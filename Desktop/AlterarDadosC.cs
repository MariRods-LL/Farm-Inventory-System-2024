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
using static Controle.Cdl;
using Controle;
using Modelo;

namespace PIM_IV_Trabalho
{
    public partial class AlterarDadosC : Form
    {
        public AlterarDadosC(String User)
        {
            InitializeComponent();
            labelName.Text = User;

        }



        Cdl cd = new Cdl();
        public String user;
        public bool modeOnThemeBlack;




        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void textNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void textEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void textPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            String name = textNome.Text;
            String email = textEmail.Text;
            String data = Convert.ToString(dateTimePicker1.Value);


            try
            {
                if (name == "" || email == "" || data == "")
                {
                    ERROR_NullVaules.Visible = true;
                }
                else
                {
                    ERROR_NullVaules.Visible = false; ERROR_unkowm.Visible = false;

                    if (cd.AtualizarUsuario(user, name, email, data) == false)
                    {
                        ERROR_unkowm.Text = "Um erro aconteceu no servidor, tente mais tarde.";
                        ERROR_unkowm.Visible = true;
                    }
                    else
                    {
                        user = textNome.Text; email = textEmail.Text; data = Convert.ToString(dateTimePicker1.Value);
                        ERROR_unkowm.Visible = false; Confim_mensage.Visible = true;
                    }
                }
            }
            catch (Exception E)
            {
                ERROR_unkowm.Text = "Um erro aconteceu no servidor, tente mais tarde.";
                ERROR_unkowm.Visible = true;
            }
        }

        private void Bback_Click(object sender, EventArgs e)
        {
            this.Hide();
            Perfil P = new Perfil(user);
            P.user = user;
            P.Closed += (s, args) => this.Close();
            P.Show();
            P.modeOnThemeBlack = modeOnThemeBlack;

            P.StartPosition = FormStartPosition.Manual;
            P.Location = this.Location;
        }

        private void Config_Click(object sender, EventArgs e)
        {
            this.Hide();
            Configurações c = new Configurações(user);
            c.Closed += (s, args) => this.Close();
            c.user = user;
            c.modeOnThemeBlack = modeOnThemeBlack;
            c.Show();
            c.StartPosition = FormStartPosition.Manual;
            c.Location = this.Location;
        }

        private void button3_Click(object sender, EventArgs e)
        {

            this.Hide();
            Login login = new Login();
            login.Closed += (s, args) => this.Close();
            login.Show();
            login.StartPosition = FormStartPosition.Manual;
            login.Location = this.Location;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void AlterarDadosC_Load(object sender, EventArgs e)
        {
            var (Nome, Email, Data) = cd.BuscarUsuario(user);
            textNome.Text = Nome;
            textEmail.Text = Email;
            dateTimePicker1.Value = DateTime.Parse(Data);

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
            Confim_mensage.ForeColor = Color.ForestGreen;
            ERROR_unkowm.ForeColor = Color.Red;
            ERROR_NullVaules.ForeColor = Color.Red;



        }
    }
}
