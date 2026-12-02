using System;
using System.Drawing;
using System.Windows.Forms;

namespace GestionClub
{
    // Outils communs aux fenêtres : même style de boutons, de grilles et de messages partout
    internal static class Ui
    {
        public static Label CreerTitre(string texte, int x, int y)
        {
            return new Label
            {
                Text = texte,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        public static Label CreerLabel(string texte, int x, int y)
        {
            return new Label { Text = texte, Location = new Point(x, y + 3), AutoSize = true };
        }

        public static Button CreerBouton(string texte, int x, int y, int largeur, int hauteur, EventHandler action)
        {
            Button b = new Button { Text = texte, Location = new Point(x, y), Size = new Size(largeur, hauteur) };
            b.Click += action;
            return b;
        }

        // Grille en lecture seule, sélection d'une ligne entière
        public static DataGridView CreerGrille(int x, int y, int largeur, int hauteur)
        {
            return new DataGridView
            {
                Location = new Point(x, y),
                Size = new Size(largeur, hauteur),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                BackgroundColor = SystemColors.Window
            };
        }

        // Id de la ligne cliquée (colonne "Id"), ou 0
        public static int IdLigne(DataGridView grille, int indexLigne)
        {
            if (indexLigne < 0 || indexLigne >= grille.Rows.Count)
                return 0;

            object valeur = grille.Rows[indexLigne].Cells["Id"].Value;
            return valeur == null ? 0 : (int)valeur;
        }

        // Fenêtre de taille fixe, centrée
        public static void PreparerFenetre(Form f, string titre, int largeur, int hauteur)
        {
            f.Text = titre;
            f.ClientSize = new Size(largeur, hauteur);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.FormBorderStyle = FormBorderStyle.FixedSingle;
            f.MaximizeBox = false;
        }

        public static void Info(string message)
        {
            MessageBox.Show(message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Avertir(string message)
        {
            MessageBox.Show(message, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirmer(string message)
        {
            return MessageBox.Show(message, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void Erreur(Exception ex)
        {
            string message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            MessageBox.Show("Erreur : " + message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Ex. "18:00 - 19:30"
        public static string Horaire(DateTime debut, TimeSpan duree)
        {
            return $"{debut:HH:mm} - {debut + duree:HH:mm}";
        }
    }
}