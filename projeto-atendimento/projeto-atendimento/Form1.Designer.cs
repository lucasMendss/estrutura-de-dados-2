namespace projeto_atendimento
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnGerarSenha = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lbSenhasGeradas = new System.Windows.Forms.ListBox();
            this.lbSenhasAtendidas = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAdicionarGuiche = new System.Windows.Forms.Button();
            this.btnAtender = new System.Windows.Forms.Button();
            this.nupGuiche = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nupGuiche)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGerarSenha
            // 
            this.btnGerarSenha.Location = new System.Drawing.Point(55, 101);
            this.btnGerarSenha.Name = "btnGerarSenha";
            this.btnGerarSenha.Size = new System.Drawing.Size(64, 50);
            this.btnGerarSenha.TabIndex = 0;
            this.btnGerarSenha.Text = "Gerar senha";
            this.btnGerarSenha.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(156, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(109, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Aguardando (0)";
            // 
            // lbSenhasGeradas
            // 
            this.lbSenhasGeradas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSenhasGeradas.FormattingEnabled = true;
            this.lbSenhasGeradas.ItemHeight = 18;
            this.lbSenhasGeradas.Location = new System.Drawing.Point(159, 84);
            this.lbSenhasGeradas.Name = "lbSenhasGeradas";
            this.lbSenhasGeradas.Size = new System.Drawing.Size(187, 94);
            this.lbSenhasGeradas.TabIndex = 2;
            // 
            // lbSenhasAtendidas
            // 
            this.lbSenhasAtendidas.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSenhasAtendidas.FormattingEnabled = true;
            this.lbSenhasAtendidas.ItemHeight = 18;
            this.lbSenhasAtendidas.Location = new System.Drawing.Point(395, 84);
            this.lbSenhasAtendidas.Name = "lbSenhasAtendidas";
            this.lbSenhasAtendidas.Size = new System.Drawing.Size(187, 112);
            this.lbSenhasAtendidas.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(392, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Atendidas (0)";
            // 
            // btnAdicionarGuiche
            // 
            this.btnAdicionarGuiche.Location = new System.Drawing.Point(196, 12);
            this.btnAdicionarGuiche.Name = "btnAdicionarGuiche";
            this.btnAdicionarGuiche.Size = new System.Drawing.Size(108, 23);
            this.btnAdicionarGuiche.TabIndex = 5;
            this.btnAdicionarGuiche.Text = "Adicionar guichê";
            this.btnAdicionarGuiche.UseVisualStyleBackColor = true;
            // 
            // btnAtender
            // 
            this.btnAtender.Location = new System.Drawing.Point(285, 185);
            this.btnAtender.Name = "btnAtender";
            this.btnAtender.Size = new System.Drawing.Size(61, 23);
            this.btnAtender.TabIndex = 6;
            this.btnAtender.Text = "Atender";
            this.btnAtender.UseVisualStyleBackColor = true;
            // 
            // nupGuiche
            // 
            this.nupGuiche.Location = new System.Drawing.Point(221, 185);
            this.nupGuiche.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupGuiche.Name = "nupGuiche";
            this.nupGuiche.Size = new System.Drawing.Size(58, 20);
            this.nupGuiche.TabIndex = 7;
            this.nupGuiche.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(156, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 18);
            this.label3.TabIndex = 8;
            this.label3.Text = "Guichê:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(187, 24);
            this.label4.TabIndex = 9;
            this.label4.Text = "Guichês operando: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MediumAquamarine;
            this.ClientSize = new System.Drawing.Size(593, 217);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nupGuiche);
            this.Controls.Add(this.btnAtender);
            this.Controls.Add(this.btnAdicionarGuiche);
            this.Controls.Add(this.lbSenhasAtendidas);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbSenhasGeradas);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnGerarSenha);
            this.Name = "Form1";
            this.Text = "Atendimento";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nupGuiche)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnGerarSenha;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lbSenhasGeradas;
        private System.Windows.Forms.ListBox lbSenhasAtendidas;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAdicionarGuiche;
        private System.Windows.Forms.Button btnAtender;
        private System.Windows.Forms.NumericUpDown nupGuiche;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}

