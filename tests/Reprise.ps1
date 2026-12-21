# Depuis Mire.ps1 -Reprise sur le profil jetable codex-mc011, Windows à 96 DPI.
function Test-Storage($step) {
    python -X utf8 "$PSScriptRoot\reprise.py" $step
    if ($LASTEXITCODE) { throw "État SQLite inattendu $step" }
}
function Set-TextField($name, $value) {
    Press-Control $name
    $field = [AutomationElement]::FocusedElement
    Assert-Test ($field.Current.Name -eq $name -and $field.Current.ProcessId -eq $process.Id) "focus $name"
    $field.GetCurrentPattern([ValuePattern]::Pattern).SetValue($value)
    Wait-Paint 500
}
function Restart-AfterCheck($step) {
    Test-Storage $step
    $process.Kill()
    $process.WaitForExit()
    Test-Storage $step
    Start-TestApp
}
function Open-Saved {
    Press-Control 'Bibliothèque'
    Press-Control 'Ouvrir Mire onze'
    Assert-Test (Find-Control 'Capture enregistrée') 'fiche ouverte'
}
if ($Relance) {
    Test-Storage modifie
    Open-Saved
    Save-Proof relance
    return
}
Test-Storage vide
Press-Control 'Rectangle'
Invoke-Click 110 192 540 330
Confirm-Image 'Rectangle' $left.Bounds 'prise'
(Get-FileHash $png).Hash | Set-Content "$out\original.sha256" -Encoding ascii
Press-Control 'Flèche'
$r = (Get-AppWindow).Current.BoundingRectangle
Invoke-Click ($r.Left+355) ($r.Top+470) 214 48
Set-TextField 'Titre' 'Mire onze'
Restart-AfterCheck neuf
Assert-Test (Find-Control 'Capture retrouvée') 'reprise proposée'
Save-Proof reprise
Press-Control 'Annuler'
Confirm-Log 'annulation navigation' cancelled
Test-Storage neuf
Press-Control 'Titre'
Press-Control 'Aide'
foreach ($code in 49..52) { Send-TestKey $code }
Send-TestKey 27
Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Titre') 'retour de l’aide au titre'
Restart-AfterCheck neuf
Test-Storage refus
try {
    Press-Control 'Enregistrer'
    Confirm-Log enregistrement error
    Assert-Test (Find-Control 'Capture non enregistrée') 'échec visible, éditeur ouvert'
    Save-Proof erreur
} finally { Test-Storage retirer }
Restart-AfterCheck bloque
Test-Storage bloque
$lock = [IO.File]::Open($png,'Open','Read','Read')
try {
    Press-Control 'Enregistrer'
    Confirm-Log enregistrement error
    Assert-Test (Find-Control 'Enregistrée · nettoyage à réessayer') 'paire validée, nettoyage empêché'
} finally { $lock.Dispose() }
Restart-AfterCheck reliquat
Confirm-Log reprise success
Test-Storage final
Open-Saved
Set-TextField 'Commentaire' 'Brouillon onze'
Restart-AfterCheck edition
Assert-Test (Find-Control 'Capture retrouvée') 'reprise de la fiche existante'
Press-Control 'Ne pas enregistrer'
Confirm-Log abandon success
Test-Storage final
Open-Saved
Set-TextField 'Commentaire' 'Brouillon onze'
Restart-AfterCheck edition
Press-Control 'Enregistrer'
Confirm-Log enregistrement success
Assert-Test (!(Test-Path $json) -and !(Test-Path $png)) 'modification enregistrée sans reliquat'
Test-Storage modifie
Assert-Test (!(Get-ChildItem $logs -Filter '*.jsonl' | Select-String 'Mire onze|Brouillon onze|[A-Z]:\\')) 'journal expurgé'
