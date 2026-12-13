using BCrypt.Net;
using Gestionnaire_CaleSons.Data;
using Gestionnaire_CaleSons.Models;
using Gestionnaire_CaleSons.Utils;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Gestionnaire_CaleSons.Services
{
    public class AuthenticationService
    {
        public bool Connecter(string email, string motDePasse)
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    // 1️⃣ On récupère l'utilisateur par email UNIQUEMENT
                    var staff = context.Staff
                        .FirstOrDefault(s => s.email == email);

                    if (staff == null)
                        return false;

                    // 2️⃣ Vérification du mot de passe hashé
                    bool motDePasseValide = BCrypt.Net.BCrypt.Verify(
                        motDePasse,
                        staff.mdp
                    );

                    if (!motDePasseValide)
                        return false;

                    // 3️⃣ Connexion OK
                    SessionUtilisateur.StaffConnecte = staff;
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur lors de la connexion : {ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return false;
            }
        }
    }
}
