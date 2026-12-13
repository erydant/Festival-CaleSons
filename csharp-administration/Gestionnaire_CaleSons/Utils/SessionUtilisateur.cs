using Gestionnaire_CaleSons.Models;

namespace Gestionnaire_CaleSons.Utils
{
    public static class SessionUtilisateur
    {
        public static Staff StaffConnecte { get; set; }

        public static void Deconnecter()
        {
            StaffConnecte = null;
        }

        public static bool EstConnecte()
        {
            return StaffConnecte != null;
        }
    }
}