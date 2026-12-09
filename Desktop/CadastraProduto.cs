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
using static Modelo.mdl;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PIM_IV_Trabalho
{
    public partial class CadastraProduto : Form
    {
        public CadastraProduto(String User)
        {
            InitializeComponent();
        }
      
        Cdl cd = new Cdl();
        public string user;
        public bool modeOnThemeBlack;
        private void CadastraProduto_Load(object sender, EventArgs e)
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
            ERROR_NullC.ForeColor = Color.Red;
            Message_confirm.ForeColor = Color.ForestGreen;
            ERROR_NotP.ForeColor = Color.Red;


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBoxNomeP_TextChanged(object sender, EventArgs e)
        {
            Message_confirm.Visible = false;
        }

        private void textBoxPreco_TextChanged(object sender, EventArgs e)
        {
            Message_confirm.Visible = false;
        }

        private void comboBoxTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            Message_confirm.Visible = false;
        }

        private void textBoxDescricao_TextChanged(object sender, EventArgs e)
        {
            Message_confirm.Visible = false;
        }

        private void btnConfimar_Click(object sender, EventArgs e)
        { if (textBoxNomeP.Text == "" || textBoxPreco.Text == "" || comboBoxTipo.Text == "")
            {
                ERROR_NullC.Visible = true;
            }
            else
            {   ERROR_NullC.Visible =false;
                string Nome = textBoxNomeP.Text;
                string des = textBoxDescricao.Text;
                double preco = Convert.ToDouble(textBoxPreco.Text);
                string tipo = comboBoxTipo.Text;
                if (cd.CadastarProduto(Nome, preco, tipo, des) == false)
                {
                    ERROR_NotP.Visible = true;
                    Message_confirm.Visible = false;
                }
                else { ERROR_NotP.Visible = false; Message_confirm.Visible = true; }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            textBoxNomeP.Text = "";
            textBoxDescricao.Text = string.Empty;
            textBoxPreco.Text = string.Empty;
        }

        private void RemoverProduto_Click(object sender, EventArgs e)
        { 
            this.Hide();
            RemoveProduto rp = new RemoveProduto();
            rp.Closed += (s, args) => this.Close();
            rp.modeOnThemeBlack = modeOnThemeBlack;
            rp.user = user;
            rp.Show();
            rp.StartPosition = FormStartPosition.Manual;
            rp.Location = this.Location;
        }

        private void voltarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Menu menu = new Menu(user);
            
            menu.Closed += (s, args) => this.Close();menu.user = user;
            menu.modeOnThemeBlack = modeOnThemeBlack;
            menu.Show();
            menu.StartPosition = FormStartPosition.Manual;
            menu.Location = this.Location;
        }

        private void ERROR_NotP_Click(object sender, EventArgs e)
        {


        }
    }
}
