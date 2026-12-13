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
    public partial class GestionSponsorsUserControl : UserControl
    {
        private int? sponsorIdEnCours = null;
        private TabControl tabControl;

        public GestionSponsorsUserControl()
        {
            InitializeComponent();
            InitialiserOnglets();
            ChargerDonneesSponsors();
            ChargerDonneesNiveaux();
            panelEditionSponsor.Visible = false;
            panelEditionNiveau.Visible = false;
        }

        private void InitialiserOnglets()
        {
            // ==========================================
            // CRÉATION DES ONGLETS
            // ==========================================
            tabControl = new TabControl
            {
                Location = new Point(10, 10),
                Size = new Size(1380, 580),
                Dock = DockStyle.Fill
            };

            // Onglet 1 : Sponsors
            var tabSponsors = new TabPage("Sponsors");
            tabSponsors.Controls.Add(CreateSponsorTab());

            // Onglet 2 : Partenariats
            var tabPartenariats = new TabPage("Partenariats");
            tabPartenariats.Controls.Add(CreatePartenariatTab());

            // Onglet 3 : Niveaux
            var tabNiveaux = new TabPage("Niveaux de Partenariat");
            tabNiveaux.Controls.Add(CreateNiveauTab());

            tabControl.TabPages.Add(tabSponsors);
            tabControl.TabPages.Add(tabPartenariats);
            tabControl.TabPages.Add(tabNiveaux);

            this.Controls.Add(tabControl);
        }

        // ==========================================
        // ONGLET 1 : SPONSORS
        // ==========================================
        private Control CreateSponsorTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill };

            // DataGridView Sponsors
            dataGridViewSponsors.Location = new Point(20, 20);
            dataGridViewSponsors.Size = new Size(750, 400);
            panel.Controls.Add(dataGridViewSponsors);

            // Boutons
            var btnAjouter = new Button
            {
                Text = "Ajouter Sponsor",
                Location = new Point(20, 430),
                Size = new Size(120, 30)
            };
            btnAjouter.Click += BtnAjouterSponsor_Click;

            var btnModifier = new Button
            {
                Text = "Modifier",
                Location = new Point(150, 430),
                Size = new Size(100, 30)
            };
            btnModifier.Click += BtnModifierSponsor_Click;

            var btnSupprimer = new Button
            {
                Text = "Supprimer",
                Location = new Point(260, 430),
                Size = new Size(100, 30)
            };
            btnSupprimer.Click += BtnSupprimerSponsor_Click;

            var btnActualiser = new Button
            {
                Text = "Actualiser",
                Location = new Point(370, 430),
                Size = new Size(100, 30)
            };
            btnActualiser.Click += (s, e) => ChargerDonneesSponsors();

            // Label compteur
            lblNBSponsors.Location = new Point(20, 470);
            lblNBSponsors.AutoSize = true;

            panel.Controls.Add(btnAjouter);
            panel.Controls.Add(btnModifier);
            panel.Controls.Add(btnSupprimer);
            panel.Controls.Add(btnActualiser);
            panel.Controls.Add(lblNBSponsors);

            // Panel édition
            panelEditionSponsor.Location = new Point(800, 20);
            panelEditionSponsor.Size = new Size(550, 500);
            panel.Controls.Add(panelEditionSponsor);

            return panel;
        }

        // ==========================================
        // ONGLET 2 : PARTENARIATS
        // ==========================================
        private Control CreatePartenariatTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill };

            // Label titre
            var lblTitre = new Label
            {
                Text = "Gestion des Partenariats Festival ↔ Sponsor",
                Location = new Point(20, 20),
                Font = new Font("Arial", 12, FontStyle.Bold),
                AutoSize = true
            };

            // ComboBox Festival
            var lblFestival = new Label
            {
                Text = "Festival :",
                Location = new Point(20, 60),
                AutoSize = true
            };

            var cbFestival = new ComboBox
            {
                Name = "cbFestivalPartenariat",
                Location = new Point(100, 57),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            ChargerFestivals(cbFestival);
            cbFestival.SelectedIndexChanged += (s, e) => ChargerPartenariatsPourFestival(cbFestival, panel);

            // DataGridView Partenariats
            var dgvPartenariats = new DataGridView
            {
                Name = "dgvPartenariats",
                Location = new Point(20, 100),
                Size = new Size(750, 300),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            // Boutons
            var btnAjouterPart = new Button
            {
                Text = "Ajouter Partenariat",
                Location = new Point(20, 410),
                Size = new Size(150, 30)
            };
            btnAjouterPart.Click += (s, e) => AjouterPartenariat(cbFestival, panel);

            var btnSupprimerPart = new Button
            {
                Text = "Supprimer",
                Location = new Point(180, 410),
                Size = new Size(100, 30)
            };
            btnSupprimerPart.Click += (s, e) => SupprimerPartenariat(panel, cbFestival);

            var lblInfo = new Label
            {
                Name = "lblInfoPartenariat",
                Location = new Point(20, 450),
                AutoSize = true
            };

            panel.Controls.AddRange(new Control[] {
                lblTitre, lblFestival, cbFestival, dgvPartenariats,
                btnAjouterPart, btnSupprimerPart, lblInfo
            });

            return panel;
        }

        // ==========================================
        // ONGLET 3 : NIVEAUX
        // ==========================================
        private Control CreateNiveauTab()
        {
            var panel = new Panel { Dock = DockStyle.Fill };

            // DataGridView Niveaux
            dataGridViewNiveaux.Location = new Point(20, 20);
            dataGridViewNiveaux.Size = new Size(500, 300);
            panel.Controls.Add(dataGridViewNiveaux);

            // Boutons
            var btnAjouter = new Button
            {
                Text = "Ajouter Niveau",
                Location = new Point(20, 330),
                Size = new Size(120, 30)
            };
            btnAjouter.Click += BtnAjouterNiveau_Click;

            var btnModifier = new Button
            {
                Text = "Modifier",
                Location = new Point(150, 330),
                Size = new Size(100, 30)
            };
            btnModifier.Click += BtnModifierNiveau_Click;

            var btnSupprimer = new Button
            {
                Text = "Supprimer",
                Location = new Point(260, 330),
                Size = new Size(100, 30)
            };
            btnSupprimer.Click += BtnSupprimerNiveau_Click;

            panel.Controls.Add(btnAjouter);
            panel.Controls.Add(btnModifier);
            panel.Controls.Add(btnSupprimer);

            // Panel édition
            panelEditionNiveau.Location = new Point(550, 20);
            panelEditionNiveau.Size = new Size(400, 300);
            panel.Controls.Add(panelEditionNiveau);

            return panel;
        }

        // ==========================================
        // GESTION SPONSORS
        // ==========================================
        private void ChargerDonneesSponsors()
        {
            using (var context = new AppDbContext())
            {
                var sponsors = context.Sponsors
                    .Select(s => new
                    {
                        ID = s.Id_Sponsor,
                        Entreprise = s.nom_entreprise,
                        Secteur = s.secteur_act,
                        Contact = s.contact_nom,
                        Email = s.contact_email,
                        Téléphone = s.contact_tel
                    })
                    .ToList();

                dataGridViewSponsors.DataSource = sponsors;
                dataGridViewSponsors.Columns["ID"].Visible = false;

                dataGridViewSponsors.Columns["Entreprise"].Width = 200;
                dataGridViewSponsors.Columns["Secteur"].Width = 120;
                dataGridViewSponsors.Columns["Contact"].Width = 120;
                dataGridViewSponsors.Columns["Email"].Width = 150;
                dataGridViewSponsors.Columns["Téléphone"].Width = 100;

                lblNBSponsors.Text = $"Sponsors : {sponsors.Count}";
            }
        }

        private void BtnAjouterSponsor_Click(object sender, EventArgs e)
        {
            sponsorIdEnCours = null;
            ViderChampsSponsor();
            panelEditionSponsor.Visible = true;
            lblTitreEditionSponsor.Text = "Ajouter un sponsor";
        }

        private void BtnModifierSponsor_Click(object sender, EventArgs e)
        {
            if (dataGridViewSponsors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un sponsor");
                return;
            }

            int idSponsor = Convert.ToInt32(
                dataGridViewSponsors.SelectedRows[0].Cells["ID"].Value);

            using (var context = new AppDbContext())
            {
                var sponsor = context.Sponsors.Find(idSponsor);
                if (sponsor == null) return;

                sponsorIdEnCours = sponsor.Id_Sponsor;

                txtNomEntreprise.Text = sponsor.nom_entreprise;
                txtSecteur.Text = sponsor.secteur_act;
                txtContactNom.Text = sponsor.contact_nom;
                txtContactEmail.Text = sponsor.contact_email;
                txtContactTel.Text = sponsor.contact_tel;
                txtDescription.Text = sponsor.desc_;
                txtUrlLogo.Text = sponsor.url_logo;
                txtUrlSite.Text = sponsor.url_site;

                panelEditionSponsor.Visible = true;
                lblTitreEditionSponsor.Text = "Modifier un sponsor";
            }
        }

        private void btnValiderSponsor_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNomEntreprise.Text))
            {
                MessageBox.Show("Le nom de l'entreprise est obligatoire");
                return;
            }

            using (var context = new AppDbContext())
            {
                Sponsor sponsor;

                if (sponsorIdEnCours.HasValue)
                {
                    sponsor = context.Sponsors.Find(sponsorIdEnCours.Value);
                    if (sponsor == null) return;
                }
                else
                {
                    sponsor = new Sponsor();
                    context.Sponsors.Add(sponsor);
                }

                sponsor.nom_entreprise = txtNomEntreprise.Text;
                sponsor.secteur_act = txtSecteur.Text;
                sponsor.contact_nom = txtContactNom.Text;
                sponsor.contact_email = txtContactEmail.Text;
                sponsor.contact_tel = txtContactTel.Text;
                sponsor.desc_ = txtDescription.Text;
                sponsor.url_logo = txtUrlLogo.Text;
                sponsor.url_site = txtUrlSite.Text;

                context.SaveChanges();
            }

            MessageBox.Show("Sponsor enregistré");
            ChargerDonneesSponsors();
            panelEditionSponsor.Visible = false;
        }

        private void BtnSupprimerSponsor_Click(object sender, EventArgs e)
        {
            if (dataGridViewSponsors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un sponsor");
                return;
            }

            int idSponsor = Convert.ToInt32(
                dataGridViewSponsors.SelectedRows[0].Cells["ID"].Value);

            var confirm = MessageBox.Show(
                "Supprimer ce sponsor ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (var context = new AppDbContext())
            {
                var sponsor = context.Sponsors.Find(idSponsor);
                if (sponsor == null) return;

                context.Sponsors.Remove(sponsor);
                context.SaveChanges();
            }

            ChargerDonneesSponsors();
        }

        private void btnAnnulerSponsor_Click(object sender, EventArgs e)
        {
            panelEditionSponsor.Visible = false;
            ViderChampsSponsor();
        }

        private void ViderChampsSponsor()
        {
            txtNomEntreprise.Clear();
            txtSecteur.Clear();
            txtContactNom.Clear();
            txtContactEmail.Clear();
            txtContactTel.Clear();
            txtDescription.Clear();
            txtUrlLogo.Clear();
            txtUrlSite.Clear();
        }

        // ==========================================
        // GESTION PARTENARIATS
        // ==========================================
        private void ChargerFestivals(ComboBox cb)
        {
            using (var context = new AppDbContext())
            {
                var festivals = context.Festivals
                    .Select(f => new
                    {
                        f.Id_Festival,
                        Libelle = f.annee + " - " + f.theme
                    })
                    .ToList();

                cb.DataSource = festivals;
                cb.DisplayMember = "Libelle";
                cb.ValueMember = "Id_Festival";
            }
        }

        private void ChargerPartenariatsPourFestival(ComboBox cbFestival, Panel panel)
        {
            if (cbFestival.SelectedValue == null) return;

            int festivalId = (int)cbFestival.SelectedValue;

            using (var context = new AppDbContext())
            {
                var partenariats = context.Partenariats
                    .Where(p => p.Id_Festival == festivalId)
                    .Include(p => p.Id_SponsorNavigation)
                    .Include(p => p.Id_NiveauNavigation)
                    .Select(p => new
                    {
                        ID = p.Id_Partenariat,
                        Sponsor = p.Id_SponsorNavigation.nom_entreprise,
                        Niveau = p.Id_NiveauNavigation.libelle_niveau,
                        Montant = p.montant_contribution,
                        Date = p.date_signature
                    })
                    .ToList();

                var dgv = panel.Controls.Find("dgvPartenariats", true).FirstOrDefault() as DataGridView;
                if (dgv != null)
                {
                    dgv.DataSource = partenariats;
                    if (dgv.Columns.Contains("ID"))
                        dgv.Columns["ID"].Visible = false;
                }

                var lblInfo = panel.Controls.Find("lblInfoPartenariat", true).FirstOrDefault() as Label;
                if (lblInfo != null)
                {
                    decimal total = partenariats.Sum(p => p.Montant ?? 0);
                    lblInfo.Text = $"Partenariats : {partenariats.Count} | Total : {total:C}";
                }
            }
        }

        private void AjouterPartenariat(ComboBox cbFestival, Panel panel)
        {
            if (cbFestival.SelectedValue == null)
            {
                MessageBox.Show("Sélectionnez un festival");
                return;
            }

            int festivalId = (int)cbFestival.SelectedValue;

            // Formulaire pour ajouter un partenariat
            var form = new Form
            {
                Text = "Ajouter un Partenariat",
                Size = new Size(500, 300),
                StartPosition = FormStartPosition.CenterParent
            };

            var lblSponsor = new Label { Text = "Sponsor :", Location = new Point(20, 20), AutoSize = true };
            var cbSponsor = new ComboBox { Location = new Point(150, 17), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblNiveau = new Label { Text = "Niveau :", Location = new Point(20, 60), AutoSize = true };
            var cbNiveau = new ComboBox { Location = new Point(150, 57), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            var lblMontant = new Label { Text = "Montant :", Location = new Point(20, 100), AutoSize = true };
            var nudMontant = new NumericUpDown { Location = new Point(150, 97), Width = 150, DecimalPlaces = 2, Maximum = 1000000 };

            var lblDate = new Label { Text = "Date signature :", Location = new Point(20, 140), AutoSize = true };
            var dtpDate = new DateTimePicker { Location = new Point(150, 137), Width = 200 };

            var btnValider = new Button { Text = "Valider", Location = new Point(150, 200), Size = new Size(100, 30) };
            var btnAnnuler = new Button { Text = "Annuler", Location = new Point(260, 200), Size = new Size(100, 30) };

            // Charger sponsors et niveaux
            using (var context = new AppDbContext())
            {
                var sponsors = context.Sponsors.Select(s => new { s.Id_Sponsor, s.nom_entreprise }).ToList();
                cbSponsor.DataSource = sponsors;
                cbSponsor.DisplayMember = "nom_entreprise";
                cbSponsor.ValueMember = "Id_Sponsor";

                var niveaux = context.Niveaus.Select(n => new { n.Id_Niveau, n.libelle_niveau }).ToList();
                cbNiveau.DataSource = niveaux;
                cbNiveau.DisplayMember = "libelle_niveau";
                cbNiveau.ValueMember = "Id_Niveau";
            }

            btnValider.Click += (s, e) =>
            {
                using (var context = new AppDbContext())
                {
                    int sponsorId = (int)cbSponsor.SelectedValue;
                    int niveauId = (int)cbNiveau.SelectedValue;

                    // Vérifier si le festival est déjà passé
                    var festival = context.Festivals.Find(festivalId);

                    DateOnly today = DateOnly.FromDateTime(DateTime.Today);

                    if (festival != null && festival.date_fin < today)
                    {
                        MessageBox.Show("Impossible de créer un partenariat : le festival est déjà passé.");
                        return;
                    }

                    var partenariat = new Partenariat
                    {
                        Id_Festival = festivalId,
                        Id_Sponsor = (int)cbSponsor.SelectedValue,
                        Id_Niveau = (int)cbNiveau.SelectedValue,
                        montant_contribution = nudMontant.Value,
                        date_signature = dtpDate.Value
                    };

                    context.Partenariats.Add(partenariat);
                    context.SaveChanges();

                    // 2. Récupérer le quota du niveau
                    var niveau = context.Niveaus.Find(niveauId);
                    int nbCodes = niveau?.quota_places_offertes ?? 0;

                    // 3. Générer les codes promo
                    for (int i = 0; i < nbCodes; i++)
                    {
                        var code = new Sponsoriser
                        {
                            Id_Festival = festivalId,
                            Id_Sponsor = sponsorId,
                            code_sponsor = GenererCodePromo(sponsorId, festivalId),
                            date_utilisation = null
                        };

                        context.Sponsorisers.Add(code);
                    }

                    context.SaveChanges();
                }

                MessageBox.Show("Partenariat ajouté");
                ChargerPartenariatsPourFestival(cbFestival, panel);
                form.Close();
            };

            btnAnnuler.Click += (s, e) => form.Close();

            form.Controls.AddRange(new Control[] {
                lblSponsor, cbSponsor, lblNiveau, cbNiveau,
                lblMontant, nudMontant, lblDate, dtpDate,
                btnValider, btnAnnuler
            });

            form.ShowDialog();
        }

        private void SupprimerPartenariat(Panel panel, ComboBox cbFestival)
        {
            var dgv = panel.Controls.Find("dgvPartenariats", true).FirstOrDefault() as DataGridView;
            if (dgv == null || dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un partenariat");
                return;
            }

            int idPartenariat = Convert.ToInt32(dgv.SelectedRows[0].Cells["ID"].Value);

            var confirm = MessageBox.Show(
                "Supprimer ce partenariat ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (var context = new AppDbContext())
            {
                var partenariat = context.Partenariats.Find(idPartenariat);
                if (partenariat != null)
                {
                    context.Partenariats.Remove(partenariat);
                    context.SaveChanges();
                }
            }

            ChargerPartenariatsPourFestival(cbFestival, panel);
        }

        // ==========================================
        // GESTION NIVEAUX
        // ==========================================
        private void ChargerDonneesNiveaux()
        {
            using (var context = new AppDbContext())
            {
                var niveaux = context.Niveaus
                    .Select(n => new
                    {
                        ID = n.Id_Niveau,
                        Libellé = n.libelle_niveau,
                        Places = n.quota_places_offertes
                    })
                    .ToList();

                dataGridViewNiveaux.DataSource = niveaux;
                dataGridViewNiveaux.Columns["ID"].Visible = false;
            }
        }

        private void BtnAjouterNiveau_Click(object sender, EventArgs e)
        {
            ViderChampsNiveau();
            panelEditionNiveau.Visible = true;
        }

        private void BtnModifierNiveau_Click(object sender, EventArgs e)
        {
            if (dataGridViewNiveaux.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un niveau");
                return;
            }

            int idNiveau = Convert.ToInt32(dataGridViewNiveaux.SelectedRows[0].Cells["ID"].Value);

            using (var context = new AppDbContext())
            {
                var niveau = context.Niveaus.Find(idNiveau);
                if (niveau == null) return;

                txtLibelleNiveau.Text = niveau.libelle_niveau;
                nudQuotaPlaces.Value = niveau.quota_places_offertes ?? 0;

                panelEditionNiveau.Visible = true;
            }
        }

        private void btnValiderNiveau_Click(object sender, EventArgs e)
        {
            using (var context = new AppDbContext())
            {
                Niveau niveau;

                if (dataGridViewNiveaux.SelectedRows.Count > 0)
                {
                    int id = Convert.ToInt32(dataGridViewNiveaux.SelectedRows[0].Cells["ID"].Value);
                    niveau = context.Niveaus.Find(id);
                }
                else
                {
                    niveau = new Niveau();
                    context.Niveaus.Add(niveau);
                }

                niveau.libelle_niveau = txtLibelleNiveau.Text;
                niveau.quota_places_offertes = (int)nudQuotaPlaces.Value;

                context.SaveChanges();
            }

            MessageBox.Show("Niveau enregistré");
            ChargerDonneesNiveaux();
            panelEditionNiveau.Visible = false;
        }

        private void BtnSupprimerNiveau_Click(object sender, EventArgs e)
        {
            if (dataGridViewNiveaux.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez un niveau");
                return;
            }

            int idNiveau = Convert.ToInt32(dataGridViewNiveaux.SelectedRows[0].Cells["ID"].Value);

            var confirm = MessageBox.Show(
                "Supprimer ce niveau ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (var context = new AppDbContext())
            {
                var niveau = context.Niveaus.Find(idNiveau);
                if (niveau != null)
                {
                    context.Niveaus.Remove(niveau);
                    context.SaveChanges();
                }
            }

            ChargerDonneesNiveaux();
        }

        private void btnAnnulerNiveau_Click(object sender, EventArgs e)
        {
            panelEditionNiveau.Visible = false;
            ViderChampsNiveau();
        }

        private void ViderChampsNiveau()
        {
            txtLibelleNiveau.Clear();
            nudQuotaPlaces.Value = 0;
        }

        private string GenererCodePromo(int sponsorId, int festivalId)
        {
            return $"SP{sponsorId}-F{festivalId}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        }
    }
}

