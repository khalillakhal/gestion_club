using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GestionClub
{
    // Cas d'utilisation "Enregistrer les résultats" (acteur : Entraîneur)
    public class FormResultats : Form
    {
        private const int LongueurMaxResultat = 100;

        private readonly ClubContext db = new ClubContext();
        private readonly Club club;
        private Competition competitionSelectionnee;
        private int membreSelectionneId;

        private DataGridView dgvCompetitions, dgvInscrits;
        private GroupBox grpResultats;
        private TextBox txtResultat;

        public FormResultats()
        {
            club = new Club("Club Sportif de Carthage", "Carthage, Tunis", db);
            InitialiserInterface();
            ChargerCompetitions();
            ChargerInscrits();
        }

        private void InitialiserInterface()
        {
            Ui.PreparerFenetre(this, "Résultats des compétitions", 1180, 560);

            // --- Compétitions (à gauche)
            Controls.Add(Ui.CreerLabel("Compétitions (cliquez sur une compétition) :", 12, 12));
            dgvCompetitions = Ui.CreerGrille(12, 35, 620, 510);
            dgvCompetitions.CellClick += DgvCompetitions_CellClick;
            Controls.Add(dgvCompetitions);

            // --- Inscrits et résultats (à droite)
            grpResultats = new GroupBox { Location = new Point(645, 12), Size = new Size(520, 533) };
            Controls.Add(grpResultats);

            dgvInscrits = Ui.CreerGrille(10, 30, 500, 400);
            dgvInscrits.CellClick += DgvInscrits_CellClick;
            grpResultats.Controls.Add(dgvInscrits);

            grpResultats.Controls.Add(Ui.CreerLabel("Résultat :", 10, 448));
            txtResultat = new TextBox { Location = new Point(85, 448), Width = 425, MaxLength = LongueurMaxResultat };
            grpResultats.Controls.Add(txtResultat);

            grpResultats.Controls.Add(Ui.CreerBouton("Enregistrer le résultat", 85, 485, 220, 34, BtnEnregistrer_Click));
        }

        // ---------------------------------------------------------------
        // Lecture
        // ---------------------------------------------------------------
        private void ChargerCompetitions()
        {
            DateTime aujourdhui = DateTime.Today;

            dgvCompetitions.DataSource = club.Competitions.Select(c => new
            {
                c.Id,
                c.Nom,
                Discipline = c.Discipline.Nom,
                Date = c.Date.ToString("dd/MM/yyyy"),
                Inscrits = c.Inscriptions.Count,
                Résultats = $"{c.Inscriptions.Count(i => !string.IsNullOrWhiteSpace(i.Resultat))}/{c.Inscriptions.Count}",
                Statut = c.Date.Date > aujourdhui ? "À venir" : "Terminée"
            }).ToList();
        }

        private void ChargerInscrits()
        {
            membreSelectionneId = 0;
            txtResultat.Clear();

            if (competitionSelectionnee == null)
            {
                grpResultats.Text = "Résultats : sélectionnez une compétition dans la liste";
                dgvInscrits.DataSource = null;
                return;
            }

            grpResultats.Text = $"Résultats de « {competitionSelectionnee.Nom} » du {competitionSelectionnee.Date:dd/MM/yyyy}";

            dgvInscrits.DataSource = competitionSelectionnee.Inscriptions.Select(i => new
            {
                Id = i.Membre.Id,
                Membre = i.Membre.ToString(),
                Résultat = string.IsNullOrWhiteSpace(i.Resultat) ? "—" : i.Resultat
            }).ToList();
        }

        private void DgvCompetitions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = Ui.IdLigne(dgvCompetitions, e.RowIndex);
            if (id == 0) return;

            competitionSelectionnee = club.RechercherCompetition(id);
            ChargerInscrits();
        }

        // Clic sur un inscrit : on affiche son résultat actuel pour le modifier
        private void DgvInscrits_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            membreSelectionneId = Ui.IdLigne(dgvInscrits, e.RowIndex);
            if (membreSelectionneId == 0 || competitionSelectionnee == null) return;

            Inscription inscription = competitionSelectionnee.Inscriptions.FirstOrDefault(i => i.Membre.Id == membreSelectionneId);
            txtResultat.Text = inscription != null && inscription.Resultat != null ? inscription.Resultat : "";
        }

        // ---------------------------------------------------------------
        // Enregistrer un résultat
        // ---------------------------------------------------------------
        private void BtnEnregistrer_Click(object sender, EventArgs e)
        {
            if (competitionSelectionnee == null)
            {
                Ui.Avertir("Sélectionnez d'abord une compétition dans la liste.");
                return;
            }
            if (competitionSelectionnee.Date.Date > DateTime.Today)
            {
                Ui.Avertir($"Cette compétition n'a pas encore eu lieu (le {competitionSelectionnee.Date:dd/MM/yyyy}) : " +
                           "les résultats ne peuvent pas encore être saisis.");
                return;
            }
            if (membreSelectionneId == 0)
            {
                Ui.Avertir("Sélectionnez un membre dans la liste des inscrits.");
                return;
            }

            string resultat = txtResultat.Text.Trim();
            if (resultat == "")
            {
                Ui.Avertir("Saisissez un résultat (ex. : 1ère place, 3e place, Éliminé en quart de finale).");
                return;
            }

            Membre m = club.RechercherMembre(membreSelectionneId);
            if (m == null) return;

            try
            {
                competitionSelectionnee.EnregistrerResultat(m, resultat);   // méthode du diagramme de classes
                club.ModifierCompetition(competitionSelectionnee);

                ChargerCompetitions();
                ChargerInscrits();
                Ui.Info($"Résultat de {m} enregistré.");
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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
