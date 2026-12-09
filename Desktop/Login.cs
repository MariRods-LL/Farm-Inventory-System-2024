using Controle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PIM_IV_Trabalho
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            textBox_Password.Text = "";
            textBox_Password.PasswordChar = '*';
            textBox_Password.MaxLength = 14;
        }

        private void textBox_User_TextChanged(object sender, EventArgs e)
        {
            if (textBox_User.Text == "") { Error_UserNotF.Visible = true; }
            else { Error_UserNotF.Visible = false; }
        }

        private void textBox_Password_TextChanged(object sender, EventArgs e)
        {
            if (textBox_User.Text == "") { Error_Password.Visible = true; }
            else { Error_Password.Visible = false; }
        }

        private void button_Login_Click(object sender, EventArgs e)
        {
           
            if (textBox_User.Text == "") { Error_UserNotF.Visible = true; }
            else
            {
                string password = textBox_Password.Text;
                string nome = textBox_User.Text;
                
                Cdl cdl = new Cdl();
                try
                {
                     if (cdl.LoginUsuario(password,nome) == false) { Error_UserNotF.Visible = true; }
                     else {
                        Error_UserNotF.Visible = false;
                    this.Hide();
                    Menu menu = new Menu(textBox_User.Text);
                    menu.user = textBox_User.Text;
                    menu.Closed += (s, args) => this.Close();
                    menu.Show();
                    menu.StartPosition = FormStartPosition.Manual;
                    menu.Location = this.Location; }
                    
                }

                catch (Exception E)
                {
                    Error_UserNotF.Visible = true;
                    Error_UserNotF.Text = "Ocorre um erro ao acessar ao servidor, tente mais tarde.";
                }
                
            }
            

           


        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void linkLabelLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Caminho do arquivo HTML local
            string caminhoHtml = Path.Combine(Application.StartupPath, "[Enter the path to the file here]/index.html");

            if (File.Exists(caminhoHtml)) // Verifica se o arquivo existe
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = caminhoHtml,
                        UseShellExecute = true // Necessário para abrir arquivos locais
                    });
                }
                catch (Exception ex)
                {
                    
                }
            }



        }
    }
}
