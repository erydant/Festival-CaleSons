using Gestionnaire_CaleSons.Services;
using Gestionnaire_CaleSons.Utils;

namespace Gestionnaire_CaleSons
{
    public partial class Connexion : Form
    {
        private readonly AuthenticationService _authService;
        public Connexion()
        {
            InitializeComponent();
            _authService = new AuthenticationService();

            txtMotDePasse.UseSystemPasswordChar = true;

            // Empeche l'agrandissement de la page :
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Dimenssionnement automatique de l'image :
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Veuillez saisir votre email.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMotDePasse.Text))
            {
                MessageBox.Show("Veuillez saisir votre mot de passe.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMotDePasse.Focus();
                return;
            }

            if (_authService.Connecter(txtEmail.Text.Trim(), txtMotDePasse.Text))
            {
                //Dashboard menu = new Dashboard(SessionUtilisateur.StaffConnecte.Id_Staff, SessionUtilisateur.StaffConnecte.role);
                Dashboard menu = new Dashboard(1,1);
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Email ou mot de passe incorrect.", "Erreur de connexion",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMotDePasse.Clear();
                txtMotDePasse.Focus();
            }
        }

        private void btnAfficherMdp_Click(object sender, EventArgs e)
        {
            if (txtMotDePasse.UseSystemPasswordChar)
            {
                // Afficher le mot de passe
                txtMotDePasse.UseSystemPasswordChar = false;
                // Si tu veux changer l’image du bouton : btnAfficherMdp.Image = ...;
            }
            else
            {
                // Masquer le mot de passe
                txtMotDePasse.UseSystemPasswordChar = true;
                // Changer l’image pour œil fermé si tu as
            }
        }
    }
}
