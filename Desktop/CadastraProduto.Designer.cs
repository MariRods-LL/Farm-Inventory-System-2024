namespace PIM_IV_Trabalho
{
    partial class CadastraProduto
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
            this.textBoxNomeP = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBoxPreco = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBoxDescricao = new System.Windows.Forms.TextBox();
            this.comboBoxTipo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnConfimar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.RemoverProduto = new System.Windows.Forms.Button();
            this.ERROR_NotP = new System.Windows.Forms.Label();
            this.Message_confirm = new System.Windows.Forms.Label();
            this.ERROR_NullC = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.voltarToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(72, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 20);
            this.label1.TabIndex = 10;
            this.label1.Text = "Nome do Produto";
            // 
            // textBoxNomeP
            // 
            this.textBoxNomeP.Location = new System.Drawing.Point(52, 94);
            this.textBoxNomeP.Name = "textBoxNomeP";
            this.textBoxNomeP.Size = new System.Drawing.Size(179, 20);
            this.textBoxNomeP.TabIndex = 11;
            this.textBoxNomeP.TextChanged += new System.EventHandler(this.textBoxNomeP_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(64, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 20);
            this.label2.TabIndex = 12;
            this.label2.Text = "Preço do Produto";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBoxPreco
            // 
            this.textBoxPreco.Location = new System.Drawing.Point(94, 189);
            this.textBoxPreco.Name = "textBoxPreco";
            this.textBoxPreco.Size = new System.Drawing.Size(137, 20);
            this.textBoxPreco.TabIndex = 13;
            this.textBoxPreco.TextChanged += new System.EventHandler(this.textBoxPreco_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(437, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 20);
            this.label3.TabIndex = 14;
            this.label3.Text = "Tipo:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(411, 154);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 20);
            this.label4.TabIndex = 15;
            this.label4.Text = "Descrição:";
            // 
            // textBoxDescricao
            // 
            this.textBoxDescricao.Location = new System.Drawing.Point(343, 177);
            this.textBoxDescricao.Multiline = true;
            this.textBoxDescricao.Name = "textBoxDescricao";
            this.textBoxDescricao.Size = new System.Drawing.Size(212, 85);
            this.textBoxDescricao.TabIndex = 16;
            this.textBoxDescricao.TextChanged += new System.EventHandler(this.textBoxDescricao_TextChanged);
            // 
            // comboBoxTipo
            // 
            this.comboBoxTipo.FormattingEnabled = true;
            this.comboBoxTipo.Items.AddRange(new object[] {
            "Hortaliças",
            "Carnes",
            "Temperos"});
            this.comboBoxTipo.Location = new System.Drawing.Point(359, 92);
            this.comboBoxTipo.Name = "comboBoxTipo";
            this.comboBoxTipo.Size = new System.Drawing.Size(196, 21);
            this.comboBoxTipo.TabIndex = 17;
            this.comboBoxTipo.SelectedIndexChanged += new System.EventHandler(this.comboBoxTipo_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(48, 189);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 20);
            this.label5.TabIndex = 18;
            this.label5.Text = "R$";
            // 
            // btnConfimar
            // 
            this.btnConfimar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfimar.Location = new System.Drawing.Point(21, 312);
            this.btnConfimar.Name = "btnConfimar";
            this.btnConfimar.Size = new System.Drawing.Size(101, 55);
            this.btnConfimar.TabIndex = 19;
            this.btnConfimar.Text = "Confimar";
            this.btnConfimar.UseVisualStyleBackColor = true;
            this.btnConfimar.Click += new System.EventHandler(this.btnConfimar_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpar.Location = new System.Drawing.Point(177, 312);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(101, 55);
            this.btnLimpar.TabIndex = 20;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // RemoverProduto
            // 
            this.RemoverProduto.BackColor = System.Drawing.Color.Green;
            this.RemoverProduto.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RemoverProduto.ForeColor = System.Drawing.Color.White;
            this.RemoverProduto.Location = new System.Drawing.Point(420, 312);
            this.RemoverProduto.Name = "RemoverProduto";
            this.RemoverProduto.Size = new System.Drawing.Size(161, 55);
            this.RemoverProduto.TabIndex = 21;
            this.RemoverProduto.Text = "Remover Produto >";
            this.RemoverProduto.UseVisualStyleBackColor = false;
            this.RemoverProduto.Click += new System.EventHandler(this.RemoverProduto_Click);
            // 
            // ERROR_NotP
            // 
            this.ERROR_NotP.AutoSize = true;
            this.ERROR_NotP.BackColor = System.Drawing.Color.Transparent;
            this.ERROR_NotP.ForeColor = System.Drawing.Color.Red;
            this.ERROR_NotP.Location = new System.Drawing.Point(18, 287);
            this.ERROR_NotP.Name = "ERROR_NotP";
            this.ERROR_NotP.Size = new System.Drawing.Size(423, 13);
            this.ERROR_NotP.TabIndex = 22;
            this.ERROR_NotP.Text = "Não foi possivel cadastrar esse produto Pode conter um produto com os mesmo valor" +
    "es.";
            this.ERROR_NotP.Visible = false;
            this.ERROR_NotP.Click += new System.EventHandler(this.ERROR_NotP_Click);
            // 
            // Message_confirm
            // 
            this.Message_confirm.AutoSize = true;
            this.Message_confirm.BackColor = System.Drawing.Color.Transparent;
            this.Message_confirm.ForeColor = System.Drawing.Color.ForestGreen;
            this.Message_confirm.Location = new System.Drawing.Point(18, 265);
            this.Message_confirm.Name = "Message_confirm";
            this.Message_confirm.Size = new System.Drawing.Size(159, 13);
            this.Message_confirm.TabIndex = 23;
            this.Message_confirm.Text = "Cadastro realizado com sucesso";
            this.Message_confirm.Visible = false;
            // 
            // ERROR_NullC
            // 
            this.ERROR_NullC.AutoSize = true;
            this.ERROR_NullC.BackColor = System.Drawing.Color.Transparent;
            this.ERROR_NullC.ForeColor = System.Drawing.Color.Red;
            this.ERROR_NullC.Location = new System.Drawing.Point(18, 249);
            this.ERROR_NullC.Name = "ERROR_NullC";
            this.ERROR_NullC.Size = new System.Drawing.Size(139, 13);
            this.ERROR_NullC.TabIndex = 24;
            this.ERROR_NullC.Text = "Preenche todos os campos.";
            this.ERROR_NullC.Visible = false;
            // 
            // CadastraProduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 379);
            this.Controls.Add(this.ERROR_NullC);
            this.Controls.Add(this.Message_confirm);
            this.Controls.Add(this.ERROR_NotP);
            this.Controls.Add(this.RemoverProduto);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnConfimar);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.comboBoxTipo);
            this.Controls.Add(this.textBoxDescricao);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBoxPreco);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBoxNomeP);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStrip1);
            this.Name = "CadastraProduto";
            this.Text = "Cadastrar Produtos";
            this.Load += new System.EventHandler(this.CadastraProduto_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem voltarToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxNomeP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxPreco;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBoxDescricao;
        private System.Windows.Forms.ComboBox comboBoxTipo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnConfimar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button RemoverProduto;
        private System.Windows.Forms.Label ERROR_NotP;
        private System.Windows.Forms.Label Message_confirm;
        private System.Windows.Forms.Label ERROR_NullC;
    }
}