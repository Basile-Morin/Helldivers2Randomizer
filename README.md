# Helldivers II — Randomizer de stratagèmes

Application Windows WPF pour gérer plusieurs arsenaux (configurations), marquer les stratagèmes possédés et tirer quatre stratagèmes distincts en appliquant une catégorie par emplacement.

## Démarrer en développement

Installer le SDK .NET 8, puis lancer `dotnet run` dans ce dossier.

## Générer l'exécutable autonome

Sous Windows, exécuter `publier-windows.ps1` (ou lancer la commande ci-dessous). Le résultat est `publish/HelldiversRandomizer.exe`, publié pour Windows x64, autonome et en fichier unique ; .NET n'a pas besoin d'être installé sur le PC cible.

```powershell
dotnet publish .\HelldiversRandomizer.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o .\publish
```

Les configurations sont enregistrées automatiquement dans `%LOCALAPPDATA%\HelldiversRandomizer\profiles.json`.

L'image `images.png` fournie est intégrée comme logo dans l'en-tête et comme icône de la fenêtre. Les symboles affichés à côté des stratagèmes restent des pictogrammes de catégorie, pas leurs illustrations officielles.
