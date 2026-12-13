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
    public partial class GestionActualitesUserControl : UserControl
    {
        private DataGridView dgvActualites;
        private Panel panelEdition;
        private TextBox txtTitre;
        private TextBox txtMessage;
        private TextBox txtRecherche;
        private TextBox TxtStaff;
        private Button btnAjouter, btnModifier, btnSupprimer, btnValider, btnAnnuler, btnActualiser;
        private Label lblStats;
        private int? actuIdEnCours = null;
        private int staff;

        public GestionActualitesUserControl(int idstaff)
        {
            InitializeComponent();
            InitialiserInterface();
            ChargerActualites();

            this.staff = idstaff;
        }

        private void InitialiserInterface()
        {
            this.BackColor = Color.FromArgb(240, 240, 240);

            // ========== DATAGRIDVIEW ==========
            dgvActualites = new DataGridView
            {
                Location = new Point(20, 140),
                Size = new Size(700, 400),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                //AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvActualites.SelectionChanged += DgvActualites_SelectionChanged;
            this.Controls.Add(dgvActualites);

            // ========== BARRE DE RECHERCHE ==========
            Label lblRecherche = new Label
            {
                Text = "🔍 Rechercher :",
                Location = new Point(20, 560),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(lblRecherche);

            txtRecherche = new TextBox
            {
                Location = new Point(140, 555),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 10)
            };
            txtRecherche.TextChanged += TxtRecherche_TextChanged;
            this.Controls.Add(txtRecherche);

            // ========== BOUTONS ACTIONS ==========
            btnAjouter = CreerBouton("Ajouter", 20, 100, BtnAjouter_Click);
            btnModifier = CreerBouton("Modifier", 120, 100, BtnModifier_Click);
            btnSupprimer = CreerBouton("Supprimer", 220, 100, BtnSupprimer_Click);
            btnActualiser = CreerBouton("Actualiser", 320, 100, BtnActualiser_Click);

            this.Controls.Add(btnAjouter);
            this.Controls.Add(btnModifier);
            this.Controls.Add(btnSupprimer);
            this.Controls.Add(btnActualiser);

            // ========== STATS ==========
            lblStats = new Label
            {
                Location = new Point(20, 590),
                Size = new Size(700, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 120, 146),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(lblStats);

            // ========== PANEL ÉDITION ==========
            panelEdition = new Panel
            {
                Location = new Point(740, 140),
                Size = new Size(320, 400),
                BackColor = Color.FromArgb(76, 120, 146),
                Visible = false
            };

            Label lblTitre = new Label
            {
                Text = "Titre :",
                ForeColor = Color.White,
                Location = new Point(15, 20),
                AutoSize = true
            };

            txtTitre = new TextBox
            {
                Location = new Point(15, 45),
                Size = new Size(290, 25)
            };

            Label lblMessage = new Label
            {
                Text = "Message :",
                ForeColor = Color.White,
                Location = new Point(15, 80),
                AutoSize = true
            };

            txtMessage = new TextBox
            {
                Location = new Point(15, 105),
                Size = new Size(290, 150),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };

            Label lblStaff = new Label
            {
                Text = "Auteur (Staff) :",
                ForeColor = Color.White,
                Location = new Point(15, 265),
                AutoSize = true
            };

            TxtStaff = new TextBox
            {
                Location = new Point(15, 290),
                Size = new Size(290, 25),
                ReadOnly = true
            };

            btnValider = new Button
            {
                Text = "Valider",
                Location = new Point(15, 340),
                Size = new Size(130, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnValider.Click += BtnValider_Click;

            btnAnnuler = new Button
            {
                Text = "Annuler",
                Location = new Point(175, 340),
                Size = new Size(130, 35),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAnnuler.Click += BtnAnnuler_Click;

            panelEdition.Controls.Add(lblTitre);
            panelEdition.Controls.Add(txtTitre);
            panelEdition.Controls.Add(lblMessage);
            panelEdition.Controls.Add(txtMessage);
            panelEdition.Controls.Add(lblStaff);
            panelEdition.Controls.Add(TxtStaff);
            panelEdition.Controls.Add(btnValider);
            panelEdition.Controls.Add(btnAnnuler);

            this.Controls.Add(panelEdition);
        }

        private Button CreerBouton(string texte, int x, int y, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = texte,
                Location = new Point(x, y),
                Size = new Size(90, 30),
                BackColor = Color.FromArgb(76, 120, 146),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btn.Click += onClick;
            return btn;
        }

        private void TxtRecherche_TextChanged(object sender, EventArgs e)
        {
            ChargerActualites(txtRecherche.Text);
        }

        private void ChargerActualites(string recherche = "")
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var query = context.actualiters
                        .Include(a => a.id_staffNavigation)
                        .AsQueryable();

                    // Filtre de recherche
                    if (!string.IsNullOrWhiteSpace(recherche))
                    {
                        recherche = recherche.ToLower();
                        query = query.Where(a =>
                            a.titre.ToLower().Contains(recherche) ||
                            a.message.ToLower().Contains(recherche) ||
                            (a.id_staffNavigation.nom + " " + a.id_staffNavigation.prenom).ToLower().Contains(recherche)
                        );
                    }

                    var actualites = query
                        .OrderByDescending(a => a.created_at)
                        .Select(a => new
                        {
                            ID = a.id_actu,
                            Titre = a.titre,
                            Message = a.message.Length > 50
                                ? a.message.Substring(0, 50) + "..."
                                : a.message,
                            Auteur = a.id_staffNavigation.nom + " " + a.id_staffNavigation.prenom,
                            Date = a.created_at
                        })
                        .ToList();

                    dgvActualites.DataSource = actualites;

                    // Configuration des colonnes
                    if (dgvActualites.Columns.Count > 0)
                    {
                        if (dgvActualites.Columns.Contains("ID"))
                            dgvActualites.Columns["ID"].Visible = false;

                        if (dgvActualites.Columns.Contains("Titre"))
                            dgvActualites.Columns["Titre"].Width = 170;

                        if (dgvActualites.Columns.Contains("Message"))
                            dgvActualites.Columns["Message"].Width = 250;

                        if (dgvActualites.Columns.Contains("Auteur"))
                            dgvActualites.Columns["Auteur"].Width = 120;

                        if (dgvActualites.Columns.Contains("Date"))
                            dgvActualites.Columns["Date"].Width = 120;
                    }

                    // ✅ MISE À JOUR DES STATS
                    MettreAJourStats(actualites.Count);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}");
            }
        }

        private void MettreAJourStats(int nbAffichees)
        {
            using (var context = new AppDbContext())
            {
                int total = context.actualiters.Count();
                var derniere = context.actualiters
                    .OrderByDescending(a => a.created_at)
                    .FirstOrDefault();

                string dateDerniere = derniere != null
                    ? derniere.created_at.ToString("dd/MM/yyyy HH:mm")
                    : "Aucune";

                lblStats.Text = $"📊 Total : {total} actualités | " +
                                $"Affichées : {nbAffichees} | " +
                                $"Dernière publication : {dateDerniere}";
            }
        }

        private void ChargerStaffs()
        {
            using (var context = new AppDbContext())
            {
                var staff = context.Staff
                    .Where(s => s.Id_Staff == this.staff) // l'ID du staff que tu veux
                    .Select(s => new { NomComplet = s.nom + " " + s.prenom })
                    .FirstOrDefault(); // récupère le premier résultat

                if (staff != null)
                {
                    TxtStaff.Text = staff.NomComplet; // le nom complet
                }
                else
                {
                    TxtStaff.Text = "Inconnu";
                }
            }
        }

        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            actuIdEnCours = null;
            txtTitre.Clear();
            txtMessage.Clear();
            ChargerStaffs();
            panelEdition.Visible = true;
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            if (dgvActualites.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez une actualité");
                return;
            }

            int id = (int)dgvActualites.SelectedRows[0].Cells["ID"].Value;

            using (var context = new AppDbContext())
            {
                var actu = context.actualiters.Find(id);
                if (actu == null) return;
                if (this.staff != actu.id_staff)
                {
                    MessageBox.Show("Vous ne pouvez pas modifié le message d'un autre Staff !");
                    return;
                }

                actuIdEnCours = id;
                txtTitre.Text = actu.titre;
                txtMessage.Text = actu.message;

                // On récupère le staff correspondant à l'actualité
                var staff = context.Staff
                    .Where(s => s.Id_Staff == actu.id_staff)
                    .Select(s => new { NomComplet = s.nom + " " + s.prenom })
                    .FirstOrDefault();

                if (staff != null)
                {
                    TxtStaff.Text = staff.NomComplet; // affichage du nom complet
                }
                else
                {
                    TxtStaff.Text = "Inconnu";
                }

                panelEdition.Visible = true;
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            if (dgvActualites.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionnez une actualité");
                return;
            }

            var confirm = MessageBox.Show(
                "Supprimer cette actualité ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            int id = (int)dgvActualites.SelectedRows[0].Cells["ID"].Value;

            using (var context = new AppDbContext())
            {
                var actu = context.actualiters.Find(id);
                if (actu == null) return;

                context.actualiters.Remove(actu);
                context.SaveChanges();
            }

            ChargerActualites();
        }

        private void BtnValider_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitre.Text))
            {
                MessageBox.Show("Le titre est obligatoire");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMessage.Text))
            {
                MessageBox.Show("Le message est obligatoire");
                return;
            }

            using (var context = new AppDbContext())
            {
                actualiter actu;

                if (actuIdEnCours.HasValue)
                {
                    actu = context.actualiters.Find(actuIdEnCours.Value);
                    if (actu == null) return;
                }
                else
                {
                    actu = new actualiter
                    {
                        created_at = DateTime.Now
                    };
                    context.actualiters.Add(actu);
                }

                actu.titre = txtTitre.Text.Trim();
                actu.message = txtMessage.Text.Trim();
                actu.id_staff = staff;
                context.SaveChanges();
            }

            panelEdition.Visible = false;
            ChargerActualites();
        }

        private void BtnAnnuler_Click(object sender, EventArgs e)
        {
            panelEdition.Visible = false;
        }

        private void BtnActualiser_Click(object sender, EventArgs e)
        {
            ChargerActualites();
        }

        private void DgvActualites_SelectionChanged(object sender, EventArgs e)
        {
            // Tu peux ajouter un aperçu ici si tu veux
        }
    }
}
