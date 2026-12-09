using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static PIM_IV_Trabalho.Menu;
using static Modelo.mdl;
using Modelo;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Controle;
using System.Reflection.Emit;
namespace PIM_IV_Trabalho
{
    public partial class Perfil : Form
    {
        public Perfil(String User)
        {
            InitializeComponent();
            labelName.Text = User;
            
        }
        Cdl cd = new Cdl();
        public string user;
        public bool modeOnThemeBlack;

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void bAlterar_Click(object sender, EventArgs e)
        {
            this.Hide();
            AlterarDadosC ac = new AlterarDadosC(user);
            ac.Closed += (s, args) => this.Close();ac.user = user;
            ac.modeOnThemeBlack = modeOnThemeBlack;

            
            ac.Show();
            ac.StartPosition = FormStartPosition.Manual;
            ac.Location = this.Location;
        }

        private void Bback_Click(object sender, EventArgs e)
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

        private void Bconfig_Click(object sender, EventArgs e)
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
            login.StartPosition = FormStartPosition.Manual;
            login.Location = this.Location;
            login.Show();
        }

        private void labelName_Click(object sender, EventArgs e)
        { 
            

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
            
        }

        private void Perfil_Load(object sender, EventArgs e)
        {
            var (Nome, Email, Data) = cd.BuscarUsuario(user);

            labelnome.Text = Nome ?? "Nome não encontrado"; 
            labelEmail.Text = Email ?? "Email não encontrado"; 
            labelData.Text = Data ?? "Data não encontrada";


            if (this.modeOnThemeBlack == false)
            {

                this.groupBox2.BackColor = Color.White;
                label2.ForeColor = Color.Black;
                label3.ForeColor = Color.Black;
                label5.ForeColor = Color.Black;
                labelnome.ForeColor = Color.Black;
                labelData.ForeColor = Color.Black;
                labelEmail.ForeColor = Color.Black;



            }
            else
            {

                this.groupBox2.BackColor = Color.Gray;
                label2.ForeColor = Color.White;
                label3.ForeColor = Color.White;
                label5.ForeColor = Color.White;
                labelnome.ForeColor = Color.White;
                labelData.ForeColor = Color.White;
                labelEmail.ForeColor = Color.White;
            }

        }

        private void labelEmail_Click(object sender, EventArgs e)
        {

        }

        private void labelData_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
