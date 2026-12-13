using BCrypt.Net;
using Gestionnaire_CaleSons.Data;
using Gestionnaire_CaleSons.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using MailKit.Net.Smtp;
using MimeKit;

namespace Gestionnaire_CaleSons
{
    public partial class GestionStaffUserControl : UserControl
    {
        private int? staffIdEnCours = null;

        public GestionStaffUserControl()
        {
            InitializeComponent();
            ConfigurerComposants();
        }

        private void ConfigurerComposants()
        {
            panelEdition.Visible = false;

            // Configuration du DataGridView existant
            dataGridViewStaff.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewStaff.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStaff.MultiSelect = false;
            dataGridViewStaff.ReadOnly = true;
            dataGridViewStaff.AllowUserToAddRows = false;
            dataGridViewStaff.AllowUserToDeleteRows = false;

            // Abonnement aux événements des boutons existants
            btnAjouter.Click += BtnAjouter_Click;
            btnModifier.Click += BtnModifier_Click;
            btnSupprimer.Click += BtnSupprimer_Click;
            btnActualiser.Click += BtnActualiser_Click;

            // Charger les rôles dans le ComboBox
            ChargerRoles();
            ChargerRolesFiltres();

            // Charger les données APRÈS la configuration
            ChargerDonneesStaff();
        }

        /// <summary>
        /// Charge les rôles disponibles dans le ComboBox
        /// </summary>
        private void ChargerRoles()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var roles = context.Roles.ToList();

                    cmbRole.DataSource = roles;
                    cmbRole.DisplayMember = "libelleRole";
                    cmbRole.ValueMember = "idRole";
                    cmbRole.SelectedIndex = -1; // Aucune sélection par défaut
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des rôles : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Charge les rôles disponibles dans le ComboBox de filtre
        /// </summary>
        private void ChargerRolesFiltres()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var roles = context.Roles
                        .Select(r => new { r.idRole, r.libelleRole })
                        .ToList();

                    // Ajouter une option "Tous les rôles" en première position
                    var rolesFiltres = new List<dynamic>
                    {
                        new { idRole = (int?)null, libelleRole = "Tous les rôles" }
                    };
                    rolesFiltres.AddRange(roles.Select(r => new { idRole = (int?)r.idRole, libelleRole = r.libelleRole }));

                    cmbFiltreRole.DataSource = rolesFiltres;
                    cmbFiltreRole.DisplayMember = "libelleRole";
                    cmbFiltreRole.ValueMember = "idRole";
                    cmbFiltreRole.SelectedIndex = 0; // Sélectionner "Tous les rôles" par défaut
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des filtres de rôles : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerDonneesStaff(string recherche = "", int? filtreRoleId = null)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    var query = context.Staff.Include(s => s.roleNavigation).AsQueryable();

                    // Nombre total de staff (sans filtre)
                    int nombreTotal = query.Count();

                    // Filtre par rôle
                    if (filtreRoleId.HasValue)
                    {
                        query = query.Where(s => s.role == filtreRoleId.Value);
                    }

                    // Filtre de recherche
                    if (!string.IsNullOrWhiteSpace(recherche))
                    {
                        recherche = recherche.ToLower();
                        query = query.Where(s =>
                            s.nom.ToLower().Contains(recherche) ||
                            s.prenom.ToLower().Contains(recherche) ||
                            s.email.ToLower().Contains(recherche) ||
                            s.telephone.Contains(recherche) ||
                            s.roleNavigation.libelleRole.ToLower().Contains(recherche)
                        );
                    }

                    // Créer une liste d'objets anonymes pour l'affichage
                    var staffDisplay = query
                        .OrderBy(s => s.roleNavigation.libelleRole)
                        .ThenBy(s => s.nom)
                        .Select(s => new
                        {
                            ID = s.Id_Staff,
                            Nom = s.nom,
                            Prénom = s.prenom,
                            Email = s.email,
                            Téléphone = s.telephone,
                            Rôle = s.roleNavigation.libelleRole
                        }).ToList();

                    dataGridViewStaff.DataSource = staffDisplay;

                    // Mise à jour du label du nombre de staff
                    ActualiserNombreStaff(staffDisplay.Count, nombreTotal);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des données : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnActualiser_Click(object sender, EventArgs e)
        {
            ChargerDonneesStaff(
                txtRechercheStaff?.Text ?? "",
                cmbFiltreRole?.SelectedValue as int?
            );
        }

        // Edition :
        private void AfficherPanelEdition()
        {
            panelEdition.Visible = true;
            txtMdp.UseSystemPasswordChar = true;
        }

        private void CacherPanelEdition()
        {
            panelEdition.Visible = false;
            staffIdEnCours = null;

            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtTelephone.Clear();
            txtMdp.Clear();
            cmbRole.SelectedIndex = -1;
        }



        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            staffIdEnCours = null; // mode AJOUT
            CacherPanelEdition();
            AfficherPanelEdition();
        }


        private void BtnModifier_Click(object sender, EventArgs e)
        {
            if (dataGridViewStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Veuillez sélectionner un staff à modifier.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idStaff = Convert.ToInt32(
                dataGridViewStaff.SelectedRows[0].Cells["ID"].Value);

            using (var context = new AppDbContext())
            {
                var staff = context.Staff.Find(idStaff);
                if (staff == null) return;

                staffIdEnCours = staff.Id_Staff;

                txtNom.Text = staff.nom;
                txtPrenom.Text = staff.prenom;
                txtEmail.Text = staff.email;
                txtTelephone.Text = staff.telephone;
                txtMdp.Clear();
                cmbRole.SelectedValue = staff.role;

                AfficherPanelEdition();
            }
        }

        /// <summary>
        /// Valide tous les champs du formulaire
        /// </summary>
        private bool ValiderChamps()
        {
            // Vérification du nom
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                MessageBox.Show("Le nom est obligatoire.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return false;
            }

            if (txtNom.Text.Length < 2)
            {
                MessageBox.Show("Le nom doit contenir au moins 2 caractères.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNom.Focus();
                return false;
            }

            // Vérification du prénom
            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                MessageBox.Show("Le prénom est obligatoire.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenom.Focus();
                return false;
            }

            if (txtPrenom.Text.Length < 2)
            {
                MessageBox.Show("Le prénom doit contenir au moins 2 caractères.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrenom.Focus();
                return false;
            }

            // Vérification de l'email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("L'email est obligatoire.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (!EstEmailValide(txtEmail.Text))
            {
                MessageBox.Show("L'adresse email n'est pas valide.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Vérification de l'unicité de l'email
            if (!EstEmailUnique(txtEmail.Text, staffIdEnCours))
            {
                MessageBox.Show("Cet email est déjà utilisé par un autre staff.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            // Vérification du téléphone
            if (string.IsNullOrWhiteSpace(txtTelephone.Text))
            {
                MessageBox.Show("Le téléphone est obligatoire.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelephone.Focus();
                return false;
            }

            if (!EstTelephoneValide(txtTelephone.Text))
            {
                MessageBox.Show("Le numéro de téléphone n'est pas valide (10 chiffres attendus).",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelephone.Focus();
                return false;
            }

            // Vérification du rôle
            if (cmbRole.SelectedValue == null)
            {
                MessageBox.Show("Le rôle est obligatoire.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbRole.Focus();
                return false;
            }

            // Vérification du mot de passe (obligatoire seulement en mode ajout)
            if (!staffIdEnCours.HasValue && string.IsNullOrWhiteSpace(txtMdp.Text))
            {
                MessageBox.Show("Le mot de passe est obligatoire lors de la création d'un staff.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMdp.Focus();
                return false;
            }

            // Validation de la force du mot de passe si renseigné
            if (!string.IsNullOrWhiteSpace(txtMdp.Text) && txtMdp.Text.Length < 6)
            {
                MessageBox.Show("Le mot de passe doit contenir au moins 6 caractères.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMdp.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Valide le format d'un email
        /// </summary>
        private bool EstEmailValide(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Vérifie si l'email est unique dans la base
        /// </summary>
        private bool EstEmailUnique(string email, int? staffIdActuel)
        {
            using (var context = new AppDbContext())
            {
                var emailExiste = context.Staff
                    .Any(s => s.email.ToLower() == email.ToLower()
                         && (!staffIdActuel.HasValue || s.Id_Staff != staffIdActuel.Value));

                return !emailExiste;
            }
        }

        /// <summary>
        /// Valide le format d'un numéro de téléphone
        /// </summary>
        private bool EstTelephoneValide(string telephone)
        {
            if (string.IsNullOrWhiteSpace(telephone))
                return false;

            // Retire les espaces, points, tirets
            var telClean = Regex.Replace(telephone, @"[\s\.\-]", "");

            // Vérifie que c'est 10 chiffres (format français)
            return Regex.IsMatch(telClean, @"^0[1-9]\d{8}$");
        }



        private void btnValider_Click(object sender, EventArgs e)
        {
            // Validation des champs
            if (!ValiderChamps())
                return;

            try
            {
                bool motDePasseModifie = false;
                string emailStaff = txtEmail.Text.Trim().ToLower();
                string nomComplet = $"{txtPrenom.Text.Trim()} {txtNom.Text.Trim()}";

                using (var context = new AppDbContext())
                {
                    Staff staff;

                    if (staffIdEnCours.HasValue)
                    {
                        // MODIFICATION
                        staff = context.Staff.Find(staffIdEnCours.Value);
                        if (staff == null)
                        {
                            MessageBox.Show("Le staff sélectionné n'existe plus.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        // AJOUT
                        staff = new Staff();
                        context.Staff.Add(staff);
                    }

                    staff.nom = txtNom.Text.Trim();
                    staff.prenom = txtPrenom.Text.Trim();
                    staff.email = emailStaff;
                    staff.telephone = txtTelephone.Text.Trim();
                    staff.role = Convert.ToInt32(cmbRole.SelectedValue);

                    // 🔐 GESTION MOT DE PASSE
                    string motDePasseTemporaire = null;
                    if (!string.IsNullOrWhiteSpace(txtMdp.Text))
                    {
                        motDePasseTemporaire = txtMdp.Text; // Sauvegarde AVANT hashage
                        string hash = BCrypt.Net.BCrypt.HashPassword(txtMdp.Text, 12);

                        // Remplacement du préfixe
                        if (hash.StartsWith("$2a$"))
                        {
                            hash = "$2y$" + hash.Substring(4);
                        }
                        staff.mdp = hash;
                        motDePasseModifie = true;
                    }

                    context.SaveChanges();

                    MessageBox.Show(
                        staffIdEnCours.HasValue
                            ? "Staff modifié avec succès."
                            : "Staff ajouté avec succès.",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // 📧 ENVOI EMAIL SI MOT DE PASSE MODIFIÉ OU NOUVEAU STAFF
                    if (motDePasseModifie)
                    {
                        bool estNouveauStaff = !staffIdEnCours.HasValue;
                        EnvoyerEmailReinitialisation(emailStaff, nomComplet, estNouveauStaff, motDePasseTemporaire);
                    }

                    ChargerDonneesStaff(
                        txtRechercheStaff?.Text ?? "",
                        cmbFiltreRole?.SelectedValue as int?
                    );
                    CacherPanelEdition();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement : {ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            CacherPanelEdition();
        }



        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            if (dataGridViewStaff.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce staff ?",
                    "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        var idStaff = Convert.ToInt32(dataGridViewStaff.SelectedRows[0].Cells["ID"].Value);

                        using (var context = new AppDbContext())
                        {
                            var staff = context.Staff.Find(idStaff);
                            if (staff != null)
                            {
                                context.Staff.Remove(staff);
                                context.SaveChanges();
                                MessageBox.Show("Staff supprimé avec succès.", "Succès");
                                ChargerDonneesStaff();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur lors de la suppression : {ex.Message}",
                            "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un staff à supprimer.",
                    "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            ChargerDonneesStaff(
                txtRechercheStaff.Text,
                cmbFiltreRole?.SelectedValue as int?
            );
        }

        /// <summary>
        /// Met à jour le label affichant le nombre de staff
        /// </summary>
        private void ActualiserNombreStaff(int nombreAffiche, int nombreTotal)
        {
            bool hasFiltre = !string.IsNullOrWhiteSpace(txtRechercheStaff?.Text) ||
                           (cmbFiltreRole?.SelectedValue as int?).HasValue;

            if (hasFiltre)
            {
                // Mode recherche/filtre : afficher "X sur Y staff(s)"
                lblNombreStaff.Text = $"{nombreAffiche} sur {nombreTotal} staff{(nombreTotal > 1 ? "s" : "")}";
            }
            else
            {
                // Mode normal : afficher "X staff(s)"
                lblNombreStaff.Text = $"{nombreTotal} staff{(nombreTotal > 1 ? "s" : "")}";
            }
        }

        /// <summary>
        /// Gestionnaire d'événement pour le filtre par rôle
        /// </summary>
        private void cmbFiltreRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChargerDonneesStaff(
                txtRechercheStaff?.Text ?? "",
                cmbFiltreRole.SelectedValue as int?
            );
        }

        /// <summary>
        /// Envoie un email pour inviter le staff à changer son mot de passe
        /// </summary>
        private void EnvoyerEmailReinitialisation(string emailDestinataire, string nomComplet, bool estNouveauStaff, string motDePasseTemporaire)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("CalesSons", "noreply@calesons.fr"));
                message.To.Add(new MailboxAddress(nomComplet, emailDestinataire));

                if (estNouveauStaff)
                {
                    message.Subject = "Bienvenue dans l'équipe CalesSons - Vos identifiants de connexion";
                }
                else
                {
                    message.Subject = "Votre mot de passe a été réinitialisé - CalesSons";
                }

                string lienConnexion = "http://192.168.110.16/login";

                string corpsEmail = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{
            font-family: Arial, sans-serif;
            line-height: 1.6;
            color: #333;
            max-width: 600px;
            margin: 0 auto;
            padding: 20px;
        }}
        .header {{
            background-color: #4C7892;
            color: white;
            padding: 20px;
            text-align: center;
            border-radius: 5px 5px 0 0;
        }}
        .content {{
            background-color: #f9f9f9;
            padding: 30px;
            border: 1px solid #ddd;
        }}
        .button {{
            display: inline-block;
            background-color: #4C7892;
            color: white;
            padding: 12px 30px;
            text-decoration: none;
            border-radius: 5px;
            margin: 20px 0;
        }}
        .footer {{
            text-align: center;
            padding: 20px;
            color: #777;
            font-size: 12px;
        }}
        .warning {{
            background-color: #fff3cd;
            border-left: 4px solid #ffc107;
            padding: 15px;
            margin: 20px 0;
        }}
        .credentials {{
            background-color: #e7f3ff;
            border-left: 4px solid #4C7892;
            padding: 15px;
            margin: 20px 0;
            font-family: monospace;
        }}
    </style>
</head>
<body>
    <div class='header'>
        <h1>🎵 CalesSons</h1>
    </div>
    <div class='content'>
        <h2>Bonjour {nomComplet},</h2>
        
        {(estNouveauStaff
            ? "<p>Votre compte staff CalesSons a été créé avec succès ! Bienvenue dans l'équipe.</p>"
            : "<p>Votre mot de passe a été réinitialisé par un administrateur.</p>")}
        
        <div class='credentials'>
            <strong>🔐 Vos identifiants de connexion :</strong><br><br>
            <strong>Email :</strong> {emailDestinataire}<br>
            <strong>Mot de passe temporaire :</strong> {motDePasseTemporaire}
        </div>
        
        <div class='warning'>
            <strong>⚠️ Action requise</strong><br>
            Pour des raisons de sécurité, vous devez <strong>impérativement changer ce mot de passe</strong> lors de votre première connexion.
        </div>
        
        <p>Cliquez sur le bouton ci-dessous pour vous connecter :</p>
        
        <a href='{lienConnexion}' class='button'>Se connecter à CalesSons</a>
        
        <p>Ou copiez ce lien dans votre navigateur :</p>
        <p style='word-break: break-all;'><a href='{lienConnexion}'>{lienConnexion}</a></p>
        
        <p><strong>Recommandations pour votre nouveau mot de passe :</strong></p>
        <ul>
            <li>Au moins 8 caractères</li>
            <li>Mélange de lettres majuscules et minuscules</li>
            <li>Au moins un chiffre</li>
            <li>Au moins un caractère spécial</li>
        </ul>
        
        <p style='color: #d9534f; font-size: 12px;'><strong>Note de sécurité :</strong> Ne partagez jamais vos identifiants. Supprimez cet email après avoir changé votre mot de passe.</p>
    </div>
    <div class='footer'>
        <p>Cet email a été envoyé automatiquement. Merci de ne pas y répondre.</p>
        <p>&copy; 2025 CalesSons - Gestion des événements musicaux</p>
    </div>
</body>
</html>";

                message.Body = new TextPart("html")
                {
                    Text = corpsEmail
                };

                // Envoi via MailCatcher
                using (var client = new SmtpClient())
                {
                    client.Connect("192.168.110.16", 1025, false);
                    // Pas d'authentification nécessaire avec MailCatcher
                    client.Send(message);
                    client.Disconnect(true);
                }

                MessageBox.Show(
                    $"Un email a été envoyé à {emailDestinataire} pour l'inviter à changer son mot de passe.",
                    "Email envoyé",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Le staff a été créé/modifié mais l'email n'a pas pu être envoyé.\n\nErreur : {ex.Message}",
                    "Avertissement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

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

        private void btnAfficherMdp_Click(object sender, EventArgs e)
        {
            if (txtMdp.UseSystemPasswordChar)
            {
                // Afficher le mot de passe
                txtMdp.UseSystemPasswordChar = false;
                // Si tu veux changer l’image du bouton : btnAfficherMdp.Image = ...;
            }
            else
            {
                // Masquer le mot de passe
                txtMdp.UseSystemPasswordChar = true;
                // Changer l’image pour œil fermé si tu as
            }
        }
    }
}