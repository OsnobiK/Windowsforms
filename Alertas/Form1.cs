using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Alertas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       

        private void btnAlerta_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Nah i'd Win", "Gojo-san??????");
        }

        private void btnAlertaRobusto_Click(object sender, EventArgs e)
        {
            DialogResult resposta = MessageBox.Show("Deseja Retornar atraves da Morte?", "Satella:",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resposta == DialogResult.Yes)
            { MessageBox.Show("Retorno concluido"); }
            else if (resposta == DialogResult.No) 
            { MessageBox.Show("A Bruxa não permite!"); }
        }
    }
}
