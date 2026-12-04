using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GestionClub
{
    // Identification du membre avant d'ouvrir son espace
    public class FormChoixMembre : Form
    {
        private ComboBox cmbMembre;

        public int MembreId { get; private set; }

        public FormChoixMembre()
        {
            Ui.PreparerFenetre(this, "Espace membre", 400, 190);

            Controls.Add(Ui.CreerTitre("Identification", 25, 20));
            Controls.Add(Ui.CreerLabel("Vous êtes :", 25, 75));

            cmbMembre = new ComboBox { Location = new Point(120, 75), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
            Controls.Add(cmbMembre);

            Controls.Add(Ui.CreerBouton("Continuer", 120, 125, 120, 36, BtnContinuer_Click));
            Controls.Add(Ui.CreerBouton("Annuler", 250, 125, 120, 36, (s, e) => { DialogResult = DialogResult.Cancel; Close(); }));

            // Lecture de la liste des membres, puis fermeture de la connexion
            using (ClubContext db = new ClubContext())
            {
                Club club = new Club("Club Sportif de Carthage", "Carthage, Tunis", db);
                List<Membre> membres = club.Membres;
                cmbMembre.DataSource = membres;
            }
        }

        private void BtnContinuer_Click(object sender, EventArgs e)
        {
            Membre m = cmbMembre.SelectedItem as Membre;
            if (m == null)
            {
                Ui.Avertir("Choisissez votre nom dans la liste.");
                return;
            }

            MembreId = m.Id;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
