using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Windows.Forms;
using System.IO;

using System.Threading.Tasks;


namespace Jogo
{
    public class Enemyrapido:Enemy
    {

        private int DirecaoVertical = 1;

        public Enemyrapido(int x, int y): base(x, y) 
        {
            
            Velocidade = 8;
            Vida = 1;
            Size = new Size(70, 70);
        }

        public override void Mover()
        {
            base.Mover();
            Top += DirecaoVertical * 3;

            if(Top <= 0 || Top + Height >= Parent.ClientSize.Height)
            {
                DirecaoVertical *= -1;
            }
        }



    }
}
