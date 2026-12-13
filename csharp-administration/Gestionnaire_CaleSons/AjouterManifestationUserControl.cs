using Gestionnaire_CaleSons.Data;
using Gestionnaire_CaleSons.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace Gestionnaire_CaleSons
{
    public partial class AjouterManifestationUserControl : UserControl
    {
        private int _festivalId;
        private int? _manifestationId;
        public event Action DemandeRetour;

        // Panels pour les champs spécifiques
        private Panel panelConcert;
        private Panel panelAtelier;
        private Panel panelExposition;
        private Panel panelConference;

        // Contrôles spécifiques CONCERT
        private DateTimePicker dtpDureeConcert;
        private CheckedListBox clbArtisteConcert;

        // Contrôles spécifiques ATELIER
        private CheckedListBox clbAnimateurs;

        // Contrôles spécifiques EXPOSITION
        private TextBox txtTypeExpo;
        private TextBox txtThemeExpo;
        private CheckedListBox clbArtisteExpo;

        // Contrôles spécifiques CONFERENCE
        private TextBox txtProblematique;
        private CheckedListBox clbIntervenants;

        // Combobox pour choisir le type
        private ComboBox cbTypeManifestation;


        public AjouterManifestationUserControl(int festivalId, int? manifestationId = null)
        {
            InitializeComponent();
            _festivalId = festivalId;
            _manifestationId = manifestationId;

            InitialiserComposantsSupplementaires();
            ChargerLieux();

            if (_manifestationId.HasValue)
                ChargerManifestation();
        }

        private void InitialiserComposantsSupplementaires()
        {
            // ==========================================
            // COMBOBOX TYPE DE MANIFESTATION
            // ==========================================
            var lblType = new Label
            {
                Text = "Type de manifestation :",
                Location = new System.Drawing.Point(13, 100),
                AutoSize = true,
                Font = new Font("Segoe UI", 13F)
            };

            cbTypeManifestation = new ComboBox
            {
                Location = new System.Drawing.Point(220, 105),
                Width = 200,
                Height = 25,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cbTypeManifestation.Items.AddRange(new[] { "Concert", "Atelier", "Exposition", "Conférence" });
            cbTypeManifestation.SelectedIndex = 0;
            cbTypeManifestation.SelectedIndexChanged += cbTypeManifestation_SelectedIndexChanged;

            this.Controls.Add(lblType);
            this.Controls.Add(cbTypeManifestation);

            // ==========================================
            // PANELS SPÉCIFIQUES
            // ==========================================
            int panelTop = 400; // Position après les champs de base

            // Panel Concert
            panelConcert = CreerPanelConcert(panelTop);
            panelAtelier = CreerPanelAtelier(panelTop);
            panelExposition = CreerPanelExposition(panelTop);
            panelConference = CreerPanelConference(panelTop);

            this.Controls.Add(panelConcert);
            this.Controls.Add(panelAtelier);
            this.Controls.Add(panelExposition);
            this.Controls.Add(panelConference);

            AfficherPanelSelonType();
        }

        private Panel CreerPanelConcert(int top)
        {
            var panel = new Panel
            {
                Location = new System.Drawing.Point(20, top),
                Size = new System.Drawing.Size(600, 200),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitre = new Label
            {
                Text = "=== CONCERT ===",
                Location = new System.Drawing.Point(10, 10),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold),
                AutoSize = true
            };

            var lblDuree = new Label
            {
                Text = "Durée :",
                Location = new System.Drawing.Point(10, 40),
                AutoSize = true
            };

            dtpDureeConcert = new DateTimePicker
            {
                Location = new System.Drawing.Point(150, 37),
                Width = 200,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };

            var lblArtistes = new Label
            {
                Text = "Artistes :",
                Location = new System.Drawing.Point(10, 70),
                AutoSize = true
            };

            clbArtisteConcert = new CheckedListBox
            {
                Location = new System.Drawing.Point(150, 70),
                Size = new System.Drawing.Size(400, 100)
            };

            panel.Controls.AddRange(new Control[] { lblTitre, lblDuree, dtpDureeConcert, lblArtistes, clbArtisteConcert });
            ChargerArtistes(clbArtisteConcert);

            return panel;
        }

        private Panel CreerPanelAtelier(int top)
        {
            var panel = new Panel
            {
                Location = new System.Drawing.Point(20, top),
                Size = new System.Drawing.Size(600, 200),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitre = new Label
            {
                Text = "=== ATELIER ===",
                Location = new System.Drawing.Point(10, 10),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold),
                AutoSize = true
            };

            var lblAnimateurs = new Label
            {
                Text = "Animateurs :",
                Location = new System.Drawing.Point(10, 40),
                AutoSize = true
            };

            clbAnimateurs = new CheckedListBox
            {
                Location = new System.Drawing.Point(150, 40),
                Size = new System.Drawing.Size(400, 140)
            };

            panel.Controls.AddRange(new Control[] { lblTitre, lblAnimateurs, clbAnimateurs });
            ChargerAnimateurs();

            return panel;
        }

        private Panel CreerPanelExposition(int top)
        {
            var panel = new Panel
            {
                Location = new System.Drawing.Point(20, top),
                Size = new System.Drawing.Size(600, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitre = new Label
            {
                Text = "=== EXPOSITION ===",
                Location = new System.Drawing.Point(10, 10),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold),
                AutoSize = true
            };

            var lblType = new Label
            {
                Text = "Type d'expo :",
                Location = new System.Drawing.Point(10, 40),
                AutoSize = true
            };

            txtTypeExpo = new TextBox
            {
                Location = new System.Drawing.Point(150, 37),
                Width = 300
            };

            var lblTheme = new Label
            {
                Text = "Thème :",
                Location = new System.Drawing.Point(10, 70),
                AutoSize = true
            };

            txtThemeExpo = new TextBox
            {
                Location = new System.Drawing.Point(150, 67),
                Width = 300
            };

            var lblArtistes = new Label
            {
                Text = "Artistes :",
                Location = new System.Drawing.Point(10, 100),
                AutoSize = true
            };

            clbArtisteExpo = new CheckedListBox
            {
                Location = new System.Drawing.Point(150, 100),
                Size = new System.Drawing.Size(400, 120)
            };

            panel.Controls.AddRange(new Control[] { lblTitre, lblType, txtTypeExpo, lblTheme, txtThemeExpo, lblArtistes, clbArtisteExpo });
            ChargerArtistes(clbArtisteExpo);

            return panel;
        }

        private Panel CreerPanelConference(int top)
        {
            var panel = new Panel
            {
                Location = new System.Drawing.Point(20, top),
                Size = new System.Drawing.Size(600, 200),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitre = new Label
            {
                Text = "=== CONFÉRENCE ===",
                Location = new System.Drawing.Point(10, 10),
                Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold),
                AutoSize = true
            };

            var lblProb = new Label
            {
                Text = "Problématique :",
                Location = new System.Drawing.Point(10, 40),
                AutoSize = true
            };

            txtProblematique = new TextBox
            {
                Location = new System.Drawing.Point(150, 37),
                Width = 400,
                Height = 60,
                Multiline = true
            };

            var lblInterv = new Label
            {
                Text = "Intervenants :",
                Location = new System.Drawing.Point(10, 110),
                AutoSize = true
            };

            clbIntervenants = new CheckedListBox
            {
                Location = new System.Drawing.Point(150, 110),
                Size = new System.Drawing.Size(400, 70)
            };

            panel.Controls.AddRange(new Control[] { lblTitre, lblProb, txtProblematique, lblInterv, clbIntervenants });
            ChargerIntervenants();

            return panel;
        }

        private void AfficherPanelSelonType()
        {
            panelConcert.Visible = false;
            panelAtelier.Visible = false;
            panelExposition.Visible = false;
            panelConference.Visible = false;

            switch (cbTypeManifestation.SelectedItem?.ToString())
            {
                case "Concert":
                    panelConcert.Visible = true;
                    break;
                case "Atelier":
                    panelAtelier.Visible = true;
                    break;
                case "Exposition":
                    panelExposition.Visible = true;
                    break;
                case "Conférence":
                    panelConference.Visible = true;
                    break;
            }
        }

        private void ChargerArtistes(CheckedListBox clb)
        {
            using (var context = new AppDbContext())
            {
                var artistes = context.Artistes
                    .Include(a => a.Id_PersonneNavigation)
                    .Select(a => new
                    {
                        a.Id_Personne,
                        Libelle = a.Id_PersonneNavigation.nom + " " + a.Id_PersonneNavigation.prenom + " (" + a.domaine + ")"
                    })
                    .ToList();

                clb.DataSource = artistes;
                clb.DisplayMember = "Libelle";
                clb.ValueMember = "Id_Personne";
            }
        }

        private void ChargerAnimateurs()
        {
            using (var context = new AppDbContext())
            {
                var animateurs = context.Animateurs
                    .Include(a => a.Id_PersonneNavigation)
                    .Select(a => new
                    {
                        a.Id_Personne,
                        Libelle = a.Id_PersonneNavigation.nom + " " + a.Id_PersonneNavigation.prenom + " (" + a.domaine + ")"
                    })
                    .ToList();

                clbAnimateurs.DataSource = animateurs;
                clbAnimateurs.DisplayMember = "Libelle";
                clbAnimateurs.ValueMember = "Id_Personne";
            }
        }

        private void ChargerIntervenants()
        {
            using (var context = new AppDbContext())
            {
                var intervenants = context.Intervenants
                    .Include(i => i.Id_PersonneNavigation)
                    .Select(i => new
                    {
                        i.Id_Personne,
                        Libelle = i.Id_PersonneNavigation.nom + " " + i.Id_PersonneNavigation.prenom + " (" + i.specialite + ")"
                    })
                    .ToList();

                clbIntervenants.DataSource = intervenants;
                clbIntervenants.DisplayMember = "Libelle";
                clbIntervenants.ValueMember = "Id_Personne";
            }
        }

        private void ChargerManifestation()
        {
            using (var context = new AppDbContext())
            {
                var manifestation = context.Manifestations
                    .Include(m => m.Id_SessionNavigation)
                    .FirstOrDefault(m => m.Id_Manifestation == _manifestationId.Value);

                if (manifestation == null) return;

                // Champs de base
                txtTitre.Text = manifestation.titre;
                txtResume.Text = manifestation.resume;
                txtPublic.Text = manifestation.public_vise;
                nudJauge.Value = manifestation.jauge_max ?? 0;
                chkPayante.Checked = manifestation.est_payante ?? false;
                nudPrix.Value = manifestation.prix ?? 0;

                this.lblTitrePage.Text = "Modifier une manifestation";

                // Session
                if (manifestation.Id_SessionNavigation != null)
                {
                    var session = manifestation.Id_SessionNavigation;
                    dtpDate.Value = session.date_?.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today;
                    dtpHeureDebut.Value = DateTime.Today + (session.heure_debut ?? TimeOnly.MinValue).ToTimeSpan();
                    dtpHeureFin.Value = DateTime.Today + (session.heure_fin ?? TimeOnly.MinValue).ToTimeSpan();
                    cbLieu.SelectedValue = session.Id_Lieu;
                }

                // Déterminer le type et charger les données spécifiques
                var concert = context.Concerts
                    .Include(c => c.Id_Personnes)
                    .FirstOrDefault(c => c.Id_Manifestation == _manifestationId.Value);

                var atelier = context.Ateliers
                    .Include(a => a.Id_Personnes)
                    .FirstOrDefault(a => a.Id_Manifestation == _manifestationId.Value);

                var exposition = context.Expositions
                    .Include(e => e.Id_Personnes)
                    .FirstOrDefault(e => e.Id_Manifestation == _manifestationId.Value);

                var conference = context.Conferences
                    .Include(c => c.Id_Personnes)
                    .FirstOrDefault(c => c.Id_Manifestation == _manifestationId.Value);

                if (concert != null)
                {
                    cbTypeManifestation.SelectedItem = "Concert";
                    dtpDureeConcert.Value = DateTime.Today + (concert.duree ?? TimeOnly.MinValue).ToTimeSpan();

                    foreach (var artiste in concert.Id_Personnes)
                    {
                        for (int i = 0; i < clbArtisteConcert.Items.Count; i++)
                        {
                            dynamic item = clbArtisteConcert.Items[i];
                            if (item.Id_Personne == artiste.Id_Personne)
                                clbArtisteConcert.SetItemChecked(i, true);
                        }
                    }
                }
                else if (atelier != null)
                {
                    cbTypeManifestation.SelectedItem = "Atelier";

                    foreach (var animateur in atelier.Id_Personnes)
                    {
                        for (int i = 0; i < clbAnimateurs.Items.Count; i++)
                        {
                            dynamic item = clbAnimateurs.Items[i];
                            if (item.Id_Personne == animateur.Id_Personne)
                                clbAnimateurs.SetItemChecked(i, true);
                        }
                    }
                }
                else if (exposition != null)
                {
                    cbTypeManifestation.SelectedItem = "Exposition";
                    txtTypeExpo.Text = exposition.type_expo;
                    txtThemeExpo.Text = exposition.theme_expo;

                    foreach (var artiste in exposition.Id_Personnes)
                    {
                        for (int i = 0; i < clbArtisteExpo.Items.Count; i++)
                        {
                            dynamic item = clbArtisteExpo.Items[i];
                            if (item.Id_Personne == artiste.Id_Personne)
                                clbArtisteExpo.SetItemChecked(i, true);
                        }
                    }
                }
                else if (conference != null)
                {
                    cbTypeManifestation.SelectedItem = "Conférence";
                    txtProblematique.Text = conference.problematique_debat;

                    foreach (var intervenant in conference.Id_Personnes)
                    {
                        for (int i = 0; i < clbIntervenants.Items.Count; i++)
                        {
                            dynamic item = clbIntervenants.Items[i];
                            if (item.Id_Personne == intervenant.Id_Personne)
                                clbIntervenants.SetItemChecked(i, true);
                        }
                    }
                }
            }

            cbTypeManifestation.Enabled = false; // Empêcher de changer le type en modification
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            using (var context = new AppDbContext())
            {
                Manifestation manifestation;
                Session session;

                // =====================
                // AJOUT ou MODIFICATION
                // =====================

                if (_manifestationId.HasValue)
                {
                    // ✏️ MODIFICATION
                    manifestation = context.Manifestations
                        .Include(m => m.Id_SessionNavigation)
                        .FirstOrDefault(m => m.Id_Manifestation == _manifestationId.Value);

                    if (manifestation == null)
                    {
                        MessageBox.Show("Manifestation introuvable");
                        return;
                    }

                    session = manifestation.Id_SessionNavigation ?? new Session();
                }
                else
                {
                    // ➕ AJOUT
                    manifestation = new Manifestation();
                    session = new Session();

                    var festival = context.Festivals
                        .Include(f => f.Id_Manifestations)
                        .FirstOrDefault(f => f.Id_Festival == _festivalId);

                    if (festival == null)
                    {
                        MessageBox.Show("Festival introuvable");
                        return;
                    }

                    festival.Id_Manifestations.Add(manifestation);
                }

                // =====================
                // REMPLISSAGE SESSION
                // =====================

                session.date_ = DateOnly.FromDateTime(dtpDate.Value);
                session.heure_debut = TimeOnly.FromDateTime(dtpHeureDebut.Value);
                session.heure_fin = TimeOnly.FromDateTime(dtpHeureFin.Value);
                session.Id_Lieu = (int)cbLieu.SelectedValue;

                if (session.Id_Session == 0)
                {
                    context.Sessions.Add(session);
                }

                manifestation.Id_SessionNavigation = session;

                // =====================
                // REMPLISSAGE MANIFESTATION
                // =====================

                manifestation.titre = txtTitre.Text;
                manifestation.resume = txtResume.Text;
                manifestation.public_vise = txtPublic.Text;
                manifestation.jauge_max = (int?)nudJauge.Value;
                manifestation.est_payante = chkPayante.Checked;
                manifestation.prix = chkPayante.Checked ? nudPrix.Value : 0;

                // =====================
                // SAUVEGARDE DE BASE
                // =====================

                context.SaveChanges();

                // =====================
                // CRÉATION DU TYPE SPÉCIALISÉ
                // =====================

                string typeSelectionne = cbTypeManifestation.SelectedItem?.ToString();

                switch (typeSelectionne)
                {
                    case "Concert":
                        EnregistrerConcert(context, manifestation.Id_Manifestation);
                        break;
                    case "Atelier":
                        EnregistrerAtelier(context, manifestation.Id_Manifestation);
                        break;
                    case "Exposition":
                        EnregistrerExposition(context, manifestation.Id_Manifestation);
                        break;
                    case "Conférence":
                        EnregistrerConference(context, manifestation.Id_Manifestation);
                        break;
                }

                context.SaveChanges();
            }

            MessageBox.Show("Manifestation enregistrée");
            DemandeRetour?.Invoke();
        }

        private void EnregistrerConcert(AppDbContext context, int manifestationId)
        {
            var concert = context.Concerts
                .Include(c => c.Id_Personnes)
                .FirstOrDefault(c => c.Id_Manifestation == manifestationId);

            if (concert == null)
            {
                concert = new Concert { Id_Manifestation = manifestationId };
                context.Concerts.Add(concert);
            }
            else
            {
                concert.Id_Personnes.Clear();
            }

            concert.duree = TimeOnly.FromDateTime(dtpDureeConcert.Value);

            foreach (var item in clbArtisteConcert.CheckedItems)
            {
                int artisteId = (int)((dynamic)item).Id_Personne;
                var artiste = context.Artistes.Find(artisteId);
                if (artiste != null)
                    concert.Id_Personnes.Add(artiste);
            }
        }

        private void EnregistrerAtelier(AppDbContext context, int manifestationId)
        {
            var atelier = context.Ateliers
                .Include(a => a.Id_Personnes)
                .FirstOrDefault(a => a.Id_Manifestation == manifestationId);

            if (atelier == null)
            {
                atelier = new Atelier { Id_Manifestation = manifestationId };
                context.Ateliers.Add(atelier);
            }
            else
            {
                atelier.Id_Personnes.Clear();
            }

            foreach (var item in clbAnimateurs.CheckedItems)
            {
                int animateurId = (int)((dynamic)item).Id_Personne;
                var animateur = context.Animateurs.Find(animateurId);
                if (animateur != null)
                    atelier.Id_Personnes.Add(animateur);
            }
        }

        private void EnregistrerExposition(AppDbContext context, int manifestationId)
        {
            var exposition = context.Expositions
                .Include(e => e.Id_Personnes)
                .FirstOrDefault(e => e.Id_Manifestation == manifestationId);

            if (exposition == null)
            {
                exposition = new Exposition { Id_Manifestation = manifestationId };
                context.Expositions.Add(exposition);
            }
            else
            {
                exposition.Id_Personnes.Clear();
            }

            exposition.type_expo = txtTypeExpo.Text;
            exposition.theme_expo = txtThemeExpo.Text;

            foreach (var item in clbArtisteExpo.CheckedItems)
            {
                int artisteId = (int)((dynamic)item).Id_Personne;
                var artiste = context.Artistes.Find(artisteId);
                if (artiste != null)
                    exposition.Id_Personnes.Add(artiste);
            }
        }


        private void EnregistrerConference(AppDbContext context, int manifestationId)
        {
            var conference = context.Conferences
                .Include(c => c.Id_Personnes)
                .FirstOrDefault(c => c.Id_Manifestation == manifestationId);

            if (conference == null)
            {
                conference = new Conference { Id_Manifestation = manifestationId };
                context.Conferences.Add(conference);
            }
            else
            {
                conference.Id_Personnes.Clear();
            }

            conference.problematique_debat = txtProblematique.Text;

            foreach (var item in clbIntervenants.CheckedItems)
            {
                int intervenantId = (int)((dynamic)item).Id_Personne;
                var intervenant = context.Intervenants.Find(intervenantId);
                if (intervenant != null)
                    conference.Id_Personnes.Add(intervenant);
            }
        }


        private void ChargerLieux()
        {
            using (var context = new AppDbContext())
            {
                var lieux = context.Lieus
                    .Select(l => new
                    {
                        l.Id_Lieu,
                        Libelle = l.nom_lieu + " (" + l.adresse + ")"
                    })
                    .ToList();

                cbLieu.DataSource = lieux;
                cbLieu.DisplayMember = "Libelle";
                cbLieu.ValueMember = "Id_Lieu";
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DemandeRetour?.Invoke();
        }

        private void cbTypeManifestation_SelectedIndexChanged(object sender, EventArgs e)
        {
            AfficherPanelSelonType();
        }

        private void AjouterManifestationUserControl_Load(object sender, EventArgs e)
        {

        }
    }
}
