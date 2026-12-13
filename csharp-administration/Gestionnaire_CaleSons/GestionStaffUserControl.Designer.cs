namespace Gestionnaire_CaleSons
{
    partial class GestionStaffUserControl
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
            dataGridViewStaff = new DataGridView();
            btnModifier = new Button();
            btnAjouter = new Button();
            btnSupprimer = new Button();
            btnActualiser = new Button();
            panelEdition = new Panel();
            label3 = new Label();
            cmbRole = new ComboBox();
            txtMdp = new TextBox();
            txtTelephone = new TextBox();
            txtEmail = new TextBox();
            txtPrenom = new TextBox();
            txtNom = new TextBox();
            btnAnnuler = new Button();
            btnValider = new Button();
            label1 = new Label();
            txtRechercheStaff = new TextBox();
            lblNombreStaff = new Label();
            label2 = new Label();
            cmbFiltreRole = new ComboBox();
            label4 = new Label();
            btnAfficherMdp = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewStaff).BeginInit();
            panelEdition.SuspendLayout();
            SuspendLayout();
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Font = new Font("Segoe UI", 25F);
            lblPage.Location = new Point(3, 20);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(286, 46);
            lblPage.TabIndex = 0;
            lblPage.Text = "Gestion des Staffs";
            // 
            // dataGridViewStaff
            // 
            dataGridViewStaff.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewStaff.Location = new Point(289, 121);
            dataGridViewStaff.Name = "dataGridViewStaff";
            dataGridViewStaff.Size = new Size(899, 515);
            dataGridViewStaff.TabIndex = 1;
            // 
            // btnModifier
            // 
            btnModifier.Font = new Font("Segoe UI", 12F);
            btnModifier.Location = new Point(145, 135);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(92, 34);
            btnModifier.TabIndex = 3;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            // 
            // btnAjouter
            // 
            btnAjouter.Font = new Font("Segoe UI", 12F);
            btnAjouter.Location = new Point(33, 135);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(92, 34);
            btnAjouter.TabIndex = 4;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Font = new Font("Segoe UI", 12F);
            btnSupprimer.Location = new Point(145, 185);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(92, 34);
            btnSupprimer.TabIndex = 5;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            // 
            // btnActualiser
            // 
            btnActualiser.Font = new Font("Segoe UI", 12F);
            btnActualiser.Location = new Point(33, 186);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(92, 34);
            btnActualiser.TabIndex = 6;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            // 
            // panelEdition
            // 
            panelEdition.Controls.Add(btnAfficherMdp);
            panelEdition.Controls.Add(label3);
            panelEdition.Controls.Add(cmbRole);
            panelEdition.Controls.Add(txtMdp);
            panelEdition.Controls.Add(txtTelephone);
            panelEdition.Controls.Add(txtEmail);
            panelEdition.Controls.Add(txtPrenom);
            panelEdition.Controls.Add(txtNom);
            panelEdition.Controls.Add(btnAnnuler);
            panelEdition.Controls.Add(btnValider);
            panelEdition.Location = new Point(24, 257);
            panelEdition.Name = "panelEdition";
            panelEdition.Size = new Size(221, 379);
            panelEdition.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(16, 234);
            label3.Name = "label3";
            label3.Size = new Size(92, 19);
            label3.TabIndex = 8;
            label3.Text = "Rôle du staff :";
            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(16, 256);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(188, 23);
            cmbRole.TabIndex = 7;
            // 
            // txtMdp
            // 
            txtMdp.Location = new Point(16, 191);
            txtMdp.Name = "txtMdp";
            txtMdp.PlaceholderText = "Mot de passe";
            txtMdp.Size = new Size(159, 23);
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
            btnAnnuler.Location = new Point(125, 339);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(75, 23);
            btnAnnuler.TabIndex = 1;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // btnValider
            // 
            btnValider.Location = new Point(16, 339);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(75, 23);
            btnValider.TabIndex = 0;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(289, 93);
            label1.Name = "label1";
            label1.Size = new Size(78, 19);
            label1.TabIndex = 18;
            label1.Text = "Recherche :";
            // 
            // txtRechercheStaff
            // 
            txtRechercheStaff.Location = new Point(373, 92);
            txtRechercheStaff.Name = "txtRechercheStaff";
            txtRechercheStaff.Size = new Size(156, 23);
            txtRechercheStaff.TabIndex = 17;
            txtRechercheStaff.TextChanged += txtRecherche_TextChanged;
            // 
            // lblNombreStaff
            // 
            lblNombreStaff.AutoSize = true;
            lblNombreStaff.Font = new Font("Segoe UI", 10F);
            lblNombreStaff.Location = new Point(1010, 93);
            lblNombreStaff.Name = "lblNombreStaff";
            lblNombreStaff.Size = new Size(33, 19);
            lblNombreStaff.TabIndex = 20;
            lblNombreStaff.Text = "N/A";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(876, 93);
            label2.Name = "label2";
            label2.Size = new Size(128, 19);
            label2.TabIndex = 19;
            label2.Text = "Nombres de Staffs :";
            // 
            // cmbFiltreRole
            // 
            cmbFiltreRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreRole.FormattingEnabled = true;
            cmbFiltreRole.Location = new Point(669, 93);
            cmbFiltreRole.Name = "cmbFiltreRole";
            cmbFiltreRole.Size = new Size(143, 23);
            cmbFiltreRole.TabIndex = 21;
            cmbFiltreRole.SelectedIndexChanged += cmbFiltreRole_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(572, 93);
            label4.Name = "label4";
            label4.Size = new Size(91, 19);
            label4.TabIndex = 22;
            label4.Text = "Trie par Rôle :";
            // 
            // btnAfficherMdp
            // 
            btnAfficherMdp.Location = new Point(183, 191);
            btnAfficherMdp.Name = "btnAfficherMdp";
            btnAfficherMdp.Size = new Size(21, 23);
            btnAfficherMdp.TabIndex = 9;
            btnAfficherMdp.Text = "O";
            btnAfficherMdp.UseVisualStyleBackColor = true;
            btnAfficherMdp.Click += btnAfficherMdp_Click;
            // 
            // GestionStaffUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label4);
            Controls.Add(cmbFiltreRole);
            Controls.Add(lblNombreStaff);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtRechercheStaff);
            Controls.Add(panelEdition);
            Controls.Add(btnActualiser);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
            Controls.Add(dataGridViewStaff);
            Controls.Add(lblPage);
            Name = "GestionStaffUserControl";
            Size = new Size(1237, 750);
            ((System.ComponentModel.ISupportInitialize)dataGridViewStaff).EndInit();
            panelEdition.ResumeLayout(false);
            panelEdition.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPage;
        private DataGridView dataGridViewStaff;
        private Button btnModifier;
        private Button btnAjouter;
        private Button btnSupprimer;
        private Button btnActualiser;
        private Panel panelEdition;
        private Button btnAnnuler;
        private Button btnValider;
        private TextBox txtMdp;
        private TextBox txtTelephone;
        private TextBox txtEmail;
        private TextBox txtPrenom;
        private TextBox txtNom;
        private Label label1;
        private TextBox txtRechercheStaff;
        private Label lblNombreStaff;
        private Label label2;
        private ComboBox cmbRole;
        private ComboBox cmbFiltreRole;
        private Label label3;
        private Label label4;
        private Button btnAfficherMdp;
    }
}
