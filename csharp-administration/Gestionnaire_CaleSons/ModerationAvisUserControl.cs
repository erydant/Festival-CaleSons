using Gestionnaire_CaleSons.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Gestionnaire_CaleSons
{
    public partial class ModerationAvisUserControl : UserControl
    {
        private int? avisSelectionneId = null;
        private int? festivalIdCmb = null;
        private bool filtreInitialApplique = false;
        private ComboBox cmbStatut;

        public ModerationAvisUserControl(int? festivalId)
        {
            InitializeComponent();
            this.festivalIdCmb = festivalId;
        }

        private void ModerationAvisUserControl_Load(object sender, EventArgs e)
        {
            dgvAvis.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAvis.MultiSelect = false;
            
            InitialiserComboBoxFestival();
            InitialiserComboBoxStatut();
            ChargerFestivals(); // ← Charge d'abord les festivals dans le ComboBox
            ChargerStatuts();

            // ✅ DÉPLACE LA SÉLECTION ICI (après ChargerFestivals)
            if (festivalIdCmb.HasValue)
            {
                //MessageBox.Show($"Recherche du festival ID: {festivalIdCmb.Value}");

                for (int i = 0; i < cmbFestival.Items.Count; i++)
                {
                    var item = cmbFestival.Items[i];
                    var festivalId = item.GetType().GetProperty("Id_Festival")?.GetValue(item) as int?;

                    //MessageBox.Show($"Item {i}: ID={festivalId}"); // Pour voir tous les IDs

                    if (festivalId == festivalIdCmb.Value)
                    {
                        cmbFestival.SelectedIndex = i;
                        //MessageBox.Show($"Trouvé à l'index {i}!");
                        break;
                    }
                }
            }

            ChargerAvis(); // ← Ensuite charge les avis avec le filtre appliqué
        }

        // Nouvelle méthode pour initialiser le ComboBox de statut
        private void InitialiserComboBoxStatut()
        {
            if (cmbStatut == null)
            {
                cmbStatut = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Width = 200,
                    Location = new Point(640, 160) // À côté du ComboBox festival497; 160
                };
                this.Controls.Add(cmbStatut);
                cmbStatut.SelectedIndexChanged += cmbStatut_SelectedIndexChanged;
            }
        }

        // Charger les statuts dans le ComboBox
        private void ChargerStatuts()
        {
            using (var context = new AppDbContext())
            {
                var statuts = context.Statuts
                    .Select(s => new { s.Id_Statut, s.etat })
                    .ToList();

                cmbStatut.Items.Clear();
                cmbStatut.Items.Add(new { Id_Statut = (int?)null, etat = "Tous les statuts" });

                foreach (var statut in statuts)
                {
                    if (statut.Id_Statut == 2 || statut.Id_Statut == 4 || statut.Id_Statut == 5)
                    cmbStatut.Items.Add(statut);
                }

                cmbStatut.DisplayMember = "etat";
                cmbStatut.ValueMember = "Id_Statut";
                cmbStatut.SelectedIndex = 0;
            }
        }

        // Gestionnaire d'événement pour le changement de statut
        private void cmbStatut_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChargerAvis();
        }

        private void ChargerAvis()
        {
            using (var context = new AppDbContext())
            {
                var query = context.Avis
                    .Include(a => a.Id_UtilisateurNavigation)
                    .Include(a => a.Id_FestivalNavigation)
                    .Include(a => a.statut_moderationNavigation)
                    .AsQueryable();

                // Filtre par festival
                if (cmbFestival?.SelectedItem != null)
                {
                    var selectedItem = cmbFestival.SelectedItem;
                    var festivalId = selectedItem.GetType().GetProperty("Id_Festival")?.GetValue(selectedItem) as int?;

                    if (festivalId.HasValue)
                    {
                        query = query.Where(a => a.Id_Festival == festivalId.Value);
                    }
                }

                // ✅ Nouveau filtre par statut
                if (cmbStatut?.SelectedItem != null)
                {
                    var selectedStatut = cmbStatut.SelectedItem;
                    var statutId = selectedStatut.GetType().GetProperty("Id_Statut")?.GetValue(selectedStatut) as int?;

                    if (statutId.HasValue)
                    {
                        query = query.Where(a => a.statut_moderation == statutId.Value);
                    }
                }

                var avis = query
                    .Select(a => new
                    {
                        ID = a.Id_Avis,
                        Note = a.note,
                        Commentaire = a.comm,
                        Statut = a.statut_moderationNavigation != null
                            ? a.statut_moderationNavigation.etat
                            : "N/A",
                        Date = a.date_creation,
                        Utilisateur = a.Id_UtilisateurNavigation.nom,
                        Festival = a.Id_FestivalNavigation != null
                            ? a.Id_FestivalNavigation.theme
                            : "N/A"
                    })
                    .ToList();

                dgvAvis.DataSource = avis;
                dgvAvis.Columns["ID"].Visible = false;

                dgvAvis.Columns["Note"].Width = 45;
                dgvAvis.Columns["Commentaire"].Width = 245;
                dgvAvis.Columns["Statut"].Width = 80;
                dgvAvis.Columns["Date"].Width = 100;
                dgvAvis.Columns["Utilisateur"].Width = 100;
                dgvAvis.Columns["Festival"].Width = 180;
            }
        }


        private void btnAccepter_Click(object sender, EventArgs e)
        {
            if (!avisSelectionneId.HasValue)
            {
                MessageBox.Show("Sélectionne un avis");
                return;
            }

            using (var context = new AppDbContext())
            {
                var avis = context.Avis.Find(avisSelectionneId.Value);
                if (avis == null) return;

                var statutAccepte = context.Statuts
                    .FirstOrDefault(s => s.etat == "Validé");

                avis.statut_moderation = statutAccepte?.Id_Statut;
                avis.date_moderation = DateTime.Now;
                avis.motif_refus = null;

                context.SaveChanges();
            }

            ChargerAvis();
        }

        private void btnRefuser_Click(object sender, EventArgs e)
        {
            if (!avisSelectionneId.HasValue)
            {
                MessageBox.Show("Sélectionne un avis");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotifRefus.Text))
            {
                MessageBox.Show("Le motif de refus est obligatoire");
                return;
            }

            using (var context = new AppDbContext())
            {
                var avis = context.Avis.Find(avisSelectionneId.Value);
                if (avis == null) return;

                var statutRefuse = context.Statuts
                    .FirstOrDefault(s => s.etat == "REFUSE");

                avis.statut_moderation = statutRefuse?.Id_Statut;
                avis.date_moderation = DateTime.Now;
                avis.motif_refus = txtMotifRefus.Text.Trim();

                context.SaveChanges();
            }

            ChargerAvis();
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerAvis();
        }

        private void dgvAvis_SelectionChanged_1(object sender, EventArgs e)
        {
            if (dgvAvis.SelectedRows.Count == 0) return;

            avisSelectionneId = Convert.ToInt32(
                dgvAvis.SelectedRows[0].Cells["ID"].Value);

            using (var context = new AppDbContext())
            {
                var avis = context.Avis
                    .Include(a => a.statut_moderationNavigation)
                    .FirstOrDefault(a => a.Id_Avis == avisSelectionneId);

                if (avis == null) return;

                txtCommentaire.Text = avis.comm;
                lblStatut.Text = avis.statut_moderationNavigation?.etat ?? "N/A";
                txtMotifRefus.Text = avis.motif_refus;
            }
        }

        private void InitialiserComboBoxFestival()
        {
            // Créer et configurer le ComboBox (si ce n'est pas déjà fait dans le Designer)
            // Si vous l'avez déjà créé dans le Designer, ignorez cette partie
            if (cmbFestival == null)
            {
                cmbFestival = new ComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Width = 300,
                    Location = new Point(10, 100) // Ajustez selon votre layout
                };
                this.Controls.Add(cmbFestival);
                cmbFestival.SelectedIndexChanged += cmbFestival_SelectedIndexChanged;
            }
        }

        // Ajoutez cette méthode pour charger les festivals dans le ComboBox
        private void ChargerFestivals()
        {
            using (var context = new AppDbContext())
            {
                var festivals = context.Festivals
                    .Select(f => new { f.Id_Festival, f.theme })
                    .ToList();

                cmbFestival.Items.Clear();
                cmbFestival.Items.Add(new { Id_Festival = (int?)null, theme = "Tous les festivals" });

                foreach (var festival in festivals)
                {
                    cmbFestival.Items.Add(festival);
                }

                cmbFestival.DisplayMember = "theme";
                cmbFestival.ValueMember = "Id_Festival";
                cmbFestival.SelectedIndex = 0;
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);

            using (var brush = new SolidBrush(Color.FromArgb(76, 120, 146)))
            {
                pe.Graphics.FillRectangle(brush, 0, 130, 315, 430);

                // Rectangle partiel : x(->), y(\/), largeur, hauteur
            }
        }

        private void cmbFestival_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChargerAvis();
        }
    }
}
