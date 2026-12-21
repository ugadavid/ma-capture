# Depuis Mire.ps1 -Zip, Windows 100 %, profil vide codex-mc012.
function Test-Library($stage) {
    python -X utf8 "$PSScriptRoot\controle_zip.py" $stage
    if ($LASTEXITCODE) { throw "Bases ou ZIP inattendus $stage" }
}
function Set-Field($name,$value) {
    Press-Control $name
    $field = [AutomationElement]::FocusedElement
    Assert-Test ($field.Current.Name -eq $name -and $field.Current.ProcessId -eq $process.Id) "focus $name"
    $field.GetCurrentPattern([ValuePattern]::Pattern).SetValue($value)
    Wait-Paint 450
}
function Open-ZipCommand([switch]$Restore) {
    Press-Control ZIP
    if ($Restore) { Send-TestKey 40 }
    Send-TestKey 13
}
function Select-Zip($file) {
    Wait-Paint 650
    $edit = [AutomationElement]::FocusedElement
    Assert-Test ($edit.Current.ProcessId -eq $process.Id -and $edit.Current.ControlType -eq [ControlType]::Edit) 'champ du sélecteur Windows'
    if (!$file) { Send-TestKey 27; return }
    $edit.GetCurrentPattern([ValuePattern]::Pattern).SetValue((Join-Path $out $file))
    Send-TestKey 13
    Wait-Paint 500
}
function Confirm-Result($action,$result,$message) {
    Confirm-Log "$action ZIP" $result
    Assert-Test (Find-Control $message) $message
}
if ($Relance) {
    Test-Library relance
    Press-Control 'Bibliothèque'
    Assert-Test (Find-Control 'Retirer des favoris') 'favori à la relance'
    Press-Control 'Ouvrir Mire A'
    Assert-Test (Find-Control 'Capture enregistrée') 'fiche restaurée à la relance'
    Save-Proof relance
    $r = (Get-AppWindow).Current.BoundingRectangle
    Invoke-Click ($r.Right-2) ($r.Top+260) -470 0
    Assert-Test ((Get-AppWindow).Current.BoundingRectangle.Width -le 760) 'fenêtre étroite'
    Open-ZipCommand -Restore
    Select-Zip $null
    Confirm-Result restauration cancelled 'Restauration annulée.'
    Test-Library relance
    Save-Proof etroit
    return
}
Test-Library vide
Assert-Test (!(Test-Path "$out\mire.zip")) 'destination neuve'
Press-Control 'Rectangle'
Invoke-Click 110 192 540 330
Confirm-Image 'Rectangle' $left.Bounds 'prise'
(Get-FileHash $png).Hash | Set-Content "$out\original.sha256" -Encoding ascii
Press-Control 'Flèche'
$r = (Get-AppWindow).Current.BoundingRectangle
Invoke-Click ($r.Left+355) ($r.Top+470) 214 48
Set-Field 'Titre' 'Mire A'
Press-Control 'Catégorie'
Send-TestKey 40
Send-TestKey 13
Set-Field 'Nom de la catégorie' 'Mires'
Press-Control 'Ajouter'
Set-Field 'Tags' 'Un, Deux'
Press-Control 'Enregistrer'
Press-Control 'Bibliothèque'
Press-Control 'Ajouter aux favoris'
Press-Control 'Ouvrir Mire A'
Set-Field 'Commentaire' 'Version A'
Send-TestKey 112
foreach ($code in 49..52) { Send-TestKey $code }
Send-TestKey 27
Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Commentaire') 'retour de F1'
Open-ZipCommand
Save-Proof choix
Send-TestKey 27
Confirm-Log 'sauvegarde ZIP' cancelled
Assert-Test (Test-Path $json) 'brouillon intact'
Test-Library refus
try {
    Open-ZipCommand -Restore
    Press-Control 'Enregistrer'
    Confirm-Log enregistrement error
    Confirm-Log 'restauration ZIP' error
    Assert-Test ((Test-Path $json) -and (Find-Control 'Modifications non enregistrées')) 'échec silencieux, édition conservée'
} finally { Test-Library retirer }
Open-ZipCommand
Press-Control 'Enregistrer'
Select-Zip 'mire.zip'
Confirm-Result sauvegarde success 'Sauvegarde ZIP vérifiée.'
Expand-Archive -LiteralPath "$out\mire.zip" -DestinationPath "$out\windows" -Force
Test-Library A
Set-Field 'Titre' 'Mire B'
Press-Control 'Enregistrer'
Press-Control 'Bibliothèque'
Press-Control 'Retirer des favoris'
Press-Control 'Liste'
Press-Control 'Ouvrir Mire B'
Set-Field 'Commentaire' 'À abandonner'
Open-ZipCommand -Restore
Press-Control 'Ne pas enregistrer'
Select-Zip 'mire.zip'
Assert-Test (Find-Control 'Remplacer la bibliothèque actuelle ?') 'confirmation explicite'
Save-Proof remplacement
Send-TestKey 27
Confirm-Result restauration cancelled 'Restauration annulée.'
Test-Library B
Press-Control 'Bibliothèque'
Open-ZipCommand
Select-Zip $null
Confirm-Result sauvegarde cancelled 'Sauvegarde annulée.'
Open-ZipCommand
Test-Library refus
try { Select-Zip 'bloque.zip' } finally { Test-Library retirer }
Confirm-Result sauvegarde error "Sauvegarde impossible. Vérifie les bases et l’emplacement du ZIP."
Assert-Test (!(Test-Path "$out\bloque.zip")) 'aucune sortie en échec'
[IO.File]::WriteAllText("$out\invalide.zip",'invalide')
Open-ZipCommand -Restore
Select-Zip 'invalide.zip'
Press-Control 'Remplacer'
Confirm-Result restauration error "Restauration impossible. Vérifie le ZIP de Ma Capture et l’accès aux bases."
Save-Proof erreur
Test-Library B
Open-ZipCommand -Restore
Select-Zip 'mire.zip'
Press-Control 'Remplacer'
Confirm-Result restauration success 'Bibliothèque restaurée.'
Test-Library A
Assert-Test ((Find-Control 'Ouvrir Mire A') -and (Find-Control 'Retirer des favoris')) 'liste rafraîchie'
Save-Proof liste
Press-Control 'Mosaïque'
Save-Proof mosaique
Assert-Test (!(Get-ChildItem $logs -Filter '*.jsonl' | Select-String 'Mire [AB]|Version A|mire.zip|[A-Z]:\\')) 'traces expurgées'
