using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GestionClub
{
    // Cas d'utilisation "Consulter le planning" (lecture seule)
    public class FormPlanning : Form
    {
        private readonly ClubContext db = new ClubContext();
        private readonly Club club;

        private CheckBox chkTout;
        private DataGridView dgvPlanning;

        public FormPlanning()
        {
            club = new Club("Club Sportif de Carthage", "Carthage, Tunis", db);

            Ui.PreparerFenetre(this, "Planning des entraînements", 980, 520);
            Controls.Add(Ui.CreerTitre("Planning des entraînements", 15, 12));

            chkTout = new CheckBox
            {
                Text = "Afficher aussi les séances passées et annulées",
                Location = new Point(620, 20),
                AutoSize = true
            };
            chkTout.CheckedChanged += (s, e) => ChargerPlanning();
            Controls.Add(chkTout);

            dgvPlanning = Ui.CreerGrille(15, 55, 950, 450);
            Controls.Add(dgvPlanning);

            ChargerPlanning();
        }

        private void ChargerPlanning()
        {
            DateTime maintenant = DateTime.Now;
            List<SeanceEntrainement> seances = club.Seances;

            if (!chkTout.Checked)
                seances = seances.FindAll(s => !s.Annulee && s.Date + s.Duree > maintenant);

            dgvPlanning.DataSource = seances.Select(s => new
            {
                s.Id,
                Date = s.Date.ToString("dddd dd/MM/yyyy"),
                Horaire = Ui.Horaire(s.Date, s.Duree),
                Discipline = s.Discipline.Nom,
                Entraîneur = s.Entraineur.ToString(),
                s.Lieu,
                Participants = s.Participants.Count,
                Statut = s.Annulee ? "Annulée" : (s.Date + s.Duree < maintenant ? "Terminée" : "Prévue")
            }).ToList();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            db.Dispose();
            base.OnFormClosed(e);
        }
    }
}