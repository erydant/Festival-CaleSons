namespace Gestionnaire_CaleSons
{
    partial class GestionLieuUserControl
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
            panelEditionLieu = new Panel();
            cmbTypeLieu = new ComboBox();
            numCapacite = new NumericUpDown();
            txtEquipements = new TextBox();
            txtAdresse = new TextBox();
            txtNomLieu = new TextBox();
            btnAnnuler = new Button();
            btnValider = new Button();
            btnActualiser = new Button();
            btnSupprimer = new Button();
            btnAjouter = new Button();
            btnModifier = new Button();
            dataGridViewLieu = new DataGridView();
            lblPage = new Label();
            webViewCarte = new Microsoft.Web.WebView2.WinForms.WebView2();
            cmbFiltreLieu = new ComboBox();
            txtRecherche = new TextBox();
            label1 = new Label();
            label4 = new Label();
            lblNombreLieux = new Label();
            panelEditionLieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacite).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLieu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)webViewCarte).BeginInit();
            SuspendLayout();
            // 
            // panelEditionLieu
            // 
            panelEditionLieu.Controls.Add(cmbTypeLieu);
            panelEditionLieu.Controls.Add(numCapacite);
            panelEditionLieu.Controls.Add(txtEquipements);
            panelEditionLieu.Controls.Add(txtAdresse);
            panelEditionLieu.Controls.Add(txtNomLieu);
            panelEditionLieu.Controls.Add(btnAnnuler);
            panelEditionLieu.Controls.Add(btnValider);
            panelEditionLieu.Location = new Point(24, 257);
            panelEditionLieu.Name = "panelEditionLieu";
            panelEditionLieu.Size = new Size(221, 325);
            panelEditionLieu.TabIndex = 21;
            // 
            // cmbTypeLieu
            // 
            cmbTypeLieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTypeLieu.FormattingEnabled = true;
            cmbTypeLieu.Location = new Point(16, 201);
            cmbTypeLieu.Name = "cmbTypeLieu";
            cmbTypeLieu.Size = new Size(188, 23);
            cmbTypeLieu.TabIndex = 22;
            // 
            // numCapacite
            // 
            numCapacite.Location = new Point(16, 153);
            numCapacite.Maximum = new decimal(new int[] { 50000, 0, 0, 0 });
            numCapacite.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCapacite.Name = "numCapacite";
            numCapacite.Size = new Size(188, 23);
            numCapacite.TabIndex = 22;
            numCapacite.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // txtEquipements
            // 
            txtEquipements.Location = new Point(16, 106);
            txtEquipements.Name = "txtEquipements";
            txtEquipements.PlaceholderText = "Equipements";
            txtEquipements.Size = new Size(188, 23);
            txtEquipements.TabIndex = 4;
            // 
            // txtAdresse
            // 
            txtAdresse.Location = new Point(16, 62);
            txtAdresse.Name = "txtAdresse";
            txtAdresse.PlaceholderText = "Adresse";
            txtAdresse.Size = new Size(188, 23);
            txtAdresse.TabIndex = 3;
            // 
            // txtNomLieu
            // 
            txtNomLieu.Location = new Point(16, 22);
            txtNomLieu.Name = "txtNomLieu";
            txtNomLieu.PlaceholderText = "Nom Lieu";
            txtNomLieu.Size = new Size(188, 23);
            txtNomLieu.TabIndex = 2;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Location = new Point(125, 290);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(75, 23);
            btnAnnuler.TabIndex = 1;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // btnValider
            // 
            btnValider.Location = new Point(16, 290);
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
            btnActualiser.TabIndex = 20;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            // 
            // btnSupprimer
            // 
            btnSupprimer.Font = new Font("Segoe UI", 12F);
            btnSupprimer.Location = new Point(145, 185);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(92, 34);
            btnSupprimer.TabIndex = 19;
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
            btnAjouter.TabIndex = 18;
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
            btnModifier.TabIndex = 17;
            btnModifier.Text = "Modifier";
            btnModifier.UseVisualStyleBackColor = true;
            btnModifier.Click += btnModifier_Click;
            // 
            // dataGridViewLieu
            // 
            dataGridViewLieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLieu.Location = new Point(280, 133);
            dataGridViewLieu.Name = "dataGridViewLieu";
            dataGridViewLieu.Size = new Size(497, 517);
            dataGridViewLieu.TabIndex = 16;
            dataGridViewLieu.SelectionChanged += dataGridViewLieu_SelectionChanged;
            // 
            // lblPage
            // 
            lblPage.AutoSize = true;
            lblPage.Font = new Font("Segoe UI", 25F);
            lblPage.Location = new Point(3, 20);
            lblPage.Name = "lblPage";
            lblPage.Size = new Size(281, 46);
            lblPage.TabIndex = 15;
            lblPage.Text = "Gestion des Lieux";
            // 
            // webViewCarte
            // 
            webViewCarte.AllowExternalDrop = true;
            webViewCarte.CreationProperties = null;
            webViewCarte.DefaultBackgroundColor = Color.White;
            webViewCarte.Location = new Point(803, 133);
            webViewCarte.Name = "webViewCarte";
            webViewCarte.Size = new Size(393, 517);
            webViewCarte.TabIndex = 22;
            webViewCarte.ZoomFactor = 1D;
            // 
            // cmbFiltreLieu
            // 
            cmbFiltreLieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltreLieu.FormattingEnabled = true;
            cmbFiltreLieu.Location = new Point(669, 93);
            cmbFiltreLieu.Name = "cmbFiltreLieu";
            cmbFiltreLieu.Size = new Size(143, 23);
            cmbFiltreLieu.TabIndex = 23;
            cmbFiltreLieu.SelectedIndexChanged += cmbFiltreLieu_SelectedIndexChanged;
            // 
            // txtRecherche
            // 
            txtRecherche.Location = new Point(373, 92);
            txtRecherche.Name = "txtRecherche";
            txtRecherche.PlaceholderText = "Nom ou adresse...";
            txtRecherche.Size = new Size(156, 23);
            txtRecherche.TabIndex = 24;
            txtRecherche.TextChanged += txtRecherche_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(289, 93);
            label1.Name = "label1";
            label1.Size = new Size(78, 19);
            label1.TabIndex = 25;
            label1.Text = "Recherche :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(572, 93);
            label4.Name = "label4";
            label4.Size = new Size(93, 19);
            label4.TabIndex = 26;
            label4.Text = "Trie par Type :";
            // 
            // lblNombreLieux
            // 
            lblNombreLieux.AutoSize = true;
            lblNombreLieux.Font = new Font("Segoe UI", 10F);
            lblNombreLieux.Location = new Point(1000, 93);
            lblNombreLieux.Name = "lblNombreLieux";
            lblNombreLieux.Size = new Size(33, 19);
            lblNombreLieux.TabIndex = 27;
            lblNombreLieux.Text = "N/A";
            // 
            // GestionLieuUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblNombreLieux);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(txtRecherche);
            Controls.Add(cmbFiltreLieu);
            Controls.Add(webViewCarte);
            Controls.Add(panelEditionLieu);
            Controls.Add(btnActualiser);
            Controls.Add(btnSupprimer);
            Controls.Add(btnAjouter);
            Controls.Add(btnModifier);
            Controls.Add(dataGridViewLieu);
            Controls.Add(lblPage);
            Name = "GestionLieuUserControl";
            Size = new Size(1237, 750);
            Load += GestionLieuUserControl_Load;
            panelEditionLieu.ResumeLayout(false);
            panelEditionLieu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCapacite).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLieu).EndInit();
            ((System.ComponentModel.ISupportInitialize)webViewCarte).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelEditionLieu;
        private TextBox txtMdp;
        private TextBox txtTelephone;
        private TextBox txtEquipements;
        private TextBox txtAdresse;
        private TextBox txtNomLieu;
        private Button btnAnnuler;
        private Button btnValider;
        private Button btnActualiser;
        private Button btnSupprimer;
        private Button btnAjouter;
        private Button btnModifier;
        private DataGridView dataGridViewLieu;
        private Label lblPage;
        private NumericUpDown numCapacite;
        private ComboBox cmbTypeLieu;
        private Microsoft.Web.WebView2.WinForms.WebView2 webViewCarte;
        private ComboBox cmbFiltreLieu;
        private TextBox txtRecherche;
        private Label label1;
        private Label label4;
        private Label lblNombreLieux;
    }
}
