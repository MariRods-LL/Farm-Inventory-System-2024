namespace PIM_IV_Trabalho
{
    partial class RemoveProduto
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
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.Descricao1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.descricao = new System.Windows.Forms.ListBox();
            this.Tipo = new System.Windows.Forms.ListBox();
            this.Preco = new System.Windows.Forms.ListBox();
            this.Nome = new System.Windows.Forms.ListBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.Deletar = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.ERROR_SQLFALL = new System.Windows.Forms.Label();
            this.ERROR_NULLCAMP = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.menuStrip2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip2.Size = new System.Drawing.Size(620, 28);
            this.menuStrip2.TabIndex = 12;
            this.menuStrip2.Text = "menuStrip2";
            this.menuStrip2.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip2_ItemClicked);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.toolStripMenuItem1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(63, 24);
            this.toolStripMenuItem1.Text = "Voltar";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(170, 64);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(294, 25);
            this.label1.TabIndex = 13;
            this.label1.Text = "Veja os Produtos Disponiveis";
            // 
            // Descricao1
            // 
            this.Descricao1.AutoSize = true;
            this.Descricao1.Location = new System.Drawing.Point(401, 103);
            this.Descricao1.Name = "Descricao1";
            this.Descricao1.Size = new System.Drawing.Size(55, 13);
            this.Descricao1.TabIndex = 27;
            this.Descricao1.Text = "Descrição";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(300, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(28, 13);
            this.label4.TabIndex = 26;
            this.label4.Text = "Tipo";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(214, 103);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 25;
            this.label3.Text = "Valor";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(111, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 24;
            this.label2.Text = "Nome";
            // 
            // descricao
            // 
            this.descricao.Enabled = false;
            this.descricao.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descricao.FormattingEnabled = true;
            this.descricao.Location = new System.Drawing.Point(279, 3);
            this.descricao.Name = "descricao";
            this.descricao.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.descricao.Size = new System.Drawing.Size(192, 355);
            this.descricao.TabIndex = 23;
            this.descricao.TabStop = false;
            this.descricao.SelectedIndexChanged += new System.EventHandler(this.descricao_SelectedIndexChanged);
            // 
            // Tipo
            // 
            this.Tipo.Enabled = false;
            this.Tipo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Tipo.FormattingEnabled = true;
            this.Tipo.Location = new System.Drawing.Point(212, 3);
            this.Tipo.Name = "Tipo";
            this.Tipo.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.Tipo.Size = new System.Drawing.Size(70, 355);
            this.Tipo.TabIndex = 22;
            this.Tipo.TabStop = false;
            this.Tipo.SelectedIndexChanged += new System.EventHandler(this.Tipo_SelectedIndexChanged);
            // 
            // Preco
            // 
            this.Preco.Enabled = false;
            this.Preco.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Preco.FormattingEnabled = true;
            this.Preco.Location = new System.Drawing.Point(137, 3);
            this.Preco.Name = "Preco";
            this.Preco.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.Preco.Size = new System.Drawing.Size(77, 355);
            this.Preco.TabIndex = 28;
            this.Preco.TabStop = false;
            this.Preco.SelectedIndexChanged += new System.EventHandler(this.Preco_SelectedIndexChanged);
            // 
            // Nome
            // 
            this.Nome.Enabled = false;
            this.Nome.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nome.FormattingEnabled = true;
            this.Nome.Location = new System.Drawing.Point(20, 3);
            this.Nome.Name = "Nome";
            this.Nome.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.Nome.Size = new System.Drawing.Size(120, 355);
            this.Nome.TabIndex = 21;
            this.Nome.TabStop = false;
            this.Nome.SelectedIndexChanged += new System.EventHandler(this.Nome_SelectedIndexChanged);
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(248, 331);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(131, 21);
            this.comboBox1.TabIndex = 29;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::PIM_IV_Trabalho.Properties.Resources.lupa;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(95, 331);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(27, 20);
            this.pictureBox1.TabIndex = 30;
            this.pictureBox1.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(139, 334);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 13);
            this.label5.TabIndex = 31;
            this.label5.Text = "Selecione o produto:";
            // 
            // Deletar
            // 
            this.Deletar.BackColor = System.Drawing.Color.Green;
            this.Deletar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Deletar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Deletar.Location = new System.Drawing.Point(404, 321);
            this.Deletar.Name = "Deletar";
            this.Deletar.Size = new System.Drawing.Size(103, 39);
            this.Deletar.TabIndex = 32;
            this.Deletar.Text = "Deletar";
            this.Deletar.UseVisualStyleBackColor = false;
            this.Deletar.Click += new System.EventHandler(this.Deletar_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.BackgroundImage = global::PIM_IV_Trabalho.Properties.Resources.produto;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox2.Location = new System.Drawing.Point(116, 46);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(48, 43);
            this.pictureBox2.TabIndex = 33;
            this.pictureBox2.TabStop = false;
            // 
            // ERROR_SQLFALL
            // 
            this.ERROR_SQLFALL.AutoSize = true;
            this.ERROR_SQLFALL.BackColor = System.Drawing.Color.Transparent;
            this.ERROR_SQLFALL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ERROR_SQLFALL.ForeColor = System.Drawing.Color.Red;
            this.ERROR_SQLFALL.Location = new System.Drawing.Point(12, 298);
            this.ERROR_SQLFALL.Name = "ERROR_SQLFALL";
            this.ERROR_SQLFALL.Size = new System.Drawing.Size(357, 30);
            this.ERROR_SQLFALL.TabIndex = 34;
            this.ERROR_SQLFALL.Text = "Ocorreu um erro ao carregar os produtos ou estão indisponiveis.\r\nTente novamente " +
    "mais tarde.\r\n";
            this.ERROR_SQLFALL.Visible = false;
            // 
            // ERROR_NULLCAMP
            // 
            this.ERROR_NULLCAMP.AutoSize = true;
            this.ERROR_NULLCAMP.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ERROR_NULLCAMP.ForeColor = System.Drawing.Color.Red;
            this.ERROR_NULLCAMP.Location = new System.Drawing.Point(164, 355);
            this.ERROR_NULLCAMP.Name = "ERROR_NULLCAMP";
            this.ERROR_NULLCAMP.Size = new System.Drawing.Size(117, 15);
            this.ERROR_NULLCAMP.TabIndex = 35;
            this.ERROR_NULLCAMP.Text = "Selecione o produto";
            this.ERROR_NULLCAMP.Visible = false;
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.descricao);
            this.panel1.Controls.Add(this.Preco);
            this.panel1.Controls.Add(this.Nome);
            this.panel1.Controls.Add(this.Tipo);
            this.panel1.Location = new System.Drawing.Point(73, 119);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(497, 176);
            this.panel1.TabIndex = 37;
            // 
            // RemoveProduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(620, 379);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ERROR_NULLCAMP);
            this.Controls.Add(this.ERROR_SQLFALL);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.Deletar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.Descricao1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip2);
            this.Name = "RemoveProduto";
            this.Text = "RemoveProduto";
            this.Load += new System.EventHandler(this.RemoveProduto_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Descricao1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox descricao;
        private System.Windows.Forms.ListBox Tipo;
        private System.Windows.Forms.ListBox Preco;
        private System.Windows.Forms.ListBox Nome;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button Deletar;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label ERROR_SQLFALL;
        private System.Windows.Forms.Label ERROR_NULLCAMP;
        private System.Windows.Forms.Panel panel1;
    }
}