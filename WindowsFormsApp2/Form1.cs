using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp2.Model;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        SistemaLoginEntities ctx = new SistemaLoginEntities();

        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            var usuarioBuscado = ctx.TbUsuario.FirstOrDefault(x => x.Email == textBox2.Text && x.Senha == textBox1.Text);

            if (usuarioBuscado == null)
            {
                MessageBox.Show("Usuário ou senha incorretos!");
                return;
            }
            else
            {
                MessageBox.Show("Bem-vindo, " + usuarioBuscado.Nome + "!");
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new Form2().Show();
        }
    }
}
