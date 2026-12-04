using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionClub
{
    // Fenêtre d'accueil : l'utilisateur choisit son rôle.
    // Les trois rôles correspondent aux acteurs du diagramme de cas d'utilisation.
    public class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            Ui.PreparerFenetre(this, "Club Sportif de Carthage", 460, 400);

            Controls.Add(new Label
            {
                Text = "Gestion du club sportif",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(95, 25)
            });
            Controls.Add(new Label
            {
                Text = "Qui êtes-vous ?",
                Font = new Font("Segoe UI", 11),
                AutoSize = true,
                Location = new Point(172, 70)
            });

            Controls.Add(Ui.CreerBouton("Administrateur", 115, 115, 230, 48, (s, e) => OuvrirEspaceAdministrateur()));
            Controls.Add(Ui.CreerBouton("Entraîneur", 115, 175, 230, 48, (s, e) => OuvrirEspaceEntraineur()));
            Controls.Add(Ui.CreerBouton("Membre", 115, 235, 230, 48, (s, e) => OuvrirEspaceMembre()));
            Controls.Add(Ui.CreerBouton("Quitter", 115, 320, 230, 38, (s, e) => Application.Exit()));
        }

        private void OuvrirEspaceAdministrateur()
        {
            FormMenu menu = new FormMenu("Espace administrateur");
            menu.AjouterBouton("Gestion des membres et des cotisations", () => new FormMembres().ShowDialog());
            menu.AjouterBouton("Compétitions et inscriptions", () => new FormCompetitions().ShowDialog());
            menu.AjouterBouton("Consulter le planning", () => new FormPlanning().ShowDialog());
            menu.AjouterRetour();
            menu.ShowDialog();
        }

        private void OuvrirEspaceEntraineur()
        {
            FormMenu menu = new FormMenu("Espace entraîneur");
            menu.AjouterBouton("Planifier les séances (planning)", () => new FormSeances().ShowDialog());
            menu.AjouterBouton("Participants aux séances", () => new FormParticipants().ShowDialog());
            menu.AjouterBouton("Résultats des compétitions", () => new FormResultats().ShowDialog());
            menu.AjouterRetour();
            menu.ShowDialog();
        }

        private void OuvrirEspaceMembre()
        {
            // Le membre doit d'abord s'identifier (choisir son nom)
            FormChoixMembre choix = new FormChoixMembre();
            if (choix.ShowDialog() == DialogResult.OK)
            {
                new FormEspaceMembre(choix.MembreId).ShowDialog();
            }
        }
    }
}
