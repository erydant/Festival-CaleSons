namespace Gestionnaire_CaleSons
{
    partial class GestionPersonnesUserControl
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
            panelEditionPersonne = new Panel();
            btnAnnuler = new Button();
            btnValider = new Button();
            txtTelephone = new TextBox();
            txtEmail = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            dataGridViewPersonnes = new DataGridView();
            lblNBPersonnes = new Label();
            btnActualiser = new Button();
            btnSupprimer = new Button();
            btnAjouter = new Button();
            btnModifier = new Button();
            lblPage = new Label();
            panelEditionPersonne.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPersonnes).BeginInit();
            SuspendLayout();
            // 
            // panelEditionPersonne
            // 
            panelEditionPersonne.Controls.Add(btnAnnuler);
            panelEditionPersonne.Controls.Add(btnValider);
            panelEditionPersonne.Controls.Add(txtTelephone);
            panelEditionPersonne.Controls.Add(txtEmail);
            panelEditionPersonne.Controls.Add(txtPrenom);
            panelEditionPersonne.Controls.Add(txtNom);
            panelEditionPersonne.Location = new Point(24, 257);
            panelEditionPersonne.Name = "panelEditionPersonne";
            panelEditionPersonne.Size = new Size(530, 438);
            panelEditionPersonne.TabIndex = 0;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(166, 395);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(75, 23);
            btnAnnuler.TabIndex = 5;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // btnValider
            // 
            btnValider.Location = new Point(57, 395);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(75, 23);
            btnValider.TabIndex = 4;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(16, 151);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.PlaceholderText = "Téléphone";
            txtTelephone.Size = new Size(188, 23);
            txtTelephone.TabIndex = 3;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(16, 107);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(188, 23);
            txtEmail.TabIndex = 2;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(16, 63);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.PlaceholderText = "Prénom";
            txtPrenom.Size = new Size(188, 23);
            txtPrenom.TabIndex = 1;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(16, 22);
            txtNom.Name = "txtNom";
            txtNom.PlaceholderText = "Nom";
            txtNom.Size = new Size(188, 23);
            txtNom.TabIndex = 0;
            // 
            // dataGridViewPersonnes
            // 
            dataGridViewPersonnes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPersonnes.Location = new Point(289, 121);
            dataGridViewPersonnes.Name = "dataGridViewPersonnes";
            dataGridViewPersonnes.Size = new Size(899, 334);
            dataGridViewPersonnes.TabIndex = 1;
            // 
            // lblNBPersonnes
            // 
            lblNBPersonnes.AutoSize = true;
            lblNBPersonnes.Font = new Font("Segoe UI", 11F);
            lblNBPersonnes.Location = new Point(734, 93);
            lblNBPersonnes.Name = "lblNBPersonnes";
            lblNBPersonnes.Size = new Size(36, 20);
            lblNBPersonnes.TabIndex = 2;
            lblNBPersonnes.Text = "N/A";
            // 
            // btnActualiser
            // 
            btnActualiser.Font = new Font("Segoe UI", 12F);
            btnActualiser.Location = new Point(33, 186);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(92, 34);
            btnActualiser.TabIndex = 17;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Font = new Font("Segoe UI", 12F);
            btnSupprimer.Location = new Point(145, 185);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(92, 34);
            btnSupprimer.TabIndex = 16;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += BtnSupprimer_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Font = new Font("Segoe UI", 12F);
            btnAjouter.Location = new Point(33, 135);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(92, 34);
            btnAjouter.TabIndex = 15;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += BtnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Font = new Font("Segoe UI", 12F);
            btnModifier.Location = new Point(145, 135);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(92, 34);
            btnModifier.TabIndex = 14;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += BtnModifier_Click;
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Font = new Font("Segoe UI", 25F);
            lblPage.Location = new Point(3, 20);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(356, 46);
            lblPage.TabIndex = 18;
            lblPage.Text = "Gestion des Personnes";
            // 
            // GestionPersonnesUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblPage);
            Controls.Add(btnActualiser);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
            Controls.Add(lblNBPersonnes);
            Controls.Add(dataGridViewPersonnes);
            Controls.Add(panelEditionPersonne);
            Name = "GestionPersonnesUserControl";
            Size = new Size(1237, 750);
            panelEditionPersonne.ResumeLayout(false);
            panelEditionPersonne.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPersonnes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelEditionPersonne;
        private DataGridView dataGridViewPersonnes;
        private Label lblNBPersonnes;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private TextBox txtEmail;
        private TextBox txtTelephone;
        private Button btnActualiser;
        private Button btnSupprimer;
        private Button btnAjouter;
        private Button btnModifier;
        private Button btnAnnuler;
        private Button btnValider;
        private Label lblPage;
    }
}
