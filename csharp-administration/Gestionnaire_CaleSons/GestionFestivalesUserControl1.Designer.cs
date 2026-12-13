namespace Gestionnaire_CaleSons
{
    partial class GestionFestivalesUserControl1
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
            btnActualiser = new Button();
            btnSupprimer = new Button();
            btnAjouter = new Button();
            btnModifier = new Button();
            lblPage = new Label();
            panelEditionFestival = new Panel();
            BtnSupprimerImage = new Button();
            BtnChoisirImage = new Button();
            lblUrlLogo = new Label();
            txtAdresse = new TextBox();
            pictureBoxLogo = new PictureBox();
            clbStaff = new CheckedListBox();
            numPrix = new NumericUpDown();
            dtpDateFin = new DateTimePicker();
            dtpDateDebut = new DateTimePicker();
            numAnnee = new NumericUpDown();
            txtTheme = new TextBox();
            btnAnnuler = new Button();
            btnValider = new Button();
            dataGridViewFestival = new DataGridView();
            btnAjouterManifestation = new Button();
            dataGridViewManifestations = new DataGridView();
            btnModifierManifestation = new Button();
            btnSupprimerManifestation = new Button();
            label1 = new Label();
            lblNBFestivals = new Label();
            btnAvis = new Button();
            txtRecherche = new TextBox();
            panelEditionFestival.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPrix).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAnnee).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFestival).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewManifestations).BeginInit();
            SuspendLayout();
            // 
            // btnActualiser
            // 
            btnActualiser.Font = new Font("Segoe UI", 12F);
            btnActualiser.Location = new Point(16, 154);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(92, 34);
            btnActualiser.TabIndex = 20;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Font = new Font("Segoe UI", 12F);
            btnSupprimer.Location = new Point(122, 154);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(92, 34);
            btnSupprimer.TabIndex = 19;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += BtnSupprimer_Click;
            // 
            // btnAjouter
            // 
            btnAjouter.Font = new Font("Segoe UI", 12F);
            btnAjouter.Location = new Point(16, 114);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(92, 34);
            btnAjouter.TabIndex = 18;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += BtnAjouter_Click;
            // 
            // btnModifier
            // 
            btnModifier.Font = new Font("Segoe UI", 12F);
            btnModifier.Location = new Point(122, 114);
            btnModifier.Name = "btnModifier";
            btnModifier.Size = new Size(92, 34);
            btnModifier.TabIndex = 17;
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
            lblPage.Size = new Size(267, 46);
            lblPage.TabIndex = 15;
            lblPage.Text = "Gestion Festivals";
            // 
            // panelEditionFestival
            // 
            panelEditionFestival.Controls.Add(BtnSupprimerImage);
            panelEditionFestival.Controls.Add(BtnChoisirImage);
            panelEditionFestival.Controls.Add(lblUrlLogo);
            panelEditionFestival.Controls.Add(txtAdresse);
            panelEditionFestival.Controls.Add(pictureBoxLogo);
            panelEditionFestival.Controls.Add(clbStaff);
            panelEditionFestival.Controls.Add(numPrix);
            panelEditionFestival.Controls.Add(dtpDateFin);
            panelEditionFestival.Controls.Add(dtpDateDebut);
            panelEditionFestival.Controls.Add(numAnnee);
            panelEditionFestival.Controls.Add(txtTheme);
            panelEditionFestival.Controls.Add(btnAnnuler);
            panelEditionFestival.Controls.Add(btnValider);
            panelEditionFestival.Location = new Point(4, 205);
            panelEditionFestival.Name = "panelEditionFestival";
            panelEditionFestival.Size = new Size(221, 517);
            panelEditionFestival.TabIndex = 21;
            // 
            // BtnSupprimerImage
            // 
            BtnSupprimerImage.Location = new Point(129, 391);
            BtnSupprimerImage.Name = "BtnSupprimerImage";
            BtnSupprimerImage.Size = new Size(75, 23);
            BtnSupprimerImage.TabIndex = 34;
            BtnSupprimerImage.Text = "Supprimer";
            BtnSupprimerImage.UseVisualStyleBackColor = true;
            BtnSupprimerImage.Click += BtnSupprimerImage_Click;
            // 
            // BtnChoisirImage
            // 
            BtnChoisirImage.Location = new Point(129, 364);
            BtnChoisirImage.Name = "BtnChoisirImage";
            BtnChoisirImage.Size = new Size(75, 23);
            BtnChoisirImage.TabIndex = 33;
            BtnChoisirImage.Text = "Choisir";
            BtnChoisirImage.UseVisualStyleBackColor = true;
            BtnChoisirImage.Click += BtnChoisirImage_Click;
            // 
            // lblUrlLogo
            // 
            lblUrlLogo.AutoSize = true;
            lblUrlLogo.Location = new Point(16, 461);
            lblUrlLogo.Name = "lblUrlLogo";
            lblUrlLogo.Size = new Size(29, 15);
            lblUrlLogo.TabIndex = 32;
            lblUrlLogo.Text = "N/A";
            // 
            // txtAdresse
            // 
            txtAdresse.Location = new Point(16, 89);
            txtAdresse.Name = "txtAdresse";
            txtAdresse.PlaceholderText = "Adresse du festival";
            txtAdresse.Size = new Size(188, 23);
            txtAdresse.TabIndex = 12;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Location = new Point(16, 364);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(100, 94);
            pictureBoxLogo.TabIndex = 31;
            pictureBoxLogo.TabStop = false;
            // 
            // clbStaff
            // 
            clbStaff.CheckOnClick = true;
            clbStaff.FormattingEnabled = true;
            clbStaff.Location = new Point(16, 246);
            clbStaff.Name = "clbStaff";
            clbStaff.Size = new Size(188, 112);
            clbStaff.TabIndex = 11;
            // 
            // numPrix
            // 
            numPrix.Location = new Point(16, 208);
            numPrix.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            numPrix.Name = "numPrix";
            numPrix.Size = new Size(188, 23);
            numPrix.TabIndex = 10;
            // 
            // dtpDateFin
            // 
            dtpDateFin.Location = new Point(16, 168);
            dtpDateFin.Name = "dtpDateFin";
            dtpDateFin.Size = new Size(188, 23);
            dtpDateFin.TabIndex = 9;
            // 
            // dtpDateDebut
            // 
            dtpDateDebut.Location = new Point(16, 129);
            dtpDateDebut.Name = "dtpDateDebut";
            dtpDateDebut.Size = new Size(188, 23);
            dtpDateDebut.TabIndex = 8;
            // 
            // numAnnee
            // 
            numAnnee.Location = new Point(16, 15);
            numAnnee.Maximum = new decimal(new int[] { 3000, 0, 0, 0 });
            numAnnee.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            numAnnee.Name = "numAnnee";
            numAnnee.Size = new Size(188, 23);
            numAnnee.TabIndex = 7;
            numAnnee.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // txtTheme
            // 
            txtTheme.Location = new Point(16, 51);
            txtTheme.Name = "txtTheme";
            txtTheme.PlaceholderText = "Thème du festival";
            txtTheme.Size = new Size(188, 23);
            txtTheme.TabIndex = 3;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(129, 485);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(75, 23);
            btnAnnuler.TabIndex = 1;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // btnValider
            // 
            btnValider.Location = new Point(16, 485);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(75, 23);
            btnValider.TabIndex = 0;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // dataGridViewFestival
            // 
            dataGridViewFestival.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFestival.Location = new Point(251, 144);
            dataGridViewFestival.Name = "dataGridViewFestival";
            dataGridViewFestival.Size = new Size(551, 537);
            dataGridViewFestival.TabIndex = 16;
            // 
            // btnAjouterManifestation
            // 
            btnAjouterManifestation.Font = new Font("Segoe UI", 10F);
            btnAjouterManifestation.Location = new Point(833, 152);
            btnAjouterManifestation.Name = "btnAjouterManifestation";
            btnAjouterManifestation.Size = new Size(104, 34);
            btnAjouterManifestation.TabIndex = 22;
            btnAjouterManifestation.Text = "Ajouter";
            btnAjouterManifestation.UseVisualStyleBackColor = true;
            btnAjouterManifestation.Click += btnAjouterManifestation_Click;
            // 
            // dataGridViewManifestations
            // 
            dataGridViewManifestations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewManifestations.Location = new Point(833, 205);
            dataGridViewManifestations.Name = "dataGridViewManifestations";
            dataGridViewManifestations.Size = new Size(374, 476);
            dataGridViewManifestations.TabIndex = 23;
            // 
            // btnModifierManifestation
            // 
            btnModifierManifestation.Font = new Font("Segoe UI", 10F);
            btnModifierManifestation.Location = new Point(969, 151);
            btnModifierManifestation.Name = "btnModifierManifestation";
            btnModifierManifestation.Size = new Size(104, 34);
            btnModifierManifestation.TabIndex = 24;
            btnModifierManifestation.Text = "Modifier";
            btnModifierManifestation.UseVisualStyleBackColor = true;
            btnModifierManifestation.Click += btnModifierManifestation_Click;
            // 
            // btnSupprimerManifestation
            // 
            btnSupprimerManifestation.Font = new Font("Segoe UI", 10F);
            btnSupprimerManifestation.Location = new Point(1103, 151);
            btnSupprimerManifestation.Name = "btnSupprimerManifestation";
            btnSupprimerManifestation.Size = new Size(104, 34);
            btnSupprimerManifestation.TabIndex = 25;
            btnSupprimerManifestation.Text = "Supprimer";
            btnSupprimerManifestation.UseVisualStyleBackColor = true;
            btnSupprimerManifestation.Click += btnSupprimerManifestation_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(833, 111);
            label1.Name = "label1";
            label1.Size = new Size(217, 25);
            label1.TabIndex = 26;
            label1.Text = "Manifestations du Festival";
            // 
            // lblNBFestivals
            // 
            lblNBFestivals.AutoSize = true;
            lblNBFestivals.Font = new Font("Segoe UI", 10F);
            lblNBFestivals.Location = new Point(592, 111);
            lblNBFestivals.Name = "lblNBFestivals";
            lblNBFestivals.Size = new Size(33, 19);
            lblNBFestivals.TabIndex = 28;
            lblNBFestivals.Text = "N/A";
            // 
            // btnAvis
            // 
            btnAvis.Location = new Point(251, 111);
            btnAvis.Name = "btnAvis";
            btnAvis.Size = new Size(118, 23);
            btnAvis.TabIndex = 29;
            btnAvis.Text = "Avis Festivals";
            btnAvis.UseVisualStyleBackColor = true;
            btnAvis.Click += btnAvis_Click;
            // 
            // txtRecherche
            // 
            txtRecherche.Location = new Point(403, 111);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.PlaceholderText = "  Recherche Festivals";
            txtRecherche.Size = new Size(156, 23);
            txtRecherche.TabIndex = 30;
            txtRecherche.TextChanged += txtRecherche_TextChanged;
            // 
            // GestionFestivalesUserControl1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtRecherche);
            Controls.Add(btnAvis);
            Controls.Add(lblNBFestivals);
            Controls.Add(label1);
            Controls.Add(btnSupprimerManifestation);
            Controls.Add(btnModifierManifestation);
            Controls.Add(dataGridViewManifestations);
            Controls.Add(btnAjouterManifestation);
            Controls.Add(btnActualiser);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
            Controls.Add(lblPage);
            Controls.Add(panelEditionFestival);
            Controls.Add(dataGridViewFestival);
            Name = "GestionFestivalesUserControl1";
            Size = new Size(1237, 750);
            panelEditionFestival.ResumeLayout(false);
            panelEditionFestival.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPrix).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAnnee).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFestival).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewManifestations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnActualiser;
        private Button btnSupprimer;
        private Button btnAjouter;
        private Button btnModifier;
        private Label lblPage;
        private Panel panelEditionFestival;
        private TextBox txtTheme;
        private Button btnAnnuler;
        private Button btnValider;
        private DataGridView dataGridViewFestival;
        private NumericUpDown numAnnee;
        private DateTimePicker dtpDateDebut;
        private DateTimePicker dtpDateFin;
        private NumericUpDown numPrix;
        private CheckedListBox clbStaff;
        private Button btnAjouterManifestation;
        private DataGridView dataGridViewManifestations;
        private Button btnModifierManifestation;
        private Button btnSupprimerManifestation;
        private Label label1;
        private Label lblNBFestivals;
        private TextBox txtAdresse;
        private Button btnAvis;
        private TextBox txtRecherche;
        private PictureBox pictureBoxLogo;
        private Label lblUrlLogo;
        private Button BtnChoisirImage;
        private Button BtnSupprimerImage;
    }
}
