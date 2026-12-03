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

        public int Vida { get; set; } = 3;

        public Enemy(int x, int y)
        {
            Size = new Size(100, 100);
            SizeMode = PictureBoxSizeMode.StretchImage;
            string caminhoImagem = Path.Combine(
                Application.StartupPath,
                "Assets",
                "caruana.jpeg"
                );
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
    }
}
