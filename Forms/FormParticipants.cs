using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GestionClub
{
    // Cas d'utilisation "Gérer les participants aux séances" (acteur : Entraîneur)
    public class FormParticipants : Form
    {
        private readonly ClubContext db = new ClubContext();
        private readonly Club club;
        private SeanceEntrainement seanceSelectionnee;
        private int participantSelectionneId;

        private DataGridView dgvSeances, dgvParticipants;
        private ComboBox cmbMembre;
        private GroupBox grpParticipants;

        public FormParticipants()
        {
            club = new Club("Club Sportif de Carthage", "Carthage, Tunis", db);
            InitialiserInterface();
            cmbMembre.DataSource = club.Membres;
            ChargerSeances();
            ChargerParticipants();
        }

        private void InitialiserInterface()
        {
            Ui.PreparerFenetre(this, "Participants aux séances", 1180, 560);

            // --- Séances à venir (à gauche)
            Controls.Add(Ui.CreerLabel("Séances à venir (cliquez sur une séance) :", 12, 12));
            dgvSeances = Ui.CreerGrille(12, 35, 620, 510);
            dgvSeances.CellClick += DgvSeances_CellClick;
            Controls.Add(dgvSeances);

            // --- Participants de la séance sélectionnée (à droite)
            grpParticipants = new GroupBox { Location = new Point(645, 12), Size = new Size(520, 533) };
            Controls.Add(grpParticipants);

            grpParticipants.Controls.Add(Ui.CreerLabel("Membre :", 10, 30));
            cmbMembre = new ComboBox { Location = new Point(80, 30), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            grpParticipants.Controls.Add(cmbMembre);

            grpParticipants.Controls.Add(Ui.CreerBouton("Ajouter", 355, 26, 150, 32, BtnAjouter_Click));
            grpParticipants.Controls.Add(Ui.CreerBouton("Retirer le participant sélectionné", 10, 485, 250, 34, BtnRetirer_Click));

            dgvParticipants = Ui.CreerGrille(10, 70, 500, 405);
            dgvParticipants.CellClick += (s, e) => participantSelectionneId = Ui.IdLigne(dgvParticipants, e.RowIndex);
            grpParticipants.Controls.Add(dgvParticipants);
        }

        // ---------------------------------------------------------------
        // Lecture
        // ---------------------------------------------------------------
        private void ChargerSeances()
        {
            DateTime maintenant = DateTime.Now;

            // Seulement les séances non annulées qui n'ont pas encore commencé
            List<SeanceEntrainement> seances = club.Seances.FindAll(s => !s.Annulee && s.Date > maintenant);

            dgvSeances.DataSource = seances.Select(s => new
            {
                s.Id,
                Date = s.Date.ToString("dd/MM/yyyy"),
                Horaire = Ui.Horaire(s.Date, s.Duree),
                Discipline = s.Discipline.Nom,
                Entraîneur = s.Entraineur.ToString(),
                s.Lieu,
                Participants = s.Participants.Count
            }).ToList();
        }

        private void ChargerParticipants()
        {
            participantSelectionneId = 0;

            if (seanceSelectionnee == null)
            {
                grpParticipants.Text = "Participants : sélectionnez une séance dans la liste";
                dgvParticipants.DataSource = null;
                return;
            }

            grpParticipants.Text = $"Participants : {seanceSelectionnee.Discipline.Nom} le " +
                                   $"{seanceSelectionnee.Date:dd/MM/yyyy} ({Ui.Horaire(seanceSelectionnee.Date, seanceSelectionnee.Duree)})";

            dgvParticipants.DataSource = seanceSelectionnee.Participants.Select(m => new
            {
                m.Id,
                Membre = m.ToString(),
                Téléphone = m.Telephone,
                Cotisation = m.CotisationPayee ? "Payée" : "Non payée"
            }).ToList();
        }

        private void DgvSeances_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = Ui.IdLigne(dgvSeances, e.RowIndex);
            if (id == 0) return;

            seanceSelectionnee = club.RechercherSeance(id);
            ChargerParticipants();
        }

        // ---------------------------------------------------------------
        // Ajouter / Retirer un participant
        // ---------------------------------------------------------------
        private void BtnAjouter_Click(object sender, EventArgs e)
        {
            if (seanceSelectionnee == null)
            {
                Ui.Avertir("Sélectionnez d'abord une séance dans la liste.");
                return;
            }

            Membre m = cmbMembre.SelectedItem as Membre;
            if (m == null)
            {
                Ui.Avertir("Choisissez un membre.");
                return;
            }
            if (!m.CotisationPayee)
            {
                Ui.Avertir($"{m} n'a pas payé sa cotisation : il/elle ne peut pas participer aux séances.");
                return;
            }
            if (seanceSelectionnee.Date <= DateTime.Now)
            {
                Ui.Avertir("Cette séance a déjà commencé : on ne peut plus ajouter de participant.");
                return;
            }

            // Un membre ne peut pas être dans deux séances au même moment
            SeanceEntrainement conflit = SeanceEnConflit(m, seanceSelectionnee);
            if (conflit != null)
            {
                Ui.Avertir($"{m} participe déjà à une séance de {conflit.Discipline.Nom} le " +
                           $"{conflit.Date:dd/MM/yyyy} de {Ui.Horaire(conflit.Date, conflit.Duree)}.");
                return;
            }

            try
            {
                seanceSelectionnee.AjouterParticipant(m);      // méthode du diagramme de classes
                club.ModifierSeance(seanceSelectionnee);

                ChargerSeances();
                ChargerParticipants();
            }
            catch (InvalidOperationException ex)
            {
                Ui.Avertir(ex.Message);                         // ex. "participe déjà"
            }
            catch (Exception ex)
            {
                Ui.Erreur(ex);
            }
        }

        private void BtnRetirer_Click(object sender, EventArgs e)
        {
            if (seanceSelectionnee == null)
            {
                Ui.Avertir("Sélectionnez d'abord une séance dans la liste.");
                return;
            }
            if (participantSelectionneId == 0)
            {
                Ui.Avertir("Sélectionnez un participant dans la liste.");
                return;
            }

            Membre m = club.RechercherMembre(participantSelectionneId);
            if (m == null) return;

            if (!Ui.Confirmer($"Retirer {m} de cette séance ?")) return;

            try
            {
                seanceSelectionnee.RetirerParticipant(m);
                club.ModifierSeance(seanceSelectionnee);

                ChargerSeances();
                ChargerParticipants();
            }
            catch (InvalidOperationException ex)
            {
                Ui.Avertir(ex.Message);
            }
            catch (Exception ex)
            {
                Ui.Erreur(ex);
            }
        }

        // Autre séance (non annulée) du membre qui chevauche la séance donnée, ou null
        private SeanceEntrainement SeanceEnConflit(Membre m, SeanceEntrainement seance)
        {
            DateTime debut = seance.Date;
            DateTime fin = seance.Date + seance.Duree;

            foreach (SeanceEntrainement s in club.Seances)
            {
                if (s.Id == seance.Id || s.Annulee)
                    continue;

                bool chevauche = s.Date < fin && debut < s.Date + s.Duree;
                if (chevauche && s.Participants.Any(p => p.Id == m.Id))
                    return s;
            }

            return null;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
