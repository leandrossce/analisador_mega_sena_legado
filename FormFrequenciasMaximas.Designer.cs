namespace AnalisadorMegaSena
{
    partial class FormFrequenciasMaximas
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
            this.buttoncarregar = new System.Windows.Forms.Button();
            this.textBox7 = new System.Windows.Forms.RichTextBox();
            this.buttonlimpar = new System.Windows.Forms.Button();
            this.buttonverificar = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttoncarregar
            // 
            this.buttoncarregar.Location = new System.Drawing.Point(874, 39);
            this.buttoncarregar.Name = "buttoncarregar";
            this.buttoncarregar.Size = new System.Drawing.Size(75, 23);
            this.buttoncarregar.TabIndex = 20;
            this.buttoncarregar.Text = "Carregar";
            this.buttoncarregar.UseVisualStyleBackColor = true;
            this.buttoncarregar.Click += new System.EventHandler(this.buttoncarregar_Click_1);
            // 
            // textBox7
            // 
            this.textBox7.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.textBox7.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox7.Location = new System.Drawing.Point(35, 33);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(554, 449);
            this.textBox7.TabIndex = 19;
            this.textBox7.Text = "";
            // 
            // buttonlimpar
            // 
            this.buttonlimpar.Location = new System.Drawing.Point(874, 99);
            this.buttonlimpar.Name = "buttonlimpar";
            this.buttonlimpar.Size = new System.Drawing.Size(75, 23);
            this.buttonlimpar.TabIndex = 18;
            this.buttonlimpar.Text = "Limpar";
            this.buttonlimpar.UseVisualStyleBackColor = true;
            // 
            // buttonverificar
            // 
            this.buttonverificar.Location = new System.Drawing.Point(874, 68);
            this.buttonverificar.Name = "buttonverificar";
            this.buttonverificar.Size = new System.Drawing.Size(75, 23);
            this.buttonverificar.TabIndex = 17;
            this.buttonverificar.Text = "Verificar";
            this.buttonverificar.UseVisualStyleBackColor = true;
            this.buttonverificar.Click += new System.EventHandler(this.buttonverificar_Click);
            this.buttonverificar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.buttonverificar_MouseMove_1);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(825, 38);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(40, 20);
            this.textBox1.TabIndex = 21;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(825, 70);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(40, 20);
            this.textBox2.TabIndex = 22;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(825, 101);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(40, 20);
            this.textBox3.TabIndex = 23;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(825, 127);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(40, 20);
            this.textBox4.TabIndex = 24;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(825, 153);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(40, 20);
            this.textBox5.TabIndex = 25;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(595, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(210, 23);
            this.label1.TabIndex = 27;
            this.label1.Text = "Número de acertos de 2 maior ou igual a:";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(595, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(224, 23);
            this.label2.TabIndex = 28;
            this.label2.Text = "Número de acertos de 3 maior ou igual a:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(595, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(224, 23);
            this.label3.TabIndex = 29;
            this.label3.Text = "Número de acertos de 4 maior ou igual a:";
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(595, 127);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(224, 23);
            this.label4.TabIndex = 30;
            this.label4.Text = "Número de acertos de 5 maior ou igual a:";
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(595, 156);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(224, 23);
            this.label5.TabIndex = 31;
            this.label5.Text = "Número de acertos de 6 maior ou igual a:";
            // 
            // FormFrequenciasMaximas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(961, 518);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.buttoncarregar);
            this.Controls.Add(this.textBox7);
            this.Controls.Add(this.buttonlimpar);
            this.Controls.Add(this.buttonverificar);
            this.Name = "FormFrequenciasMaximas";
            this.Text = "Frequências Máximas";
            this.Load += new System.EventHandler(this.FormFrequenciasMaximas_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttoncarregar;
        private System.Windows.Forms.RichTextBox textBox7;
        private System.Windows.Forms.Button buttonlimpar;
        private System.Windows.Forms.Button buttonverificar;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
    }
}