namespace Gestionnaire_CaleSons
{
    partial class GestionSponsorsUserControl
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
            dataGridViewSponsors = new DataGridView();
            panelEditionSponsor = new Panel();
            btnAnnulerSponsor = new Button();
            btnValiderSponsor = new Button();
            txtUrlSite = new TextBox();
            lblUrlSite = new Label();
            txtUrlLogo = new TextBox();
            lblUrlLogo = new Label();
            txtDescription = new TextBox();
            lblDescription = new Label();
            txtContactTel = new TextBox();
            lblContactTel = new Label();
            txtContactEmail = new TextBox();
            lblContactEmail = new Label();
            txtContactNom = new TextBox();
            lblContactNom = new Label();
            txtSecteur = new TextBox();
            lblSecteur = new Label();
            txtNomEntreprise = new TextBox();
            lblNomEntreprise = new Label();
            lblTitreEditionSponsor = new Label();
            lblNBSponsors = new Label();
            dataGridViewNiveaux = new DataGridView();
            panelEditionNiveau = new Panel();
            btnAnnulerNiveau = new Button();
            btnValiderNiveau = new Button();
            nudQuotaPlaces = new NumericUpDown();
            lblQuotaPlaces = new Label();
            txtLibelleNiveau = new TextBox();
            lblLibelleNiveau = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSponsors).BeginInit();
            panelEditionSponsor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNiveaux).BeginInit();
            panelEditionNiveau.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuotaPlaces).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewSponsors
            // 
            dataGridViewSponsors.AllowUserToAddRows = false;
            dataGridViewSponsors.AllowUserToDeleteRows = false;
            dataGridViewSponsors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSponsors.Location = new Point(23, 102);
            dataGridViewSponsors.Margin = new Padding(4, 3, 4, 3);
            dataGridViewSponsors.MultiSelect = false;
            dataGridViewSponsors.Name = "dataGridViewSponsors";
            dataGridViewSponsors.ReadOnly = true;
            dataGridViewSponsors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSponsors.Size = new Size(845, 462);
            dataGridViewSponsors.TabIndex = 0;
            // 
            // panelEditionSponsor
            // 
            panelEditionSponsor.BorderStyle = BorderStyle.FixedSingle;
            panelEditionSponsor.Controls.Add(btnAnnulerSponsor);
            panelEditionSponsor.Controls.Add(btnValiderSponsor);
            panelEditionSponsor.Controls.Add(txtUrlSite);
            panelEditionSponsor.Controls.Add(lblUrlSite);
            panelEditionSponsor.Controls.Add(txtUrlLogo);
            panelEditionSponsor.Controls.Add(lblUrlLogo);
            panelEditionSponsor.Controls.Add(txtDescription);
            panelEditionSponsor.Controls.Add(lblDescription);
            panelEditionSponsor.Controls.Add(txtContactTel);
            panelEditionSponsor.Controls.Add(lblContactTel);
            panelEditionSponsor.Controls.Add(txtContactEmail);
            panelEditionSponsor.Controls.Add(lblContactEmail);
            panelEditionSponsor.Controls.Add(txtContactNom);
            panelEditionSponsor.Controls.Add(lblContactNom);
            panelEditionSponsor.Controls.Add(txtSecteur);
            panelEditionSponsor.Controls.Add(lblSecteur);
            panelEditionSponsor.Controls.Add(txtNomEntreprise);
            panelEditionSponsor.Controls.Add(lblNomEntreprise);
            panelEditionSponsor.Controls.Add(lblTitreEditionSponsor);
            panelEditionSponsor.Location = new Point(895, 102);
            panelEditionSponsor.Margin = new Padding(4, 3, 4, 3);
            panelEditionSponsor.Name = "panelEditionSponsor";
            panelEditionSponsor.Size = new Size(432, 577);
            panelEditionSponsor.TabIndex = 1;
            // 
            // btnAnnulerSponsor
            // 
            btnAnnulerSponsor.Location = new Point(291, 438);
            btnAnnulerSponsor.Margin = new Padding(4, 3, 4, 3);
            btnAnnulerSponsor.Name = "btnAnnulerSponsor";
            btnAnnulerSponsor.Size = new Size(117, 35);
            btnAnnulerSponsor.TabIndex = 18;
            btnAnnulerSponsor.Text = "Annuler";
            btnAnnulerSponsor.UseVisualStyleBackColor = true;
            btnAnnulerSponsor.Click += btnAnnulerSponsor_Click;
            // 
            // btnValiderSponsor
            // 
            btnValiderSponsor.Location = new Point(124, 438);
            btnValiderSponsor.Margin = new Padding(4, 3, 4, 3);
            btnValiderSponsor.Name = "btnValiderSponsor";
            btnValiderSponsor.Size = new Size(117, 35);
            btnValiderSponsor.TabIndex = 17;
            btnValiderSponsor.Text = "Valider";
            btnValiderSponsor.UseVisualStyleBackColor = true;
            btnValiderSponsor.Click += btnValiderSponsor_Click;
            // 
            // txtUrlSite
            // 
            txtUrlSite.Location = new Point(124, 377);
            txtUrlSite.Margin = new Padding(4, 3, 4, 3);
            txtUrlSite.Name = "txtUrlSite";
            txtUrlSite.Size = new Size(284, 23);
            txtUrlSite.TabIndex = 16;
            // 
            // lblUrlSite
            // 
            lblUrlSite.AutoSize = true;
            lblUrlSite.Location = new Point(23, 381);
            lblUrlSite.Margin = new Padding(4, 0, 4, 0);
            lblUrlSite.Name = "lblUrlSite";
            lblUrlSite.Size = new Size(56, 15);
            lblUrlSite.TabIndex = 15;
            lblUrlSite.Text = "URL Site :";
            // 
            // txtUrlLogo
            // 
            txtUrlLogo.Location = new Point(124, 343);
            txtUrlLogo.Margin = new Padding(4, 3, 4, 3);
            txtUrlLogo.Name = "txtUrlLogo";
            txtUrlLogo.Size = new Size(284, 23);
            txtUrlLogo.TabIndex = 14;
            // 
            // lblUrlLogo
            // 
            lblUrlLogo.AutoSize = true;
            lblUrlLogo.Location = new Point(23, 346);
            lblUrlLogo.Margin = new Padding(4, 0, 4, 0);
            lblUrlLogo.Name = "lblUrlLogo";
            lblUrlLogo.Size = new Size(64, 15);
            lblUrlLogo.TabIndex = 13;
            lblUrlLogo.Text = "URL Logo :";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(124, 239);
            txtDescription.Margin = new Padding(4, 3, 4, 3);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(284, 92);
            txtDescription.TabIndex = 12;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(23, 242);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(73, 15);
            lblDescription.TabIndex = 11;
            lblDescription.Text = "Description :";
            // 
            // txtContactTel
            // 
            txtContactTel.Location = new Point(124, 204);
            txtContactTel.Margin = new Padding(4, 3, 4, 3);
            txtContactTel.Name = "txtContactTel";
            txtContactTel.Size = new Size(284, 23);
            txtContactTel.TabIndex = 10;
            // 
            // lblContactTel
            // 
            lblContactTel.AutoSize = true;
            lblContactTel.Location = new Point(23, 208);
            lblContactTel.Margin = new Padding(4, 0, 4, 0);
            lblContactTel.Name = "lblContactTel";
            lblContactTel.Size = new Size(79, 15);
            lblContactTel.TabIndex = 9;
            lblContactTel.Text = "Contact (tél) :";
            // 
            // txtContactEmail
            // 
            txtContactEmail.Location = new Point(124, 170);
            txtContactEmail.Margin = new Padding(4, 3, 4, 3);
            txtContactEmail.Name = "txtContactEmail";
            txtContactEmail.Size = new Size(284, 23);
            txtContactEmail.TabIndex = 8;
            // 
            // lblContactEmail
            // 
            lblContactEmail.AutoSize = true;
            lblContactEmail.Location = new Point(23, 173);
            lblContactEmail.Margin = new Padding(4, 0, 4, 0);
            lblContactEmail.Name = "lblContactEmail";
            lblContactEmail.Size = new Size(95, 15);
            lblContactEmail.TabIndex = 7;
            lblContactEmail.Text = "Contact (email) :";
            // 
            // txtContactNom
            // 
            txtContactNom.Location = new Point(124, 135);
            txtContactNom.Margin = new Padding(4, 3, 4, 3);
            txtContactNom.Name = "txtContactNom";
            txtContactNom.Size = new Size(284, 23);
            txtContactNom.TabIndex = 6;
            // 
            // lblContactNom
            // 
            lblContactNom.AutoSize = true;
            lblContactNom.Location = new Point(23, 138);
            lblContactNom.Margin = new Padding(4, 0, 4, 0);
            lblContactNom.Name = "lblContactNom";
            lblContactNom.Size = new Size(91, 15);
            lblContactNom.TabIndex = 5;
            lblContactNom.Text = "Contact (nom) :";
            // 
            // txtSecteur
            // 
            txtSecteur.Location = new Point(124, 100);
            txtSecteur.Margin = new Padding(4, 3, 4, 3);
            txtSecteur.Name = "txtSecteur";
            txtSecteur.Size = new Size(284, 23);
            txtSecteur.TabIndex = 4;
            // 
            // lblSecteur
            // 
            lblSecteur.AutoSize = true;
            lblSecteur.Location = new Point(23, 104);
            lblSecteur.Margin = new Padding(4, 0, 4, 0);
            lblSecteur.Name = "lblSecteur";
            lblSecteur.Size = new Size(52, 15);
            lblSecteur.TabIndex = 3;
            lblSecteur.Text = "Secteur :";
            // 
            // txtNomEntreprise
            // 
            txtNomEntreprise.Location = new Point(124, 66);
            txtNomEntreprise.Margin = new Padding(4, 3, 4, 3);
            txtNomEntreprise.Name = "txtNomEntreprise";
            txtNomEntreprise.Size = new Size(284, 23);
            txtNomEntreprise.TabIndex = 2;
            // 
            // lblNomEntreprise
            // 
            lblNomEntreprise.AutoSize = true;
            lblNomEntreprise.Location = new Point(23, 69);
            lblNomEntreprise.Margin = new Padding(4, 0, 4, 0);
            lblNomEntreprise.Name = "lblNomEntreprise";
            lblNomEntreprise.Size = new Size(103, 15);
            lblNomEntreprise.TabIndex = 1;
            lblNomEntreprise.Text = "Nom entreprise * :";
            // 
            // lblTitreEditionSponsor
            // 
            lblTitreEditionSponsor.AutoSize = true;
            lblTitreEditionSponsor.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            lblTitreEditionSponsor.Location = new Point(18, 17);
            lblTitreEditionSponsor.Margin = new Padding(4, 0, 4, 0);
            lblTitreEditionSponsor.Name = "lblTitreEditionSponsor";
            lblTitreEditionSponsor.Size = new Size(161, 20);
            lblTitreEditionSponsor.TabIndex = 0;
            lblTitreEditionSponsor.Text = "Ajouter un sponsor";
            // 
            // lblNBSponsors
            // 
            lblNBSponsors.AutoSize = true;
            lblNBSponsors.Location = new Point(23, 621);
            lblNBSponsors.Margin = new Padding(4, 0, 4, 0);
            lblNBSponsors.Name = "lblNBSponsors";
            lblNBSponsors.Size = new Size(70, 15);
            lblNBSponsors.TabIndex = 2;
            lblNBSponsors.Text = "Sponsors : 0";
            // 
            // dataGridViewNiveaux
            // 
            dataGridViewNiveaux.AllowUserToAddRows = false;
            dataGridViewNiveaux.AllowUserToDeleteRows = false;
            dataGridViewNiveaux.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNiveaux.Location = new Point(23, 102);
            dataGridViewNiveaux.Margin = new Padding(4, 3, 4, 3);
            dataGridViewNiveaux.MultiSelect = false;
            dataGridViewNiveaux.Name = "dataGridViewNiveaux";
            dataGridViewNiveaux.ReadOnly = true;
            dataGridViewNiveaux.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewNiveaux.Size = new Size(583, 346);
            dataGridViewNiveaux.TabIndex = 3;
            // 
            // panelEditionNiveau
            // 
            panelEditionNiveau.BorderStyle = BorderStyle.FixedSingle;
            panelEditionNiveau.Controls.Add(btnAnnulerNiveau);
            panelEditionNiveau.Controls.Add(btnValiderNiveau);
            panelEditionNiveau.Controls.Add(nudQuotaPlaces);
            panelEditionNiveau.Controls.Add(lblQuotaPlaces);
            panelEditionNiveau.Controls.Add(txtLibelleNiveau);
            panelEditionNiveau.Controls.Add(lblLibelleNiveau);
            panelEditionNiveau.Location = new Point(642, 102);
            panelEditionNiveau.Margin = new Padding(4, 3, 4, 3);
            panelEditionNiveau.Name = "panelEditionNiveau";
            panelEditionNiveau.Size = new Size(466, 346);
            panelEditionNiveau.TabIndex = 4;
            // 
            // btnAnnulerNiveau
            // 
            btnAnnulerNiveau.Location = new Point(255, 222);
            btnAnnulerNiveau.Margin = new Padding(4, 3, 4, 3);
            btnAnnulerNiveau.Name = "btnAnnulerNiveau";
            btnAnnulerNiveau.Size = new Size(117, 35);
            btnAnnulerNiveau.TabIndex = 5;
            btnAnnulerNiveau.Text = "Annuler";
            btnAnnulerNiveau.UseVisualStyleBackColor = true;
            btnAnnulerNiveau.Click += btnAnnulerNiveau_Click;
            // 
            // btnValiderNiveau
            // 
            btnValiderNiveau.Location = new Point(127, 222);
            btnValiderNiveau.Margin = new Padding(4, 3, 4, 3);
            btnValiderNiveau.Name = "btnValiderNiveau";
            btnValiderNiveau.Size = new Size(117, 35);
            btnValiderNiveau.TabIndex = 4;
            btnValiderNiveau.Text = "Valider";
            btnValiderNiveau.UseVisualStyleBackColor = true;
            btnValiderNiveau.Click += btnValiderNiveau_Click;
            // 
            // nudQuotaPlaces
            // 
            nudQuotaPlaces.Location = new Point(152, 67);
            nudQuotaPlaces.Margin = new Padding(4, 3, 4, 3);
            nudQuotaPlaces.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudQuotaPlaces.Name = "nudQuotaPlaces";
            nudQuotaPlaces.Size = new Size(140, 23);
            nudQuotaPlaces.TabIndex = 3;
            // 
            // lblQuotaPlaces
            // 
            lblQuotaPlaces.AutoSize = true;
            lblQuotaPlaces.Location = new Point(23, 69);
            lblQuotaPlaces.Margin = new Padding(4, 0, 4, 0);
            lblQuotaPlaces.Name = "lblQuotaPlaces";
            lblQuotaPlaces.Size = new Size(125, 15);
            lblQuotaPlaces.TabIndex = 2;
            lblQuotaPlaces.Text = "Quota places offertes :";
            // 
            // txtLibelleNiveau
            // 
            txtLibelleNiveau.Location = new Point(152, 31);
            txtLibelleNiveau.Margin = new Padding(4, 3, 4, 3);
            txtLibelleNiveau.Name = "txtLibelleNiveau";
            txtLibelleNiveau.Size = new Size(227, 23);
            txtLibelleNiveau.TabIndex = 1;
            // 
            // lblLibelleNiveau
            // 
            lblLibelleNiveau.AutoSize = true;
            lblLibelleNiveau.Location = new Point(23, 35);
            lblLibelleNiveau.Margin = new Padding(4, 0, 4, 0);
            lblLibelleNiveau.Name = "lblLibelleNiveau";
            lblLibelleNiveau.Size = new Size(47, 15);
            lblLibelleNiveau.TabIndex = 0;
            lblLibelleNiveau.Text = "Libellé :";
            // 
            // GestionSponsorsUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelEditionNiveau);
            Controls.Add(dataGridViewNiveaux);
            Controls.Add(lblNBSponsors);
            Controls.Add(panelEditionSponsor);
            Controls.Add(dataGridViewSponsors);
            Margin = new Padding(4, 3, 4, 3);
            Name = "GestionSponsorsUserControl";
            Size = new Size(1237, 750);
            ((System.ComponentModel.ISupportInitialize)dataGridViewSponsors).EndInit();
            panelEditionSponsor.ResumeLayout(false);
            panelEditionSponsor.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNiveaux).EndInit();
            panelEditionNiveau.ResumeLayout(false);
            panelEditionNiveau.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuotaPlaces).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private System.Windows.Forms.DataGridView dataGridViewSponsors;
        private System.Windows.Forms.Panel panelEditionSponsor;
        private System.Windows.Forms.Label lblTitreEditionSponsor;
        private System.Windows.Forms.Label lblNomEntreprise;
        private System.Windows.Forms.TextBox txtNomEntreprise;
        private System.Windows.Forms.Label lblSecteur;
        private System.Windows.Forms.TextBox txtSecteur;
        private System.Windows.Forms.Label lblContactNom;
        private System.Windows.Forms.TextBox txtContactNom;
        private System.Windows.Forms.Label lblContactEmail;
        private System.Windows.Forms.TextBox txtContactEmail;
        private System.Windows.Forms.Label lblContactTel;
        private System.Windows.Forms.TextBox txtContactTel;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblUrlLogo;
        private System.Windows.Forms.TextBox txtUrlLogo;
        private System.Windows.Forms.Label lblUrlSite;
        private System.Windows.Forms.TextBox txtUrlSite;
        private System.Windows.Forms.Button btnValiderSponsor;
        private System.Windows.Forms.Button btnAnnulerSponsor;
        private System.Windows.Forms.Label lblNBSponsors;
        private System.Windows.Forms.DataGridView dataGridViewNiveaux;
        private System.Windows.Forms.Panel panelEditionNiveau;
        private System.Windows.Forms.Label lblLibelleNiveau;
        private System.Windows.Forms.TextBox txtLibelleNiveau;
        private System.Windows.Forms.Label lblQuotaPlaces;
        private System.Windows.Forms.NumericUpDown nudQuotaPlaces;
        private System.Windows.Forms.Button btnValiderNiveau;
        private System.Windows.Forms.Button btnAnnulerNiveau;
    }
}
