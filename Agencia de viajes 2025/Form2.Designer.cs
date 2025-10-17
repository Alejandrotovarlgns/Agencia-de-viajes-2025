namespace Agencia_de_viajes_2025
{
    partial class FrmDestinos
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            userControl11 = new UserControl1();
            userControl12 = new UserControl1();
            userControl13 = new UserControl1();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(0, 192, 192);
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(289, 9);
            label1.Name = "label1";
            label1.Size = new Size(128, 37);
            label1.TabIndex = 0;
            label1.Text = "Destinos";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(360, 92);
            label2.Name = "label2";
            label2.Size = new Size(57, 30);
            label2.TabIndex = 1;
            label2.Text = "París";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(360, 188);
            label3.Name = "label3";
            label3.Size = new Size(68, 30);
            label3.TabIndex = 2;
            label3.Text = "Roma";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(342, 275);
            label4.Name = "label4";
            label4.Size = new Size(122, 30);
            label4.TabIndex = 3;
            label4.Text = "Nueva York";
            label4.Click += label4_Click;
            // 
            // userControl11
            // 
            userControl11.Location = new Point(251, 49);
            userControl11.Name = "userControl11";
            userControl11.Size = new Size(203, 96);
            userControl11.TabIndex = 4;
            // 
            // userControl12
            // 
            userControl12.Location = new Point(251, 151);
            userControl12.Name = "userControl12";
            userControl12.Size = new Size(203, 85);
            userControl12.TabIndex = 5;
            // 
            // userControl13
            // 
            userControl13.Location = new Point(251, 242);
            userControl13.Name = "userControl13";
            userControl13.Size = new Size(258, 94);
            userControl13.TabIndex = 6;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Red;
            btnCancelar.Location = new Point(331, 369);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(86, 38);
            btnCancelar.TabIndex = 7;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmDestinos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Snow;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(userControl12);
            Controls.Add(userControl11);
            Controls.Add(userControl13);
            Name = "FrmDestinos";
            Text = "Destinos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private UserControl1 userControl11;
        private UserControl1 userControl12;
        private UserControl1 userControl13;
        private Button btnCancelar;
    }
}