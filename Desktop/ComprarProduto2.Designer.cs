namespace PIM_IV_Trabalho
{
    partial class ComprarProduto2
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.voltarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label_Produto = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.comboBox_P = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.BtnContinuar = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label_ValorP = new System.Windows.Forms.Label();
            this.label_ValorTotal = new System.Windows.Forms.Label();
            this.ERROR_NULLVAULES = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.ERROR_SQLFALL = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.voltarToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(516, 28);
            this.menuStrip1.TabIndex = 9;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // voltarToolStripMenuItem
            // 
            this.voltarToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.voltarToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.voltarToolStripMenuItem.Name = "voltarToolStripMenuItem";
            this.voltarToolStripMenuItem.Size = new System.Drawing.Size(63, 24);
            this.voltarToolStripMenuItem.Text = "Voltar";
            this.voltarToolStripMenuItem.Click += new System.EventHandler(this.voltarToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(101, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 31);
            this.label1.TabIndex = 10;
            this.label1.Text = "Sua Compra";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(67, 112);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 17);
            this.label2.TabIndex = 11;
            this.label2.Text = "Seu produto:";
            // 
            // label_Produto
            // 
            this.label_Produto.AutoSize = true;
            this.label_Produto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_Produto.Location = new System.Drawing.Point(163, 112);
            this.label_Produto.Name = "label_Produto";
            this.label_Produto.Size = new System.Drawing.Size(40, 17);
            this.label_Produto.TabIndex = 12;
            this.label_Produto.Text = "none";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(29, 237);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(138, 17);
            this.label4.TabIndex = 13;
            this.label4.Text = "Meio de Pagamento:";
            // 
            // comboBox_P
            // 
            this.comboBox_P.FormattingEnabled = true;
            this.comboBox_P.Items.AddRange(new object[] {
            "Débito",
            "Crédito",
            "Pix"});
            this.comboBox_P.Location = new System.Drawing.Point(190, 237);
            this.comboBox_P.Name = "comboBox_P";
            this.comboBox_P.Size = new System.Drawing.Size(143, 21);
            this.comboBox_P.TabIndex = 14;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(20, 146);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 17);
            this.label5.TabIndex = 15;
            this.label5.Text = "Valor cada Unidade:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(76, 183);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(81, 17);
            this.label6.TabIndex = 16;
            this.label6.Text = "Valor Total:";
            // 
            // BtnContinuar
            // 
            this.BtnContinuar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.BtnContinuar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnContinuar.ForeColor = System.Drawing.Color.White;
            this.BtnContinuar.Location = new System.Drawing.Point(228, 291);
            this.BtnContinuar.Name = "BtnContinuar";
            this.BtnContinuar.Size = new System.Drawing.Size(105, 47);
            this.BtnContinuar.TabIndex = 17;
            this.BtnContinuar.Text = "Continuar";
            this.BtnContinuar.UseVisualStyleBackColor = false;
            this.BtnContinuar.Click += new System.EventHandler(this.BtnContinuar_ClickAsync);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::PIM_IV_Trabalho.Properties.Resources.Ilustração_Carrinho_de_Compras_PNG_2166914962;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(352, 43);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(133, 99);
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // label_ValorP
            // 
            this.label_ValorP.AutoSize = true;
            this.label_ValorP.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ValorP.Location = new System.Drawing.Point(187, 146);
            this.label_ValorP.Name = "label_ValorP";
            this.label_ValorP.Size = new System.Drawing.Size(40, 17);
            this.label_ValorP.TabIndex = 19;
            this.label_ValorP.Text = "none";
            // 
            // label_ValorTotal
            // 
            this.label_ValorTotal.AutoSize = true;
            this.label_ValorTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_ValorTotal.Location = new System.Drawing.Point(187, 183);
            this.label_ValorTotal.Name = "label_ValorTotal";
            this.label_ValorTotal.Size = new System.Drawing.Size(40, 17);
            this.label_ValorTotal.TabIndex = 20;
            this.label_ValorTotal.Text = "none";
            // 
            // ERROR_NULLVAULES
            // 
            this.ERROR_NULLVAULES.AutoSize = true;
            this.ERROR_NULLVAULES.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ERROR_NULLVAULES.ForeColor = System.Drawing.Color.Red;
            this.ERROR_NULLVAULES.Location = new System.Drawing.Point(12, 306);
            this.ERROR_NULLVAULES.Name = "ERROR_NULLVAULES";
            this.ERROR_NULLVAULES.Size = new System.Drawing.Size(206, 15);
            this.ERROR_NULLVAULES.TabIndex = 21;
            this.ERROR_NULLVAULES.Text = "Preenche o valor do campo primeiro";
            this.ERROR_NULLVAULES.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(352, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 34);
            this.label3.TabIndex = 22;
            this.label3.Text = "Confima sua compra\r\nantes de continuar\r\n";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ERROR_SQLFALL
            // 
            this.ERROR_SQLFALL.AutoSize = true;
            this.ERROR_SQLFALL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ERROR_SQLFALL.ForeColor = System.Drawing.Color.Red;
            this.ERROR_SQLFALL.Location = new System.Drawing.Point(377, 276);
            this.ERROR_SQLFALL.Name = "ERROR_SQLFALL";
            this.ERROR_SQLFALL.Size = new System.Drawing.Size(97, 45);
            this.ERROR_SQLFALL.TabIndex = 23;
            this.ERROR_SQLFALL.Text = "Ocorreu um erro\r\nno servidor tente\r\nmais tarde\r\n";
            this.ERROR_SQLFALL.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(163, 183);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(26, 17);
            this.label7.TabIndex = 24;
            this.label7.Text = "R$";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(163, 146);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(26, 17);
            this.label8.TabIndex = 25;
            this.label8.Text = "R$";
            // 
            // ComprarProduto2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 371);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.ERROR_SQLFALL);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ERROR_NULLVAULES);
            this.Controls.Add(this.label_ValorTotal);
            this.Controls.Add(this.label_ValorP);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.BtnContinuar);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboBox_P);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label_Produto);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "ComprarProduto2";
            this.Text = "Comprar Produto";
            this.Load += new System.EventHandler(this.ComprarProduto2_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem voltarToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label_Produto;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboBox_P;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button BtnContinuar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label_ValorP;
        private System.Windows.Forms.Label label_ValorTotal;
        private System.Windows.Forms.Label ERROR_NULLVAULES;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label ERROR_SQLFALL;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}