using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using System.IO;

using System.Threading.Tasks;

namespace Jogo
{
    public class Enemy : PictureBox
    {

        public int Velocidade { get; set; } = 4;
        public List<Bullet> Balas { get; set; } = new List<Bullet>();
        public int Vida { get; set; } = 3;
        public string caminhoBala { get; set; } = "";
        public Enemy(int x, int y)
        {
            Size = new Size(100, 100);
            SizeMode = PictureBoxSizeMode.StretchImage;
            string caminhoImagem = Path.Combine(
                Application.StartupPath,
                "Assets",
                "caruana.jpeg"
                );
            this.caminhoBala = Path.Combine(
                Application.StartupPath,
                "assets",
                "torre.png");
        if (File.Exists(caminhoImagem))
            {
                Image = Image.FromFile(caminhoImagem);
            } else
            {
                BackColor = Color.Red;
            }
            Left = x;
            Top = y;
        }
        public virtual void Mover()
        {
            Left -= Velocidade;
        }

        public void ReceberDano(int dano = 1)
        {
            Vida -= dano;
        }

        public bool NaoEstaVivo()
        {
            return Vida <= 0;
        }


        public bool SaiuDaTela()
        {
            return Left + Width < 0;
        }

        public Bullet atirar()
        {
            Bullet disparo = new Bullet(
                Left + (Width / 2),
                Top + 80,
                this.caminhoBala
                );
            Balas.Add(disparo);
            return disparo;

        }


    }

    
}
