namespace PIM_IV_Trabalho
{
    partial class Menu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.cofiguraçãoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.perfilToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBoxCP = new System.Windows.Forms.GroupBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label_CasProduto = new System.Windows.Forms.Label();
            this.labelWellcome = new System.Windows.Forms.Label();
            this.groupBoxVP = new System.Windows.Forms.GroupBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBoxCCP = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            this.groupBoxCP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBoxVP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.groupBoxCCP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cofiguraçãoToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // cofiguraçãoToolStripMenuItem
            // 
            this.cofiguraçãoToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.perfilToolStripMenuItem,
            this.sairToolStripMenuItem});
            this.cofiguraçãoToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.cofiguraçãoToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.cofiguraçãoToolStripMenuItem.Name = "cofiguraçãoToolStripMenuItem";
            this.cofiguraçãoToolStripMenuItem.Size = new System.Drawing.Size(114, 24);
            this.cofiguraçãoToolStripMenuItem.Text = "Configuração";
            this.cofiguraçãoToolStripMenuItem.Click += new System.EventHandler(this.cofiguraçãoToolStripMenuItem_Click);
            // 
            // perfilToolStripMenuItem
            // 
            this.perfilToolStripMenuItem.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.perfilToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.perfilToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.perfilToolStripMenuItem.Name = "perfilToolStripMenuItem";
            this.perfilToolStripMenuItem.Size = new System.Drawing.Size(115, 24);
            this.perfilToolStripMenuItem.Text = "Perfil";
            this.perfilToolStripMenuItem.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.perfilToolStripMenuItem.Click += new System.EventHandler(this.perfilToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.sairToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(115, 24);
            this.sairToolStripMenuItem.Text = "Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // groupBoxCP
            // 
            this.groupBoxCP.BackColor = System.Drawing.Color.LimeGreen;
            this.groupBoxCP.Controls.Add(this.pictureBox1);
            this.groupBoxCP.Controls.Add(this.label_CasProduto);
            this.groupBoxCP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.groupBoxCP.Location = new System.Drawing.Point(562, 91);
            this.groupBoxCP.Name = "groupBoxCP";
            this.groupBoxCP.Size = new System.Drawing.Size(226, 143);
            this.groupBoxCP.TabIndex = 2;
            this.groupBoxCP.TabStop = false;
            this.groupBoxCP.Enter += new System.EventHandler(this.groupBoxCP_Enter);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = global::PIM_IV_Trabalho.Properties.Resources.produto;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(98, 31);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(50, 50);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // label_CasProduto
            // 
            this.label_CasProduto.AutoSize = true;
            this.label_CasProduto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_CasProduto.ForeColor = System.Drawing.Color.White;
            this.label_CasProduto.Location = new System.Drawing.Point(24, 99);
            this.label_CasProduto.Name = "label_CasProduto";
            this.label_CasProduto.Size = new System.Drawing.Size(177, 24);
            this.label_CasProduto.TabIndex = 0;
            this.label_CasProduto.Text = "Cadastrar Produto";
            this.label_CasProduto.Click += new System.EventHandler(this.label_CasProduto_Click);
            // 
            // labelWellcome
            // 
            this.labelWellcome.AutoSize = true;
            this.labelWellcome.BackColor = System.Drawing.Color.Transparent;
            this.labelWellcome.Font = new System.Drawing.Font("Arial Narrow", 21.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelWellcome.Location = new System.Drawing.Point(24, 40);
            this.labelWellcome.Name = "labelWellcome";
            this.labelWellcome.Size = new System.Drawing.Size(165, 33);
            this.labelWellcome.TabIndex = 3;
            this.labelWellcome.Text = "Olá, Usuário!";
            this.labelWellcome.Click += new System.EventHandler(this.labelWellcome_Click);
            // 
            // groupBoxVP
            // 
            this.groupBoxVP.BackColor = System.Drawing.Color.LimeGreen;
            this.groupBoxVP.Controls.Add(this.pictureBox2);
            this.groupBoxVP.Controls.Add(this.label2);
            this.groupBoxVP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.groupBoxVP.Location = new System.Drawing.Point(285, 91);
            this.groupBoxVP.Name = "groupBoxVP";
            this.groupBoxVP.Size = new System.Drawing.Size(226, 143);
            this.groupBoxVP.TabIndex = 3;
            this.groupBoxVP.TabStop = false;
            this.groupBoxVP.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::PIM_IV_Trabalho.Properties.Resources.lupa;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(90, 31);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(62, 50);
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(24, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(179, 24);
            this.label2.TabIndex = 0;
            this.label2.Text = "Visualizar Produto";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // groupBoxCCP
            // 
            this.groupBoxCCP.BackColor = System.Drawing.Color.LimeGreen;
            this.groupBoxCCP.Controls.Add(this.label3);
            this.groupBoxCCP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.groupBoxCCP.Location = new System.Drawing.Point(12, 91);
            this.groupBoxCCP.Name = "groupBoxCCP";
            this.groupBoxCCP.Size = new System.Drawing.Size(226, 143);
            this.groupBoxCCP.TabIndex = 4;
            this.groupBoxCCP.TabStop = false;
            this.groupBoxCCP.Enter += new System.EventHandler(this.groupBoxCCP_Enter);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(24, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(169, 24);
            this.label3.TabIndex = 0;
            this.label3.Text = "Comprar Produto";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.LimeGreen;
            this.pictureBox3.BackgroundImage = global::PIM_IV_Trabalho.Properties.Resources.carrinho;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox3.Location = new System.Drawing.Point(55, 110);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(142, 77);
            this.pictureBox3.TabIndex = 1;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::PIM_IV_Trabalho.Properties.Resources.edit2;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 282);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.groupBoxCCP);
            this.Controls.Add(this.groupBoxVP);
            this.Controls.Add(this.labelWellcome);
            this.Controls.Add(this.groupBoxCP);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Menu";
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.Menu_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBoxCP.ResumeLayout(false);
            this.groupBoxCP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBoxVP.ResumeLayout(false);
            this.groupBoxVP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.groupBoxCCP.ResumeLayout(false);
            this.groupBoxCCP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cofiguraçãoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem perfilToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBoxCP;
        private System.Windows.Forms.Label label_CasProduto;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupBoxVP;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBoxCCP;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.Label labelWellcome;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}