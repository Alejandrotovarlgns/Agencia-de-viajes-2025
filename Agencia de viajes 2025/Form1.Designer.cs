namespace Agencia_de_viajes_2025
{
    partial class FrmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            menuStrip1 = new MenuStrip();
            destinosToolStripMenuItem = new ToolStripMenuItem();
            ofertasToolStripMenuItem = new ToolStripMenuItem();
            reservasToolStripMenuItem = new ToolStripMenuItem();
            btnDestino = new Button();
            btnOfertas = new Button();
            btnReservas = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTitulo.AutoSize = true;
            lblTitulo.BackColor = Color.FromArgb(0, 192, 192);
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.Black;
            lblTitulo.Location = new Point(227, 60);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(310, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Agencia de viajes 2025";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Aqua;
            menuStrip1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.Items.AddRange(new ToolStripItem[] { destinosToolStripMenuItem, ofertasToolStripMenuItem, reservasToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 29);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // destinosToolStripMenuItem
            // 
            destinosToolStripMenuItem.Name = "destinosToolStripMenuItem";
            destinosToolStripMenuItem.Size = new Size(85, 25);
            destinosToolStripMenuItem.Text = "Destinos";
            // 
            // ofertasToolStripMenuItem
            // 
            ofertasToolStripMenuItem.Name = "ofertasToolStripMenuItem";
            ofertasToolStripMenuItem.Size = new Size(76, 25);
            ofertasToolStripMenuItem.Text = "Ofertas";
            // 
            // reservasToolStripMenuItem
            // 
            reservasToolStripMenuItem.Name = "reservasToolStripMenuItem";
            reservasToolStripMenuItem.Size = new Size(87, 25);
            reservasToolStripMenuItem.Text = "Reservas";
            // 
            // btnDestino
            // 
            btnDestino.BackColor = Color.FromArgb(192, 255, 255);
            btnDestino.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDestino.ForeColor = Color.Black;
            btnDestino.Location = new Point(122, 168);
            btnDestino.Name = "btnDestino";
            btnDestino.Size = new Size(95, 43);
            btnDestino.TabIndex = 2;
            btnDestino.Text = "Destinos";
            btnDestino.UseVisualStyleBackColor = false;
            btnDestino.Click += btnDestino_Click;
            // 
            // btnOfertas
            // 
            btnOfertas.BackColor = Color.FromArgb(192, 255, 255);
            btnOfertas.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOfertas.ForeColor = Color.Black;
            btnOfertas.Location = new Point(327, 168);
            btnOfertas.Name = "btnOfertas";
            btnOfertas.Size = new Size(114, 43);
            btnOfertas.TabIndex = 3;
            btnOfertas.Text = "Ofertas";
            btnOfertas.UseVisualStyleBackColor = false;
            btnOfertas.Click += btnOfertas_Click_1;
            // 
            // btnReservas
            // 
            btnReservas.BackColor = Color.FromArgb(192, 255, 255);
            btnReservas.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReservas.ForeColor = Color.Black;
            btnReservas.Location = new Point(557, 170);
            btnReservas.Name = "btnReservas";
            btnReservas.Size = new Size(121, 43);
            btnReservas.TabIndex = 4;
            btnReservas.Text = "Reservas";
            btnReservas.UseVisualStyleBackColor = false;
            btnReservas.Click += btnReservas_Click;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(800, 450);
            Controls.Add(btnReservas);
            Controls.Add(btnOfertas);
            Controls.Add(btnDestino);
            Controls.Add(lblTitulo);
            Controls.Add(menuStrip1);
            ForeColor = Color.Aqua;
            MainMenuStrip = menuStrip1;
            Name = "FrmPrincipal";
            Text = "Agencia de viajes 2025";
            Load += FrmPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem destinosToolStripMenuItem;
        private ToolStripMenuItem ofertasToolStripMenuItem;
        private ToolStripMenuItem reservasToolStripMenuItem;
        private Button btnDestino;
        private Button btnOfertas;
        private Button btnReservas;
    }
}
