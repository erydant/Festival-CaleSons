namespace Gestionnaire_CaleSons
{
    partial class Connexion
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
            txtEmail = new TextBox();
            pictureBox1 = new PictureBox();
            txtMotDePasse = new TextBox();
            label1 = new Label();
            btnValider = new Button();
            btnAfficherMdp = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(243, 321);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "  Adresse mail";
            txtEmail.Size = new Size(312, 23);
            txtEmail.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logoAP;
            pictureBox1.Location = new Point(290, 26);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(223, 223);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // txtMotDePasse
            // 
            txtMotDePasse.Location = new Point(243, 375);
            txtMotDePasse.Name = "txtMotDePasse";
            txtMotDePasse.PlaceholderText = "  Mot de passe";
            txtMotDePasse.Size = new Size(312, 23);
            txtMotDePasse.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19F);
            label1.Location = new Point(334, 264);
            label1.Name = "label1";
            label1.Size = new Size(126, 36);
            label1.TabIndex = 3;
            label1.Text = "Cale Sons";
            // 
            // btnValider
            // 
            btnValider.Location = new Point(359, 415);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(75, 23);
            btnValider.TabIndex = 4;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // btnAfficherMdp
            // 
            btnAfficherMdp.Location = new Point(561, 375);
            btnAfficherMdp.Name = "btnAfficherMdp";
            btnAfficherMdp.Size = new Size(21, 23);
            btnAfficherMdp.TabIndex = 5;
            btnAfficherMdp.Text = "O";
            btnAfficherMdp.UseVisualStyleBackColor = true;
            btnAfficherMdp.Click += btnAfficherMdp_Click;
            // 
            // Connexion
            // 
            ClientSize = new Size(830, 444);
            Controls.Add(btnAfficherMdp);
            Controls.Add(btnValider);
            Controls.Add(label1);
            Controls.Add(txtMotDePasse);
            Controls.Add(pictureBox1);
            Controls.Add(txtEmail);
            Name = "Connexion";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEmail;
        private PictureBox pictureBox1;
        private TextBox txtMotDePasse;
        private Label label1;
        private Button btnValider;
        private Button btnAfficherMdp;
    }
}
