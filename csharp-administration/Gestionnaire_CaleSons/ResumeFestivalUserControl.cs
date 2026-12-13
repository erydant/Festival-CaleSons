using Gestionnaire_CaleSons.Data;
using Gestionnaire_CaleSons.Models;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace Gestionnaire_CaleSons
{
    public partial class ResumeFestivalUserControl : UserControl
    {
        public ResumeFestivalUserControl()
        {
            InitializeComponent();
            ChargerFestivals();

            // Configuration de QuestPDF (requis pour la version Community)
            QuestPDF.Settings.License = LicenseType.Community;
        }

        /// <summary>
        /// Charge la liste des festivals dans la ComboBox
        /// </summary>
        private void ChargerFestivals()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var festivals = context.Festivals
                        .OrderByDescending(f => f.date_debut)
                        .Select(f => new
                        {
                            f.Id_Festival,
                            NomFestival = f.theme ?? "Festival " + f.annee,
                            f.date_debut,
                            f.annee
                        })
                        .ToList();

                    cmbFestival.DataSource = festivals;
                    cmbFestival.DisplayMember = "NomFestival";
                    cmbFestival.ValueMember = "Id_Festival";

                    if (festivals.Any())
                    {
                        cmbFestival.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des festivals : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        /// <summary>
        /// Gère le changement de sélection du festival
        /// </summary>
        private void cmbFestival_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFestival.SelectedValue != null && cmbFestival.SelectedValue is int)
            {
                int festivalId = (int)cmbFestival.SelectedValue;
                ChargerResumeFestival(festivalId);
            }
        }

        /// <summary>
        /// Charge et affiche le résumé complet du festival sélectionné
        /// </summary>
        private void ChargerResumeFestival(int festivalId)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    // Récupérer le festival avec toutes ses relations
                    var festival = context.Festivals
                        .Include(f => f.Id_Manifestations)
                            .ThenInclude(m => m.Id_SessionNavigation)
                                .ThenInclude(s => s.Id_LieuNavigation)
                        .Include(f => f.Id_Manifestations)
                            .ThenInclude(m => m.Atelier)
                                .ThenInclude(a => a.Id_Personnes)
                        .Include(f => f.Id_Manifestations)
                            .ThenInclude(m => m.Concert)
                                .ThenInclude(c => c.Id_Personnes)
                        .Include(f => f.Id_Manifestations)
                            .ThenInclude(m => m.Conference)
                                .ThenInclude(c => c.Id_Personnes)
                        .Include(f => f.Id_Manifestations)
                            .ThenInclude(m => m.Exposition)
                                .ThenInclude(e => e.Id_Personnes)
                        .Include(f => f.Id_Staffs)
                        .Include(f => f.Reservations)
                        .Include(f => f.Partenariats)
                        .FirstOrDefault(f => f.Id_Festival == festivalId);

                    if (festival == null)
                    {
                        MessageBox.Show("Festival introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Afficher les informations générales
                    AfficherInfosGenerales(festival);

                    // Calculer et afficher les statistiques
                    AfficherStatistiques(festival);

                    // Afficher la liste des manifestations
                    AfficherManifestations(festival);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement du résumé : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Affiche les informations générales du festival
        /// </summary>
        private void AfficherInfosGenerales(Festival festival)
        {
            lblNomFestival.Text = festival.theme ?? $"Festival {festival.annee}";
            lblAnnee.Text = festival.annee?.ToString() ?? "Non définie";
            lblDateDebut.Text = festival.date_debut?.ToString("dd/MM/yyyy") ?? "Non définie";
            lblDateFin.Text = festival.date_fin?.ToString("dd/MM/yyyy") ?? "Non définie";
            lblAdresse.Text = festival.adresse ?? "Non définie";
            lblPrix.Text = festival.prix.HasValue ? $"{festival.prix:C}" : "Gratuit";

            // Calculer la durée
            if (festival.date_debut.HasValue && festival.date_fin.HasValue)
            {
                int duree = festival.date_fin.Value.DayNumber - festival.date_debut.Value.DayNumber + 1;
                lblDuree.Text = $"{duree} jour{(duree > 1 ? "s" : "")}";
            }
            else
            {
                lblDuree.Text = "Non définie";
            }

            // Statut du festival
            if (festival.date_fin.HasValue && festival.date_fin.Value < DateOnly.FromDateTime(DateTime.Now))
            {
                lblStatut.Text = "Terminé";
                lblStatut.ForeColor = System.Drawing.Color.Gray;
            }
            else if (festival.date_debut.HasValue && festival.date_debut.Value > DateOnly.FromDateTime(DateTime.Now))
            {
                lblStatut.Text = "À venir";
                lblStatut.ForeColor = System.Drawing.Color.FromArgb(76, 120, 146);
            }
            else
            {
                lblStatut.Text = "En cours";
                lblStatut.ForeColor = System.Drawing.Color.Green;
            }
        }

        /// <summary>
        /// Calcule et affiche les statistiques du festival
        /// </summary>
        private void AfficherStatistiques(Festival festival)
        {
            // Nombre total de manifestations
            int nbManifestations = festival.Id_Manifestations?.Count ?? 0;
            lblNbManifestations.Text = nbManifestations.ToString();

            // Nombre total d'intervenants (artistes, animateurs, intervenants)
            int nbIntervenants = 0;
            if (festival.Id_Manifestations != null)
            {
                foreach (var manif in festival.Id_Manifestations)
                {
                    // Compter les animateurs des ateliers
                    if (manif.Atelier != null)
                        nbIntervenants += manif.Atelier.Id_Personnes?.Count ?? 0;

                    // Compter les artistes des concerts
                    if (manif.Concert != null)
                        nbIntervenants += manif.Concert.Id_Personnes?.Count ?? 0;

                    // Compter les intervenants des conférences
                    if (manif.Conference != null)
                        nbIntervenants += manif.Conference.Id_Personnes?.Count ?? 0;

                    // Compter les artistes des expositions
                    if (manif.Exposition != null)
                        nbIntervenants += manif.Exposition.Id_Personnes?.Count ?? 0;
                }
            }
            lblNbIntervenants.Text = nbIntervenants.ToString();

            // Nombre de membres du staff
            var nbStaff = festival.Id_Staffs?.Count ?? 0;
            lblNbStaff.Text = nbStaff.ToString();

            // Nombre de lieux différents utilisés
            var lieuxUniques = festival.Id_Manifestations?
                .Select(m => m.Id_SessionNavigation?.Id_Lieu)
                .Where(l => l.HasValue)
                .Distinct()
                .Count() ?? 0;
            lblNbLieux.Text = lieuxUniques.ToString();

            // Types de manifestations
            var typesManifestations = new List<string>();
            int nbConcerts = festival.Id_Manifestations?.Count(m => m.Concert != null) ?? 0;
            int nbAteliers = festival.Id_Manifestations?.Count(m => m.Atelier != null) ?? 0;
            int nbConferences = festival.Id_Manifestations?.Count(m => m.Conference != null) ?? 0;
            int nbExpositions = festival.Id_Manifestations?.Count(m => m.Exposition != null) ?? 0;

            if (nbConcerts > 0) typesManifestations.Add($"Concert ({nbConcerts})");
            if (nbAteliers > 0) typesManifestations.Add($"Atelier ({nbAteliers})");
            if (nbConferences > 0) typesManifestations.Add($"Conférence ({nbConferences})");
            if (nbExpositions > 0) typesManifestations.Add($"Exposition ({nbExpositions})");

            lblTypesManifestations.Text = typesManifestations.Any()
                ? string.Join(", ", typesManifestations)
                : "Aucune";

            // Capacité totale (somme des jauges max)
            var capaciteTotale = festival.Id_Manifestations?
                .Sum(m => m.jauge_max ?? 0) ?? 0;
            lblCapaciteTotale.Text = capaciteTotale.ToString();

            // Nombre de réservations
            var nbReservations = festival.Reservations?.Count ?? 0;
            lblNbReservations.Text = nbReservations.ToString();

            // Nombre de partenariats
            var nbPartenariats = festival.Partenariats?.Count ?? 0;
            lblNbPartenariats.Text = nbPartenariats.ToString();

            // Manifestation la plus longue
            var manifPlusLongue = festival.Id_Manifestations?
                .Where(m => m.Id_SessionNavigation?.heure_debut != null && m.Id_SessionNavigation?.heure_fin != null)
                .OrderByDescending(m =>
                {
                    var debut = m.Id_SessionNavigation.heure_debut.Value;
                    var fin = m.Id_SessionNavigation.heure_fin.Value;
                    return (fin.ToTimeSpan() - debut.ToTimeSpan()).TotalMinutes;
                })
                .FirstOrDefault();

            if (manifPlusLongue?.Id_SessionNavigation != null)
            {
                var debut = manifPlusLongue.Id_SessionNavigation.heure_debut.Value;
                var fin = manifPlusLongue.Id_SessionNavigation.heure_fin.Value;
                var duree = fin.ToTimeSpan() - debut.ToTimeSpan();
                int heures = (int)duree.TotalHours;
                int minutes = duree.Minutes;
                lblManifPlusLongue.Text = $"{manifPlusLongue.titre ?? "Sans titre"} ({heures}h{minutes:D2})";
            }
            else
            {
                lblManifPlusLongue.Text = "N/A";
            }
        }

        /// <summary>
        /// Affiche la liste détaillée des manifestations
        /// </summary>
        private void AfficherManifestations(Festival festival)
        {
            if (festival.Id_Manifestations == null || !festival.Id_Manifestations.Any())
            {
                dataGridViewManifestations.DataSource = null;
                return;
            }

            var manifestations = festival.Id_Manifestations
                .OrderBy(m => m.Id_SessionNavigation?.date_)
                .ThenBy(m => m.Id_SessionNavigation?.heure_debut)
                .Select(m => new
                {
                    ID = m.Id_Manifestation,
                    Titre = m.titre ?? "Sans titre",
                    Date = m.Id_SessionNavigation?.date_?.ToString("dd/MM/yyyy") ?? "",
                    Début = m.Id_SessionNavigation?.heure_debut?.ToString(@"hh\:mm") ?? "",
                    Fin = m.Id_SessionNavigation?.heure_fin?.ToString(@"hh\:mm") ?? "",
                    Lieu = m.Id_SessionNavigation?.Id_LieuNavigation?.nom_lieu ?? "Non défini",
                    Type = GetTypeManif(m),
                    Jauge = m.jauge_max ?? 0,
                    Payante = m.est_payante == true ? "Oui" : "Non",
                    Prix = m.prix.HasValue ? $"{m.prix:C}" : "-"
                })
                .ToList();

            dataGridViewManifestations.DataSource = manifestations;

            // Configuration des colonnes
            if (dataGridViewManifestations.Columns["ID"] != null)
                dataGridViewManifestations.Columns["ID"].Visible = false;

            if (dataGridViewManifestations.Columns["Titre"] != null)
                dataGridViewManifestations.Columns["Titre"].Width = 200;

            if (dataGridViewManifestations.Columns["Date"] != null)
                dataGridViewManifestations.Columns["Date"].Width = 80;

            if (dataGridViewManifestations.Columns["Début"] != null)
                dataGridViewManifestations.Columns["Début"].Width = 60;

            if (dataGridViewManifestations.Columns["Fin"] != null)
                dataGridViewManifestations.Columns["Fin"].Width = 60;

            if (dataGridViewManifestations.Columns["Lieu"] != null)
                dataGridViewManifestations.Columns["Lieu"].Width = 120;

            if (dataGridViewManifestations.Columns["Type"] != null)
                dataGridViewManifestations.Columns["Type"].Width = 100;

            if (dataGridViewManifestations.Columns["Jauge"] != null)
                dataGridViewManifestations.Columns["Jauge"].Width = 70;

            if (dataGridViewManifestations.Columns["Payante"] != null)
                dataGridViewManifestations.Columns["Payante"].Width = 70;

            if (dataGridViewManifestations.Columns["Prix"] != null)
                dataGridViewManifestations.Columns["Prix"].Width = 80;
        }

        /// <summary>
        /// Détermine le type de manifestation
        /// </summary>
        private string GetTypeManif(Manifestation m)
        {
            if (m.Concert != null) return "Concert";
            if (m.Atelier != null) return "Atelier";
            if (m.Conference != null) return "Conférence";
            if (m.Exposition != null) return "Exposition";
            return "Autre";
        }

        /// <summary>
        /// Bouton pour actualiser les données
        /// </summary>
        private void btnActualiser_Click(object sender, EventArgs e)
        {
            if (cmbFestival.SelectedValue != null && cmbFestival.SelectedValue is int)
            {
                int festivalId = (int)cmbFestival.SelectedValue;
                ChargerResumeFestival(festivalId);
            }
        }

        /// <summary>
        /// Bouton pour exporter le résumé en PDF (optionnel)
        /// </summary>
        private void btnExporter_Click(object sender, EventArgs e)
        {
            if (cmbFestival.SelectedValue == null || !(cmbFestival.SelectedValue is int))
            {
                MessageBox.Show("Veuillez sélectionner un festival à exporter.",
                    "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Fichier PDF|*.pdf";
                    saveDialog.Title = "Enregistrer le résumé du festival";
                    saveDialog.FileName = $"Resume_Festival_{lblNomFestival.Text.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.pdf";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        int festivalId = (int)cmbFestival.SelectedValue;
                        GenererPDFQuestPDF(festivalId, saveDialog.FileName);

                        var result = MessageBox.Show(
                            $"Le PDF a été créé avec succès !\n\nVoulez-vous ouvrir le fichier ?",
                            "Export réussi",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Information);

                        if (result == DialogResult.Yes)
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = saveDialog.FileName,
                                UseShellExecute = true
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'export : {ex.Message}\n\n{ex.StackTrace}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Génère le PDF avec QuestPDF
        /// </summary>
        private void GenererPDFQuestPDF(int festivalId, string outputPath)
        {
            // Récupérer les données du festival
            Festival festival;
            using (var context = new AppDbContext())
            {
                festival = context.Festivals
                    .Include(f => f.Id_Manifestations)
                        .ThenInclude(m => m.Id_SessionNavigation)
                            .ThenInclude(s => s.Id_LieuNavigation)
                    .Include(f => f.Id_Manifestations)
                        .ThenInclude(m => m.Atelier)
                    .Include(f => f.Id_Manifestations)
                        .ThenInclude(m => m.Concert)
                    .Include(f => f.Id_Manifestations)
                        .ThenInclude(m => m.Conference)
                    .Include(f => f.Id_Manifestations)
                        .ThenInclude(m => m.Exposition)
                    .FirstOrDefault(f => f.Id_Festival == festivalId);
            }

            if (festival == null)
                throw new Exception("Festival introuvable");

            // Générer le PDF
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    page.Header()
                        .Column(column =>
                        {
                            column.Item().AlignCenter().Text("Résumé du Festival")
                                .FontSize(24).Bold().FontColor("#4C7892");
                            column.Item().AlignCenter().Text(festival.theme ?? $"Festival {festival.annee}")
                                .FontSize(18).Bold().FontColor("#4C7892");
                            column.Item().PaddingVertical(10);
                        });

                    page.Content()
                        .Column(column =>
                        {
                            // Section Informations Générales
                            column.Item().Text("Informations Générales")
                                .FontSize(16).Bold().FontColor("#4C7892");

                            column.Item().PaddingVertical(5);

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1);
                                    columns.RelativeColumn(2);
                                });

                                AjouterLigneInfo(table, "Année:", festival.annee?.ToString() ?? "Non définie");
                                AjouterLigneInfo(table, "Date de début:", festival.date_debut?.ToString("dd/MM/yyyy") ?? "Non définie");
                                AjouterLigneInfo(table, "Date de fin:", festival.date_fin?.ToString("dd/MM/yyyy") ?? "Non définie");
                                AjouterLigneInfo(table, "Durée:", lblDuree.Text);
                                AjouterLigneInfo(table, "Statut:", lblStatut.Text);
                                AjouterLigneInfo(table, "Adresse:", festival.adresse ?? "Non définie");
                                AjouterLigneInfo(table, "Prix d'entrée:", festival.prix.HasValue ? $"{festival.prix:C}" : "Gratuit");
                            });

                            column.Item().PaddingVertical(10);

                            // Section Statistiques
                            column.Item().Text("Statistiques")
                                .FontSize(16).Bold().FontColor("#4C7892");

                            column.Item().PaddingVertical(5);

                            column.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(1.5f);
                                    columns.RelativeColumn(2);
                                });

                                AjouterLigneInfo(table, "Nombre de manifestations:", lblNbManifestations.Text);
                                AjouterLigneInfo(table, "Types de manifestations:", lblTypesManifestations.Text);
                                AjouterLigneInfo(table, "Nombre d'intervenants:", lblNbIntervenants.Text);
                                AjouterLigneInfo(table, "Membres du staff:", lblNbStaff.Text);
                                AjouterLigneInfo(table, "Lieux utilisés:", lblNbLieux.Text);
                                AjouterLigneInfo(table, "Capacité totale:", lblCapaciteTotale.Text);
                                AjouterLigneInfo(table, "Réservations:", lblNbReservations.Text);
                                AjouterLigneInfo(table, "Partenariats:", lblNbPartenariats.Text);
                            });

                            // Programme des manifestations (nouvelle page si nécessaire)
                            if (festival.Id_Manifestations != null && festival.Id_Manifestations.Any())
                            {
                                column.Item().PageBreak();

                                column.Item().Text("Programme des Manifestations")
                                    .FontSize(16).Bold().FontColor("#4C7892");

                                column.Item().PaddingVertical(5);

                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(3);
                                        columns.RelativeColumn(1.5f);
                                        columns.RelativeColumn(1.5f);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(1.5f);
                                        columns.RelativeColumn(1);
                                    });

                                    // En-tête
                                    table.Header(header =>
                                    {
                                        header.Cell().Background("#4C7892").Padding(5).Text("Titre").FontColor(Colors.White).Bold().FontSize(9);
                                        header.Cell().Background("#4C7892").Padding(5).Text("Date").FontColor(Colors.White).Bold().FontSize(9);
                                        header.Cell().Background("#4C7892").Padding(5).Text("Horaire").FontColor(Colors.White).Bold().FontSize(9);
                                        header.Cell().Background("#4C7892").Padding(5).Text("Lieu").FontColor(Colors.White).Bold().FontSize(9);
                                        header.Cell().Background("#4C7892").Padding(5).Text("Type").FontColor(Colors.White).Bold().FontSize(9);
                                        header.Cell().Background("#4C7892").Padding(5).Text("Jauge").FontColor(Colors.White).Bold().FontSize(9);
                                    });

                                    // Données
                                    bool alternateCouleur = false;
                                    foreach (var manif in festival.Id_Manifestations.OrderBy(m => m.Id_SessionNavigation?.date_))
                                    {
                                        var bgColor = alternateCouleur ? "#F5F5F5" : "#FFFFFF";
                                        var horaire = "";
                                        if (manif.Id_SessionNavigation?.heure_debut != null && manif.Id_SessionNavigation?.heure_fin != null)
                                        {
                                            horaire = $"{manif.Id_SessionNavigation.heure_debut:hh\\:mm} - {manif.Id_SessionNavigation.heure_fin:hh\\:mm}";
                                        }

                                        table.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(manif.titre ?? "Sans titre").FontSize(8);
                                        table.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(manif.Id_SessionNavigation?.date_?.ToString("dd/MM/yyyy") ?? "").FontSize(8);
                                        table.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(horaire).FontSize(8);
                                        table.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(manif.Id_SessionNavigation?.Id_LieuNavigation?.nom_lieu ?? "Non défini").FontSize(8);
                                        table.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(GetTypeManif(manif)).FontSize(8);
                                        table.Cell().Background(bgColor).BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text((manif.jauge_max ?? 0).ToString()).FontSize(8);

                                        alternateCouleur = !alternateCouleur;
                                    }
                                });
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text($"Document généré le {DateTime.Now:dd/MM/yyyy à HH:mm}")
                        .FontSize(8)
                        .FontColor(Colors.Grey.Medium);
                });
            }).GeneratePdf(outputPath);
        }

        private void AjouterLigneInfo(TableDescriptor table, string label, string valeur)
        {
            table.Cell().Background("#E8F0F5").BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(label).Bold().AlignRight();
            table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(valeur);
        }

        /// <summary>
        /// Style 
        /// </summary>
        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);

            using (var brush = new SolidBrush(System.Drawing.Color.FromArgb(76, 120, 146)))
            using (var path = new System.Drawing.Drawing2D.GraphicsPath())
            {
                int radius = 15;
                var rect = new Rectangle(25, 125, 220, 104);

                path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
                path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
                path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);

                path.CloseFigure();

                pe.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                pe.Graphics.FillPath(brush, path);
            }
        }

    }
}
