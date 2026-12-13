using Gestionnaire_CaleSons.Data;
using Gestionnaire_CaleSons.Models;
using Gestionnaire_CaleSons.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Gestionnaire_CaleSons
{
    public partial class Dashboard : Form
    {
        public int idStaff;
        public int idRole;
        public enum Role
        {
            Admin = 1,
            Staff = 3,
            Moderateur = 2,
            Gestion = 4
        }

        public Dashboard(int staff, int role)
        {
            this.idStaff = staff;
            this.idRole = role;

            InitializeComponent();
            menuDashboard.BackColor = ColorTranslator.FromHtml("#4C7892");
            menuDashboard.ForeColor = Color.White; // couleur du texte

            ChargerPage(new StatsUserControl()); // Page par défaut
        }

        private void Dashboard_Load(object sender, EventArgs e) { }

        private bool PeutAcceder(Role[] rolesAutorises)
        {
            return Array.Exists(rolesAutorises, r => (int)r == idRole);
        }


        // Méthode pour charger dynamiquement les pages
        private void ChargerPage(UserControl page)
        {
            // Nettoyer le panel
            panelPrincipal.Controls.Clear();

            // Configurer le UserControl
            page.Dock = DockStyle.Fill;

            // Ajouter au panel
            panelPrincipal.Controls.Add(page);
            page.BringToFront();
        }


        private void staffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PeutAcceder(new Role[] { Role.Admin }))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette page.", "Accès refusé");
                return;
            }
            ChargerPage(new GestionStaffUserControl());
        }


        private void utilisateursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PeutAcceder(new Role[] { Role.Admin, Role.Moderateur, Role.Gestion }))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette page.", "Accès refusé");
                return;
            }
            ChargerPage(new GestionUtilisateurUserControl());
        }


        private void lieuxToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PeutAcceder(new Role[] { Role.Admin, Role.Gestion }))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette page.", "Accès refusé");
                return;
            }
            ChargerPage(new GestionLieuUserControl());
        }


        private void festivalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PeutAcceder(new Role[] { Role.Admin, Role.Gestion }))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette page.", "Accès refusé");
                return;
            }

            var pageFestival = new GestionFestivalesUserControl1();

            // Configuration de l'événement
            pageFestival.DemandeEditionManifestation += (festivalId, manifestationId) =>
            {
                var page = new AjouterManifestationUserControl(festivalId, manifestationId);

                page.DemandeRetour += () =>
                {
                    pageFestival.RafraichirAffichage(); // On rafraîchit les données
                    ChargerPage(pageFestival); // On recharge la MÊME instance
                };

                ChargerPage(page);
            };

            // NOUVEAU : ouverture des avis
            pageFestival.DemandeOuvertureAvis += (festivalId) =>
            {
                ChargerPage(new ModerationAvisUserControl(festivalId));
            };

            ChargerPage(pageFestival);
        }


        private void avisToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PeutAcceder(new Role[] { Role.Admin, Role.Moderateur, Role.Gestion }))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette page.", "Accès refusé");
                return;
            }

            ChargerPage(new ModerationAvisUserControl(null));
        }


        private void personnesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PeutAcceder(new Role[] { Role.Admin, Role.Gestion }))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette page.", "Accès refusé");
                return;
            }
            ChargerPage(new GestionPersonnesUserControl());
        }


        private void sponsorsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PeutAcceder(new Role[] { Role.Admin, Role.Gestion }))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette page.", "Accès refusé");
                return;
            }
            ChargerPage(new GestionSponsorsUserControl());
        }


        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChargerPage(new StatsUserControl());
        }


        private void recapFestivalsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PeutAcceder(new Role[] { Role.Admin, Role.Gestion }))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette page.", "Accès refusé");
                return;
            }
            ChargerPage(new ResumeFestivalUserControl());
        }


        private void actualitésToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!PeutAcceder(new Role[] { Role.Admin, Role.Moderateur, Role.Gestion }))
            {
                MessageBox.Show("Vous n'avez pas les droits pour accéder à cette page.", "Accès refusé");
                return;
            }

            ChargerPage(new GestionActualitesUserControl(this.idStaff));
        }

        private void déconnectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SessionUtilisateur.Deconnecter();
            Connexion menu = new Connexion();
            menu.Show();
            this.Close();
        }
    }
}
