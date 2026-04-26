using System;
using System.Windows.Forms;

namespace AnalisadorMegaSena
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void meuJogoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAnaliseJogoPessoal child = new FormAnaliseJogoPessoal();
            child.MdiParent = this;
            child.Show();
            
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Programa escrito por: Leandro Soares\n E-mail: leandrossce@yahoo.com.br");
        }

        private void gerarAleatóriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAleatorio child = new FormAleatorio();
            child.MdiParent = this;
            child.Show();

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frequênciasMáximasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormFrequenciasMaximas child = new FormFrequenciasMaximas();
            child.MdiParent = this;
            child.Show();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
