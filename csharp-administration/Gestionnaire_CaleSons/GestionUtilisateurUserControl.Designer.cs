namespace Gestionnaire_CaleSons
{
    partial class GestionUtilisateurUserControl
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
            panelEditionUtilisateur = new Panel();
            txtMdp = new TextBox();
            txtTelephone = new TextBox();
            txtEmail = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            btnAnnuler = new Button();
            btnValider = new Button();
            btnActualiser = new Button();
            btnSupprimer = new Button();
            btnAjouter = new Button();
            btnModifier = new Button();
            dataGridViewUtilisateur = new DataGridView();
            lblPage = new Label();
            txtRecherche = new TextBox();
            label1 = new Label();
            label2 = new Label();
            lblNombreUtilisateurs = new Label();
            btnAfficherMdp = new Button();
            panelEditionUtilisateur.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUtilisateur).BeginInit();
            SuspendLayout();
            // 
            // panelEditionUtilisateur
            // 
            panelEditionUtilisateur.Controls.Add(btnAfficherMdp);
            panelEditionUtilisateur.Controls.Add(txtMdp);
            panelEditionUtilisateur.Controls.Add(txtTelephone);
            panelEditionUtilisateur.Controls.Add(txtEmail);
            panelEditionUtilisateur.Controls.Add(txtPrenom);
            panelEditionUtilisateur.Controls.Add(txtNom);
            panelEditionUtilisateur.Controls.Add(btnAnnuler);
            panelEditionUtilisateur.Controls.Add(btnValider);
            panelEditionUtilisateur.Location = new Point(24, 257);
            panelEditionUtilisateur.Name = "panelEditionUtilisateur";
            panelEditionUtilisateur.Size = new Size(221, 379);
            panelEditionUtilisateur.TabIndex = 14;
            // 
            // txtMdp
            // 
            txtMdp.Location = new Point(16, 191);
            txtMdp.Name = "txtMdp";
            txtMdp.PlaceholderText = "Mot de passe";
            txtMdp.Size = new Size(160, 23);
            txtMdp.TabIndex = 6;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(16, 148);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.PlaceholderText = "Téléphone";
            txtTelephone.Size = new Size(188, 23);
            txtTelephone.TabIndex = 5;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(16, 106);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(188, 23);
            txtEmail.TabIndex = 4;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(16, 62);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.PlaceholderText = "Prénom";
            txtPrenom.Size = new Size(188, 23);
            txtPrenom.TabIndex = 3;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(16, 22);
            txtNom.Name = "txtNom";
            txtNom.PlaceholderText = "Nom";
            txtNom.Size = new Size(188, 23);
            txtNom.TabIndex = 2;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(125, 263);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(75, 23);
            btnAnnuler.TabIndex = 1;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // btnValider
            // 
            btnValider.Location = new Point(16, 263);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(75, 23);
            btnValider.TabIndex = 0;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // btnActualiser
            // 
            btnActualiser.Font = new Font("Segoe UI", 12F);
            btnActualiser.Location = new Point(33, 186);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(92, 34);
            btnActualiser.TabIndex = 13;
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
            btnSupprimer.TabIndex = 12;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Font = new Font("Segoe UI", 12F);
            btnAjouter.Location = new Point(33, 135);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(92, 34);
            btnAjouter.TabIndex = 11;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Font = new Font("Segoe UI", 12F);
            btnModifier.Location = new Point(145, 135);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(92, 34);
            btnModifier.TabIndex = 10;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // dataGridViewUtilisateur
            // 
            dataGridViewUtilisateur.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewUtilisateur.Location = new Point(289, 121);
            dataGridViewUtilisateur.Name = "dataGridViewUtilisateur";
            dataGridViewUtilisateur.Size = new Size(891, 517);
            dataGridViewUtilisateur.TabIndex = 9;
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Font = new Font("Segoe UI", 25F);
            lblPage.Location = new Point(3, 20);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(369, 46);
            lblPage.TabIndex = 8;
            lblPage.Text = "Gestion des Utilisateurs";
            // 
            // txtRecherche
            // 
            txtRecherche.Location = new Point(373, 92);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.Size = new Size(156, 23);
            txtRecherche.TabIndex = 15;
            txtRecherche.TextChanged += txtRecherche_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(289, 93);
            label1.Name = "label1";
            label1.Size = new Size(78, 19);
            label1.TabIndex = 16;
            label1.Text = "Recherche :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(572, 93);
            label2.Name = "label2";
            label2.Size = new Size(153, 19);
            label2.TabIndex = 17;
            label2.Text = "Nombres d'utilisateurs :";
            // 
            // lblNombreUtilisateurs
            // 
            lblNombreUtilisateurs.AutoSize = true;
            lblNombreUtilisateurs.Font = new Font("Segoe UI", 10F);
            lblNombreUtilisateurs.Location = new Point(731, 93);
            lblNombreUtilisateurs.Name = "lblNombreUtilisateurs";
            lblNombreUtilisateurs.Size = new Size(33, 19);
            lblNombreUtilisateurs.TabIndex = 18;
            lblNombreUtilisateurs.Text = "N/A";
            // 
            // btnAfficherMdp
            // 
            btnAfficherMdp.Location = new Point(183, 191);
            btnAfficherMdp.Name = "btnAfficherMdp";
            btnAfficherMdp.Size = new Size(21, 23);
            btnAfficherMdp.TabIndex = 10;
            btnAfficherMdp.Text = "O";
            btnAfficherMdp.UseVisualStyleBackColor = true;
            btnAfficherMdp.Click += btnAfficherMdp_Click;
            // 
            // GestionUtilisateurUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblNombreUtilisateurs);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtRecherche);
            Controls.Add(panelEditionUtilisateur);
            Controls.Add(btnActualiser);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
            Controls.Add(dataGridViewUtilisateur);
            Controls.Add(lblPage);
            Name = "GestionUtilisateurUserControl";
            Size = new Size(1237, 750);
            panelEditionUtilisateur.ResumeLayout(false);
            panelEditionUtilisateur.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewUtilisateur).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelEditionUtilisateur;
        private TextBox txtMdp;
        private TextBox txtTelephone;
        private TextBox txtEmail;
        private TextBox txtPrenom;
        private TextBox txtNom;
        private Button btnAnnuler;
        private Button btnValider;
        private Button btnActualiser;
        private Button btnSupprimer;
        private Button btnAjouter;
        private Button btnModifier;
        private DataGridView dataGridViewUtilisateur;
        private Label lblPage;
        private TextBox txtRecherche;
        private Label label1;
        private Label label2;
        private Label lblNombreUtilisateurs;
        private Button btnAfficherMdp;
    }
}
