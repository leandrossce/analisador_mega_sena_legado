namespace AnalisadorMegaSena
{
    partial class FormPrincipal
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
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.meuJogoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.frequênciasMáximasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.gerarAleatóriosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sobreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem,
            this.sobreToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(761, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.meuJogoToolStripMenuItem,
            this.frequênciasMáximasToolStripMenuItem,
            this.gerarAleatóriosToolStripMenuItem,
            this.sairToolStripMenuItem});
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(45, 20);
            this.menuToolStripMenuItem.Text = "Menu";
            // 
            // meuJogoToolStripMenuItem
            // 
            this.meuJogoToolStripMenuItem.Name = "meuJogoToolStripMenuItem";
            this.meuJogoToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.meuJogoToolStripMenuItem.Text = "Verificar Meu Jogo";
            this.meuJogoToolStripMenuItem.Click += new System.EventHandler(this.meuJogoToolStripMenuItem_Click);
            // 
            // frequênciasMáximasToolStripMenuItem
            // 
            this.frequênciasMáximasToolStripMenuItem.Name = "frequênciasMáximasToolStripMenuItem";
            this.frequênciasMáximasToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.frequênciasMáximasToolStripMenuItem.Text = "Frequências Máximas";
            this.frequênciasMáximasToolStripMenuItem.Click += new System.EventHandler(this.frequênciasMáximasToolStripMenuItem_Click);
            // 
            // gerarAleatóriosToolStripMenuItem
            // 
            this.gerarAleatóriosToolStripMenuItem.Name = "gerarAleatóriosToolStripMenuItem";
            this.gerarAleatóriosToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.gerarAleatóriosToolStripMenuItem.Text = "Gerar Aleatórios";
            this.gerarAleatóriosToolStripMenuItem.Click += new System.EventHandler(this.gerarAleatóriosToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(176, 22);
            this.sairToolStripMenuItem.Text = "&Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // sobreToolStripMenuItem
            // 
            this.sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            this.sobreToolStripMenuItem.Size = new System.Drawing.Size(47, 20);
            this.sobreToolStripMenuItem.Text = "Sobre";
            this.sobreToolStripMenuItem.Click += new System.EventHandler(this.sobreToolStripMenuItem_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(761, 431);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Analisador Mega Sena";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem meuJogoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem frequênciasMáximasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem gerarAleatóriosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sobreToolStripMenuItem;
    }
}

