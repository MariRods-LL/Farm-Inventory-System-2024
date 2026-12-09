using Controle;
using Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PIM_IV_Trabalho
{
    public partial class CompraProduto : Form
    {
        public CompraProduto(String user)
        {
            InitializeComponent();

        }
        Cdl cd = new Cdl();
        public string user;
        public double preco;
        public bool modeOnThemeBlack;
        private void CompraProduto_Load(object sender, EventArgs e)
        {

            if (this.modeOnThemeBlack == false)
            {

                this.BackColor = Color.White;
                foreach (Control controle in this.Controls)
                {
                    if (controle is Label label)
                    {
                        label.ForeColor = Color.Black;
                    }

                }

            }
            else
            {

                this.BackColor = Color.Gray;

                foreach (Control controle in this.Controls)
                {

                    if (controle is Label label)
                    {
                        label.ForeColor = Color.White;
                    }

                }
            }
            ERROR_SQLFALL.ForeColor = Color.Red;
            label1.ForeColor = Color.Lime;






            string[,] produtos = cd.BuscarTodosProdutos();
            if (produtos == null) { ERROR_SQLFALL.Visible = true; }
            else
            {
                ERROR_SQLFALL.Visible = false;

                for (int i = 0; i < produtos.GetLength(0); i++)
                {
                    comboBox1.Items.Add(produtos[i, 0]);
                   
                }
            }
            
            
         }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void voltarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Menu menu = new Menu(user);
            menu.user = user;
            menu.modeOnThemeBlack = modeOnThemeBlack;
            menu.Closed += (s, args) => this.Close();
            menu.Show();
            menu.StartPosition = FormStartPosition.Manual;
            menu.Location = this.Location;
        }

        private void domainUpDown1_SelectedItemChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                string produto = comboBox1.SelectedItem.ToString();
                int qta = (int)numericUpQuantidade.Value;
                this.Hide();

                ComprarProduto2 cp2 = new ComprarProduto2();
               
                cp2.Closed += (s, args) => this.Close();
               cp2.user = user;
                cp2.nameP = produto;
                cp2.Qta = qta;
                cp2.modeOnThemeBlack = modeOnThemeBlack;
                cp2.StartPosition = FormStartPosition.Manual;
                cp2.Location = this.Location;
                cp2.Show();
                
                
            }
            else
            {
                MessageBox.Show("Por favor, selecione um alimento.");
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                
                    int qta = (int)numericUpQuantidade.Value;
                    label_Valor.Text = "Valor Total: R$" + (this.preco * qta);

                

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBox1.SelectedItem != null)
            {
                this.preco = cd.BuscarProdutoPreco(comboBox1.SelectedItem.ToString());
                if (this.preco != 0)
                {
                    label_preco.Text = "Preço /kg : R$" + this.preco;
                    int qta = (int)numericUpQuantidade.Value;
                    label_Valor.Text = "Valor Total: R$" + (this.preco * qta);

                }

            }
        }

        private void label_preco_Click(object sender, EventArgs e)
        {

        }

        private void label_Valor_Click(object sender, EventArgs e)
        {

        }
    }
}
