using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Reflection.Metadata.Ecma335;

namespace Jogo
{
    public class Bullet : PictureBox
    {
        public int Velocidade { get; set; } = 20;

        public Bullet(int x, int y, string caminhoimagem)
        {
            Left = x;
            Top = y;
            Size = new System.Drawing.Size(200, 200);
            SizeMode = PictureBoxSizeMode.StretchImage;
            //string caminhoimagem = Path.Combine(
            //    Application.StartupPath,
            //    "assets",
            //    "bullet.png"
            //    );
            Image = Image.FromFile(caminhoimagem);
        }
        public void Mover()
        {
            Left += Velocidade;
        }
        public bool SaiuDaTela()
        {
            return Left + Width > 1920;
        }

        public bool colisao(int t, int l)
        {
            if(this.Left + Width >= l + 200 &&
           this.Top >= t &&
           this.Top + Height <= t + 200)
            {
                return true;
            }




            return false;
        }
        
    }
}
