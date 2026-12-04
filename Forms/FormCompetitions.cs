using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GestionClub
{
    // Cas d'utilisation "Créer une compétition" et "Gérer les inscriptions aux compétitions"
    // (acteur : Administrateur)
    public class FormCompetitions : Form
    {
        private static readonly string[] Categories =
            { "Poussin", "Benjamin", "Minime", "Cadet", "Junior", "Senior", "Vétéran" };

        private readonly ClubContext db = new ClubContext();
        private readonly Club club;
        private Competition competitionSelectionnee;
        private int membreInscritSelectionneId;

        private TextBox txtNom, txtLieu;
        private ComboBox cmbDiscipline, cmbCategorie, cmbMembre;
        private DateTimePicker dtpDate;
        private DataGridView dgvCompetitions, dgvInscrits;
        private GroupBox grpInscriptions;

        public FormCompetitions()
        {
            club = new Club("Club Sportif de Carthage", "Carthage, Tunis", db);
            InitialiserInterface();
            ChargerListes();
            ChargerCompetitions();
            ChargerInscrits();
        }

        // ---------------------------------------------------------------
        // Interface
        // ---------------------------------------------------------------
        private void InitialiserInterface()
        {
            Ui.PreparerFenetre(this, "Compétitions et inscriptions", 1180, 640);

            // --- Fiche de la compétition (à gauche)
            GroupBox grp = new GroupBox { Text = "Compétition", Location = new Point(12, 12), Size = new Size(330, 615) };
            Controls.Add(grp);

            int y = 30;
            grp.Controls.Add(Ui.CreerLabel("Nom :", 10, y));
            txtNom = new TextBox { Location = new Point(120, y), Width = 195 };
            grp.Controls.Add(txtNom);
            y += 35;

            grp.Controls.Add(Ui.CreerLabel("Discipline :", 10, y));
            cmbDiscipline = new ComboBox { Location = new Point(120, y), Width = 195, DropDownStyle = ComboBoxStyle.DropDownList };
            grp.Controls.Add(cmbDiscipline);
            y += 35;

            grp.Controls.Add(Ui.CreerLabel("Date :", 10, y));
            dtpDate = new DateTimePicker { Location = new Point(120, y), Width = 195, Format = DateTimePickerFormat.Short };
            grp.Controls.Add(dtpDate);
            y += 35;

            grp.Controls.Add(Ui.CreerLabel("Lieu :", 10, y));
            txtLieu = new TextBox { Location = new Point(120, y), Width = 195 };
            grp.Controls.Add(txtLieu);
            y += 35;

            grp.Controls.Add(Ui.CreerLabel("Catégorie :", 10, y));
            cmbCategorie = new ComboBox { Location = new Point(120, y), Width = 195, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategorie.Items.AddRange(Categories);
            grp.Controls.Add(cmbCategorie);
            y += 50;

            grp.Controls.Add(Ui.CreerBouton("Créer", 10, y, 150, 34, BtnCreer_Click));
            grp.Controls.Add(Ui.CreerBouton("Modifier", 170, y, 150, 34, BtnModifier_Click));
            y += 42;
            grp.Controls.Add(Ui.CreerBouton("Supprimer", 10, y, 150, 34, BtnSupprimer_Click));
            grp.Controls.Add(Ui.CreerBouton("Vider les champs", 170, y, 150, 34, (s, e) => ViderChamps()));

            // --- Liste des compétitions (en haut à droite)
            Controls.Add(Ui.CreerLabel("Compétitions (cliquez sur une ligne pour la sélectionner) :", 355, 12));
            dgvCompetitions = Ui.CreerGrille(355, 35, 810, 250);
            dgvCompetitions.CellClick += DgvCompetitions_CellClick;
            Controls.Add(dgvCompetitions);

            // --- Inscriptions de la compétition sélectionnée (en bas à droite)
            grpInscriptions = new GroupBox { Location = new Point(355, 295), Size = new Size(810, 332) };
            Controls.Add(grpInscriptions);

            grpInscriptions.Controls.Add(Ui.CreerLabel("Membre :", 10, 28));
            cmbMembre = new ComboBox { Location = new Point(80, 28), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            grpInscriptions.Controls.Add(cmbMembre);
            grpInscriptions.Controls.Add(Ui.CreerBouton("Inscrire", 355, 24, 140, 32, BtnInscrire_Click));
            grpInscriptions.Controls.Add(Ui.CreerBouton("Désinscrire", 505, 24, 140, 32, BtnDesinscrire_Click));

            dgvInscrits = Ui.CreerGrille(10, 68, 790, 255);
            dgvInscrits.CellClick += (s, e) => membreInscritSelectionneId = Ui.IdLigne(dgvInscrits, e.RowIndex);
            grpInscriptions.Controls.Add(dgvInscrits);

            ViderChamps();
        }

        // ---------------------------------------------------------------
        // Lecture
        // ---------------------------------------------------------------
        private void ChargerListes()
        {
            cmbDiscipline.DataSource = club.Disciplines;
            cmbMembre.DataSource = club.Membres;
        }

        private void ChargerCompetitions()
        {
            DateTime aujourdhui = DateTime.Today;

            dgvCompetitions.DataSource = club.Competitions.Select(c => new
            {
                c.Id,
                c.Nom,
                Discipline = c.Discipline.Nom,
                Date = c.Date.ToString("dd/MM/yyyy"),
                c.Lieu,
                Catégorie = c.Categorie,
                Inscrits = c.Inscriptions.Count,
                Statut = c.Date.Date < aujourdhui ? "Passée" : (c.Date.Date == aujourdhui ? "Aujourd'hui" : "À venir")
            }).ToList();
        }

        private void ChargerInscrits()
        {
            membreInscritSelectionneId = 0;

            if (competitionSelectionnee == null)
            {
                grpInscriptions.Text = "Inscriptions : sélectionnez une compétition dans la liste";
                dgvInscrits.DataSource = null;
                return;
            }

            grpInscriptions.Text = $"Inscriptions à « {competitionSelectionnee.Nom} » du {competitionSelectionnee.Date:dd/MM/yyyy}";

            dgvInscrits.DataSource = competitionSelectionnee.Inscriptions.Select(i => new
            {
                Id = i.Membre.Id,
                Membre = i.Membre.ToString(),
                Cotisation = i.Membre.CotisationPayee ? "Payée" : "Non payée",
                Inscription = i.DateInscription.ToString("dd/MM/yyyy"),
                Résultat = string.IsNullOrWhiteSpace(i.Resultat) ? "—" : i.Resultat
            }).ToList();
        }

        private void DgvCompetitions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int id = Ui.IdLigne(dgvCompetitions, e.RowIndex);
            if (id == 0) return;

            competitionSelectionnee = club.RechercherCompetition(id);
            if (competitionSelectionnee == null) return;

            txtNom.Text = competitionSelectionnee.Nom;
            cmbDiscipline.SelectedItem = competitionSelectionnee.Discipline;
            dtpDate.Value = competitionSelectionnee.Date;
            txtLieu.Text = competitionSelectionnee.Lieu;
            cmbCategorie.SelectedItem = competitionSelectionnee.Categorie;

            ChargerInscrits();
        }

        // ---------------------------------------------------------------
        // Créer / Modifier / Supprimer une compétition
        // ---------------------------------------------------------------
        private void BtnCreer_Click(object sender, EventArgs e)
        {
            if (!FormulaireValide(0)) return;

            try
            {
                Competition c = new Competition(0, txtNom.Text.Trim(), dtpDate.Value.Date, txtLieu.Text.Trim(),
                    (string)cmbCategorie.SelectedItem, (Discipline)cmbDiscipline.SelectedItem);
                club.AjouterCompetition(c);

                ChargerCompetitions();
                ViderChamps();
                Ui.Info("Compétition créée. Sélectionnez-la dans la liste pour y inscrire des membres.");
            }
            catch (Exception ex)
            {
                Ui.Erreur(ex);
            }
        }

        private void BtnModifier_Click(object sender, EventArgs e)
        {
            if (competitionSelectionnee == null)
            {
                Ui.Avertir("Sélectionnez d'abord une compétition dans la liste.");
                return;
            }
            if (competitionSelectionnee.Date.Date < DateTime.Today)
            {
                Ui.Avertir("Cette compétition a déjà eu lieu : elle ne peut plus être modifiée.");
                return;
            }
            if (!FormulaireValide(competitionSelectionnee.Id)) return;

            try
            {
                competitionSelectionnee.Nom = txtNom.Text.Trim();
                competitionSelectionnee.Discipline = (Discipline)cmbDiscipline.SelectedItem;
                competitionSelectionnee.Date = dtpDate.Value.Date;
                competitionSelectionnee.Lieu = txtLieu.Text.Trim();
                competitionSelectionnee.Categorie = (string)cmbCategorie.SelectedItem;

                club.ModifierCompetition(competitionSelectionnee);

                ChargerCompetitions();
                ChargerInscrits();
                Ui.Info("Compétition modifiée.");
            }
            catch (Exception ex)
            {
                Ui.Erreur(ex);
            }
        }

        private void BtnSupprimer_Click(object sender, EventArgs e)
        {
            if (competitionSelectionnee == null)
            {
                Ui.Avertir("Sélectionnez d'abord une compétition dans la liste.");
                return;
            }

            int nbInscrits = competitionSelectionnee.Inscriptions.Count;
            string message = $"Supprimer la compétition « {competitionSelectionnee.Nom} » ?";
            if (nbInscrits > 0)
                message += $"\n\nSes {nbInscrits} inscription(s) seront aussi supprimées.";

            if (!Ui.Confirmer(message)) return;

            try
            {
                club.SupprimerCompetition(competitionSelectionnee.Id);
                ChargerCompetitions();
                ViderChamps();
            }
            catch (Exception ex)
            {
                Ui.Erreur(ex);
            }
        }

        // ---------------------------------------------------------------
        // Inscriptions
        // ---------------------------------------------------------------
        private void BtnInscrire_Click(object sender, EventArgs e)
        {
            if (competitionSelectionnee == null)
            {
                Ui.Avertir("Sélectionnez d'abord une compétition dans la liste.");
                return;
            }
            if (competitionSelectionnee.Date.Date < DateTime.Today)
            {
                Ui.Avertir("Cette compétition a déjà eu lieu : les inscriptions sont fermées.");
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
                Ui.Avertir($"{m} n'a pas payé sa cotisation : il/elle ne peut pas être inscrit(e) à une compétition.");
                return;
            }

            try
            {
                competitionSelectionnee.InscrireMembre(m);     // méthode du diagramme de classes
                club.ModifierCompetition(competitionSelectionnee);

                ChargerCompetitions();
                ChargerInscrits();
            }
            catch (InvalidOperationException ex)
            {
                Ui.Avertir(ex.Message);                         // ex. "déjà inscrit"
            }
            catch (Exception ex)
            {
                Ui.Erreur(ex);
            }
        }

        private void BtnDesinscrire_Click(object sender, EventArgs e)
        {
            if (competitionSelectionnee == null)
            {
                Ui.Avertir("Sélectionnez d'abord une compétition dans la liste.");
                return;
            }
            if (membreInscritSelectionneId == 0)
            {
                Ui.Avertir("Sélectionnez un membre dans la liste des inscrits.");
                return;
            }
            if (competitionSelectionnee.Date.Date < DateTime.Today)
            {
                Ui.Avertir("Cette compétition a déjà eu lieu : on ne peut plus désinscrire un membre.");
                return;
            }

            Membre m = club.RechercherMembre(membreInscritSelectionneId);
            if (m == null) return;

            if (!Ui.Confirmer($"Désinscrire {m} de « {competitionSelectionnee.Nom} » ?")) return;

            try
            {
                competitionSelectionnee.DesinscrireMembre(m);
                club.ModifierCompetition(competitionSelectionnee);

                ChargerCompetitions();
                ChargerInscrits();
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

        // ---------------------------------------------------------------
        // Contrôles de saisie
        // idIgnore : Id de la compétition modifiée (0 pour une création)
        // ---------------------------------------------------------------
        private bool FormulaireValide(int idIgnore)
        {
            string nom = txtNom.Text.Trim();
            DateTime date = dtpDate.Value.Date;

            if (nom == "")
            {
                Ui.Avertir("Le nom de la compétition est obligatoire.");
                return false;
            }
            if (cmbDiscipline.SelectedItem == null)
            {
                Ui.Avertir("Choisissez une discipline.");
                return false;
            }
            if (txtLieu.Text.Trim() == "")
            {
                Ui.Avertir("Le lieu est obligatoire.");
                return false;
            }
            if (cmbCategorie.SelectedItem == null)
            {
                Ui.Avertir("Choisissez une catégorie.");
                return false;
            }
            if (date < DateTime.Today)
            {
                Ui.Avertir("La date de la compétition ne peut pas être dans le passé.");
                return false;
            }

            // Pas deux compétitions de même nom le même jour
            foreach (Competition c in club.Competitions)
            {
                if (c.Id != idIgnore &&
                    c.Date.Date == date &&
                    string.Equals(c.Nom.Trim(), nom, StringComparison.OrdinalIgnoreCase))
                {
                    Ui.Avertir($"Une compétition « {c.Nom} » existe déjà le {date:dd/MM/yyyy}.");
                    return false;
                }
            }

            return true;
        }

        private void ViderChamps()
        {
            competitionSelectionnee = null;
            txtNom.Clear();
            txtLieu.Clear();
            dtpDate.Value = DateTime.Today.AddDays(7);
            cmbCategorie.SelectedItem = "Senior";
            dgvCompetitions.ClearSelection();
            ChargerInscrits();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            db.Dispose();
            base.OnFormClosed(e);
        }
    }
}
