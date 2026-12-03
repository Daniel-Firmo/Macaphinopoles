using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Jogo
{
    public partial class Derrota : Form
    {
        public Derrota()
        {
            InitializeComponent();
            List<string> data = ["voce desconectou e o caruana ganhou", "voce tomou o mate do pastor pro caruana", "voce piscou e o caruana sabotou o jogo", "voce deixou o caruana ganhar para ele nao ficar tristinho", "voce tomou o gambyves", "o caruana te pagou para deixa-lo ganhar", "dia de sorte do caruana", "voce é o daniel pastelico?"];
            string sorteado = "brin de calcinha";
            if (data.Count > 0)
            {
                int indice = Random.Shared.Next(data.Count);
                sorteado = data[indice];
            }

            label1.Text = sorteado;
        }


        

        
        private void button1_Click(object sender, EventArgs e)
        {
            Nomeaar nomear = new Nomeaar();
            nomear.Show();
            this.Close();
        }
    }
}
