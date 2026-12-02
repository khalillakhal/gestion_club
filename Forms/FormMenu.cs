using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionClub
{
    // Menu d'un rôle : une liste de boutons, un par fonctionnalité
    public class FormMenu : Form
    {
        private int y = 80;

        public FormMenu(string titre)
        {
            Ui.PreparerFenetre(this, titre, 420, 140);
            Controls.Add(Ui.CreerTitre(titre, 25, 25));
        }

        public void AjouterBouton(string texte, Action action)
        {
            Controls.Add(Ui.CreerBouton(texte, 50, y, 320, 44, (s, e) => action()));
            y += 54;
            ClientSize = new Size(420, y + 20);
        }

        public void AjouterRetour()
        {
            y += 10;
            Controls.Add(Ui.CreerBouton("Retour à l'accueil", 50, y, 320, 36, (s, e) => Close()));
            y += 46;
            ClientSize = new Size(420, y + 20);
        }
    }
}