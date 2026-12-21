# Installer Ma Capture pour le compte Windows courant

Sur CODEX_VM, utiliser PowerShell 7, Git, le SDK fixé par global.json, NuGet et Inno Setup 7.1.1 avec le français. Depuis la racine synchronisée et propre, exécuter `./installer/Construire.ps1`. Le paramètre -Iscc accepte le chemin complet du compilateur. Chaque construction utilise un nouveau répertoire obj/Setup/<révision source>. La date UTC est intégrée à la DLL. Identifier la livraison par empreinte, même à sources égales.

L’assistant privé embarque la publication win-x64 autonome et les textes de licence. Dépendances de cette construction : .NET Desktop et Microsoft.Data.Sqlite 10.0.15, SQLitePCLRaw 2.1.13 et son SQLite natif. Aucun outil de développement requis sur la cible Windows x64. Le [kit Iris](Iris/Lisez-moi.md) reste la source graphique. Ne jamais déposer les binaires, les journaux ou les bases dans Git.

Fermer l’application. Exécuter MaCapture Setup.exe dans la session voulue. Le menu Démarrer et le Bureau pointent sur %LOCALAPPDATA%\Programs\MaCapture\MaCapture.exe sans arguments. Le Bureau est facultatif. En mode /VERYSILENT /SUPPRESSMSGBOXES /NORESTART, aucun démarrage. Pour retirer le programme, utiliser Applications installées. Les profils et journaux restent sous %LOCALAPPDATA%\McSkys. Utiliser uniquement des données fictives.
