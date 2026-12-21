param(
    [switch]$Demo,
    [switch]$Apercu,
    [ValidatePattern('^[a-zA-Z0-9_-]{1,32}$')][string]$Profil = 'local',
    [switch]$Compiler
)
$ErrorActionPreference = 'Stop'
if ($Apercu -and !$Demo) { throw 'Apercu exige -Demo.' }
Push-Location $PSScriptRoot
try {
    $exe = Join-Path $PSScriptRoot 'src\bin\Release\net10.0-windows\MaCapture.exe'
    if ($Compiler -or !(Test-Path -LiteralPath $exe)) {
        dotnet build src/MaCapture.csproj -c Release --nologo
        if ($LASTEXITCODE) { throw 'Compilation impossible.' }
    }
    $options = @("--profile=$Profil")
    if ($Demo) { $options += '--demo' }
    if ($Apercu) { $options += '--preview' }
    Start-Process -FilePath $exe -ArgumentList $options -PassThru
} finally {
    Pop-Location
}
