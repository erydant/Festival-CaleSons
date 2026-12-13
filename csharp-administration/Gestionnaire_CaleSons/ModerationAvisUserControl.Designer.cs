namespace Gestionnaire_CaleSons
{
    partial class ModerationAvisUserControl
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
            dgvAvis = new DataGridView();
            label1 = new Label();
            txtCommentaire = new TextBox();
            txtMotifRefus = new TextBox();
            lblStatut = new Label();
            btnAccepter = new Button();
            btnRefuser = new Button();
            btnActualiser = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            cmbFestival = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgvAvis).BeginInit();
            SuspendLayout();
            // 
            // dgvAvis
            // 
            dgvAvis.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvis.Location = new Point(380, 191);
            dgvAvis.Name = "dgvAvis";
            dgvAvis.Size = new Size(793, 493);
            dgvAvis.TabIndex = 0;
            dgvAvis.SelectionChanged += dgvAvis_SelectionChanged_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F);
            label1.Location = new Point(3, 20);
            label1.Name = "label1";
            label1.Size = new Size(265, 46);
            label1.TabIndex = 1;
            label1.Text = "Modération Avis";
            // 
            // txtCommentaire
            // 
            txtCommentaire.Font = new Font("Segoe UI", 10F);
            txtCommentaire.Location = new Point(8, 209);
            txtCommentaire.Multiline = true;
            txtCommentaire.Name = "txtCommentaire";
            txtCommentaire.ReadOnly = true;
            txtCommentaire.Size = new Size(298, 93);
            txtCommentaire.TabIndex = 2;
            // 
            // txtMotifRefus
            // 
            txtMotifRefus.Font = new Font("Segoe UI", 10F);
            txtMotifRefus.Location = new Point(8, 417);
            txtMotifRefus.Name = "txtMotifRefus";
            txtMotifRefus.PlaceholderText = "Motif refus";
            txtMotifRefus.Size = new Size(298, 25);
            txtMotifRefus.TabIndex = 3;
            // 
            // lblStatut
            // 
            lblStatut.AutoSize = true;
            lblStatut.BackColor = Color.FromArgb(76, 120, 146);
            lblStatut.Font = new Font("Segoe UI", 12F);
            lblStatut.ForeColor = Color.White;
            lblStatut.Location = new Point(73, 329);
            lblStatut.Name = "lblStatut";
            lblStatut.Size = new Size(38, 21);
            lblStatut.TabIndex = 4;
            lblStatut.Text = "N/A";
            // 
            // btnAccepter
            // 
            btnAccepter.Font = new Font("Segoe UI", 12F);
            btnAccepter.Location = new Point(14, 471);
            btnAccepter.Name = "btnAccepter";
            btnAccepter.Size = new Size(114, 32);
            btnAccepter.TabIndex = 5;
            btnAccepter.Text = "Accepter";
            btnAccepter.UseVisualStyleBackColor = true;
            btnAccepter.Click += btnAccepter_Click;
            // 
            // btnRefuser
            // 
            btnRefuser.Font = new Font("Segoe UI", 12F);
            btnRefuser.Location = new Point(182, 471);
            btnRefuser.Name = "btnRefuser";
            btnRefuser.Size = new Size(114, 32);
            btnRefuser.TabIndex = 6;
            btnRefuser.Text = "Refuser";
            btnRefuser.UseVisualStyleBackColor = true;
            btnRefuser.Click += btnRefuser_Click;
            // 
            // btnActualiser
            // 
            btnActualiser.Font = new Font("Segoe UI", 12F);
            btnActualiser.Location = new Point(380, 154);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(94, 31);
            btnActualiser.TabIndex = 7;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(76, 120, 146);
            label2.Font = new Font("Segoe UI", 18F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(8, 160);
            label2.Name = "label2";
            label2.Size = new Size(171, 32);
            label2.TabIndex = 8;
            label2.Text = "Commentaire :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.FromArgb(76, 120, 146);
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.White;
            label3.Location = new Point(8, 383);
            label3.Name = "label3";
            label3.Size = new Size(120, 21);
            label3.TabIndex = 9;
            label3.Text = "En cas de refus :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.FromArgb(76, 120, 146);
            label4.Font = new Font("Segoe UI", 12F);
            label4.ForeColor = Color.White;
            label4.Location = new Point(8, 329);
            label4.Name = "label4";
            label4.Size = new Size(59, 21);
            label4.TabIndex = 10;
            label4.Text = "Status :";
            // 
            // cmbFestival
            // 
            cmbFestival.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFestival.FormattingEnabled = true;
            cmbFestival.Location = new Point(497, 160);
            cmbFestival.Name = "cmbFestival";
            cmbFestival.Size = new Size(121, 23);
            cmbFestival.TabIndex = 11;
            cmbFestival.SelectedIndexChanged += cmbFestival_SelectedIndexChanged;
            // 
            // ModerationAvisUserControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(cmbFestival);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnActualiser);
            Controls.Add(btnRefuser);
            Controls.Add(btnAccepter);
            Controls.Add(lblStatut);
            Controls.Add(txtMotifRefus);
            Controls.Add(txtCommentaire);
            Controls.Add(label1);
            Controls.Add(dgvAvis);
            Name = "ModerationAvisUserControl";
            Size = new Size(1237, 750);
            Load += ModerationAvisUserControl_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAvis).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvAvis;
        private Label label1;
        private TextBox txtCommentaire;
        private TextBox txtMotifRefus;
        private Label lblStatut;
        private Button btnAccepter;
        private Button btnRefuser;
        private Button btnActualiser;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox cmbFestival;
    }
}
