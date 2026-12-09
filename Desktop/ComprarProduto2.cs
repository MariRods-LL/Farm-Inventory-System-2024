using Controle;
using Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace PIM_IV_Trabalho
{
    public partial class ComprarProduto2 : Form
    {
        public ComprarProduto2()
        {
            InitializeComponent();
        }
        public string user;
        public string nameP;
        public int Qta;
        public double values;
        public double valuesTotal;
        public bool modeOnThemeBlack;
        Cdl cdl = new Cdl();
        private void ComprarProduto2_Load(object sender, EventArgs e)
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
            ERROR_NULLVAULES.ForeColor = Color.Red;
            ERROR_SQLFALL.ForeColor = Color.Red;
            label1.ForeColor = Color.Lime;





            label_Produto.Text = Qta + " de " + nameP;
            (string Name, double Preco, string Tipo, string Descricao) =
                cdl.BuscarProduto(nameP);
            if (Name == null && Preco == 0 && Tipo == null)
            {
                ERROR_SQLFALL.Visible = true;
            }
            else
            {
                values = Preco; valuesTotal = Qta * Preco;
                label_ValorP.Text = values.ToString();
                label_ValorTotal.Text = valuesTotal.ToString();
            }

        }

        private void voltarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            CompraProduto cp = new CompraProduto(user);
            cp.user = user;
            cp.modeOnThemeBlack = modeOnThemeBlack;

            cp.StartPosition = FormStartPosition.Manual;
            cp.Location = this.Location; cp.Show();
        }

        private void BtnContinuar_ClickAsync(object sender, EventArgs e)
        {
           

            string CaminhoHtml = "[Enter the path to the file here]./pagamento.html";
            Configlocal configlocal = new Configlocal();


            if (!File.Exists(CaminhoHtml))
            {
                MessageBox.Show("Página não encontrado!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var paymentData = new
            {
                CardName = "test",
                CardNumber = "1234-5678-9101-1121",
                ExpiryDate = "11/11",
                Cvv = "111"
            };

            try
            {
                var resultado = configlocal.EnviarDadosPagamentoAsync(paymentData);
                if (ProcessarResposta(resultado.ToString()) == true)
                {

                    // Sucesso na compra
                    if (cdl.FazerPedido(user, nameP, values, Qta, valuesTotal) == false)
                    {
                        ERROR_SQLFALL.Visible = true;
                    }
                    else
                    {
                        this.Hide();
                        var cp = new CompraProduto(user)
                        {
                            user = user,
                            modeOnThemeBlack = modeOnThemeBlack,
                            StartPosition = FormStartPosition.Manual,
                            Location = this.Location
                        };
                        MessageBox.Show("Compra realizada com Sucesso.");
                        cp.Show();
                    }
                }
            }


            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ERROR_SQLFALL.Visible = true;
            }
        }
        private bool ProcessarResposta(String resultado)
        {
            dynamic responseData = JsonSerializer.Deserialize<dynamic>(resultado);
            if (responseData?.message == "Compra realizada com Sucesso")
            {
                return true;
            }
            else
            {
                MessageBox.Show("Pagamento aceito, mas ocorreu um erro ao confirmar a compra.");
                return false;
            }


        }
        



    }
}

