namespace PIM_IV_Trabalho
{
    partial class AlterarDadosC
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlterarDadosC));
            this.Confim_mensage = new System.Windows.Forms.Label();
            this.ERROR_unkowm = new System.Windows.Forms.Label();
            this.ERROR_NullVaules = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.textEmail = new System.Windows.Forms.TextBox();
            this.textNome = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Bback = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.Config = new System.Windows.Forms.Button();
            this.AlterarDados = new System.Windows.Forms.Button();
            this.labelName = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnfoto = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // Confim_mensage
            // 
            this.Confim_mensage.AutoSize = true;
            this.Confim_mensage.ForeColor = System.Drawing.Color.ForestGreen;
            this.Confim_mensage.Location = new System.Drawing.Point(169, 283);
            this.Confim_mensage.Name = "Confim_mensage";
            this.Confim_mensage.Size = new System.Drawing.Size(150, 13);
            this.Confim_mensage.TabIndex = 14;
            this.Confim_mensage.Text = "Dados Alterados com sucesso";
            this.Confim_mensage.Visible = false;
            // 
            // ERROR_unkowm
            // 
            this.ERROR_unkowm.AutoSize = true;
            this.ERROR_unkowm.ForeColor = System.Drawing.Color.Red;
            this.ERROR_unkowm.Location = new System.Drawing.Point(169, 305);
            this.ERROR_unkowm.Name = "ERROR_unkowm";
            this.ERROR_unkowm.Size = new System.Drawing.Size(237, 13);
            this.ERROR_unkowm.TabIndex = 13;
            this.ERROR_unkowm.Text = "Algum erro aconteceu, por favor tente mais tarde";
            this.ERROR_unkowm.Visible = false;
            // 
            // ERROR_NullVaules
            // 
            this.ERROR_NullVaules.AutoSize = true;
            this.ERROR_NullVaules.ForeColor = System.Drawing.Color.Red;
            this.ERROR_NullVaules.Location = new System.Drawing.Point(169, 328);
            this.ERROR_NullVaules.Name = "ERROR_NullVaules";
            this.ERROR_NullVaules.Size = new System.Drawing.Size(176, 13);
            this.ERROR_NullVaules.TabIndex = 12;
            this.ERROR_NullVaules.Text = "Precisa preencher todos os campos";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(342, 80);
            this.dateTimePicker1.MaxDate = new System.DateTime(2999, 12, 31, 0, 0, 0, 0);
            this.dateTimePicker1.MinDate = new System.DateTime(1900, 1, 1, 0, 0, 0, 0);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(252, 20);
            this.dateTimePicker1.TabIndex = 11;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // btnConfirm
            // 
            this.btnConfirm.Location = new System.Drawing.Point(342, 255);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(85, 41);
            this.btnConfirm.TabIndex = 10;
            this.btnConfirm.Text = "Confimar";
            this.btnConfirm.UseVisualStyleBackColor = true;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // textEmail
            // 
            this.textEmail.Location = new System.Drawing.Point(342, 132);
            this.textEmail.Name = "textEmail";
            this.textEmail.Size = new System.Drawing.Size(252, 20);
            this.textEmail.TabIndex = 8;
            this.textEmail.TextChanged += new System.EventHandler(this.textEmail_TextChanged);
            // 
            // textNome
            // 
            this.textNome.Location = new System.Drawing.Point(342, 30);
            this.textNome.Name = "textNome";
            this.textNome.Size = new System.Drawing.Size(252, 20);
            this.textNome.TabIndex = 5;
            this.textNome.TextChanged += new System.EventHandler(this.textNome_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(216, 130);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 20);
            this.label5.TabIndex = 3;
            this.label5.Text = "Email:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(168, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(158, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Data de Nascimento:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(168, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Nome do Usuário:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.groupBox1.Controls.Add(this.Bback);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.Config);
            this.groupBox1.Controls.Add(this.AlterarDados);
            this.groupBox1.Controls.Add(this.labelName);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Location = new System.Drawing.Point(-4, -5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(153, 389);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // Bback
            // 
            this.Bback.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Bback.Cursor = System.Windows.Forms.Cursors.Default;
            this.Bback.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Bback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Bback.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Bback.ForeColor = System.Drawing.SystemColors.Window;
            this.Bback.Location = new System.Drawing.Point(30, 336);
            this.Bback.Name = "Bback";
            this.Bback.Size = new System.Drawing.Size(91, 36);
            this.Bback.TabIndex = 11;
            this.Bback.Text = "Voltar";
            this.Bback.UseVisualStyleBackColor = false;
            this.Bback.Click += new System.EventHandler(this.Bback_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button3.Cursor = System.Windows.Forms.Cursors.Default;
            this.button3.FlatAppearance.BorderColor = System.Drawing.SystemColors.Desktop;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.SystemColors.Window;
            this.button3.Location = new System.Drawing.Point(0, 269);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(153, 38);
            this.button3.TabIndex = 4;
            this.button3.Text = "Login off";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // Config
            // 
            this.Config.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.Config.Cursor = System.Windows.Forms.Cursors.Default;
            this.Config.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonFace;
            this.Config.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Config.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Config.ForeColor = System.Drawing.SystemColors.Window;
            this.Config.Location = new System.Drawing.Point(0, 225);
            this.Config.Name = "Config";
            this.Config.Size = new System.Drawing.Size(153, 38);
            this.Config.TabIndex = 3;
            this.Config.Text = "Configurações";
            this.Config.UseVisualStyleBackColor = false;
            this.Config.Click += new System.EventHandler(this.Config_Click);
            // 
            // AlterarDados
            // 
            this.AlterarDados.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.AlterarDados.Cursor = System.Windows.Forms.Cursors.Default;
            this.AlterarDados.FlatAppearance.BorderColor = System.Drawing.SystemColors.ButtonFace;
            this.AlterarDados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AlterarDados.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AlterarDados.ForeColor = System.Drawing.SystemColors.Window;
            this.AlterarDados.Location = new System.Drawing.Point(0, 181);
            this.AlterarDados.Name = "AlterarDados";
            this.AlterarDados.Size = new System.Drawing.Size(153, 38);
            this.AlterarDados.TabIndex = 2;
            this.AlterarDados.Text = "Alterar dados";
            this.AlterarDados.UseVisualStyleBackColor = false;
            this.AlterarDados.Click += new System.EventHandler(this.button1_Click);
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.BackColor = System.Drawing.Color.Transparent;
            this.labelName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelName.ForeColor = System.Drawing.Color.White;
            this.labelName.Location = new System.Drawing.Point(40, 128);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(61, 22);
            this.labelName.TabIndex = 1;
            this.labelName.Text = "Name";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pictureBox1.Location = new System.Drawing.Point(21, 35);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 74);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnfoto
            // 
            this.btnfoto.Location = new System.Drawing.Point(478, 176);
            this.btnfoto.Name = "btnfoto";
            this.btnfoto.Size = new System.Drawing.Size(85, 41);
            this.btnfoto.TabIndex = 15;
            this.btnfoto.Text = "Procurar arquivo";
            this.btnfoto.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(354, 185);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 20);
            this.label1.TabIndex = 16;
            this.label1.Text = "Alterar Foto";
            // 
            // AlterarDadosC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(620, 379);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnfoto);
            this.Controls.Add(this.Confim_mensage);
            this.Controls.Add(this.ERROR_unkowm);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ERROR_NullVaules);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textEmail);
            this.Controls.Add(this.textNome);
            this.Name = "AlterarDadosC";
            this.Text = "AlterarDadosC";
            this.Load += new System.EventHandler(this.AlterarDadosC_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button Config;
        private System.Windows.Forms.Button AlterarDados;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.TextBox textEmail;
        private System.Windows.Forms.TextBox textNome;
        private System.Windows.Forms.Button Bback;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label ERROR_unkowm;
        private System.Windows.Forms.Label ERROR_NullVaules;
        private System.Windows.Forms.Label Confim_mensage;
        private System.Windows.Forms.Button btnfoto;
        private System.Windows.Forms.Label label1;
    }
}