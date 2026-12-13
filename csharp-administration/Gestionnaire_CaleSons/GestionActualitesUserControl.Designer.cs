namespace Gestionnaire_CaleSons
{
    partial class GestionActualitesUserControl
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
            SuspendLayout();
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Font = new Font("Segoe UI", 25F);
            lblPage.Location = new Point(3, 20);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(350, 46);
            lblPage.TabIndex = 9;
            lblPage.Text = "Gestion des Actualités";
            // 
            // GestionActualitesUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblPage);
            Name = "GestionActualitesUserControl";
            Size = new Size(1237, 750);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPage;
    }
}
