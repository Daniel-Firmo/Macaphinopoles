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


        async private void sair(Bullet d)
        {
            await Task.Delay(2500);
            v = 0;
            a = false;

            Controls.Remove(d);
            jogador2.Balas.Remove(d);
            d.Dispose();

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            for (int i = jogador.Balas.Count - 1; i >= 0; i--)
            {
                Bullet disparo = jogador.Balas[i];
                disparo.Mover();
                if (disparo.SaiuDaTela())
                {
                    Controls.Remove(disparo);
                    jogador.Balas.RemoveAt(i);
                    disparo.Dispose();
                }

            }

            for (int i = jogador2.Balas.Count - 1; i >= 0; i--)
            {

                Bullet disparo = jogador2.Balas[i];
                if (v == 0 ) v = -disparo.Velocidade;
                disparo.Mover();
                if (disparo.SaiuDaTela())
                {
                    Controls.Remove(disparo);
                    jogador2.Balas.RemoveAt(i);
                    disparo.Dispose();
                }

                if (disparo.colisao(jogador.Top, jogador.Left))
                {
                    a = true;
                }
                if (a)
                {
                    jogador.Left += v == 0 ? 0 : v + 10;
                    disparo.Velocidade = v;
                    sair(disparo);


                }
            }
        }

    }
}
