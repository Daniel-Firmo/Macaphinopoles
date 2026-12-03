using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Jogo
{
    public partial class Game : Form
    {
        private Player jogador;
        private Player jogador2;
        private List<Enemy> inimigos = new List<Enemy>();
        private Random random = new Random();
        private int contadorSpawn = 0;


        public Game(string nome1, string nome2)
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            IniciarJogo(nome1, nome2);

        }

        private void IniciarJogo(string nome1, string nome2)
        {
            // Instanciar um objeto Player
            jogador = new Player(1);
            jogador2 = new Player(2);
            // Definir uma posição para o jogador
            jogador.Location = new Point(50, 340);
            jogador2.Location = new Point(290, 340);
            jogador.setNome(nome1);
            jogador2.setNome(nome2);
            label1.Text = jogador.Nomar();
            label8.Text = jogador2.Nomar();
            //Adicionar o Player no formulário
            Controls.Add(jogador);
            Controls.Add(jogador2);
            KeyPreview = true;

            KeyDown += Game_KeyDown;

        }
        bool teclaLPressionada = false;
        private void Game_KeyDown(object sender, KeyEventArgs e)
        {
            jogador.Mover(e.KeyCode, ClientSize.Width, ClientSize.Height);
            jogador2.Mover(e.KeyCode, ClientSize.Width, ClientSize.Height);
            label1.Location = new Point(jogador.Left, jogador.Top - 20);
            label8.Location = new Point(jogador2.Left, jogador2.Top - 20);
            if (e.KeyCode == Keys.F)
            {
                Bullet disparo = jogador.Atirar();
                Controls.Add(disparo);
            }
            if (e.KeyCode == Keys.L && !teclaLPressionada)
            {
                teclaLPressionada = true;
                Bullet disparo = jogador2.Atirar();
                Controls.Add(disparo);
            }
        }
        private void Game_KeyUp(object sender, KeyEventArgs e)
        {
            teclaLPressionada = false;
        }
        bool a = false;
        int v = 0;
        int pontos = 0;

        async private void sair(Bullet d)
        {
            await Task.Delay(500);
            v = 0;
            a = false;

            Controls.Remove(d);
            jogador2.Balas.Remove(d);
            d.Dispose();

        }



        private void CriarInimigo()
        {
            int x = ClientSize.Width;
            int y = random.Next(0, ClientSize.Height - 100);

            Enemy inimigo;

            if(random.Next(0, 100) < 30)
            {
                inimigo = new Enemyrapido(x, y);
            }
            else
            {

                inimigo = new Enemy(x, y);

            }


            inimigos.Add(inimigo);
            Controls.Add(inimigo);


        }

        private void RemoverInimigo(Enemy inimigo)
        {
            Controls.Remove(inimigo);
            inimigos.Remove(inimigo);
            inimigo.Dispose();
        }

        private void removerBala(Bullet bala)
        {
            Controls.Remove(bala);
            jogador.Balas.Remove(bala);
            bala.Dispose();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            for (int i = jogador.Balas.Count - 1; i >= 0; i--)
            {
                Bullet disparo = jogador.Balas[i];
                disparo.Mover();
                if (disparo.SaiuDaTela())
                {
                    removerBala(disparo);
                }

            }

            contadorSpawn++;

            if (contadorSpawn >= 50) { 
                CriarInimigo();
                contadorSpawn = 0;
            
            }



            for (int i = inimigos.Count - 1; i >= 0; i--) {

                Enemy inimigo = inimigos[i];
                inimigo.Mover();

                if (contadorSpawn >= 49)
                {
                    Bullet disparoe = inimigo.atirar();
                    disparoe.Velocidade = -20;

                    Controls.Add(disparoe);


                }
               
                if (inimigo.SaiuDaTela()){
                    RemoverInimigo(inimigo);
                    continue;
                }
                for (int g = inimigos.Count - 1; g >= 0; g--)
                {
                    for (int k = inimigos[g].Balas.Count - 1; k >= 0; k--)
                    {
                        inimigos[g].Balas[k].Mover();

                        if(inimigos[g].Balas[k].Left < 0)
                        {
                            Controls.Remove(inimigos[g].Balas[k]);
                            inimigos[g].Balas[k].Dispose();
                            inimigos[g].Balas.RemoveAt(k);
                            
                            continue;

                        }



                        if (inimigos[g].Balas[k].Bounds.IntersectsWith(jogador.Bounds) || inimigos[g].Balas[k].Bounds.IntersectsWith(jogador2.Bounds))
                        {
                            jogador.Vida -= 1;

                            if (jogador.Vida <= 0 || jogador2.Vida <= 0)
                            {
                                timer1.Stop();
                                Derrota derrota = new Derrota();
                                derrota.Show();
                                this.Close();
                            }
                        }
                    }

                }

                    for (int j = jogador.Balas.Count - 1; j >= 0; j--)
                {
                    Bullet disparo = jogador.Balas[j];
                    if (disparo.Bounds.IntersectsWith(inimigo.Bounds))
                    {
                        inimigo.ReceberDano();
                        removerBala(disparo);
                        break;
                    }
                }

                if (inimigo.NaoEstaVivo())
                {
                    RemoverInimigo(inimigo);
                    pontos += 10;
                    labelPontos.Text = $"Rating: {pontos}";
                    if (pontos >= 100)
                    {
                        Vitoria vitoria = new Vitoria();
                        vitoria.Show();
                        this.Close();
                    }
                    continue;
                }

                if (inimigo.Bounds.IntersectsWith(jogador.Bounds))
                {
                    jogador.Vida--;
                    jogador2.Vida--;

                    RemoverInimigo(inimigo);

                    if(jogador.Vida <= 0 || jogador2.Vida <= 0)
                    {
                        timer1.Stop();
                        Derrota derrota = new Derrota();
                        derrota.Show();
                        this.Close();
                    }
                }
                
            }



            for (int i = jogador2.Balas.Count - 1; i >= 0; i--)
            {

                Bullet disparo = jogador2.Balas[i];
                disparo.Velocidade = 100;
                if (v == 0 ) v = -disparo.Velocidade;
                disparo.Mover();
                if (disparo.SaiuDaTela())
                {
                    Controls.Remove(disparo);
                    jogador2.Balas.RemoveAt(i);
                    disparo.Dispose();
                }

                if (disparo.colisao(jogador))
                {
                    a = true;
                }
                if (a)
                {
                    jogador.Left += v == 0 ? 0 : v - 100;
                    disparo.Velocidade = v-100;
                    sair(disparo);


                }
               
            }
        }

    }
}
