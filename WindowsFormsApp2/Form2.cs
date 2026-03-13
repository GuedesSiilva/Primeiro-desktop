using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp2.Model;

namespace WindowsFormsApp2
{
    public partial class Form2 : Form
    {
        SistemaLoginEntities ctx = new SistemaLoginEntities();

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_click(object sender, EventArgs e)
        {
            if (textBox4.Text == "" || textBox2.Text == "" || textBox1.Text == "") { 
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            TbUsuario nUser = new TbUsuario();
            {
                nUser.Nome = textBox4.Text;
                nUser.Email = textBox2.Text;
                nUser.Senha = textBox1.Text;
                nUser.TipoUsuario = "Comum";
                nUser.DataCriacao = DateTime.Now;

                ctx.TbUsuario.Add(nUser);
                ctx.SaveChanges();

                MessageBox.Show("Usuário cadastrado com sucesso!");
            }
            ;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSenha_Click(object sender, EventArgs e)
        {

        }

        private void txtEmail_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
