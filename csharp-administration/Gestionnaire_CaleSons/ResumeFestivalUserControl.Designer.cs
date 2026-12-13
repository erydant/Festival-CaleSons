namespace Gestionnaire_CaleSons
{
    partial class ResumeFestivalUserControl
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
            SuspendLayout();
            // 
            // ResumeFestivalUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Name = "ResumeFestivalUserControl";
            Size = new Size(1237, 750);
            ResumeLayout(false);

            this.panelHeader = new System.Windows.Forms.Panel();
            this.btnExporter = new System.Windows.Forms.Button();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.cmbFestival = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panelInfos = new System.Windows.Forms.Panel();
            this.lblStatut = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.lblPrix = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lblAdresse = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.lblDuree = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblDateFin = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblDateDebut = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblNomFestival = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panelStats = new System.Windows.Forms.Panel();
            this.lblManifPlusLongue = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.lblNbPartenariats = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.lblNbReservations = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.lblCapaciteTotale = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lblTypesManifestations = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblNbLieux = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.lblNbStaff = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblNbIntervenants = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblNbManifestations = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelManifestations = new System.Windows.Forms.Panel();
            this.dataGridViewManifestations = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelInfos.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.panelManifestations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewManifestations)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.btnExporter);
            this.panelHeader.Controls.Add(this.btnActualiser);
            this.panelHeader.Controls.Add(this.cmbFestival);
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Padding = new System.Windows.Forms.Padding(20);
            this.panelHeader.Size = new System.Drawing.Size(1200, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // btnExporter
            // 
            this.btnExporter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExporter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(120)))), ((int)(((byte)(146)))));
            this.btnExporter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExporter.ForeColor = System.Drawing.Color.White;
            this.btnExporter.Location = new System.Drawing.Point(1060, 25);
            this.btnExporter.Name = "btnExporter";
            this.btnExporter.Size = new System.Drawing.Size(120, 35);
            this.btnExporter.TabIndex = 3;
            this.btnExporter.Text = "📄 Exporter PDF";
            this.btnExporter.UseVisualStyleBackColor = false;
            this.btnExporter.Click += new System.EventHandler(this.btnExporter_Click);
            // 
            // btnActualiser
            // 
            this.btnActualiser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualiser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(120)))), ((int)(((byte)(146)))));
            this.btnActualiser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualiser.ForeColor = System.Drawing.Color.White;
            this.btnActualiser.Location = new System.Drawing.Point(930, 25);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(120, 35);
            this.btnActualiser.TabIndex = 2;
            this.btnActualiser.Text = "🔄 Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = false;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            // 
            // cmbFestival
            // 
            this.cmbFestival.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFestival.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFestival.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbFestival.FormattingEnabled = true;
            this.cmbFestival.Location = new System.Drawing.Point(170, 28);
            this.cmbFestival.Name = "cmbFestival";
            this.cmbFestival.Size = new System.Drawing.Size(740, 31);
            this.cmbFestival.TabIndex = 1;
            this.cmbFestival.SelectedIndexChanged += new System.EventHandler(this.cmbFestival_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Festival à afficher :";
            // 
            // panelInfos
            // 
            this.panelInfos.BackColor = System.Drawing.Color.White;
            this.panelInfos.Controls.Add(this.lblStatut);
            this.panelInfos.Controls.Add(this.label18);
            this.panelInfos.Controls.Add(this.lblPrix);
            this.panelInfos.Controls.Add(this.label19);
            this.panelInfos.Controls.Add(this.lblAdresse);
            this.panelInfos.Controls.Add(this.label13);
            this.panelInfos.Controls.Add(this.lblDuree);
            this.panelInfos.Controls.Add(this.label11);
            this.panelInfos.Controls.Add(this.lblDateFin);
            this.panelInfos.Controls.Add(this.label9);
            this.panelInfos.Controls.Add(this.lblDateDebut);
            this.panelInfos.Controls.Add(this.label7);
            this.panelInfos.Controls.Add(this.lblAnnee);
            this.panelInfos.Controls.Add(this.label5);
            this.panelInfos.Controls.Add(this.lblNomFestival);
            this.panelInfos.Controls.Add(this.label2);
            this.panelInfos.Location = new System.Drawing.Point(20, 100);
            this.panelInfos.Name = "panelInfos";
            this.panelInfos.Padding = new System.Windows.Forms.Padding(15);
            this.panelInfos.Size = new System.Drawing.Size(580, 350);
            this.panelInfos.TabIndex = 1;
            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatut.ForeColor = System.Drawing.Color.Green;
            this.lblStatut.Location = new System.Drawing.Point(150, 285);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(66, 20);
            this.lblStatut.TabIndex = 15;
            this.lblStatut.Text = "En cours";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label18.Location = new System.Drawing.Point(18, 285);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(55, 20);
            this.label18.TabIndex = 14;
            this.label18.Text = "Statut :";
            // 
            // lblPrix
            // 
            this.lblPrix.AutoSize = true;
            this.lblPrix.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrix.Location = new System.Drawing.Point(150, 255);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Size = new System.Drawing.Size(51, 20);
            this.lblPrix.TabIndex = 13;
            this.lblPrix.Text = "Gratuit";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label19.Location = new System.Drawing.Point(18, 255);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(41, 20);
            this.label19.TabIndex = 12;
            this.label19.Text = "Prix :";
            // 
            // lblAdresse
            // 
            this.lblAdresse.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAdresse.ForeColor = System.Drawing.Color.Gray;
            this.lblAdresse.Location = new System.Drawing.Point(150, 215);
            this.lblAdresse.Name = "lblAdresse";
            this.lblAdresse.Size = new System.Drawing.Size(412, 30);
            this.lblAdresse.TabIndex = 11;
            this.lblAdresse.Text = "Adresse";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(18, 215);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(70, 20);
            this.label13.TabIndex = 10;
            this.label13.Text = "Adresse :";
            // 
            // lblDuree
            // 
            this.lblDuree.AutoSize = true;
            this.lblDuree.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDuree.Location = new System.Drawing.Point(150, 185);
            this.lblDuree.Name = "lblDuree";
            this.lblDuree.Size = new System.Drawing.Size(51, 20);
            this.lblDuree.TabIndex = 9;
            this.lblDuree.Text = "X jours";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(18, 185);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(57, 20);
            this.label11.TabIndex = 8;
            this.label11.Text = "Durée :";
            // 
            // lblDateFin
            // 
            this.lblDateFin.AutoSize = true;
            this.lblDateFin.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateFin.Location = new System.Drawing.Point(150, 155);
            this.lblDateFin.Name = "lblDateFin";
            this.lblDateFin.Size = new System.Drawing.Size(87, 20);
            this.lblDateFin.TabIndex = 7;
            this.lblDateFin.Text = "DD/MM/YYYY";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(18, 155);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 20);
            this.label9.TabIndex = 6;
            this.label9.Text = "Date fin :";
            // 
            // lblDateDebut
            // 
            this.lblDateDebut.AutoSize = true;
            this.lblDateDebut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateDebut.Location = new System.Drawing.Point(150, 125);
            this.lblDateDebut.Name = "lblDateDebut";
            this.lblDateDebut.Size = new System.Drawing.Size(87, 20);
            this.lblDateDebut.TabIndex = 5;
            this.lblDateDebut.Text = "DD/MM/YYYY";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(18, 125);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(93, 20);
            this.label7.TabIndex = 4;
            this.label7.Text = "Date début :";
            // 
            // lblAnnee
            // 
            this.lblAnnee.AutoSize = true;
            this.lblAnnee.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAnnee.Location = new System.Drawing.Point(150, 95);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.Size = new System.Drawing.Size(41, 20);
            this.lblAnnee.TabIndex = 3;
            this.lblAnnee.Text = "2025";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(18, 95);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 20);
            this.label5.TabIndex = 2;
            this.label5.Text = "Année :";
            // 
            // lblNomFestival
            // 
            this.lblNomFestival.AutoSize = true;
            this.lblNomFestival.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblNomFestival.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(120)))), ((int)(((byte)(146)))));
            this.lblNomFestival.Location = new System.Drawing.Point(15, 50);
            this.lblNomFestival.Name = "lblNomFestival";
            this.lblNomFestival.Size = new System.Drawing.Size(215, 32);
            this.lblNomFestival.TabIndex = 1;
            this.lblNomFestival.Text = "Nom du Festival";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(15, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(257, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "📋 Informations générales";
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.White;
            this.panelStats.Controls.Add(this.lblManifPlusLongue);
            this.panelStats.Controls.Add(this.label20);
            this.panelStats.Controls.Add(this.lblNbPartenariats);
            this.panelStats.Controls.Add(this.label24);
            this.panelStats.Controls.Add(this.lblNbReservations);
            this.panelStats.Controls.Add(this.label25);
            this.panelStats.Controls.Add(this.lblCapaciteTotale);
            this.panelStats.Controls.Add(this.label22);
            this.panelStats.Controls.Add(this.lblTypesManifestations);
            this.panelStats.Controls.Add(this.label17);
            this.panelStats.Controls.Add(this.lblNbLieux);
            this.panelStats.Controls.Add(this.label15);
            this.panelStats.Controls.Add(this.lblNbStaff);
            this.panelStats.Controls.Add(this.label12);
            this.panelStats.Controls.Add(this.lblNbIntervenants);
            this.panelStats.Controls.Add(this.label10);
            this.panelStats.Controls.Add(this.lblNbManifestations);
            this.panelStats.Controls.Add(this.label8);
            this.panelStats.Controls.Add(this.label3);
            this.panelStats.Location = new System.Drawing.Point(620, 100);
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(15);
            this.panelStats.Size = new System.Drawing.Size(560, 350);
            this.panelStats.TabIndex = 2;
            // 
            // lblManifPlusLongue
            // 
            this.lblManifPlusLongue.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblManifPlusLongue.Location = new System.Drawing.Point(200, 300);
            this.lblManifPlusLongue.Name = "lblManifPlusLongue";
            this.lblManifPlusLongue.Size = new System.Drawing.Size(342, 35);
            this.lblManifPlusLongue.TabIndex = 18;
            this.lblManifPlusLongue.Text = "N/A";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label20.Location = new System.Drawing.Point(18, 300);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(141, 20);
            this.label20.TabIndex = 17;
            this.label20.Text = "Manif. la + longue :";
            // 
            // lblNbPartenariats
            // 
            this.lblNbPartenariats.AutoSize = true;
            this.lblNbPartenariats.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNbPartenariats.Location = new System.Drawing.Point(200, 275);
            this.lblNbPartenariats.Name = "lblNbPartenariats";
            this.lblNbPartenariats.Size = new System.Drawing.Size(17, 20);
            this.lblNbPartenariats.TabIndex = 16;
            this.lblNbPartenariats.Text = "0";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label24.Location = new System.Drawing.Point(18, 275);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(100, 20);
            this.label24.TabIndex = 15;
            this.label24.Text = "Partenariats :";
            // 
            // lblNbReservations
            // 
            this.lblNbReservations.AutoSize = true;
            this.lblNbReservations.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNbReservations.Location = new System.Drawing.Point(200, 250);
            this.lblNbReservations.Name = "lblNbReservations";
            this.lblNbReservations.Size = new System.Drawing.Size(17, 20);
            this.lblNbReservations.TabIndex = 14;
            this.lblNbReservations.Text = "0";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label25.Location = new System.Drawing.Point(18, 250);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(103, 20);
            this.label25.TabIndex = 13;
            this.label25.Text = "Réservations :";
            // 
            // lblCapaciteTotale
            // 
            this.lblCapaciteTotale.AutoSize = true;
            this.lblCapaciteTotale.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCapaciteTotale.Location = new System.Drawing.Point(200, 225);
            this.lblCapaciteTotale.Name = "lblCapaciteTotale";
            this.lblCapaciteTotale.Size = new System.Drawing.Size(17, 20);
            this.lblCapaciteTotale.TabIndex = 12;
            this.lblCapaciteTotale.Text = "0";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label22.Location = new System.Drawing.Point(18, 225);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(127, 20);
            this.label22.TabIndex = 11;
            this.label22.Text = "Capacité totale :";
            // 
            // lblTypesManifestations
            // 
            this.lblTypesManifestations.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblTypesManifestations.Location = new System.Drawing.Point(200, 195);
            this.lblTypesManifestations.Name = "lblTypesManifestations";
            this.lblTypesManifestations.Size = new System.Drawing.Size(342, 25);
            this.lblTypesManifestations.TabIndex = 10;
            this.lblTypesManifestations.Text = "Concert (5), Atelier (3)...";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label17.Location = new System.Drawing.Point(18, 195);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(178, 20);
            this.label17.TabIndex = 9;
            this.label17.Text = "Types de manifestations :";
            // 
            // lblNbLieux
            // 
            this.lblNbLieux.AutoSize = true;
            this.lblNbLieux.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNbLieux.Location = new System.Drawing.Point(200, 170);
            this.lblNbLieux.Name = "lblNbLieux";
            this.lblNbLieux.Size = new System.Drawing.Size(17, 20);
            this.lblNbLieux.TabIndex = 8;
            this.lblNbLieux.Text = "0";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label15.Location = new System.Drawing.Point(18, 170);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(113, 20);
            this.label15.TabIndex = 7;
            this.label15.Text = "Lieux utilisés :";
            // 
            // lblNbStaff
            // 
            this.lblNbStaff.AutoSize = true;
            this.lblNbStaff.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNbStaff.Location = new System.Drawing.Point(200, 145);
            this.lblNbStaff.Name = "lblNbStaff";
            this.lblNbStaff.Size = new System.Drawing.Size(17, 20);
            this.lblNbStaff.TabIndex = 6;
            this.lblNbStaff.Text = "0";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label12.Location = new System.Drawing.Point(18, 145);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(111, 20);
            this.label12.TabIndex = 5;
            this.label12.Text = "Staff mobilisé :";
            // 
            // lblNbIntervenants
            // 
            this.lblNbIntervenants.AutoSize = true;
            this.lblNbIntervenants.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNbIntervenants.Location = new System.Drawing.Point(200, 120);
            this.lblNbIntervenants.Name = "lblNbIntervenants";
            this.lblNbIntervenants.Size = new System.Drawing.Size(17, 20);
            this.lblNbIntervenants.TabIndex = 4;
            this.lblNbIntervenants.Text = "0";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(18, 120);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(99, 20);
            this.label10.TabIndex = 3;
            this.label10.Text = "Intervenants :";
            // 
            // lblNbManifestations
            // 
            this.lblNbManifestations.AutoSize = true;
            this.lblNbManifestations.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblNbManifestations.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(120)))), ((int)(((byte)(146)))));
            this.lblNbManifestations.Location = new System.Drawing.Point(200, 60);
            this.lblNbManifestations.Name = "lblNbManifestations";
            this.lblNbManifestations.Size = new System.Drawing.Size(32, 37);
            this.lblNbManifestations.TabIndex = 2;
            this.lblNbManifestations.Text = "0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(18, 70);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(118, 20);
            this.label8.TabIndex = 1;
            this.label8.Text = "Manifestations :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(15, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 28);
            this.label3.TabIndex = 0;
            this.label3.Text = "📊 Statistiques";
            // 
            // panelManifestations
            // 
            this.panelManifestations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelManifestations.BackColor = System.Drawing.Color.White;
            this.panelManifestations.Controls.Add(this.dataGridViewManifestations);
            this.panelManifestations.Controls.Add(this.label4);
            this.panelManifestations.Location = new System.Drawing.Point(20, 470);
            this.panelManifestations.Name = "panelManifestations";
            this.panelManifestations.Padding = new System.Windows.Forms.Padding(15);
            this.panelManifestations.Size = new System.Drawing.Size(1160, 300);
            this.panelManifestations.TabIndex = 3;
            // 
            // dataGridViewManifestations
            // 
            this.dataGridViewManifestations.AllowUserToAddRows = false;
            this.dataGridViewManifestations.AllowUserToDeleteRows = false;
            this.dataGridViewManifestations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewManifestations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewManifestations.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewManifestations.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewManifestations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewManifestations.Location = new System.Drawing.Point(18, 55);
            this.dataGridViewManifestations.MultiSelect = false;
            this.dataGridViewManifestations.Name = "dataGridViewManifestations";
            this.dataGridViewManifestations.ReadOnly = true;
            this.dataGridViewManifestations.RowHeadersWidth = 51;
            this.dataGridViewManifestations.RowTemplate.Height = 29;
            this.dataGridViewManifestations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewManifestations.Size = new System.Drawing.Size(1124, 227);
            this.dataGridViewManifestations.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(15, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(239, 28);
            this.label4.TabIndex = 0;
            this.label4.Text = "📅 Liste des manifestations";
            // 
            // ResumeFestivalUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.Controls.Add(this.panelManifestations);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.panelInfos);
            this.Controls.Add(this.panelHeader);
            this.Name = "ResumeFestivalUserControl";
            this.Size = new System.Drawing.Size(1200, 800);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelInfos.ResumeLayout(false);
            this.panelInfos.PerformLayout();
            this.panelStats.ResumeLayout(false);
            this.panelStats.PerformLayout();
            this.panelManifestations.ResumeLayout(false);
            this.panelManifestations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewManifestations)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.ComboBox cmbFestival;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panelInfos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblNomFestival;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDateDebut;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblDateFin;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblDuree;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblAdresse;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lblStatut;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblNbManifestations;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblNbIntervenants;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblNbStaff;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblNbLieux;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label lblTypesManifestations;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lblCapaciteTotale;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label lblNbReservations;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label lblNbPartenariats;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label lblManifPlusLongue;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Panel panelManifestations;
        private System.Windows.Forms.DataGridView dataGridViewManifestations;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnActualiser;
        private System.Windows.Forms.Button btnExporter;
    }
}
