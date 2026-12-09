namespace PIM_IV_Trabalho
{
    partial class VisualizaProduto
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
            this.buttonVerMais = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Nome = new System.Windows.Forms.ListBox();
            this.Preco = new System.Windows.Forms.ListBox();
            this.Qta = new System.Windows.Forms.ListBox();
            this.Valor_Total = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.ERROR_SQLFALL = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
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
            this.menuStrip1.Size = new System.Drawing.Size(620, 28);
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
            // buttonVerMais
            // 
            this.buttonVerMais.BackColor = System.Drawing.Color.Green;
            this.buttonVerMais.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonVerMais.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonVerMais.Location = new System.Drawing.Point(260, 302);
            this.buttonVerMais.Name = "buttonVerMais";
            this.buttonVerMais.Size = new System.Drawing.Size(134, 55);
            this.buttonVerMais.TabIndex = 10;
            this.buttonVerMais.Text = "Ver produtos Disponivels";
            this.buttonVerMais.UseVisualStyleBackColor = false;
            this.buttonVerMais.Click += new System.EventHandler(this.buttonVerMais_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(138, 56);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(317, 25);
            this.label1.TabIndex = 11;
            this.label1.Text = "Veja seus Produtos Comprados";
            // 
            // Nome
            // 
            this.Nome.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nome.FormattingEnabled = true;
            this.Nome.Location = new System.Drawing.Point(15, 10);
            this.Nome.Name = "Nome";
            this.Nome.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.Nome.Size = new System.Drawing.Size(120, 394);
            this.Nome.TabIndex = 12;
            this.Nome.SelectedIndexChanged += new System.EventHandler(this.Nome_SelectedIndexChanged);
            // 
            // Preco
            // 
            this.Preco.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Preco.FormattingEnabled = true;
            this.Preco.Location = new System.Drawing.Point(132, 10);
            this.Preco.Name = "Preco";
            this.Preco.Size = new System.Drawing.Size(69, 394);
            this.Preco.TabIndex = 20;
            this.Preco.TabStop = false;
            this.Preco.SelectedIndexChanged += new System.EventHandler(this.Preco_SelectedIndexChanged);
            // 
            // Qta
            // 
            this.Qta.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Qta.FormattingEnabled = true;
            this.Qta.Location = new System.Drawing.Point(197, 10);
            this.Qta.Name = "Qta";
            this.Qta.Size = new System.Drawing.Size(87, 394);
            this.Qta.TabIndex = 14;
            this.Qta.SelectedIndexChanged += new System.EventHandler(this.Qta_SelectedIndexChanged);
            // 
            // Valor_Total
            // 
            this.Valor_Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Valor_Total.FormattingEnabled = true;
            this.Valor_Total.Location = new System.Drawing.Point(277, 10);
            this.Valor_Total.Name = "Valor_Total";
            this.Valor_Total.Size = new System.Drawing.Size(71, 394);
            this.Valor_Total.TabIndex = 15;
            this.Valor_Total.SelectedIndexChanged += new System.EventHandler(this.Valor_Total_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(173, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 16;
            this.label2.Text = "Nome";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(276, 99);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(31, 13);
            this.label3.TabIndex = 17;
            this.label3.Text = "Valor";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(335, 99);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 13);
            this.label4.TabIndex = 18;
            this.label4.Text = "Quantidade";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(418, 99);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 13);
            this.label5.TabIndex = 19;
            this.label5.Text = "Valor Total";
            // 
            // ERROR_SQLFALL
            // 
            this.ERROR_SQLFALL.AutoSize = true;
            this.ERROR_SQLFALL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ERROR_SQLFALL.ForeColor = System.Drawing.Color.Red;
            this.ERROR_SQLFALL.Location = new System.Drawing.Point(12, 321);
            this.ERROR_SQLFALL.Name = "ERROR_SQLFALL";
            this.ERROR_SQLFALL.Size = new System.Drawing.Size(176, 30);
            this.ERROR_SQLFALL.TabIndex = 25;
            this.ERROR_SQLFALL.Text = "Nenhum Produto foi comprado\r\npor enquanto.\r\n";
            this.ERROR_SQLFALL.Visible = false;
            this.ERROR_SQLFALL.Click += new System.EventHandler(this.ERROR_SQLFALL_Click);
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.Nome);
            this.panel1.Controls.Add(this.Preco);
            this.panel1.Controls.Add(this.Qta);
            this.panel1.Controls.Add(this.Valor_Total);
            this.panel1.Location = new System.Drawing.Point(128, 120);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(382, 176);
            this.panel1.TabIndex = 38;
            // 
            // VisualizaProduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 379);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ERROR_SQLFALL);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonVerMais);
            this.Controls.Add(this.menuStrip1);
            this.Name = "VisualizaProduto";
            this.Text = "VisualizaProduto";
            this.Load += new System.EventHandler(this.VisualizaProduto_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem voltarToolStripMenuItem;
        private System.Windows.Forms.Button buttonVerMais;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox Nome;
        private System.Windows.Forms.ListBox Preco;
        private System.Windows.Forms.ListBox Qta;
        private System.Windows.Forms.ListBox Valor_Total;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label ERROR_SQLFALL;
        private System.Windows.Forms.Panel panel1;
    }
}