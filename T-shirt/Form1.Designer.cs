namespace T_shirt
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
            this.azul = new System.Windows.Forms.RadioButton();
            this.verde = new System.Windows.Forms.RadioButton();
            this.vermelha = new System.Windows.Forms.RadioButton();
            this.CorTshirt = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.TamanhoTshirt = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Nome = new System.Windows.Forms.CheckBox();
            this.Numero = new System.Windows.Forms.CheckBox();
            this.confirmar = new System.Windows.Forms.Button();
            this.limpar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.Cor = new System.Windows.Forms.TextBox();
            this.Tamanho = new System.Windows.Forms.TextBox();
            this.Extras = new System.Windows.Forms.TextBox();
            this.Preco = new System.Windows.Forms.TextBox();
            this.CorTshirt.SuspendLayout();
            this.SuspendLayout();
            // 
            // azul
            // 
            this.azul.AutoSize = true;
            this.azul.Location = new System.Drawing.Point(0, 19);
            this.azul.Name = "azul";
            this.azul.Size = new System.Drawing.Size(44, 17);
            this.azul.TabIndex = 1;
            this.azul.TabStop = true;
            this.azul.Text = "azul";
            this.azul.UseVisualStyleBackColor = true;
            this.azul.CheckedChanged += new System.EventHandler(this.azul_CheckedChanged);
            // 
            // verde
            // 
            this.verde.AutoSize = true;
            this.verde.Location = new System.Drawing.Point(0, 42);
            this.verde.Name = "verde";
            this.verde.Size = new System.Drawing.Size(52, 17);
            this.verde.TabIndex = 1;
            this.verde.TabStop = true;
            this.verde.Text = "verde";
            this.verde.UseVisualStyleBackColor = true;
            this.verde.CheckedChanged += new System.EventHandler(this.verde_CheckedChanged);
            // 
            // vermelha
            // 
            this.vermelha.AutoSize = true;
            this.vermelha.Location = new System.Drawing.Point(0, 65);
            this.vermelha.Name = "vermelha";
            this.vermelha.Size = new System.Drawing.Size(68, 17);
            this.vermelha.TabIndex = 0;
            this.vermelha.TabStop = true;
            this.vermelha.Text = "vermelha";
            this.vermelha.UseVisualStyleBackColor = true;
            this.vermelha.CheckedChanged += new System.EventHandler(this.vermelha_CheckedChanged);
            // 
            // CorTshirt
            // 
            this.CorTshirt.Controls.Add(this.azul);
            this.CorTshirt.Controls.Add(this.vermelha);
            this.CorTshirt.Controls.Add(this.verde);
            this.CorTshirt.Location = new System.Drawing.Point(15, 12);
            this.CorTshirt.Name = "CorTshirt";
            this.CorTshirt.Size = new System.Drawing.Size(200, 100);
            this.CorTshirt.TabIndex = 2;
            this.CorTshirt.TabStop = false;
            this.CorTshirt.Text = "Cor da Tshirt";
            this.CorTshirt.Enter += new System.EventHandler(this.CorTshirt_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 143);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Tamanho da Tshirt";
            // 
            // TamanhoTshirt
            // 
            this.TamanhoTshirt.FormattingEnabled = true;
            this.TamanhoTshirt.Items.AddRange(new object[] {
            "S",
            "M",
            "L",
            "XL",
            "XXL"});
            this.TamanhoTshirt.Location = new System.Drawing.Point(114, 140);
            this.TamanhoTshirt.Name = "TamanhoTshirt";
            this.TamanhoTshirt.Size = new System.Drawing.Size(121, 21);
            this.TamanhoTshirt.TabIndex = 4;
            this.TamanhoTshirt.SelectedIndexChanged += new System.EventHandler(this.TamanhoTshirt_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(44, 230);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Extras";
            // 
            // Nome
            // 
            this.Nome.AutoSize = true;
            this.Nome.Location = new System.Drawing.Point(15, 246);
            this.Nome.Name = "Nome";
            this.Nome.Size = new System.Drawing.Size(54, 17);
            this.Nome.TabIndex = 6;
            this.Nome.Text = "Nome";
            this.Nome.UseVisualStyleBackColor = true;
            this.Nome.CheckedChanged += new System.EventHandler(this.Nome_CheckedChanged);
            // 
            // Numero
            // 
            this.Numero.AutoSize = true;
            this.Numero.Location = new System.Drawing.Point(75, 246);
            this.Numero.Name = "Numero";
            this.Numero.Size = new System.Drawing.Size(63, 17);
            this.Numero.TabIndex = 7;
            this.Numero.Text = "Numero";
            this.Numero.UseVisualStyleBackColor = true;
            this.Numero.CheckedChanged += new System.EventHandler(this.Numero_CheckedChanged);
            // 
            // confirmar
            // 
            this.confirmar.Location = new System.Drawing.Point(334, 54);
            this.confirmar.Name = "confirmar";
            this.confirmar.Size = new System.Drawing.Size(75, 23);
            this.confirmar.TabIndex = 8;
            this.confirmar.Text = "confirmar";
            this.confirmar.UseVisualStyleBackColor = true;
            this.confirmar.Click += new System.EventHandler(this.confirmar_Click);
            // 
            // limpar
            // 
            this.limpar.Location = new System.Drawing.Point(434, 53);
            this.limpar.Name = "limpar";
            this.limpar.Size = new System.Drawing.Size(75, 23);
            this.limpar.TabIndex = 9;
            this.limpar.Text = "limpar";
            this.limpar.UseVisualStyleBackColor = true;
            this.limpar.Click += new System.EventHandler(this.limpar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(334, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Escolheu";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(334, 173);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(23, 13);
            this.label4.TabIndex = 11;
            this.label4.Text = "Cor";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(331, 199);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "Tamanho";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(334, 225);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(36, 13);
            this.label6.TabIndex = 13;
            this.label6.Text = "Extras";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(335, 247);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(48, 19);
            this.label7.TabIndex = 14;
            this.label7.Text = "Preço";
            // 
            // Cor
            // 
            this.Cor.Location = new System.Drawing.Point(390, 170);
            this.Cor.Name = "Cor";
            this.Cor.Size = new System.Drawing.Size(100, 20);
            this.Cor.TabIndex = 15;
            this.Cor.TextChanged += new System.EventHandler(this.Cor_TextChanged);
            // 
            // Tamanho
            // 
            this.Tamanho.Location = new System.Drawing.Point(390, 196);
            this.Tamanho.Name = "Tamanho";
            this.Tamanho.Size = new System.Drawing.Size(100, 20);
            this.Tamanho.TabIndex = 16;
            this.Tamanho.TextChanged += new System.EventHandler(this.Tamanho_TextChanged);
            // 
            // Extras
            // 
            this.Extras.Location = new System.Drawing.Point(390, 222);
            this.Extras.Name = "Extras";
            this.Extras.Size = new System.Drawing.Size(100, 20);
            this.Extras.TabIndex = 17;
            this.Extras.TextChanged += new System.EventHandler(this.Extras_TextChanged);
            // 
            // Preco
            // 
            this.Preco.Location = new System.Drawing.Point(390, 244);
            this.Preco.Name = "Preco";
            this.Preco.Size = new System.Drawing.Size(100, 20);
            this.Preco.TabIndex = 18;
            this.Preco.TextChanged += new System.EventHandler(this.Preco_TextChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Preco);
            this.Controls.Add(this.Extras);
            this.Controls.Add(this.Tamanho);
            this.Controls.Add(this.Cor);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.limpar);
            this.Controls.Add(this.confirmar);
            this.Controls.Add(this.Numero);
            this.Controls.Add(this.Nome);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TamanhoTshirt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.CorTshirt);
            this.Name = "Form1";
            this.Text = "Form1";
            this.CorTshirt.ResumeLayout(false);
            this.CorTshirt.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.RadioButton azul;
        private System.Windows.Forms.RadioButton verde;
        private System.Windows.Forms.RadioButton vermelha;
        private System.Windows.Forms.GroupBox CorTshirt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox TamanhoTshirt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox Nome;
        private System.Windows.Forms.CheckBox Numero;
        private System.Windows.Forms.Button confirmar;
        private System.Windows.Forms.Button limpar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox Cor;
        private System.Windows.Forms.TextBox Tamanho;
        private System.Windows.Forms.TextBox Extras;
        private System.Windows.Forms.TextBox Preco;
    }
}

