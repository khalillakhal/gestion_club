# Gestion d'un club sportif (C#)

Mini-projet de Programmation Avancée : gestion des membres, du planning des entraînements et des compétitions d'un club sportif.

Application **Windows Forms** (.NET 10) avec **Entity Framework Core** (approche **Code First**) et une base **SQLite** (`club.db`).

## Lancer le projet

Nécessite Visual Studio avec le SDK .NET 10.

1. Ouvrir `GestionClub.slnx` (ou `GestionClub.csproj`) dans Visual Studio.
2. Lancer avec F5.

La base `club.db` est copiée automatiquement à côté de l'exécutable (`bin\Debug\net10.0-windows\`).
Si elle est absente, elle est recréée au démarrage à partir des migrations (`Database.Migrate()`).

## Fonctionnalités (par rôle)

Au démarrage, l'utilisateur choisit son rôle (acteurs du diagramme de cas d'utilisation).

| Rôle | Fonctionnalités |
| --- | --- |
| **Administrateur** | Inscrire, modifier, supprimer un membre · gérer les cotisations · créer, modifier, supprimer une compétition · inscrire / désinscrire des membres · consulter le planning |
| **Entraîneur** | Planifier, modifier, annuler une séance · gérer les participants aux séances · enregistrer les résultats des compétitions · consulter le planning |
| **Membre** | S'identifier · consulter le planning (et ses participations) · s'inscrire à une compétition à venir · consulter ses compétitions et ses résultats |

Principales règles métier : un entraîneur n'anime que sa spécialité ; pas de séance dans le passé ni de conflit d'horaire (même entraîneur, même lieu ou même participant) ; une séance annulée n'est plus modifiable ; seuls les membres à jour de cotisation participent aux séances et aux compétitions ; les résultats ne sont saisis qu'une fois la compétition passée ; pas de doublon de membre ni de compétition.
## Objectif 3 : intégration de la base de données

- `Data/ClubContext.cs` : le DbContext qui relie nos classes à la base SQLite.
- `Migrations/` : générées par EF Core à partir des classes du dossier `Models/`.
- `Services/Club.cs` : le club lit et enregistre maintenant ses données en base (et non plus dans des listes en mémoire).
- Deux interfaces CRUD :
  - **Gestion des membres** : ajouter, modifier, supprimer, rechercher, payer la cotisation.
  - **Planning des séances** : planifier une séance (entraîneur + discipline), la modifier, l'annuler ou la supprimer.

### Choix de conception

- **Héritage** : `Membre` et `Entraineur` (qui héritent de `Personne`) sont stockés dans **une seule table `Personnes`**, avec une colonne `TypePersonne` (stratégie TPH, la « généralisation »).
- **Membre ↔ Séance** (plusieurs-à-plusieurs) : table de liaison `Participations`.
- **Inscription** : classe d'association entre `Membre` et `Competition`, avec une clé primaire composée (`MembreId`, `CompetitionId`).
- **Suppression** : un entraîneur ou une discipline utilisés par une séance ne peuvent pas être supprimés (`Restrict`). Supprimer un membre supprime ses inscriptions et participations (`Cascade`).
- **Changements dans les classes pour EF Core** :
  - un constructeur vide privé dans chaque classe, qu'EF Core utilise pour recréer les objets lus en base ;
  - un `set` privé sur `Id`, `Annulee`, `Membre` et `Competition`, pour qu'EF Core puisse remplir ces propriétés ;
  - les identifiants sont maintenant générés par la base (on passe `0` au constructeur).

## Faire évoluer la base

Après une modification d'une classe du modèle :

```
Add-Migration NomDeLaModification
Update-Database
```

