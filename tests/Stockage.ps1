# Scénario de Mire.ps1 -Stockage, sur le seul profil fictif codex-mc003 initialement vide.
function Test-Archive {
    python "$PSScriptRoot\stockage.py" @args
    if ($LASTEXITCODE) { throw "Échec de la vérification SQLite $args" }
}
function Read-Draft { Get-Content -Raw $json | ConvertFrom-Json }
function New-TestCapture($index) {
    Press-Control 'Rectangle'
    Invoke-Click 110 192 540 330
    Confirm-Image 'Rectangle' $left.Bounds "editeur$index"
    Copy-Item $png "$out\prise$index.png"
    Copy-Item $json "$out\prise$index.json"
    Assert-Test ((Read-Draft).titre -match '^Capture \d{4}-\d\d-\d\d \d\d-\d\d-\d\d$') 'titre proposé'
}
function Confirm-Clean {
    Wait-Paint 550
    Assert-Test (!(Get-ChildItem -Force $dir)) 'aucun fichier différé'
    Confirm-Log 'enregistrement' success
}
function Restart-TestApp {
    $process.Kill()
    $process.WaitForExit()
    Start-TestApp
}
Test-Archive schema
Test-Archive verifier 0 0
New-TestCapture 1
$title = (Read-Draft).titre
Press-Control 'Enregistrer'
Confirm-Clean
Assert-Test (Find-Control 'Capture enregistrée') 'validation affichée'
Test-Archive verifier 1 1
Press-Control 'Bibliothèque'
Press-Control 'Nouvelle capture'
New-TestCapture 2
Test-Archive bloquer
try {
    Send-TestKey 83 -Ctrl
    Confirm-Log 'enregistrement' error
    Assert-Test ((Read-Draft).image_id -eq 2 -and (Test-Path $png) -and (Find-Control 'Capture non enregistrée')) 'seconde insertion interrompue'
    Save-Proof 'interruption'
    Test-Archive verifier 1 2
    Restart-TestApp
    Assert-Test ((Find-Control 'Capture retrouvée') -and (Read-Draft).image_id -eq 2) 'BLOB protégé après arrêt'
    Test-Archive verifier 1 2
    Press-Control 'Annuler'
    Confirm-Log 'annulation navigation' cancelled
} finally { Test-Archive retirer }
$lock = [IO.File]::Open($png,'Open','Read','Read')
try {
    Send-TestKey 83 -Ctrl
    Confirm-Log 'enregistrement' error
    Assert-Test ((Find-Control 'Enregistrée · nettoyage à réessayer') -and (Test-Path $png) -and (Test-Path $json)) 'purge empêchée'
    Save-Proof 'nettoyage'
    Test-Archive verifier 2 2
} finally { $lock.Dispose() }
Send-TestKey 83 -Ctrl
Confirm-Clean
Test-Archive verifier 2 2
$imageDb = Join-Path (Split-Path $dir) 'images.db'
$hashBefore = (Get-FileHash $imageDb).Hash
Press-Control 'Fermer'
Assert-Test ($process.WaitForExit(2500)) 'fermeture normale'
Start-TestApp
Press-Control 'Bibliothèque'
Save-Proof 'bibliotheque'
Press-Control "Ouvrir $title"
Assert-Test ((Find-Control '540 × 330 px · Bibliothèque') -and (Find-Control 'Capture enregistrée')) 'réouverture depuis la carte'
Press-Control 'Titre'
Send-TestKey 65 -Ctrl
Send-TestKey 70
Wait-Paint 450
Assert-Test ((Read-Draft).capture_id -eq 1 -and (Read-Draft).titre -eq 'f' -and !(Test-Path $png)) 'JSON seul pour une modification'
$lock = [IO.File]::Open($json,'Open','Read','Read')
try {
    Send-TestKey 71
    Wait-Paint 450
    Confirm-Log 'provisoire' error
    Assert-Test ((Read-Draft).titre -eq 'f' -and (Find-Control 'fg')) 'dernière copie lisible et saisie conservée'
    Send-TestKey 83 -Ctrl
    Confirm-Log 'enregistrement' error
    Test-Archive verifier 2 2
} finally { $lock.Dispose() }
foreach ($failure in 'ignorer','alterer') {
    Test-Archive $failure
    try {
        Press-Control 'Bibliothèque'
        Press-Control 'Enregistrer'
        Confirm-Log 'enregistrement' error
        Assert-Test ((Read-Draft).titre -eq 'fg' -and (Find-Control 'fg')) 'échec silencieux détecté, sortie bloquée'
        Test-Archive verifier 2 2
    } finally { Test-Archive retirer }
}
Restart-TestApp
Assert-Test ((Find-Control 'fg') -and (Find-Control 'Capture retrouvée')) 'reprise par capture_id'
Press-Control 'Annuler'
Press-Control 'Fermer'
Save-Proof 'modale'
Send-TestKey 27
Confirm-Log 'annulation navigation' cancelled
Assert-Test ((Read-Draft).titre -eq 'fg' -and (Find-Control 'fg')) 'Échap garde le titre'
Send-TestKey 83 -Ctrl
Confirm-Clean
Test-Archive verifier 2 2 fg
Press-Control 'Titre'
Send-TestKey 65 -Ctrl
Send-TestKey 72
Send-TestKey 83 -Ctrl
Confirm-Clean
Test-Archive verifier 2 2 h
Press-Control 'Bibliothèque'
Press-Control 'Ouvrir h'
Assert-Test ((Find-Control 'h') -and !(Test-Path $json)) 'titre enregistré sans rappel tardif'
Press-Control 'Titre'
Send-TestKey 65 -Ctrl
Send-TestKey 74
Press-Control 'Bibliothèque'
Press-Control 'Ne pas enregistrer'
$second = (Get-Content "$out\prise2.json" -Raw | ConvertFrom-Json).titre
Press-Control "Ouvrir $second"
Wait-Paint 500
Assert-Test ((Find-Control $second) -and !(Test-Path $json)) 'aucune contamination de la fiche suivante'
Press-Control 'Titre'
Send-TestKey 65 -Ctrl
Send-TestKey 75
Press-Control 'Bibliothèque'
Press-Control 'Enregistrer'
Confirm-Clean
Assert-Test ((Find-Control 'Ouvrir k') -and (Find-Control 'Ouvrir h')) 'enregistrement par la modale puis navigation'
Press-Control 'Ouvrir k'
Press-Control 'Titre'
$inputTitle = (Get-AppWindow).FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::NameProperty,'Titre')) |
    Where-Object { $_.Current.ControlType -eq [ControlType]::Edit } | Select-Object -First 1
$inputTitle.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).SetValue($second)
Send-TestKey 83 -Ctrl
Confirm-Clean
Assert-Test ((Get-FileHash $imageDb).Hash -eq $hashBefore) 'entrepôt strictement inchangé pendant les modifications'
Test-Archive verifier 2 2 h
Press-Control 'Bibliothèque'
Press-Control 'Nouvelle capture'
New-TestCapture 3
$lock = [IO.File]::Open($png,'Open','Read','Read')
try {
    Press-Control 'Enregistrer'
    Confirm-Log 'enregistrement' error
    Test-Archive verifier 3 3 h
} finally { $lock.Dispose() }
Restart-TestApp
Assert-Test ((Find-Control 'Rectangle') -and !(Test-Path $json) -and !(Test-Path $png)) 'reliquat validé puis purgé à la relance'
Confirm-Log 'reprise' success
Test-Archive verifier 3 3 h
