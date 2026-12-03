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
    public partial class Vitoria : Form
    {
        public Vitoria()
        {
            InitializeComponent();
            List<string> data = ["se perdesse isso aqui", "com um oponente desse é facil", "se fosse o hikaru nao teria ganhado", "ganhar do caruana é rotineiro", "nada extraordinario, mais uma vitoria contra o newba caruana", "se fosse o whateverfenixz nao teria ganhado", "caruana joga igual o yves obvio que voce que ganhou"];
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
