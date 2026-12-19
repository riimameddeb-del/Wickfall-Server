# Wickfall Server — interface d'administration

Application Unity qui sert de **serveur d'administration** au jeu 2D [Wickfall](https://github.com/riimameddeb-del/Wickfall).
Projet réalisé dans le cadre du module **Animation 2D avancée** (Licence Informatique et Multimédia, SESAME).

## Rôle

Le jeu (client) et ce serveur partagent un fichier **JSON** qui sert de base de données :

```
C:\Users\<utilisateur>\SharedDB\playerData.json
```

- Le jeu y enregistre régulièrement la scène en cours et le Transform du joueur.
- Le serveur lit ce fichier, l'affiche et permet de le modifier.
- Au clic sur « Continuer », le jeu relit le fichier et replace le joueur.

## Fonctionnalités

- **Liste des scènes** : choix du niveau du joueur (menu déroulant, dans l'ordre des niveaux).
- **Transform du joueur** : position (X, Y), rotation (X, Y) et échelle (X, Y), modifiables.
- **Load / Apply** : charger les données du fichier JSON, puis enregistrer les modifications.
- **Contrôle de la progression (anti-triche)** : les niveaux doivent être terminés dans l'ordre. Si le joueur se trouve dans un niveau qu'il n'a pas débloqué, le serveur le détecte, affiche « TRICHE DÉTECTÉE » et le ramène au dernier niveau autorisé dans le fichier JSON. La vérification se fait au chargement, à l'enregistrement et toutes les 2 secondes.

## Scripts

| Script | Rôle |
|---|---|
| `PlayerData.cs` | Structure des données enregistrées (scène, Transform, progression) |
| `PlayerDatabase.cs` | Lecture et écriture du fichier JSON partagé |
| `PlayerUIManager.cs` | Interface d'administration et contrôle de la progression |

## Utilisation

1. Ouvrir le projet avec Unity 6 (6000.4).
2. Dans le menu déroulant, les options doivent porter exactement le nom des scènes du jeu, dans l'ordre des niveaux.
3. Lancer **Play** : les champs se remplissent avec les données du joueur.
4. Pour modifier la partie : fermer le jeu, changer les valeurs, cliquer sur **Apply**, puis relancer le jeu et cliquer sur **Continuer**.

> Le jeu réécrit le fichier toutes les 2 secondes pendant une partie. Les modifications du serveur doivent donc être faites pendant que le jeu est fermé.

## Technologies

Unity 6, C#, TextMeshPro, JSON (JsonUtility)
