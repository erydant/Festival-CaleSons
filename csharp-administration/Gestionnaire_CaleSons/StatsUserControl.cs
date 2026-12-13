using Gestionnaire_CaleSons.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Gestionnaire_CaleSons
{
    public partial class StatsUserControl : UserControl
    {
        private Chart chartFestivalsParAnnee;
        private Chart chartManifestationsParType;
        private Chart chartAvisParStatut;
        private Panel panelStats;
        public StatsUserControl()
        {
            InitializeComponent();

            InitialiserInterface();
            ChargerStatistiques();
        }

        private void InitialiserInterface()
        {
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.Dock = DockStyle.Fill;

            // Panel pour les cartes de stats rapides
            panelStats = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(this.Width - 40, 120),
                BackColor = Color.Transparent
            };
            this.Controls.Add(panelStats);

            // Graphique 1 : Festivals par année
            chartFestivalsParAnnee = new Chart
            {
                Location = new Point(20, 130),
                Size = new Size(500, 300),
                BackColor = Color.White
            };
            ConfigurerGraphique(chartFestivalsParAnnee, "Festivals par année");
            this.Controls.Add(chartFestivalsParAnnee);

            // Graphique 2 : Manifestations par type
            chartManifestationsParType = new Chart
            {
                Location = new Point(540, 130),
                Size = new Size(400, 300),
                BackColor = Color.White
            };
            ConfigurerGraphique(chartManifestationsParType, "Manifestations par type");
            this.Controls.Add(chartManifestationsParType);

            // Graphique 3 : Avis par statut
            chartAvisParStatut = new Chart
            {
                Location = new Point(20, 450),
                Size = new Size(500, 300),
                BackColor = Color.White
            };
            ConfigurerGraphique(chartAvisParStatut, "Avis par statut");
            this.Controls.Add(chartAvisParStatut);
        }

        private void ConfigurerGraphique(Chart chart, string titre)
        {
            chart.Titles.Add(titre);
            chart.Titles[0].Font = new Font("Segoe UI", 14, FontStyle.Bold);

            ChartArea area = new ChartArea();
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            chart.ChartAreas.Add(area);

            chart.Legends.Add(new Legend());
        }

        private void ChargerStatistiques()
        {
            using (var context = new AppDbContext())
            {
                // 📊 STATS RAPIDES (cartes en haut)
                AfficherCartesStats(context);

                // 📈 Festivals par année
                ChargerGraphiqueFestivalsParAnnee(context);

                // 🎭 Manifestations par type de public
                ChargerGraphiqueManifestations(context);

                // ⭐ Avis par statut
                ChargerGraphiqueAvis(context);
            }
        }

        private void AfficherCartesStats(AppDbContext context)
        {
            int totalFestivals = context.Festivals.Count();
            int totalManifestations = context.Manifestations.Count();
            int totalAvis = context.Avis.Count();
            decimal noteMoyenne = context.Avis.Any()
                ? (decimal)context.Avis.Average(a => a.note ?? 0)
                : 0;

            CreerCarte("Festivals", totalFestivals.ToString(), 0, Color.FromArgb(76, 120, 146));
            CreerCarte("Manifestations", totalManifestations.ToString(), 250, Color.FromArgb(100, 140, 160));
            CreerCarte("Avis", totalAvis.ToString(), 500, Color.FromArgb(120, 160, 180));
            CreerCarte("Note moyenne", noteMoyenne.ToString("0.0") + "/5", 750, Color.FromArgb(140, 180, 200));
        }

        private void CreerCarte(string titre, string valeur, int x, Color couleur)
        {
            Panel carte = new Panel
            {
                Location = new Point(x, 0),
                Size = new Size(200, 85),
                BackColor = couleur
            };

            Label lblTitre = new Label
            {
                Text = titre,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10),
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblValeur = new Label
            {
                Text = valeur,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 23, FontStyle.Bold),
                Location = new Point(10, 35),
                AutoSize = true
            };

            carte.Controls.Add(lblTitre);
            carte.Controls.Add(lblValeur);
            panelStats.Controls.Add(carte);
        }

        private void ChargerGraphiqueFestivalsParAnnee(AppDbContext context)
        {
            var data = context.Festivals
                .GroupBy(f => f.annee)
                .Select(g => new { Annee = g.Key, Nombre = g.Count() })
                .OrderBy(x => x.Annee)
                .ToList();

            Series series = new Series
            {
                Name = "Festivals",
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(76, 120, 146),
                BorderWidth = 2
            };

            foreach (var item in data)
            {
                series.Points.AddXY(item.Annee, item.Nombre);
            }

            chartFestivalsParAnnee.Series.Add(series);
        }

        private void ChargerGraphiqueManifestations(AppDbContext context)
        {
            var data = context.Manifestations
                .GroupBy(m => m.public_vise)
                .Select(g => new { Type = g.Key, Nombre = g.Count() })
                .ToList();

            Series series = new Series
            {
                Name = "Manifestations",
                ChartType = SeriesChartType.Pie,
                BorderWidth = 2
            };

            foreach (var item in data)
            {
                var point = series.Points.Add(item.Nombre);
                point.Label = $"{item.Type}\n({item.Nombre})";
                point.LegendText = item.Type;
            }

            chartManifestationsParType.Series.Add(series);
        }

        private void ChargerGraphiqueAvis(AppDbContext context)
        {
            var data = context.Avis
                .Include(a => a.statut_moderationNavigation)
                .GroupBy(a => a.statut_moderationNavigation.etat)
                .Select(g => new { Statut = g.Key, Nombre = g.Count() })
                .ToList();

            Series series = new Series
            {
                Name = "Avis",
                ChartType = SeriesChartType.Doughnut
            };

            var couleurs = new[] { Color.Orange, Color.Green,  Color.Red };
            int index = 0;

            foreach (var item in data)
            {
                var point = series.Points.Add(item.Nombre);
                point.Label = $"{item.Statut}\n{item.Nombre}";
                point.Color = couleurs[index % couleurs.Length];
                index++;
            }

            chartAvisParStatut.Series.Add(series);
        }
    }
}
