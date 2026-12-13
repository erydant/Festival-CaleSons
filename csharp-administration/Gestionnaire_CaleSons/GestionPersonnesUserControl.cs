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

namespace Gestionnaire_CaleSons
{
    public partial class GestionPersonnesUserControl : UserControl
    {
        private int? personneIdEnCours = null;

        // Panels pour les champs spécifiques
        private Panel panelArtiste;
        private Panel panelAnimateur;
        private Panel panelIntervenant;

        // Contrôles spécifiques ARTISTE
        private TextBox txtDomaineArtiste;
        private TextBox txtUrlFacebook;
        private TextBox txtUrlSiteWeb;

        // Contrôles spécifiques ANIMATEUR
        private TextBox txtDomaineAnimateur;
        private NumericUpDown nudExperience;

        // Contrôles spécifiques INTERVENANT
        private TextBox txtSpecialite;
        private TextBox txtOrganisme;

        // Contrôles de base
        private ComboBox cbTypePersonne;
        private ComboBox cbFiltreType;


        public GestionPersonnesUserControl()
        {
            InitializeComponent();
            InitialiserComposantsSupplementaires();
            ChargerDonneesPersonnes();
            panelEditionPersonne.Visible = false;
        }

        private void InitialiserComposantsSupplementaires()
        {
            // ==========================================
            // FILTRE PAR TYPE (en haut du DataGridView)
            // ==========================================
            var lblFiltre = new Label
            {
                Text = "Filtrer par type :",
                Location = new Point(289, 93),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F)
            };

            cbFiltreType = new ComboBox
            {
                Location = new Point(398, 92),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cbFiltreType.Items.AddRange(new[] { "Tous", "Artiste", "Animateur", "Intervenant" });
            cbFiltreType.SelectedIndex = 0;
            cbFiltreType.SelectedIndexChanged += CbFiltreType_SelectedIndexChanged;

            this.Controls.Add(lblFiltre);
            this.Controls.Add(cbFiltreType);

            // DataGridView :
            dataGridViewPersonnes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPersonnes.MultiSelect = false;

            // ==========================================
            // TYPE DANS LE PANEL D'ÉDITION
            // ==========================================
            // Supposons que le panel d'édition commence à Y=300
            var lblType = new Label
            {
                Text = "Type :",
                Location = new Point(20, 60),
                AutoSize = true,
                Parent = panelEditionPersonne
            };

            cbTypePersonne = new ComboBox
            {
                Location = new Point(17, 198),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Parent = panelEditionPersonne
            };
            cbTypePersonne.Items.AddRange(new[] { "Artiste", "Animateur", "Intervenant" });
            cbTypePersonne.SelectedIndex = 0;
            cbTypePersonne.SelectedIndexChanged += CbTypePersonne_SelectedIndexChanged;

            // ==========================================
            // PANELS SPÉCIFIQUES
            // ==========================================
            int panelTop = 250; // Position dans le panel d'édition

            panelArtiste = CreerPanelArtiste(panelTop);
            panelAnimateur = CreerPanelAnimateur(panelTop);
            panelIntervenant = CreerPanelIntervenant(panelTop);

            panelEditionPersonne.Controls.Add(panelArtiste);
            panelEditionPersonne.Controls.Add(panelAnimateur);
            panelEditionPersonne.Controls.Add(panelIntervenant);

            AfficherPanelSelonType();
        }


        private Panel CreerPanelArtiste(int top)
        {
            var panel = new Panel
            {
                Location = new Point(20, top),
                Size = new Size(500, 180),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitre = new Label
            {
                Text = "=== ARTISTE ===",
                Location = new Point(10, 10),
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true
            };

            var lblDomaine = new Label
            {
                Text = "Domaine :",
                Location = new Point(10, 40),
                AutoSize = true
            };

            txtDomaineArtiste = new TextBox
            {
                Location = new Point(130, 37),
                Width = 300
            };

            var lblFacebook = new Label
            {
                Text = "URL Facebook :",
                Location = new Point(10, 70),
                AutoSize = true
            };

            txtUrlFacebook = new TextBox
            {
                Location = new Point(130, 67),
                Width = 300
            };

            var lblSite = new Label
            {
                Text = "URL Site Web :",
                Location = new Point(10, 100),
                AutoSize = true
            };

            txtUrlSiteWeb = new TextBox
            {
                Location = new Point(130, 97),
                Width = 300
            };

            panel.Controls.AddRange(new Control[] {
                lblTitre, lblDomaine, txtDomaineArtiste,
                lblFacebook, txtUrlFacebook, lblSite, txtUrlSiteWeb
            });

            return panel;
        }

        private Panel CreerPanelAnimateur(int top)
        {
            var panel = new Panel
            {
                Location = new Point(20, top),
                Size = new Size(500, 120),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitre = new Label
            {
                Text = "=== ANIMATEUR ===",
                Location = new Point(10, 10),
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true
            };

            var lblDomaine = new Label
            {
                Text = "Domaine :",
                Location = new Point(10, 40),
                AutoSize = true
            };

            txtDomaineAnimateur = new TextBox
            {
                Location = new Point(130, 37),
                Width = 300
            };

            var lblExperience = new Label
            {
                Text = "Expérience (ans) :",
                Location = new Point(10, 70),
                AutoSize = true
            };

            nudExperience = new NumericUpDown
            {
                Location = new Point(130, 67),
                Width = 100,
                Minimum = 0,
                Maximum = 50
            };

            panel.Controls.AddRange(new Control[] {
                lblTitre, lblDomaine, txtDomaineAnimateur,
                lblExperience, nudExperience
            });

            return panel;
        }

        private Panel CreerPanelIntervenant(int top)
        {
            var panel = new Panel
            {
                Location = new Point(20, top),
                Size = new Size(500, 120),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblTitre = new Label
            {
                Text = "=== INTERVENANT ===",
                Location = new Point(10, 10),
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true
            };

            var lblSpecialite = new Label
            {
                Text = "Spécialité :",
                Location = new Point(10, 40),
                AutoSize = true
            };

            txtSpecialite = new TextBox
            {
                Location = new Point(130, 37),
                Width = 300
            };

            var lblOrganisme = new Label
            {
                Text = "Organisme :",
                Location = new Point(10, 70),
                AutoSize = true
            };

            txtOrganisme = new TextBox
            {
                Location = new Point(130, 67),
                Width = 300
            };

            panel.Controls.AddRange(new Control[] {
                lblTitre, lblSpecialite, txtSpecialite,
                lblOrganisme, txtOrganisme
            });

            return panel;
        }

        private void CbTypePersonne_SelectedIndexChanged(object sender, EventArgs e)
        {
            AfficherPanelSelonType();
        }

        private void AfficherPanelSelonType()
        {
            panelArtiste.Visible = false;
            panelAnimateur.Visible = false;
            panelIntervenant.Visible = false;

            switch (cbTypePersonne.SelectedItem?.ToString())
            {
                case "Artiste":
                    panelArtiste.Visible = true;
                    break;
                case "Animateur":
                    panelAnimateur.Visible = true;
                    break;
                case "Intervenant":
                    panelIntervenant.Visible = true;
                    break;
            }
        }

        private void CbFiltreType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChargerDonneesPersonnes();
        }

        private void ChargerDonneesPersonnes()
        {
            using (var context = new AppDbContext())
            {
                string filtre = cbFiltreType?.SelectedItem?.ToString() ?? "Tous";

                var personnes = context.Personnes
                    .Include(p => p.Artiste)
                    .Include(p => p.Animateur)
                    .Include(p => p.Intervenant)
                    .Select(p => new
                    {
                        ID = p.Id_Personne,
                        Type = p.Artiste != null ? "Artiste" :
                               p.Animateur != null ? "Animateur" :
                               p.Intervenant != null ? "Intervenant" : "Non défini",
                        Nom = p.nom,
                        Prénom = p.prenom,
                        Email = p.email,
                        Téléphone = p.telephone,
                        Spécialité = p.Artiste != null ? p.Artiste.domaine :
                                     p.Animateur != null ? p.Animateur.domaine :
                                     p.Intervenant != null ? p.Intervenant.specialite : ""
                    })
                    .ToList();

                // Appliquer le filtre
                if (filtre != "Tous")
                {
                    personnes = personnes.Where(p => p.Type == filtre).ToList();
                }

                dataGridViewPersonnes.DataSource = personnes;

                dataGridViewPersonnes.Columns["ID"].Visible = false;

                dataGridViewPersonnes.Columns["Type"].Width = 90;
                dataGridViewPersonnes.Columns["Nom"].Width = 100;
                dataGridViewPersonnes.Columns["Prénom"].Width = 100;
                dataGridViewPersonnes.Columns["Email"].Width = 180;
                dataGridViewPersonnes.Columns["Téléphone"].Width = 100;
                dataGridViewPersonnes.Columns["Spécialité"].Width = 180;

                // Colorer selon le type
                ColorerSelonType();

                // Mettre à jour le label de comptage
                lblNBPersonnes.Text = $"Personnes : {personnes.Count} | " +
                                      $"Artistes : {personnes.Count(p => p.Type == "Artiste")} | " +
                                      $"Animateurs : {personnes.Count(p => p.Type == "Animateur")} | " +
                                      $"Intervenants : {personnes.Count(p => p.Type == "Intervenant")}";
            }
        }

        private void ColorerSelonType()
        {
            foreach (DataGridViewRow row in dataGridViewPersonnes.Rows)
            {
                if (row.Cells["Type"].Value != null)
                {
                    string type = row.Cells["Type"].Value.ToString();

                    switch (type)
                    {
                        case "Artiste":
                            row.DefaultCellStyle.BackColor = Color.LightCoral;
                            break;
                        case "Animateur":
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                            break;
                        case "Intervenant":
                            row.DefaultCellStyle.BackColor = Color.LightSkyBlue;
                            break;
                        default:
                            row.DefaultCellStyle.BackColor = Color.LightGray;
                            break;
                    }
                }
            }
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            personneIdEnCours = null;
            ViderChamps();
            panelEditionPersonne.Visible = true;
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            if (dataGridViewPersonnes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez une personne à modifier");
                return;
            }

            int idPersonne = Convert.ToInt32(
                dataGridViewPersonnes.SelectedRows[0].Cells["ID"].Value);

            using (var context = new AppDbContext())
            {
                var personne = context.Personnes
                    .Include(p => p.Artiste)
                    .Include(p => p.Animateur)
                    .Include(p => p.Intervenant)
                    .FirstOrDefault(p => p.Id_Personne == idPersonne);

                if (personne == null)
                    return;

                personneIdEnCours = personne.Id_Personne;

                // Champs de base
                txtNom.Text = personne.nom;
                txtPrenom.Text = personne.prenom;
                txtEmail.Text = personne.email;
                txtTelephone.Text = personne.telephone;

                // Déterminer le type et charger les données spécifiques
                if (personne.Artiste != null)
                {
                    cbTypePersonne.SelectedItem = "Artiste";
                    txtDomaineArtiste.Text = personne.Artiste.domaine;
                    txtUrlFacebook.Text = personne.Artiste.url_facebook;
                    txtUrlSiteWeb.Text = personne.Artiste.url_site_web;
                }
                else if (personne.Animateur != null)
                {
                    cbTypePersonne.SelectedItem = "Animateur";
                    txtDomaineAnimateur.Text = personne.Animateur.domaine;
                    nudExperience.Value = personne.Animateur.experience ?? 0;
                }
                else if (personne.Intervenant != null)
                {
                    cbTypePersonne.SelectedItem = "Intervenant";
                    txtSpecialite.Text = personne.Intervenant.specialite;
                    txtOrganisme.Text = personne.Intervenant.organisme;
                }

                panelEditionPersonne.Visible = true;
            }

            cbTypePersonne.Enabled = false; // Empêcher de changer le type en modification
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Le nom et le prénom sont obligatoires");
                return;
            }

            using (var context = new AppDbContext())
            {
                Personne personne;

                if (personneIdEnCours.HasValue)
                {
                    // ✏️ MODIFICATION
                    personne = context.Personnes
                        .Include(p => p.Artiste)
                        .Include(p => p.Animateur)
                        .Include(p => p.Intervenant)
                        .FirstOrDefault(p => p.Id_Personne == personneIdEnCours.Value);

                    if (personne == null)
                    {
                        MessageBox.Show("Personne introuvable");
                        return;
                    }
                }
                else
                {
                    // ➕ AJOUT
                    personne = new Personne();
                    context.Personnes.Add(personne);
                }

                // Remplissage des champs de base
                personne.nom = txtNom.Text;
                personne.prenom = txtPrenom.Text;
                personne.email = txtEmail.Text;
                personne.telephone = txtTelephone.Text;

                // Sauvegarde de base pour obtenir l'ID
                context.SaveChanges();

                // Création/Modification du type spécialisé
                string typeSelectionne = cbTypePersonne.SelectedItem?.ToString();

                switch (typeSelectionne)
                {
                    case "Artiste":
                        EnregistrerArtiste(context, personne.Id_Personne);
                        break;
                    case "Animateur":
                        EnregistrerAnimateur(context, personne.Id_Personne);
                        break;
                    case "Intervenant":
                        EnregistrerIntervenant(context, personne.Id_Personne);
                        break;
                }

                context.SaveChanges();
            }

            MessageBox.Show("Personne enregistrée");
            ChargerDonneesPersonnes();
            panelEditionPersonne.Visible = false;
            cbTypePersonne.Enabled = true;
        }

        private void EnregistrerArtiste(AppDbContext context, int personneId)
        {
            var artiste = context.Artistes.Find(personneId);

            if (artiste == null)
            {
                artiste = new Artiste { Id_Personne = personneId };
                context.Artistes.Add(artiste);
            }

            artiste.domaine = txtDomaineArtiste.Text;
            artiste.url_facebook = txtUrlFacebook.Text;
            artiste.url_site_web = txtUrlSiteWeb.Text;
        }

        private void EnregistrerAnimateur(AppDbContext context, int personneId)
        {
            var animateur = context.Animateurs.Find(personneId);

            if (animateur == null)
            {
                animateur = new Animateur { Id_Personne = personneId };
                context.Animateurs.Add(animateur);
            }

            animateur.domaine = txtDomaineAnimateur.Text;
            animateur.experience = (int?)nudExperience.Value;
        }

        private void EnregistrerIntervenant(AppDbContext context, int personneId)
        {
            var intervenant = context.Intervenants.Find(personneId);

            if (intervenant == null)
            {
                intervenant = new Intervenant { Id_Personne = personneId };
                context.Intervenants.Add(intervenant);
            }

            intervenant.specialite = txtSpecialite.Text;
            intervenant.organisme = txtOrganisme.Text;
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            if (dataGridViewPersonnes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez une personne");
                return;
            }

            int idPersonne = Convert.ToInt32(
                dataGridViewPersonnes.SelectedRows[0].Cells["ID"].Value);

            var confirm = MessageBox.Show(
                "Supprimer cette personne ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (var context = new AppDbContext())
            {
                var personne = context.Personnes.Find(idPersonne);
                if (personne == null) return;

                context.Personnes.Remove(personne);
                context.SaveChanges();
            }

            ChargerDonneesPersonnes();
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            panelEditionPersonne.Visible = false;
            cbTypePersonne.Enabled = true;
            ViderChamps();
        }

        private void ViderChamps()
        {
            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtTelephone.Clear();
            txtDomaineArtiste.Clear();
            txtUrlFacebook.Clear();
            txtUrlSiteWeb.Clear();
            txtDomaineAnimateur.Clear();
            nudExperience.Value = 0;
            txtSpecialite.Clear();
            txtOrganisme.Clear();
            cbTypePersonne.SelectedIndex = 0;
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerDonneesPersonnes();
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
    }
}
