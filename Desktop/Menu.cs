using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Modelo.mdl;

namespace PIM_IV_Trabalho
{
    public partial class Menu : Form
    {
        public Menu(String User) {
            InitializeComponent();
            this.labelWellcome.Text = "Olá, " + User + "!"; }
           public String user;
        public bool modeOnThemeBlack;
        private void label_CasProduto_Click(object sender, EventArgs e)
        {
            CadastraProduto cp = new CadastraProduto(user);
            this.Hide();
            cp.modeOnThemeBlack = modeOnThemeBlack;
            cp.user = user;
            cp.Closed += (s, args) => this.Close();
            cp.StartPosition = FormStartPosition.Manual;
            cp.Location = this.Location;
            cp.Show();

        }

        private void perfilToolStripMenuIteSm_Click(object sender, EventArgs e)
        {
            Perfil p = new Perfil(user);
            p.Closed += (s, args) => this.Close();
            p.Show();
            p.modeOnThemeBlack = modeOnThemeBlack;
            p.StartPosition = FormStartPosition.Manual;
            p.Location = this.Location;
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            this.Hide();
            CompraProduto cp = new CompraProduto(user);
            cp.user = user;
            cp.modeOnThemeBlack = modeOnThemeBlack;
            cp.Show();
            cp.StartPosition = FormStartPosition.Manual;
            cp.Location = this.Location;
            


        }

        private void groupBoxCCP_Enter(object sender, EventArgs e)
        {

        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        private void groupBoxCP_Enter(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Hide();
            VisualizaProduto vp = new VisualizaProduto();
            vp.user = user;
            vp.modeOnThemeBlack = modeOnThemeBlack;
            vp.StartPosition = FormStartPosition.Manual;
            vp.Location = this.Location;
            vp.Show();

        }
 
        private void labelWellcome_Click(object sender, EventArgs e)
        {
           
        }

        private void cofiguraçãoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void perfilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Perfil P = new Perfil(user);
            P.user = user;
            P.modeOnThemeBlack = modeOnThemeBlack;
            P.Closed += (s, args) => this.Close();
            P.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }
    }
}

