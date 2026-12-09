using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Modelo.mdl;

namespace PIM_IV_Trabalho
{
    public partial class Configurações : Form
    {
        public Configurações(String User)
        {
            InitializeComponent();
            labelName.Text = User;
        }
        public String user;
        public bool modeOnThemeBlack;
        private void Configurações_Load(object sender, EventArgs e)
        {
            if (this.modeOnThemeBlack == false)
            {
                button4.Text = "Modo escuro: Desligado";
                

                Color backColor = Color.White;
                groupBox2.BackColor = backColor;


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
                button4.Text = "Modo escuro: Ligado";
                Color backColor = Color.Gray;
                groupBox2.BackColor = backColor;




                foreach (Control controle in this.Controls)
                {

                    if (controle is Label label)
                    {
                        label.ForeColor = Color.White;
                    }

                }
            }
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void LoginOf_Click(object sender, EventArgs e)
        {
                this.Hide();
                Login login = new Login();
                login.Closed += (s, args) => this.Close();
            login.StartPosition = FormStartPosition.Manual;
            login.Location = this.Location;
            login.Show();
        }

        private void Alteradados_Click(object sender, EventArgs e)
        {
            this.Hide();
            AlterarDadosC ac = new AlterarDadosC(user);
            ac.user = user;
            ac.modeOnThemeBlack = modeOnThemeBlack;
            ac.Closed += (s, args) => this.Close();
            ac.StartPosition = FormStartPosition.Manual;
            ac.Location = this.Location;
            ac.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {

            this.Hide();
            Perfil P = new Perfil(user);
            P.user = user;
            P.modeOnThemeBlack = modeOnThemeBlack;
            P.Closed += (s, args) => this.Close();
            P.StartPosition = FormStartPosition.Manual;
            P.Location = this.Location;
            P.Show();
        }

        private void button_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (this.modeOnThemeBlack == false)
            {
                button4.Text = "Modo escuro: Ligado";
                this.modeOnThemeBlack = true;
                
               Color backColor = Color.Gray;
                groupBox2.BackColor = backColor;


                foreach (Control controle in this.Controls)
                {

                    if (controle is Label label)
                    {
                        label.ForeColor = Color.White;
                    }
                
                }

            }
            else
            {
                button4.Text = "Modo escuro: Desligado";
                this.modeOnThemeBlack = false;
               Color backColor =  Color.White;
               groupBox2.BackColor = backColor;




                foreach (Control controle in this.Controls)
                {

                    if (controle is Label label)
                    {
                        label.ForeColor = Color.Black;
                    }

                }
            }
        }
    }
}
