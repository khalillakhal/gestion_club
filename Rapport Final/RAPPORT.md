# Rapport – Mini-projet « Gestion d'un club sportif »

**ENICarthage – GSIL2 – Programmation Avancée (C#.NET) – 2026/2027**
**Binôme :** Khalil Lakhal & Mohamed Mustapha Dhifallah
**Encadrant :** M. Omar Kallel
**Dépôt :** https://github.com/khalillakhal/gestion_club

---

## 1. Présentation de l'application

**GestionClub** est une application de bureau qui informatise la gestion d'un club sportif : membres, cotisations, entraîneurs, séances d'entraînement, compétitions, inscriptions et résultats.

**Technologies :** C# / .NET 10, Windows Forms, Entity Framework Core 10 (approche *Code First*, migrations), base SQLite.

Au lancement, l'écran **« Qui êtes-vous ? »** propose trois profils. Chaque profil n'accède qu'aux fonctions qui le concernent :

| Profil | Fonctionnalités |
|---|---|
| **Administrateur** | Gérer les membres (ajout, modification, suppression, recherche) et leurs cotisations · Créer, modifier et supprimer les compétitions · Inscrire et désinscrire des membres · Consulter le planning |
| **Entraîneur** | Planifier, modifier et annuler les séances d'entraînement · Gérer les participants aux séances · Enregistrer les résultats des compétitions |
| **Membre** | Choisir son nom, puis accéder à son espace personnel : planning des séances (avec sa participation), compétitions à venir et inscription en un clic, historique de ses compétitions et résultats |

---

## 2. Conception

### 2.1 Diagramme de cas d'utilisation (vue générale)

![Diagramme de cas d'utilisation](docs/diagramme_cas_utilisation.png)

- **Administrateur** : inscrire un membre, modifier ou supprimer un membre, gérer les cotisations, créer une compétition, gérer les inscriptions aux compétitions, consulter le planning.
- **Entraîneur** : planifier une séance, gérer les participants aux séances, enregistrer les résultats, consulter le planning.
- **Membre** : consulter le planning, s'inscrire à une compétition, consulter ses résultats.

### 2.2 Diagramme de classes

![Diagramme de classes](docs/diagramme_classes.png)

- **`Personne`** (abstraite) regroupe les données communes (nom, prénom, date de naissance, téléphone). **`Membre`** et **`Entraineur`** en héritent.
- **`Club`** est la classe de service. Elle possède les membres, emploie les entraîneurs, propose les disciplines et organise séances et compétitions. Toutes les opérations CRUD passent par elle, qui s'appuie sur **`ClubContext`** (le `DbContext` d'EF Core).
- Une **`SeanceEntrainement`** est animée par un entraîneur, concerne une discipline et réunit de 0 à n membres participants.
- Une **`Competition`** concerne une discipline. Les membres s'y inscrivent via la classe d'association **`Inscription`**, qui porte la date d'inscription et le résultat.
- Les règles métier sont codées dans les classes elles-mêmes : `AjouterParticipant` / `RetirerParticipant`, `InscrireMembre` / `DesinscrireMembre`, `EnregistrerResultat`, `Annuler`, etc.

### 2.3 Base de données

La base est générée par EF Core à partir des classes (migration `InitialCreate`).

| Table | Contenu | Clés |
|---|---|---|
| `Personnes` | Membres **et** entraîneurs (héritage TPH, colonne discriminante `TypePersonne`) | PK `Id` |
| `Disciplines` | Football, Basketball, Natation… | PK `Id` |
| `Seances` | Séances d'entraînement | PK `Id`, FK `EntraineurId`, FK `DisciplineId` |
| `Competitions` | Compétitions | PK `Id`, FK `DisciplineId` |
| `Inscriptions` | Membre ↔ compétition, avec date et résultat | PK composée (`MembreId`, `CompetitionId`) |
| `Participations` | Membre ↔ séance (relation plusieurs-à-plusieurs) | PK composée, 2 FK |

**Règles de suppression :**

- On ne peut pas supprimer un entraîneur ou une discipline encore utilisés (`Restrict`).
- La suppression d'un membre ou d'une compétition supprime automatiquement ses inscriptions et participations (`Cascade`).

### 2.4 Principales règles métier contrôlées

- **Membres** : champs obligatoires, au moins 5 ans, pas de doublon (même nom, prénom et date de naissance).
- **Séances** :
  - pas de date passée ;
  - l'entraîneur doit être spécialisé dans la discipline ;
  - pas de chevauchement horaire pour un même entraîneur ni dans un même lieu ;
  - une séance annulée n'est plus modifiable.
- **Participants** :
  - cotisation payée ;
  - séance pas encore commencée ;
  - pas deux séances au même moment pour un même membre ;
  - pas de doublon.
- **Compétitions** :
  - pas de date passée ;
  - pas deux compétitions de même nom le même jour ;
  - une compétition passée n'est plus modifiable et n'accepte plus d'inscriptions.
- **Inscriptions** : cotisation payée, pas d'inscription en double.
- **Résultats** : saisie seulement à partir du jour de la compétition, texte non vide (100 caractères maximum).

---

## 3. Architecture du code

```
GestionClub/
├── Models/       Classes métier du diagramme (Personne, Membre, Entraineur, Discipline,
│                 SeanceEntrainement, Competition, Inscription)
├── Services/     Club.cs : opérations CRUD et requêtes (lien entre interfaces et base)
├── Data/         ClubContext.cs (EF Core, mapping) + DonneesInitiales.cs (données de démo)
├── Migrations/   Migration InitialCreate générée par EF Core
├── Forms/        Interfaces Windows Forms (une fenêtre par cas d'utilisation)
│                 + Ui.cs (fabrique de contrôles commune : style homogène, messages)
├── Program.cs    Point d'entrée : applique les migrations, insère les données, ouvre l'accueil
└── club.db       Base SQLite fournie avec des données de démonstration
```

**Bonnes pratiques appliquées :**

- séparation modèle / service / interface ;
- règles métier dans les classes métier ;
- validation des saisies avant tout enregistrement ;
- confirmation avant chaque suppression ;
- gestion des exceptions avec des messages clairs ;
- un `DbContext` par fenêtre, libéré à la fermeture.

---

## 4. Installation et portabilité

1. Cloner le dépôt (ou télécharger le ZIP) et ouvrir **`GestionClub.slnx`** dans Visual Studio 2022+ (.NET 10).
2. Lancer avec **F5** : les paquets NuGet sont restaurés automatiquement.

Aucune configuration n'est nécessaire :

- la base `club.db` est copiée **à côté de l'exécutable** et l'application l'utilise via un chemin relatif à l'exe (aucun chemin absolu) ;
- si la base est absente, `Database.Migrate()` la recrée et la remplit avec des données de démonstration.

---

## 5. Bilan et limites

**Bilan :**

- Tous les cas d'utilisation du diagramme sont implémentés, avec une interface par profil.
- Les données sont persistées avec EF Core et SQLite.
- Les règles métier sont vérifiées à chaque saisie.

**Limites et améliorations possibles :**

- pas d'authentification réelle : le profil est choisi à l'accueil (on pourrait ajouter des comptes avec mot de passe) ;
- pas d'impression ni d'export du planning et des résultats (PDF ou Excel) ;
- pas de statistiques (taux de participation, palmarès).
