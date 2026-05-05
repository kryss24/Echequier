# Echequier

Un projet d'application d'échecs en C# avec interface Windows Forms.

## Description

Echequier est une application Windows Forms permettant de jouer aux échecs. Le projet inclut des formulaires pour les clients et serveurs, ainsi que la gestion des pièces et des joueurs.

## Structure du projet

- **ClientForm.cs** : Formulaire client pour l'interface utilisateur
- **ServeurForm.cs** : Formulaire serveur pour gérer les connexions
- **Form1.cs** : Formulaire principal
- **PieceEchecs.cs** : Classe représentant les pièces d'échecs
- **Player.cs** : Classe représentant un joueur
- **MainTypePlayer.cs** : Gestion des types de joueurs
- **Program.cs** : Point d'entrée de l'application

## Prérequis

- .NET Framework ou .NET Core
- Visual Studio (optionnel, mais recommandé)

## Compilation

### Avec Visual Studio

1. Ouvrir `Echequier.sln`
2. Appuyer sur `F5` pour lancer le projet en mode Debug
3. Ou utiliser Build > Build Solution pour compiler

### Avec la ligne de commande

```bash
msbuild Echequier.sln
```

## Utilisation

Lancez `Echequier.exe` depuis le dossier `bin/Debug/` ou `bin/Release/` selon votre configuration de compilation.

## Ressources

Les ressources du projet (polices, images, etc.) se trouvent dans le dossier `Resources/`.

## Licence

À définir

## Auteur

À définir
