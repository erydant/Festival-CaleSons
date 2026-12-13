using Gestionnaire_CaleSons.Data;
using Gestionnaire_CaleSons.Models;
using Gestionnaire_CaleSons.Services;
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
    public partial class GestionFestivalesUserControl1 : UserControl
    {
        private int? festivalIdEnCours = null;
        public event Action<int, int?> DemandeEditionManifestation;
        public event Action<int> DemandeOuvertureAvis;

        private ImageUploadService _imageUploadService;
        private string _cheminImageTemporaire = null;


        public GestionFestivalesUserControl1()
        {
            InitializeComponent();
            _imageUploadService = new ImageUploadService();
            dataGridViewFestival.SelectionChanged += DataGridViewFestival_SelectionChanged;
            ChargerDonneesFestivals();
            panelEditionFestival.Visible = false;
        }

        private void BtnChoisirImage_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Images|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
                openFileDialog.Title = "Choisir une image pour le logo";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _cheminImageTemporaire = openFileDialog.FileName;

                    // Afficher l'aperçu
                    try
                    {
                        pictureBoxLogo.Image = Image.FromFile(_cheminImageTemporaire);
                        pictureBoxLogo.SizeMode = PictureBoxSizeMode.StretchImage;
                        lblUrlLogo.Text = "Image sélectionnée";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur lors du chargement de l'image : {ex.Message}");
                    }
                }
            }
        }

        private void BtnSupprimerImage_Click(object sender, EventArgs e)
        {
            pictureBoxLogo.Image = null;
            _cheminImageTemporaire = null;
            lblUrlLogo.Text = "";
        }

        private void DataGridViewFestival_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewFestival.SelectedRows.Count == 0)
                return;

            int festivalId = (int)dataGridViewFestival.SelectedRows[0].Cells["ID"].Value;

            ChargerManifestations(festivalId);
        }

        private void ChargerManifestations(int festivalId)
        {
            using (var context = new AppDbContext())
            {
                var manifestations = context.Festivals
                    .Where(f => f.Id_Festival == festivalId)
                    .SelectMany(f => f.Id_Manifestations)
                    .Select(m => new
                    {
                        m.Id_Manifestation,
                        Titre = m.titre,
                        Public = m.public_vise,
                        Place = m.jauge_max,
                        Payant = m.est_payante,
                        Prix = m.prix
                    })
                    .ToList();

                dataGridViewManifestations.DataSource = manifestations;

                dataGridViewManifestations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridViewManifestations.MultiSelect = false;

                dataGridViewManifestations.Columns["Id_Manifestation"].Visible = false;

                dataGridViewManifestations.Columns["Titre"].Width = 130;
                dataGridViewManifestations.Columns["Public"].Width = 80;
                dataGridViewManifestations.Columns["Place"].Width = 40;
                dataGridViewManifestations.Columns["Payant"].Width = 40;
                dataGridViewManifestations.Columns["Prix"].Width = 40;


            }
        }


        private void AfficherPanelFestival()
        {
            ChargerStaffsPourFestival();
            panelEditionFestival.Visible = true;
        }

        private void CacherPanelFestival()
        {
            panelEditionFestival.Visible = false;
            festivalIdEnCours = null;

            numAnnee.Value = DateTime.Now.Year;
            txtTheme.Clear();
            txtAdresse.Clear();
            dtpDateDebut.Value = DateTime.Today;
            dtpDateFin.Value = DateTime.Today;
            numPrix.Value = 0;

            // Réinitialiser l'image
            pictureBoxLogo.Image = null;
            _cheminImageTemporaire = null;
            lblUrlLogo.Text = "";
        }

        private void ChargerDonneesFestivals(string recherche = "")
        {
            using (var context = new AppDbContext())
            {
                var query = context.Festivals.AsQueryable();

                // ✅ Filtre de recherche
                if (!string.IsNullOrWhiteSpace(recherche))
                {
                    recherche = recherche.ToLower();
                    query = query.Where(f =>
                        f.theme.ToLower().Contains(recherche) ||
                        f.adresse.ToLower().Contains(recherche) ||
                        f.annee.ToString().Contains(recherche)
                    );
                }

                var festivals = query
                    .Select(f => new
                    {
                        ID = f.Id_Festival,
                        Année = f.annee,
                        Thème = f.theme,
                        Adresse = f.adresse,
                        Début = f.date_debut,
                        Fin = f.date_fin,
                        Prix = f.prix
                    })
                    .ToList();

                dataGridViewFestival.DataSource = festivals;
                dataGridViewFestival.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridViewFestival.MultiSelect = false;
                dataGridViewFestival.Columns["ID"].Visible = false;

                dataGridViewFestival.Columns["Année"].Width = 50;
                dataGridViewFestival.Columns["Thème"].Width = 250;
                dataGridViewFestival.Columns["Adresse"].Width = 200;
                dataGridViewFestival.Columns["Début"].Width = 80;
                dataGridViewFestival.Columns["Fin"].Width = 80;
                dataGridViewFestival.Columns["Prix"].Width = 50;

                lblNBFestivals.Text = $"Festivals : {festivals.Count} | " +
                                      $"Cette année : {festivals.Count(f => f.Année == DateTime.Now.Year)}";
            }
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            festivalIdEnCours = null;
            CacherPanelFestival();
            AfficherPanelFestival();
        }


        private void BtnModifier_Click(object sender, EventArgs e)
        {
            if (dataGridViewFestival.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionne un festival à modifier");
                return;
            }

            int idFestival = Convert.ToInt32(
                dataGridViewFestival.SelectedRows[0].Cells["ID"].Value);

            using (var context = new AppDbContext())
            {
                var festival = context.Festivals
                    .Include(f => f.Id_Staffs)
                    .FirstOrDefault(f => f.Id_Festival == idFestival);

                if (festival == null)
                    return;

                festivalIdEnCours = festival.Id_Festival;

                numAnnee.Value = festival.annee ?? numAnnee.Minimum;
                txtTheme.Text = festival.theme;
                txtAdresse.Text = festival.adresse;

                dtpDateDebut.Value = festival.date_debut.HasValue
                    ? festival.date_debut.Value.ToDateTime(TimeOnly.MinValue)
                    : DateTime.Today;

                dtpDateFin.Value = festival.date_fin.HasValue
                    ? festival.date_fin.Value.ToDateTime(TimeOnly.MinValue)
                    : DateTime.Today;

                numPrix.Value = festival.prix ?? 0;

                // Charger l'image existante
                if (!string.IsNullOrEmpty(festival.url_logo))
                {
                    ChargerImageDepuisUrl(festival.url_logo);
                    lblUrlLogo.Text = festival.url_logo;
                }

                ChargerStaffsPourFestival();

                for (int i = 0; i < clbStaff.Items.Count; i++)
                {
                    clbStaff.SetItemChecked(i, false);
                }

                for (int i = 0; i < clbStaff.Items.Count; i++)
                {
                    dynamic item = clbStaff.Items[i];
                    int staffId = item.Id_Staff;

                    if (festival.Id_Staffs.Any(s => s.Id_Staff == staffId))
                    {
                        clbStaff.SetItemChecked(i, true);
                    }
                }

                panelEditionFestival.Visible = true;
            }
        }


        private async void btnValider_Click(object sender, EventArgs e)
        {
            // Désactiver le bouton pendant le traitement
            btnValider.Enabled = false;

            try
            {
                string urlLogo = null;

                // Upload de l'image si une nouvelle image a été sélectionnée
                if (!string.IsNullOrEmpty(_cheminImageTemporaire))
                {
                    try
                    {
                        string fileName = $"festival_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(_cheminImageTemporaire)}";
                        urlLogo = await _imageUploadService.UploadImageAsync(_cheminImageTemporaire, fileName);
                    }
                    catch (Exception ex)
                    {
                        //MessageBox.Show($"Erreur lors de l'upload de l'image : {ex.Message}");
                        btnValider.Enabled = true;
                        //return;
                    }
                }

                using (var context = new AppDbContext())
                {
                    Festival festival;

                    if (festivalIdEnCours.HasValue)
                    {
                        festival = context.Festivals
                            .Include(f => f.Id_Staffs)
                            .FirstOrDefault(f => f.Id_Festival == festivalIdEnCours.Value);

                        if (festival == null)
                        {
                            btnValider.Enabled = true;
                            return;
                        }

                        festival.Id_Staffs.Clear();

                        // Supprimer l'ancienne image si une nouvelle a été uploadée
                        if (urlLogo != null && !string.IsNullOrEmpty(festival.url_logo))
                        {
                            try
                            {
                                await _imageUploadService.DeleteImageAsync(festival.url_logo);
                            }
                            catch
                            {
                                // Ignorer l'erreur de suppression
                            }
                        }
                    }
                    else
                    {
                        festival = new Festival();
                        context.Festivals.Add(festival);
                    }

                    festival.annee = (short)numAnnee.Value;
                    festival.theme = txtTheme.Text;
                    festival.adresse = txtAdresse.Text;
                    festival.date_debut = DateOnly.FromDateTime(dtpDateDebut.Value);
                    festival.date_fin = DateOnly.FromDateTime(dtpDateFin.Value);
                    festival.prix = numPrix.Value;

                    // Mettre à jour l'URL du logo uniquement si une nouvelle image a été uploadée
                    if (urlLogo != null)
                    {
                        festival.url_logo = urlLogo;
                    }

                    foreach (var item in clbStaff.CheckedItems)
                    {
                        int staffId = (int)((dynamic)item).Id_Staff;
                        var staff = context.Staff.Find(staffId);
                        if (staff != null)
                            festival.Id_Staffs.Add(staff);
                    }

                    context.SaveChanges();
                }

                MessageBox.Show("Festival enregistré avec succès !");
                ChargerDonneesFestivals();
                CacherPanelFestival();
            }
            finally
            {
                btnValider.Enabled = true;
            }
        }

        private async void ChargerImageDepuisUrl(string url)
        {
            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    var imageBytes = await client.GetByteArrayAsync(url);
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        pictureBoxLogo.Image = Image.FromStream(ms);
                    }
                }
            }
            catch
            {
                // Si le chargement échoue, ne rien afficher
                pictureBoxLogo.Image = null;
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            if (dataGridViewFestival.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionne un festival");
                return;
            }

            int idFestival = Convert.ToInt32(
                dataGridViewFestival.SelectedRows[0].Cells["ID"].Value);

            var confirm = MessageBox.Show(
                "Supprimer ce festival ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (var context = new AppDbContext())
            {
                var festival = context.Festivals.Find(idFestival);
                if (festival == null) return;

                // Supprimer l'image associée
                if (!string.IsNullOrEmpty(festival.url_logo))
                {
                    try
                    {
                        _imageUploadService.DeleteImageAsync(festival.url_logo).Wait();
                    }
                    catch
                    {
                        // Ignorer l'erreur de suppression
                    }
                }

                context.Festivals.Remove(festival);
                context.SaveChanges();
            }

            ChargerDonneesFestivals();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            clbStaff.ClearSelected();
            for (int i = 0; i < clbStaff.Items.Count; i++)
            {
                clbStaff.SetItemChecked(i, false);
            }

            panelEditionFestival.Visible = false;
            ChargerDonneesFestivals();
        }

        private void ChargerStaffsPourFestival()
        {
            using (var context = new AppDbContext())
            {
                var staffs = context.Staff
                    .Select(s => new
                    {
                        s.Id_Staff,
                        Libelle = s.nom + " " + s.prenom + " (" + s.role + ")"
                    })
                    .ToList();

                clbStaff.DataSource = staffs;
                clbStaff.DisplayMember = "Libelle";
                clbStaff.ValueMember = "Id_Staff";
            }
        }

        // Actualise la liste des festivals :
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerDonneesFestivals();
        }

        private void btnAjouterManifestation_Click(object sender, EventArgs e)
        {
            if (dataGridViewFestival.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un festival.");
                return;
            }

            int festivalId = (int)dataGridViewFestival
                .SelectedRows[0]
                .Cells["ID"].Value;

            DemandeEditionManifestation?.Invoke(festivalId, null);
        }

        private void btnModifierManifestation_Click(object sender, EventArgs e)
        {
            if (dataGridViewFestival.SelectedRows.Count == 0 ||
        dataGridViewManifestations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionne un festival et une manifestation.");
                return;
            }

            int festivalId = (int)dataGridViewFestival.SelectedRows[0].Cells["ID"].Value;
            int manifestationId = (int)dataGridViewManifestations
                .SelectedRows[0].Cells["Id_Manifestation"].Value;

            DemandeEditionManifestation?.Invoke(festivalId, manifestationId);
        }

        private void btnSupprimerManifestation_Click(object sender, EventArgs e)
        {
            if (dataGridViewManifestations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez une manifestation");
                return;
            }

            int idFestivals = Convert.ToInt32(
                dataGridViewFestival.SelectedRows[0].Cells["ID"].Value);
            int idManifestation = Convert.ToInt32(
                dataGridViewManifestations.SelectedRows[0].Cells["Id_Manifestation"].Value);

            var confirm = MessageBox.Show(
                "Supprimer cette Manifestation ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (var context = new AppDbContext())
            {
                var manifestation = context.Manifestations.Find(idManifestation);
                if (manifestation == null) return;

                context.Manifestations.Remove(manifestation);
                context.SaveChanges();
            }

            ChargerManifestations(idFestivals);
        }

        public void RafraichirAffichage()
        {
            ChargerDonneesFestivals();

            // Si un festival est sélectionné, recharger ses manifestations
            if (dataGridViewFestival.SelectedRows.Count > 0)
            {
                int festivalId = (int)dataGridViewFestival.SelectedRows[0].Cells["ID"].Value;
                ChargerManifestations(festivalId);
            }
        }

        private void btnAvis_Click(object sender, EventArgs e)
        {
            if (dataGridViewFestival.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un festival.");
                return;
            }

            int festivalId = (int)dataGridViewFestival
                .SelectedRows[0]
                .Cells["ID"].Value;

            DemandeOuvertureAvis?.Invoke(festivalId);
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            ChargerDonneesFestivals(txtRecherche.Text);
        }
    }
}
