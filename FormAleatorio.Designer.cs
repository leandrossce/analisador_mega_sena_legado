namespace AnalisadorMegaSena
{
    partial class FormAleatorio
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.checkListaAleatorios = new System.Windows.Forms.CheckedListBox();
            this.richTextaleatorios = new System.Windows.Forms.RichTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(484, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Números Gerados";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(496, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 29);
            this.label2.TabIndex = 3;
            this.label2.Text = "Quantidades";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // checkListaAleatorios
            // 
            this.checkListaAleatorios.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.checkListaAleatorios.FormattingEnabled = true;
            this.checkListaAleatorios.Items.AddRange(new object[] {
            "5",
            "10",
            "15",
            "25",
            "30",
            "35",
            "40",
            "45",
            "50",
            "55",
            "60",
            "65",
            "70",
            "75",
            "80",
            "85",
            "90",
            "95",
            "100",
            "200",
            "300"});
            this.checkListaAleatorios.Location = new System.Drawing.Point(496, 35);
            this.checkListaAleatorios.Name = "checkListaAleatorios";
            this.checkListaAleatorios.Size = new System.Drawing.Size(131, 319);
            this.checkListaAleatorios.TabIndex = 2;
            this.checkListaAleatorios.SelectedIndexChanged += new System.EventHandler(this.checkListaAleatorios_SelectedIndexChanged);
            // 
            // richTextaleatorios
            // 
            this.richTextaleatorios.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextaleatorios.Location = new System.Drawing.Point(6, 35);
            this.richTextaleatorios.Name = "richTextaleatorios";
            this.richTextaleatorios.Size = new System.Drawing.Size(484, 319);
            this.richTextaleatorios.TabIndex = 4;
            this.richTextaleatorios.Text = "";
            this.richTextaleatorios.TextChanged += new System.EventHandler(this.richTextaleatorios_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(6, 360);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(484, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Verificar frequências";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(496, 360);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(131, 23);
            this.button2.TabIndex = 6;
            this.button2.Text = "Limpar";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // FormAleatorio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 386);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.richTextaleatorios);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.checkListaAleatorios);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormAleatorio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gerador de Números Mega-Sena";
            this.Load += new System.EventHandler(this.FormAleatorio_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckedListBox checkListaAleatorios;
        private System.Windows.Forms.RichTextBox richTextaleatorios;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}