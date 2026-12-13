using Gestionnaire_CaleSons.Data;
using Gestionnaire_CaleSons.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Web.WebView2.WinForms;

namespace Gestionnaire_CaleSons
{
    public partial class GestionLieuUserControl : UserControl
    {
        private int? lieuIdEnCours = null;
        private bool webViewInitialized = false;


        public GestionLieuUserControl()
        {
            InitializeComponent();
            ChargerTypesLieu();
            ChargerDonneesLieux();
            panelEditionLieu.Visible = false;
            InitialiserCarte();
            ChargerTypesPourFiltre();

            dataGridViewLieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewLieu.MultiSelect = false;

        }

        private async void InitialiserCarte()
        {
            await webViewCarte.EnsureCoreWebView2Async(null);

            string htmlCarte = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <link rel='stylesheet' href='https://unpkg.com/leaflet@1.9.4/dist/leaflet.css' />
    <script src='https://unpkg.com/leaflet@1.9.4/dist/leaflet.js'></script>
    <style>
        body { margin: 0; padding: 0; }
        #map { height: 100vh; width: 100%; }
    </style>
</head>
<body>
    <div id='map'></div>
    <script>
        var map = L.map('map').setView([48.8566, 2.3522], 13); // Paris par défaut
        
        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            attribution: '© OpenStreetMap contributors'
        }).addTo(map);
        
        var marker = null;
        
        function afficherLieu(adresse, nom) {
            // Géocodage avec Nominatim (gratuit)
            fetch('https://nominatim.openstreetmap.org/search?format=json&q=' + encodeURIComponent(adresse))
                .then(response => response.json())
                .then(data => {
                    if (data && data.length > 0) {
                        var lat = parseFloat(data[0].lat);
                        var lon = parseFloat(data[0].lon);
                        
                        if (marker) {
                            map.removeLayer(marker);
                        }
                        
                        marker = L.marker([lat, lon]).addTo(map)
                            .bindPopup('<b>' + nom + '</b><br>' + adresse)
                            .openPopup();
                        
                        map.setView([lat, lon], 15);
                    }
                });
        }
    </script>
</body>
</html>";

            webViewCarte.NavigateToString(htmlCarte);
            webViewInitialized = true;
        }


        private async Task AfficherLieuSurCarte(string adresse, string nomLieu)
        {
            if (!webViewInitialized) return;

            string script = $"afficherLieu('{adresse.Replace("'", "\\'")}', '{nomLieu.Replace("'", "\\'")}');";
            await webViewCarte.ExecuteScriptAsync(script);
        }

        private void ChargerTypesLieu()
        {
            using (var context = new AppDbContext())
            {
                var types = context.Type_Lieus
                    .Select(t => new
                    {
                        t.id,
                        t.libelle
                    })
                    .ToList();

                cmbTypeLieu.DataSource = types;
                cmbTypeLieu.DisplayMember = "libelle";
                cmbTypeLieu.ValueMember = "id";
                cmbTypeLieu.SelectedIndex = -1;
            }
        }

        /// <summary>
        /// Charge les types de lieux pour le ComboBox de filtre
        /// </summary>
        private void ChargerTypesPourFiltre()
        {
            using (var context = new AppDbContext())
            {
                var types = context.Type_Lieus
                    .Select(t => new
                    {
                        t.id,
                        t.libelle
                    })
                    .ToList();

                // Ajouter une option "Tous"
                var tousLesTypes = new List<dynamic> { new { id = 0, libelle = "-- Tous les types --" } };
                tousLesTypes.AddRange(types);

                cmbFiltreLieu.DataSource = tousLesTypes;
                cmbFiltreLieu.DisplayMember = "libelle";
                cmbFiltreLieu.ValueMember = "id";
                cmbFiltreLieu.SelectedIndex = 0;
            }
        }

        private void AfficherPanelLieu()
        {
            ChargerTypesLieu();
            panelEditionLieu.Visible = true;
        }

        private void CacherPanelLieu()
        {
            panelEditionLieu.Visible = false;
            lieuIdEnCours = null;

            txtNomLieu.Clear();
            txtAdresse.Clear();
            txtEquipements.Clear();
            numCapacite.Value = 1;
            cmbTypeLieu.SelectedIndex = -1;
        }

        private void ChargerDonneesLieux()
        {
            using (var context = new AppDbContext())
            {
                // Récupérer tous les lieux
                var query = context.Lieus.AsQueryable();

                // Filtrer par type de lieu si sélectionné
                if (cmbFiltreLieu != null && cmbFiltreLieu.SelectedIndex >= 0 && cmbFiltreLieu.SelectedItem != null)
                {
                    // Extraire l'id de l'objet anonyme sélectionné
                    dynamic selectedItem = cmbFiltreLieu.SelectedItem;
                    int typeSelectionne = selectedItem.id;

                    if (typeSelectionne > 0)
                    {
                        query = query.Where(l => l.type_lieu == typeSelectionne);
                    }
                }

                // Appliquer la recherche si du texte est saisi
                if (txtRecherche != null && !string.IsNullOrWhiteSpace(txtRecherche.Text))
                {
                    string recherche = txtRecherche.Text.ToLower();
                    query = query.Where(l =>
                        l.nom_lieu.ToLower().Contains(recherche) ||
                        l.adresse.ToLower().Contains(recherche));
                }

                var lieux = query
                    .Select(l => new
                    {
                        ID = l.Id_Lieu,
                        Nom = l.nom_lieu,
                        Adresse = l.adresse,
                        Place = l.capacite_max,
                        Type = l.type_lieuNavigation.libelle
                    })
                    .ToList();

                dataGridViewLieu.DataSource = lieux;

                dataGridViewLieu.Columns["ID"].Visible = false;

                dataGridViewLieu.Columns["Nom"].Width = 140;
                dataGridViewLieu.Columns["Adresse"].Width = 150;
                dataGridViewLieu.Columns["Place"].Width = 45;
                dataGridViewLieu.Columns["Type"].Width = 120;

                // Mettre à jour le compteur
                if (lblNombreLieux != null)
                {
                    MettreAJourNombreLieux(lieux.Count);
                }
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            lieuIdEnCours = null;
            CacherPanelLieu();
            AfficherPanelLieu();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dataGridViewLieu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionne un lieu");
                return;
            }

            int idLieu = Convert.ToInt32(
                dataGridViewLieu.SelectedRows[0].Cells["ID"].Value);

            using (var context = new AppDbContext())
            {
                var lieu = context.Lieus.Find(idLieu);
                if (lieu == null) return;

                lieuIdEnCours = lieu.Id_Lieu;

                // Afficher le panel et charger les types d'abord
                AfficherPanelLieu();

                // Remplir les champs
                txtNomLieu.Text = lieu.nom_lieu;
                txtAdresse.Text = lieu.adresse;
                numCapacite.Value = lieu.capacite_max ?? 0;
                txtEquipements.Text = lieu.equipements;

                // Sélectionner le bon type dans la combobox
                if (lieu.type_lieu.HasValue)
                {
                    // Chercher l'item correspondant dans la liste
                    for (int i = 0; i < cmbTypeLieu.Items.Count; i++)
                    {
                        dynamic item = cmbTypeLieu.Items[i];
                        if (item.id == lieu.type_lieu.Value)
                        {
                            cmbTypeLieu.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            // Validation des champs obligatoires
            if (string.IsNullOrWhiteSpace(txtNomLieu.Text))
            {
                MessageBox.Show("Le nom du lieu est obligatoire.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbTypeLieu.SelectedIndex < 0 || cmbTypeLieu.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un type de lieu.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var context = new AppDbContext())
            {
                Lieu lieu;

                if (lieuIdEnCours.HasValue)
                {
                    lieu = context.Lieus.Find(lieuIdEnCours.Value);
                    if (lieu == null) return;
                }
                else
                {
                    lieu = new Lieu();
                    context.Lieus.Add(lieu);
                }

                lieu.nom_lieu = txtNomLieu.Text;
                lieu.adresse = txtAdresse.Text;
                lieu.capacite_max = (int)numCapacite.Value;

                // Extraire l'id de l'objet anonyme
                dynamic selectedType = cmbTypeLieu.SelectedItem;
                lieu.type_lieu = selectedType.id;

                lieu.equipements = txtEquipements.Text;

                context.SaveChanges();
            }

            ChargerDonneesLieux();
            CacherPanelLieu();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dataGridViewLieu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionne un lieu");
                return;
            }

            int idLieu = Convert.ToInt32(
                dataGridViewLieu.SelectedRows[0].Cells["ID"].Value);

            var confirm = MessageBox.Show(
                "Supprimer ce lieu ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (var context = new AppDbContext())
            {
                var lieu = context.Lieus.Find(idLieu);
                if (lieu == null) return;

                context.Lieus.Remove(lieu);
                context.SaveChanges();
            }

            ChargerDonneesLieux();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            CacherPanelLieu();
        }

        private void GestionLieuUserControl_Load(object sender, EventArgs e)
        {

        }

        private async void dataGridViewLieu_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewLieu.SelectedRows.Count > 0)
            {
                var adresse = dataGridViewLieu.SelectedRows[0].Cells["Adresse"].Value?.ToString();
                var nom = dataGridViewLieu.SelectedRows[0].Cells["Nom"].Value?.ToString();

                if (!string.IsNullOrEmpty(adresse))
                {
                    await AfficherLieuSurCarte(adresse, nom);
                }
            }
        }

        /// <summary>
        /// Style 
        /// </summary>
        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);

            using (var brush = new SolidBrush(Color.FromArgb(76, 120, 146)))
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                int radius = 15;
                var rect = new Rectangle(25, 125, 220, 104);
                // Rectangle partiel : x(->), y(\/), largeur, hauteur

                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);

                path.CloseFigure();

                pe.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                pe.Graphics.FillPath(brush, path);
            }
        }

        /// <summary>
        /// Gère le changement de filtre par type
        /// </summary>
        private void cmbFiltreLieu_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChargerDonneesLieux();
        }

        /// <summary>
        /// Gère la recherche en temps réel
        /// </summary>
        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            ChargerDonneesLieux();
        }

        /// <summary>
        /// Met à jour le label du nombre de lieux
        /// </summary>
        private void MettreAJourNombreLieux(int nombre)
        {
            lblNombreLieux.Text = $"{nombre} lieu{(nombre > 1 ? "x" : "")} trouvé{(nombre > 1 ? "s" : "")}";
        }
    }
}
