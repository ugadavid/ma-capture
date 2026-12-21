# PowerShell 7, depuis une révision publiée. Ne jamais réutiliser un dossier de publication.
param([string]$Iscc = "$env:LOCALAPPDATA\Programs\InnoSetup7\ISCC.exe")
$ErrorActionPreference = 'Stop'
Push-Location "$PSScriptRoot\.."
try {
    if (git status --porcelain -- src installer global.json MaCapture.ps1) { throw 'Sources modifiées' }
    $revision = git rev-list -1 HEAD -- src global.json MaCapture.ps1
    if (!$revision) { throw 'Révision inconnue' }
    git merge-base --is-ancestor $revision origin/main
    if ($LASTEXITCODE) { throw 'Révision absente de origin/main' }
    foreach ($line in Get-Content installer/Iris/SHA256SUMS.txt) {
        $hash,$file = $line -split '  ',2
        if ((Get-FileHash "installer/Iris/$file").Hash -ne $hash) { throw "Iris · $file" }
    }
    $out = (New-Item -ItemType Directory "obj/Setup/$revision").FullName
    $payload = "$out\app"
    dotnet publish src -c Release -r win-x64 --self-contained true -o $payload -p:DebugType=None
    if ($LASTEXITCODE) { throw 'Échec de publication' }
    $meta = (Get-Item "$payload\MaCapture.exe").VersionInfo
    $label = $meta.ProductVersion
    $number = $meta.FileVersion
    $deps = Get-Content "$payload\MaCapture.deps.json" -Raw | ConvertFrom-Json
    $nuget = (Get-Content src/obj/project.assets.json -Raw | ConvertFrom-Json).packageFolders.PSObject.Properties.Name | Select-Object -First 1
    $licenses = (New-Item -ItemType Directory "$payload\Licences").FullName
    foreach ($pack in 'Microsoft.NETCore.App','Microsoft.WindowsDesktop.App') {
        $id = "$pack.Runtime.win-x64"
        $version = ($deps.libraries.PSObject.Properties.Name -like "runtimepack.$id/*").Split('/')[-1]
        Copy-Item "$nuget\$id\$version\LICENSE*" "$licenses\$pack.txt"
    }
    (Get-Content "$licenses\Microsoft.NETCore.App.txt" -Raw).Replace("Copyright (c) .NET Foundation and Contributors","© Microsoft Corporation. All rights reserved.") | Set-Content "$licenses\Microsoft.Data.Sqlite.txt"
    $runtime = ($deps.libraries.PSObject.Properties.Name -like "runtimepack.Microsoft.NETCore.App.Runtime.win-x64/*").Split("/")[-1]
    Copy-Item "$nuget\Microsoft.NETCore.App.Runtime.win-x64\$runtime\THIRD-PARTY-NOTICES.TXT" $licenses
    Copy-Item (Join-Path (Split-Path $Iscc) license.txt) "$licenses\InnoSetup.txt"
    & $Iscc /Qp "/DPayload=$payload" "/DLabelVersion=$label" "/DNumericVersion=$number" "/O$out" installer/MaCapture.iss
    if ($LASTEXITCODE) { throw 'Échec Inno Setup' }
    Get-FileHash "$out\MaCapture Setup.exe","$payload\MaCapture.exe","$payload\MaCapture.dll" | Format-List
} finally { Pop-Location }
