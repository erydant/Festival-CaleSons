namespace Gestionnaire_CaleSons
{
    partial class AccueilUserControl
    {
        /// <summary> 
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary> 
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            lblPage = new Label();
            logoPage = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)logoPage).BeginInit();
            SuspendLayout();
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Font = new Font("Segoe UI", 25F);
            lblPage.Location = new Point(94, 32);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(183, 46);
            lblPage.TabIndex = 0;
            lblPage.Text = "Dashboard";
            // 
            // logoPage
            // 
            logoPage.Image = Properties.Resources.logopetit1;
            logoPage.Location = new Point(21, 32);
            logoPage.Name = "logoPage";
            logoPage.Size = new Size(55, 55);
            logoPage.TabIndex = 1;
            logoPage.TabStop = false;
            // 
            // AccueilUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(logoPage);
            Controls.Add(lblPage);
            Name = "AccueilUserControl";
            Size = new Size(1354, 684);
            ((System.ComponentModel.ISupportInitialize)logoPage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPage;
        private PictureBox logoPage;
    }
}
