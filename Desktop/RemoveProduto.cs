using Controle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PIM_IV_Trabalho
{
    public partial class RemoveProduto : Form
    {
        public RemoveProduto()
        {
            InitializeComponent();
        }
        Cdl cd = new Cdl();
        public string user;
        public bool modeOnThemeBlack;
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Nome_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Preco_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Tipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void descricao_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void RemoveProduto_Load(object sender, EventArgs e)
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
            ERROR_SQLFALL.ForeColor = Color.Red;
            label1.ForeColor = Color.Lime;



            string[,] produtos = cd.BuscarTodosProdutoslist();
            if (produtos == null) { ERROR_SQLFALL.Visible = true; }
            else
            {
                ERROR_SQLFALL.Visible = false;

                for (int i = 0; i < produtos.GetLength(0); i++)
                {
                    Nome.Items.Add(produtos[i, 0].ToString());
                    comboBox1.Items.Add(produtos[i, 0].ToString());
                    Preco.Items.Add("R$/kg " + produtos[i, 1].ToString());

                    Tipo.Items.Add(produtos[i, 2].ToString());
                    descricao.Items.Add( produtos[i, 3].ToString());
                }
            }

        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {   this.Hide();
            CadastraProduto cp = new CadastraProduto(user);
           
            cp.Closed += (s, args) => this.Close(); cp.user = user;
            cp.modeOnThemeBlack = modeOnThemeBlack;

            cp.StartPosition = FormStartPosition.Manual;
            cp.Location = this.Location;
            cp.Show();
        }

        private void Deletar_Click(object sender, EventArgs e)
        {
            string produto = comboBox1.SelectedItem.ToString();
            if (comboBox1.SelectedItem == null) { ERROR_NULLCAMP.Visible = true; }
            else { ERROR_NULLCAMP.Visible = false;
                string message = "Tem certeza que deseja deletar o Produto?";
                string caption = "Deletando: "+produto;
                MessageBoxButtons buttons = MessageBoxButtons.YesNo;
                DialogResult result;
                result = MessageBox.Show(message, caption, buttons);
                if (result == System.Windows.Forms.DialogResult.Yes)
                {
                    if (cd.DeletarProduto(produto) == false) { ERROR_SQLFALL.Visible = true; }
                else {
                        ERROR_SQLFALL.Visible = false;

                        Nome.Items.Clear();
                        Tipo.Items.Clear();
                        Preco.Items.Clear();
                        descricao.Items.Clear();
                        comboBox1.Items.Clear();


                        string[,] produtos1 = cd.BuscarTodosProdutoslist();
                        if (produtos1 == null) { ERROR_SQLFALL.Visible = true; }
                        else
                        {
                            ERROR_SQLFALL.Visible = false;

                            for (int i = 0; i < produtos1.GetLength(0); i++)
                            {
                                Nome.Items.Add(produtos1[i, 0].ToString());
                                comboBox1.Items.Add(produtos1[i, 0].ToString());
                                Preco.Items.Add("R$ " + produtos1[i, 1].ToString());

                                Tipo.Items.Add(produtos1[i, 2].ToString());
                                descricao.Items.Add(produtos1[i, 3].ToString());
                            }
                        }



                    }
                }
                }
                
        }

       
    }
}
