using Controle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PIM_IV_Trabalho
{
    public partial class VisualizaProduto : Form
    {
        public VisualizaProduto()
        {
            InitializeComponent();
        }
        Cdl cd = new Cdl();
        public string user;
        public bool modeOnThemeBlack;
        private void buttonVerMais_Click(object sender, EventArgs e)
        {
            Verproduto1 verproduto = new Verproduto1();

            verproduto.Show();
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

        private void VisualizaProduto_Load(object sender, EventArgs e)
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





            string[,] produtos = cd.BuscarPedidos(user);
          if (produtos == null) { ERROR_SQLFALL.Visible = true; }
         else
           {
                ERROR_SQLFALL.Visible = false;

               for (int i = 0; i < produtos.GetLength(0); i++)
               {
                    Nome.Items.Add(produtos[i,0].ToString());
                    Preco.Items.Add("R$ "+ produtos[i, 1].ToString());
                    Qta.Items.Add(produtos[i, 2].ToString());
                    Valor_Total.Items.Add("R$ " + produtos[i, 3].ToString());
                }
            }
        }

        private void Nome_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Preco_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Qta_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Valor_Total_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ERROR_SQLFALL_Click(object sender, EventArgs e)
        {

        }
    }
}
