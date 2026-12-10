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

Les symboles affichés dans cette version sont des pictogrammes de catégorie, pas les illustrations officielles des stratagèmes. Le projet est prêt à recevoir des images locales, mais celles-ci ne sont pas incluses.
