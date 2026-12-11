# Helldivers II — Randomizer de stratagèmes

Application Windows WPF pour gérer plusieurs arsenaux et tirer quatre stratagèmes distincts pour une mission.

## Préparer un tirage

1. Choisissez une configuration et cochez vos stratagèmes. La recherche filtre par nom ou par catégorie, sans tenir compte des accents. Les boutons « Cocher la liste » et « Décocher la liste » n’agissent que sur les résultats affichés.
2. Choisissez une catégorie par emplacement, ou laissez « Toutes catégories ».
3. Lancez le tirage : les quatre résultats sont affichés dans l’ordre des emplacements.

L’arsenal et les réglages de chaque configuration sont enregistrés à chaque modification dans `%LOCALAPPDATA%\HelldiversRandomizer\profiles.json`. Les anciennes sélections sont reprises lorsqu’elles correspondent à un stratagème du catalogue. Les anciens filtres « Barrage » et « Tourelle » deviennent « Frappe orbitale » et « Sentinelle » ; « Divers » revient à « Toutes catégories ».

## Catalogue

Le catalogue couvre les 95 stratagèmes équipables dans les quatre emplacements de mission, d’après la version Steam `27243501` vérifiée le 11 décembre 2026 et la [liste du Helldivers Wiki](https://helldivers.wiki.gg/index.php?title=Stratagems&oldid=143729). Il inclut les récompenses permanentes, mais pas les appels de mission (renfort, ravitaillement), ni les prêts temporaires ou les ajouts annoncés qui ne sont pas encore jouables.

Les libellés français et les icônes de l’arsenal proviennent des données du jeu. Les icônes sont intégrées à l’application et disponibles hors ligne. Elles appartiennent à Arrowhead Game Studios et à ses ayants droit ; ce projet n’est pas officiel.

## Démarrer en développement

Installer le SDK .NET 8, puis lancer `dotnet run` dans ce dossier.

## Versions et téléchargements

`main` sert au développement. Chaque branche `release/*` contient son `HelldiversRandomizer.exe` à la racine, stocké avec Git LFS. Pour la 0.1.0, il est accessible depuis [`release/0.1`](https://github.com/Basile-Morin/Helldivers2Randomizer/tree/release/0.1) ou les [GitHub Releases](https://github.com/Basile-Morin/Helldivers2Randomizer/releases). Les nouveautés sont suivies dans le [changelog](CHANGELOG.md).

Pour ajouter le binaire d’une prochaine version, exécuter ces commandes depuis sa branche `release/*`, une fois [Git LFS](https://git-lfs.com/) installé :

```powershell
git lfs install
.\publier-windows.ps1
Copy-Item .\publish\HelldiversRandomizer.exe .
git add HelldiversRandomizer.exe
git commit -m "Ajouter l’exécutable Windows"
git push
```

Ne pas ajouter l’exécutable à `main`.

## Générer l'exécutable autonome

Sous Windows, exécuter `publier-windows.ps1` (ou lancer la commande ci-dessous). Le résultat est `publish/HelldiversRandomizer.exe`, publié pour Windows x64, autonome et en fichier unique ; .NET n'a pas besoin d'être installé sur le PC cible.

```powershell
dotnet publish .\HelldiversRandomizer.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o .\publish
```

L’image `images.png` sert de logo dans l’en-tête et d’icône de fenêtre. Le fichier `.ico` de l’exécutable est généré à la compilation.

La police [Rajdhani](https://fonts.google.com/specimen/Rajdhani) est intégrée à l’application : aucune installation n’est nécessaire. Sa [licence SIL Open Font License](Fonts/OFL.txt) accompagne l’exécutable sous le nom `Rajdhani-OFL.txt`.
