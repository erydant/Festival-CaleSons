namespace Gestionnaire_CaleSons
{
    partial class AjouterManifestationUserControl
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
            btnValider = new Button();
            txtTitre = new TextBox();
            txtResume = new TextBox();
            txtPublic = new TextBox();
            nudJauge = new NumericUpDown();
            chkPayante = new CheckBox();
            nudPrix = new NumericUpDown();
            btnAnnuler = new Button();
            lblTitrePage = new Label();
            dtpDate = new DateTimePicker();
            dtpHeureDebut = new DateTimePicker();
            dtpHeureFin = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            cbLieu = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)nudJauge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrix).BeginInit();
            SuspendLayout();
            // 
            // btnValider
            // 
            btnValider.Font = new Font("Segoe UI", 11F);
            btnValider.Location = new Point(648, 154);
            btnValider.Name = "btnValider";
            btnValider.Size = new Size(111, 41);
            btnValider.TabIndex = 0;
            btnValider.Text = "Valider";
            btnValider.UseVisualStyleBackColor = true;
            btnValider.Click += btnValider_Click;
            // 
            // txtTitre
            // 
            txtTitre.Location = new Point(40, 154);
            txtTitre.Name = "txtTitre";
            txtTitre.PlaceholderText = "Titre";
            txtTitre.Size = new Size(217, 23);
            txtTitre.TabIndex = 1;
            // 
            // txtResume
            // 
            txtResume.Location = new Point(40, 197);
            txtResume.Name = "txtResume";
            txtResume.PlaceholderText = "Résumé";
            txtResume.Size = new Size(217, 23);
            txtResume.TabIndex = 2;
            // 
            // txtPublic
            // 
            txtPublic.Location = new Point(40, 241);
            txtPublic.Name = "txtPublic";
            txtPublic.PlaceholderText = "Public";
            txtPublic.Size = new Size(217, 23);
            txtPublic.TabIndex = 3;
            // 
            // nudJauge
            // 
            nudJauge.Location = new Point(99, 286);
            nudJauge.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudJauge.Name = "nudJauge";
            nudJauge.Size = new Size(158, 23);
            nudJauge.TabIndex = 4;
            // 
            // chkPayante
            // 
            chkPayante.AutoSize = true;
            chkPayante.Font = new Font("Segoe UI", 11F);
            chkPayante.Location = new Point(40, 369);
            chkPayante.Name = "chkPayante";
            chkPayante.Size = new Size(71, 24);
            chkPayante.TabIndex = 5;
            chkPayante.Text = "Payant";
            chkPayante.UseVisualStyleBackColor = true;
            // 
            // nudPrix
            // 
            nudPrix.Location = new Point(99, 329);
            nudPrix.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            nudPrix.Name = "nudPrix";
            nudPrix.Size = new Size(158, 23);
            nudPrix.TabIndex = 6;
            // 
            // btnAnnuler
            // 
            btnAnnuler.Font = new Font("Segoe UI", 11F);
            btnAnnuler.Location = new Point(648, 207);
            btnAnnuler.Name = "btnAnnuler";
            btnAnnuler.Size = new Size(111, 41);
            btnAnnuler.TabIndex = 7;
            btnAnnuler.Text = "Annuler";
            btnAnnuler.UseVisualStyleBackColor = true;
            btnAnnuler.Click += btnAnnuler_Click;
            // 
            // lblTitrePage
            // 
            lblTitrePage.AutoSize = true;
            lblTitrePage.Font = new Font("Segoe UI", 25F);
            lblTitrePage.Location = new Point(3, 20);
            lblTitrePage.Name = "lblTitrePage";
            lblTitrePage.Size = new Size(411, 46);
            lblTitrePage.TabIndex = 10;
            lblTitrePage.Text = "Ajouter une Manifestation";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(389, 173);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(200, 23);
            dtpDate.TabIndex = 11;
            // 
            // dtpHeureDebut
            // 
            dtpHeureDebut.Location = new Point(389, 241);
            dtpHeureDebut.Name = "dtpHeureDebut";
            dtpHeureDebut.Size = new Size(200, 23);
            dtpHeureDebut.TabIndex = 12;
            // 
            // dtpHeureFin
            // 
            dtpHeureFin.Location = new Point(389, 309);
            dtpHeureFin.Name = "dtpHeureFin";
            dtpHeureFin.Size = new Size(200, 23);
            dtpHeureFin.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(389, 150);
            label1.Name = "label1";
            label1.Size = new Size(143, 20);
            label1.TabIndex = 14;
            label1.Text = "Date manifestation :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(389, 218);
            label2.Name = "label2";
            label2.Size = new Size(120, 20);
            label2.TabIndex = 15;
            label2.Text = "Heure de debut :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F);
            label3.Location = new Point(389, 286);
            label3.Name = "label3";
            label3.Size = new Size(98, 20);
            label3.TabIndex = 16;
            label3.Text = "Heure de fin :";
            // 
            // cbLieu
            // 
            cbLieu.FormattingEnabled = true;
            cbLieu.Location = new Point(388, 365);
            cbLieu.Name = "cbLieu";
            cbLieu.Size = new Size(201, 23);
            cbLieu.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F);
            label4.Location = new Point(389, 342);
            label4.Name = "label4";
            label4.Size = new Size(43, 20);
            label4.TabIndex = 18;
            label4.Text = "Lieu :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F);
            label5.Location = new Point(40, 286);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 19;
            label5.Text = "Jauge :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F);
            label6.Location = new Point(53, 332);
            label6.Name = "label6";
            label6.Size = new Size(40, 20);
            label6.TabIndex = 20;
            label6.Text = "Prix :";
            // 
            // AjouterManifestationUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cbLieu);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpHeureFin);
            Controls.Add(dtpHeureDebut);
            Controls.Add(dtpDate);
            Controls.Add(lblTitrePage);
            Controls.Add(btnAnnuler);
            Controls.Add(nudPrix);
            Controls.Add(chkPayante);
            Controls.Add(nudJauge);
            Controls.Add(txtPublic);
            Controls.Add(txtResume);
            Controls.Add(txtTitre);
            Controls.Add(btnValider);
            Name = "AjouterManifestationUserControl";
            Size = new Size(1237, 750);
            Load += AjouterManifestationUserControl_Load;
            ((System.ComponentModel.ISupportInitialize)nudJauge).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrix).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnValider;
        private TextBox txtTitre;
        private TextBox txtResume;
        private TextBox txtPublic;
        private NumericUpDown nudJauge;
        private CheckBox chkPayante;
        private NumericUpDown nudPrix;
        private Button btnAnnuler;
        private Label lblTitrePage;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpHeureDebut;
        private DateTimePicker dtpHeureFin;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cbLieu;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}
