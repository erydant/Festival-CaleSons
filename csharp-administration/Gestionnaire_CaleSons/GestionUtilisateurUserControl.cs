using BCrypt.Net;
using Elskom.Generic.Libs;
using Gestionnaire_CaleSons.Data;
using Gestionnaire_CaleSons.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MailKit.Net.Smtp;
using MimeKit;

namespace Gestionnaire_CaleSons
{
    public partial class GestionUtilisateurUserControl : UserControl
    {
        private int? utilisateurIdEnCours = null;


        public GestionUtilisateurUserControl()
        {
            InitializeComponent();
            ChargerDonneesUtilisateurs();
            panelEditionUtilisateur.Visible = false;

            // Configuration du DataGridView existant
            dataGridViewUtilisateur.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewUtilisateur.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewUtilisateur.MultiSelect = false;
            dataGridViewUtilisateur.ReadOnly = true;
            dataGridViewUtilisateur.AllowUserToAddRows = false;
            dataGridViewUtilisateur.AllowUserToDeleteRows = false;
        }


        private void AfficherPanelUtilisateur()
        {
            panelEditionUtilisateur.Visible = true;
            txtMdp.UseSystemPasswordChar = true;
        }

        private void CacherPanelUtilisateur()
        {
            panelEditionUtilisateur.Visible = false;
            utilisateurIdEnCours = null;

            txtNom.Clear();
            txtPrenom.Clear();
            txtEmail.Clear();
            txtTelephone.Clear();
            txtMdp.Clear();
        }


        private void ChargerDonneesUtilisateurs(string recherche = "")
        {
            using (var context = new AppDbContext())
            {
                var query = context.Utilisateurs.AsQueryable();

                // Nombre total d'utilisateurs (sans filtre)
                int nombreTotal = query.Count();

                // Filtre de recherche
                if (!string.IsNullOrWhiteSpace(recherche))
                {
                    recherche = recherche.ToLower();
                    query = query.Where(u =>
                        u.nom.ToLower().Contains(recherche) ||
                        u.prenom.ToLower().Contains(recherche) ||
                        u.email.ToLower().Contains(recherche) ||
                        u.telephone.Contains(recherche)
                    );
                }

                var utilisateurs = query
                    .Select(u => new
                    {
                        ID = u.Id_Utilisateur,
                        Nom = u.nom,
                        Prénom = u.prenom,
                        Email = u.email,
                        Téléphone = u.telephone
                    })
                    .ToList();

                dataGridViewUtilisateur.DataSource = utilisateurs;

                // Mise à jour du label du nombre d'utilisateurs
                ActualiserNombreUtilisateurs(utilisateurs.Count, nombreTotal);
            }
        }


        private void btnAjouter_Click(object sender, EventArgs e)
        {
            utilisateurIdEnCours = null;
            CacherPanelUtilisateur();
            AfficherPanelUtilisateur();
        }


        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (dataGridViewUtilisateur.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionne un utilisateur");
                return;
            }

            int idUtilisateur = Convert.ToInt32(
                dataGridViewUtilisateur.SelectedRows[0].Cells["ID"].Value);

            using (var context = new AppDbContext())
            {
                var utilisateur = context.Utilisateurs.Find(idUtilisateur);
                if (utilisateur == null) return;

                utilisateurIdEnCours = utilisateur.Id_Utilisateur;

                txtNom.Text = utilisateur.nom;
                txtPrenom.Text = utilisateur.prenom;
                txtEmail.Text = utilisateur.email;
                txtTelephone.Text = utilisateur.telephone;
                txtMdp.Clear(); // jamais afficher le mdp

                AfficherPanelUtilisateur();
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            // Validation des champs
            if (!ValiderChamps())
                return;

            try
            {
                bool motDePasseModifie = false;
                string emailUtilisateur = txtEmail.Text.Trim().ToLower();
                string nomComplet = $"{txtPrenom.Text.Trim()} {txtNom.Text.Trim()}";

                using (var context = new AppDbContext())
                {
                    Utilisateur utilisateur;

                    if (utilisateurIdEnCours.HasValue)
                    {
                        // MODIFICATION
                        utilisateur = context.Utilisateurs.Find(utilisateurIdEnCours.Value);
                        if (utilisateur == null)
                        {
                            MessageBox.Show("Le staff sélectionné n'existe plus.",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        // AJOUT
                        utilisateur = new Utilisateur();
                        context.Utilisateurs.Add(utilisateur);
                    }

                    utilisateur.nom = txtNom.Text.Trim();
                    utilisateur.prenom = txtPrenom.Text.Trim();
                    utilisateur.email = emailUtilisateur;
                    utilisateur.telephone = txtTelephone.Text.Trim();
                    utilisateur.isFirstConnection = 0;


                    // 🔐 GESTION MOT DE PASSE
                    string motDePasseTemporaire = null;
                    if (!string.IsNullOrWhiteSpace(txtMdp.Text))
                    {
                        motDePasseTemporaire = txtMdp.Text; // Sauvegarder avant le hashage
                        string hash = BCrypt.Net.BCrypt.HashPassword(txtMdp.Text, 12);

                        // Remplacement du préfixe
                        if (hash.StartsWith("$2a$"))
                        {
                            hash = "$2y$" + hash.Substring(4);
                        }
                        utilisateur.mdp = hash;
                        motDePasseModifie = true;
                    }


                    context.SaveChanges();

                    MessageBox.Show(
                        utilisateurIdEnCours.HasValue
                            ? "Utilisateur modifié avec succès."
                            : "Utilisateur ajouté avec succès.",
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // 📧 ENVOI EMAIL SI MOT DE PASSE MODIFIÉ OU NOUVEL UTILISATEUR
                    if (motDePasseModifie)
                    {
                        bool estNouveauUtilisateur = !utilisateurIdEnCours.HasValue;
                        EnvoyerEmailReinitialisation(emailUtilisateur, nomComplet, estNouveauUtilisateur, motDePasseTemporaire);
                    }

                    ChargerDonneesUtilisateurs();
                    CacherPanelUtilisateur();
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
            CacherPanelUtilisateur();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (dataGridViewUtilisateur.SelectedRows.Count == 0)
            {
                MessageBox.Show("Sélectionne un utilisateur");
                return;
            }

            int idUtilisateur = Convert.ToInt32(
                dataGridViewUtilisateur.SelectedRows[0].Cells["ID"].Value);

            var confirm = MessageBox.Show(
                "Supprimer cet utilisateur ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            using (var context = new AppDbContext())
            {
                var utilisateur = context.Utilisateurs.Find(idUtilisateur);
                if (utilisateur == null) return;

                context.Utilisateurs.Remove(utilisateur);
                context.SaveChanges();
            }

            ChargerDonneesUtilisateurs();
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
            if (!EstEmailUnique(txtEmail.Text, utilisateurIdEnCours))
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

            // Vérification du mot de passe (obligatoire seulement en mode ajout)
            if (!utilisateurIdEnCours.HasValue && string.IsNullOrWhiteSpace(txtMdp.Text))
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
        private bool EstEmailUnique(string email, int? UtilisateurIdActuel)
        {
            using (var context = new AppDbContext())
            {
                var emailExiste = context.Utilisateurs
                    .Any(s => s.email.ToLower() == email.ToLower()
                         && (!UtilisateurIdActuel.HasValue || s.Id_Utilisateur != UtilisateurIdActuel.Value));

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

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerDonneesUtilisateurs();
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            ChargerDonneesUtilisateurs(txtRecherche.Text);
        }

        /// <summary>
        /// Met à jour le label affichant le nombre d'utilisateurs
        /// </summary>
        private void ActualiserNombreUtilisateurs(int nombreAffiche, int nombreTotal)
        {
            if (!string.IsNullOrWhiteSpace(txtRecherche?.Text))
            {
                // Mode recherche : afficher "X sur Y utilisateur(s)"
                lblNombreUtilisateurs.Text = $"{nombreAffiche} sur {nombreTotal} utilisateur{(nombreTotal > 1 ? "s" : "")}";
            }
            else
            {
                // Mode normal : afficher "X utilisateur(s)"
                lblNombreUtilisateurs.Text = $"{nombreTotal} utilisateur{(nombreTotal > 1 ? "s" : "")}";
            }
        }


        /// <summary>
        /// Envoie un email pour inviter l'utilisateur à changer son mot de passe
        /// </summary>
        private void EnvoyerEmailReinitialisation(string emailDestinataire, string nomComplet, bool estNouveauUtilisateur, string motDePasseTemporaire)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("CalesSons", "noreply@calesons.fr"));
                message.To.Add(new MailboxAddress(nomComplet, emailDestinataire));

                if (estNouveauUtilisateur)
                {
                    message.Subject = "Bienvenue sur CalesSons - Vos identifiants de connexion";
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
        
        {(estNouveauUtilisateur
            ? "<p>Votre compte CalesSons a été créé avec succès ! Bienvenue.</p>"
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
        
        <a href='{lienConnexion}' class='button'>Se connecter</a>
        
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
                    $"L'utilisateur a été créé/modifié mais l'email n'a pas pu être envoyé.\n\nErreur : {ex.Message}",
                    "Avertissement",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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
