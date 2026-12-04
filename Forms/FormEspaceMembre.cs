using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GestionClub
{
    // Espace du membre connecté. Cas d'utilisation (acteur : Membre) :
    // "Consulter le planning", "S'inscrire à une compétition", "Consulter ses résultats"
    public class FormEspaceMembre : Form
    {
        private readonly ClubContext db = new ClubContext();
        private readonly Club club;
        private readonly Membre membre;
        private int competitionSelectionneeId;

        private DataGridView dgvPlanning, dgvCompetitions, dgvResultats;

        public FormEspaceMembre(int membreId)
        {
            club = new Club("Club Sportif de Carthage", "Carthage, Tunis", db);
            membre = club.RechercherMembre(membreId);

            InitialiserInterface();
            ChargerTout();
        }

        private void InitialiserInterface()
        {
            Ui.PreparerFenetre(this, "Espace membre", 1000, 600);

            Controls.Add(Ui.CreerTitre($"Bonjour {membre.Prenom} {membre.Nom}", 15, 12));

            Label lblCotisation = new Label
            {
                AutoSize = true,
                Location = new Point(18, 48),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            if (membre.CotisationPayee)
            {
                lblCotisation.Text = "Cotisation payée";
                lblCotisation.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblCotisation.Text = "Cotisation non payée : vous ne pouvez pas vous inscrire aux compétitions. " +
                                     "Contactez l'administration du club.";
                lblCotisation.ForeColor = Color.DarkRed;
            }
            Controls.Add(lblCotisation);

            TabControl onglets = new TabControl { Location = new Point(15, 80), Size = new Size(970, 505) };
            Controls.Add(onglets);

            // --- Onglet 1 : planning
            TabPage ongletPlanning = new TabPage("Planning des entraînements");
            dgvPlanning = Ui.CreerGrille(0, 0, 100, 100);
            dgvPlanning.Dock = DockStyle.Fill;
            ongletPlanning.Controls.Add(dgvPlanning);
            onglets.TabPages.Add(ongletPlanning);

            // --- Onglet 2 : compétitions à venir + inscription
            TabPage ongletCompetitions = new TabPage("Compétitions à venir");
            Panel panneauBas = new Panel { Dock = DockStyle.Bottom, Height = 50 };
            panneauBas.Controls.Add(Ui.CreerBouton("M'inscrire à la compétition sélectionnée", 10, 8, 320, 34, BtnInscrire_Click));
            dgvCompetitions = Ui.CreerGrille(0, 0, 100, 100);
            dgvCompetitions.Dock = DockStyle.Fill;
            dgvCompetitions.CellClick += (s, e) => competitionSelectionneeId = Ui.IdLigne(dgvCompetitions, e.RowIndex);
            ongletCompetitions.Controls.Add(panneauBas);
            ongletCompetitions.Controls.Add(dgvCompetitions);
            dgvCompetitions.BringToFront();   // la grille occupe la place restante au-dessus du bouton
            onglets.TabPages.Add(ongletCompetitions);

            // --- Onglet 3 : mes résultats
            TabPage ongletResultats = new TabPage("Mes compétitions et résultats");
            dgvResultats = Ui.CreerGrille(0, 0, 100, 100);
            dgvResultats.Dock = DockStyle.Fill;
            ongletResultats.Controls.Add(dgvResultats);
            onglets.TabPages.Add(ongletResultats);
        }

        private void ChargerTout()
        {
            ChargerPlanning();
            ChargerCompetitions();
            ChargerResultats();
        }

        // Séances à venir, avec l'indication "Je participe"
        private void ChargerPlanning()
        {
            DateTime maintenant = DateTime.Now;
            List<SeanceEntrainement> seances = club.Seances.FindAll(s => !s.Annulee && s.Date + s.Duree > maintenant);

            dgvPlanning.DataSource = seances.Select(s => new
            {
                Date = s.Date.ToString("dddd dd/MM/yyyy"),
                Horaire = Ui.Horaire(s.Date, s.Duree),
                Discipline = s.Discipline.Nom,
                Entraîneur = s.Entraineur.ToString(),
                s.Lieu,
                Participation = s.Participants.Any(p => p.Id == membre.Id) ? "Oui" : "Non"
            }).ToList();
        }

        // Compétitions d'aujourd'hui ou à venir, avec l'indication "Inscrit"
        private void ChargerCompetitions()
        {
            competitionSelectionneeId = 0;
            DateTime aujourdhui = DateTime.Today;
            List<Competition> competitions = club.Competitions.FindAll(c => c.Date.Date >= aujourdhui);

            dgvCompetitions.DataSource = competitions.Select(c => new
            {
                c.Id,
                c.Nom,
                Discipline = c.Discipline.Nom,
                Date = c.Date.ToString("dd/MM/yyyy"),
                c.Lieu,
                Catégorie = c.Categorie,
                Inscrit = c.Inscriptions.Any(i => i.Membre.Id == membre.Id) ? "Oui" : "Non"
            }).ToList();
        }

        // Toutes les compétitions du membre, avec le résultat s'il existe
        private void ChargerResultats()
        {
            DateTime aujourdhui = DateTime.Today;

            dgvResultats.DataSource = club.InscriptionsDuMembre(membre.Id).Select(i => new
            {
                Compétition = i.Competition.Nom,
                Discipline = i.Competition.Discipline.Nom,
                Date = i.Competition.Date.ToString("dd/MM/yyyy"),
                Résultat = !string.IsNullOrWhiteSpace(i.Resultat)
                    ? i.Resultat
                    : (i.Competition.Date.Date > aujourdhui ? "À venir" : "En attente du résultat")
            }).ToList();
        }

        private void BtnInscrire_Click(object sender, EventArgs e)
        {
            if (competitionSelectionneeId == 0)
            {
                Ui.Avertir("Sélectionnez une compétition dans la liste.");
                return;
            }
            if (!membre.CotisationPayee)
            {
                Ui.Avertir("Votre cotisation n'est pas payée : vous ne pouvez pas vous inscrire à une compétition.");
                return;
            }

            Competition c = club.RechercherCompetition(competitionSelectionneeId);
            if (c == null) return;

            if (c.Date.Date < DateTime.Today)
            {
                Ui.Avertir("Cette compétition a déjà eu lieu.");
                return;
            }

            if (!Ui.Confirmer($"Confirmer votre inscription à « {c.Nom} » du {c.Date:dd/MM/yyyy} ?")) return;

            try
            {
                c.InscrireMembre(membre);                // méthode du diagramme de classes
                club.ModifierCompetition(c);

                ChargerTout();
                Ui.Info("Inscription enregistrée. Bonne compétition !");
            }
            catch (InvalidOperationException ex)
            {
                Ui.Avertir(ex.Message);                   // ex. "déjà inscrit"
            }
            catch (Exception ex)
            {
                Ui.Erreur(ex);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
