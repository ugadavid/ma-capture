# Mire.ps1 -Navigation à 96 DPI, sur le seul profil fictif codex-mc016-mc007.
function Test-Pair($stage) {
    python -X utf8 "$PSScriptRoot\navigation.py" $stage
    if ($LASTEXITCODE) { throw "Échec SQLite $stage" }
}
function Set-Field($name,$value) {
    Press-Control $name
    Confirm-Focus $name
    [AutomationElement]::FocusedElement.GetCurrentPattern([ValuePattern]::Pattern).SetValue($value)
}
function Confirm-Focus($name) {
    $f = [AutomationElement]::FocusedElement.Current
    Assert-Test ($f.Name -eq $name -and $f.ProcessId -eq $process.Id) "focus $name (observé $($f.Name))"
}
function Send-Close {
    [Pointer]::keybd_event(18,0,0,0)
    Send-TestKey 115
    [Pointer]::keybd_event(18,0,2,0)
    Wait-Paint
}
function Get-Events {
    Get-ChildItem $logs -Filter '*.jsonl' | Sort-Object Name | Get-Content | ConvertFrom-Json
}
function Invoke-Double($name) {
    $b = (Get-AppWindow).FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::NameProperty,$name)) |
        Where-Object { $_.Current.ControlType -eq [ControlType]::Button } | Select-Object -Last 1
    $r = $b.Current.BoundingRectangle
    Move-Pointer ($r.X+$r.Width/2) ($r.Y+$r.Height/2)
    $before = @(Get-Events).Count
    foreach ($i in 1,2) {
        [Pointer]::mouse_event(2)
        [Pointer]::mouse_event(4)
        Wait-Paint 80
    }
    Wait-Paint 400
    $events = @(Get-Events | Select-Object -Skip $before)
    $action = if ($name -eq 'Supprimer') { 'suppression' } else { 'enregistrement' }
    Assert-Test (@($events | Where-Object action -eq $action).Count -eq 1) "double clic $action unique"
    Assert-Test (@($events | Where-Object action -eq navigation).Count -eq 1 -and (Find-Control 'Recherche')) 'une transition vers la bibliothèque'
}
function New-Card($n,$title) {
    Press-Control 'Rectangle'
    Invoke-Click 110 192 540 330
    if ($n -eq 1) { Confirm-Image 'Rectangle' $left.Bounds 'prise' }
    Copy-Item $png "$out\prise$n.png" -Force
    Set-Field 'Titre' $title
    Press-Control 'Catégorie'
    Send-TestKey 40
    if ($n -eq 2) { Send-TestKey 40 }
    Send-TestKey 13
    if ($n -eq 1) {
        Set-Field 'Nom de la catégorie' 'Mires'
        Press-Control 'Ajouter'
    }
    Set-Field 'Tags' 'Partage, Essai'
}
function Open-Target {
    Press-Control 'Bibliothèque'
    Press-Control 'Ouvrir Cible'
    Assert-Test (Find-Control 'Capture enregistrée') 'cible rouverte'
}
function Request-ListDelete {
    $target = (Find-Control 'Ouvrir Cible').Current.BoundingRectangle
    $buttons = (Get-AppWindow).FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::NameProperty,'Actions'))
    $line = @($buttons | Where-Object {
        $rect = $_.Current.BoundingRectangle
        ($rect.Top + $rect.Height/2) -gt $target.Top -and ($rect.Top + $rect.Height/2) -lt $target.Bottom
    })
    Assert-Test ($line.Count -eq 1) 'un seul menu sur la ligne Cible'
    $r = $line[0].Current.BoundingRectangle
    Invoke-Click ($r.Left+$r.Width/2) ($r.Top+$r.Height/2)
    Send-TestKey 40
    Send-TestKey 13
    $names = (Get-AppWindow).FindAll([TreeScope]::Descendants,[Condition]::TrueCondition) | ForEach-Object { $_.Current.Name }
    Assert-Test ((Find-Control 'Supprimer cette capture ?') -and ($names -match '^« Cible »')) 'confirmation de Cible depuis la ligne'
    Confirm-Focus 'Annuler'
}
if ($Relance) {
    Press-Control 'Bibliothèque'
    Press-Control 'Ouvrir Temoin'
    Test-Pair final
    Assert-Test (Find-Control 'Capture enregistrée') 'témoin rouvert après nettoyage'
    Save-Proof relance
    return
}
Test-Pair vide
New-Card 1 Temoin
Send-TestKey 78 -Ctrl
Confirm-Focus 'Annuler'
Send-TestKey 9
Confirm-Focus 'Enregistrer'
Send-TestKey 9
Confirm-Focus 'Ne pas enregistrer'
Send-TestKey 27
Confirm-Focus 'Tags'
Confirm-Log 'annulation navigation' cancelled
Assert-Test ((Get-Content $json -Raw | ConvertFrom-Json).tags -eq 'Partage, Essai' -and (Test-Path $png)) 'dernière saisie et PNG'
Press-Control 'Nouvelle capture'
Press-Control 'Enregistrer'
Confirm-Log enregistrement success
Test-Pair temoin
New-Card 2 Cible
Send-Close
Send-Close
Confirm-Log 'annulation navigation' cancelled
Confirm-Focus 'Tags'
Test-Pair insertion
try {
    Press-Control 'Nouvelle capture'
    Press-Control 'Enregistrer'
    Confirm-Log enregistrement error
    Assert-Test (Find-Control 'Capture non enregistrée') 'nouvelle capture empêchée'
    Test-Pair echec1
    Save-Proof echec
} finally { Test-Pair retirer }
Press-Control 'Bibliothèque'
Invoke-Double 'Enregistrer'
Confirm-Log enregistrement success
Test-Pair paire
Press-Control 'Ouvrir Cible'
Press-Control 'Commentaire'
Send-TestKey 83 -Ctrl
$message = 'Capture enregistrée dans la bibliothèque.'
$notice = (Find-Control $message).Current.BoundingRectangle
$delete = (Find-Control 'Supprimer').Current.BoundingRectangle
Assert-Test ($notice.Width -gt 0 -and $notice.Bottom -lt $delete.Top) "toast bas $($notice.Bottom) avant Supprimer haut $($delete.Top)"
Save-Proof toast
Invoke-Click ($delete.Left+10) ($delete.Top+18)
Confirm-Focus 'Annuler'
Assert-Test (Find-Control 'Supprimer cette capture ?') 'clic au bord gauche'
Save-Proof suppression
Send-TestKey 13
Confirm-Focus 'Commentaire'
Assert-Test (Find-Control $message) 'toast encore visible après annulation'
Confirm-Log suppression cancelled
Test-Pair paire
Press-Control 'Aide'
foreach ($key in 49..52) { Send-TestKey $key }
Send-TestKey 27
Confirm-Focus 'Commentaire'
Press-Control 'Taille réelle (100 %)'
Set-Field 'Commentaire' 'Fin'
Send-TestKey 35 -Ctrl
[Pointer]::keybd_event(88,0,0,0)
[Pointer]::keybd_event(88,0,2,0)
Press-Control 'Nouvelle capture'
Confirm-Focus 'Annuler'
Save-Proof navigation
Press-Control 'Annuler'
Confirm-Log 'annulation navigation' cancelled
Confirm-Focus 'Commentaire'
Assert-Test ((Find-Control '100 %') -and (Get-Content $json -Raw | ConvertFrom-Json).commentaire -ceq 'Finx') 'zoom et frappe juste avant le départ'
Test-Pair miseajour
try {
    Send-Close
    Press-Control 'Enregistrer'
    Confirm-Log enregistrement error
    Confirm-Focus 'Commentaire'
    Test-Pair echec2
} finally { Test-Pair retirer }
Send-Close
Press-Control 'Enregistrer'
Assert-Test ($process.WaitForExit(2500)) 'Alt + F4 puis sauvegarde et fermeture'
Test-Pair modifiee
Start-TestApp
Open-Target
Press-Control 'Texte'
$r = (Get-AppWindow).Current.BoundingRectangle
Invoke-Click ($r.X+322) ($r.Y+425)
Set-Field "Texte sur l’image" 'Annotation'
Press-Control 'Nouvelle capture'
Send-TestKey 27
Confirm-Log 'annulation navigation' cancelled
Confirm-Focus "Texte sur l’image"
Assert-Test ((Get-Content $json -Raw | ConvertFrom-Json).annotations[0].text -ceq 'Annotation') 'texte non validé protégé'
Send-TestKey 27
Confirm-Log annotation cancelled
Invoke-Click ($r.X+322) ($r.Y+495)
Set-Field "Texte sur l’image" 'Deux'
Send-TestKey 13
Wait-Paint 460
Assert-Test (((Get-Content $json -Raw | ConvertFrom-Json).annotations.text -join ',') -ceq 'Annotation,Deux') 'nouveau texte distinct après reprise'
Press-Control 'Nouvelle capture'
Press-Control 'Ne pas enregistrer'
Confirm-Log abandon success
Test-Pair modifiee
Open-Target
Set-Field 'Commentaire' 'Abandon'
Press-Control 'Bibliothèque'
Press-Control 'Ne pas enregistrer'
Test-Pair modifiee
Press-Control 'Ouvrir Temoin'
Assert-Test ((Find-Control 'Temoin') -and !(Find-Control 'Abandon')) 'autre fiche sans contamination'
Open-Target
Set-Field 'Description' 'Test provisoire'
Press-Control 'Supprimer'
Press-Control 'Annuler'
Confirm-Log 'annulation navigation' cancelled
Confirm-Focus 'Description'
Assert-Test ((Get-Content $json -Raw | ConvertFrom-Json).description -ceq 'Test provisoire') 'aucune suppression implicite'
Press-Control 'Supprimer'
Press-Control 'Ne pas enregistrer'
Confirm-Focus 'Annuler'
Send-TestKey 27
Confirm-Log suppression cancelled
Confirm-Focus 'Supprimer'
Test-Pair modifiee
Test-Pair image
try {
    Press-Control 'Supprimer'
    Press-Control 'Supprimer'
    Confirm-Log suppression error
    Test-Pair modifiee
} finally { Test-Pair retirer }
Press-Control 'Supprimer'
Invoke-Double 'Supprimer'
Confirm-Log suppression success
Test-Pair final
Press-Control 'Nouvelle capture'
Press-Control 'Rectangle'
Invoke-Click 110 192 540 330
Press-Control 'Supprimer'
Press-Control 'Ne pas enregistrer'
Confirm-Log abandon success
Test-Pair final
New-Card 2 Cible
Press-Control 'Bibliothèque'
Press-Control 'Enregistrer'
Press-Control 'Liste'
Request-ListDelete
Send-TestKey 27
Confirm-Focus 'Actions'
Confirm-Log suppression cancelled
Test-Pair paire
Request-ListDelete
Test-Pair incident
try {
    Press-Control 'Supprimer'
    Confirm-Log suppression error
    Assert-Test (Find-Control 'Image supprimée. Suppression de la fiche non confirmée.') 'incident signalé'
    Save-Proof incident
    Test-Pair orpheline
} finally { Test-Pair retirer }
Press-Control 'Nouvelle capture'
Press-Control 'Rectangle'
Invoke-Click 740 216 460 380
Press-Control 'Enregistrer'
Confirm-Log enregistrement error
Test-Pair collision
Press-Control 'Fermer'
Press-Control 'Ne pas enregistrer'
Assert-Test ($process.WaitForExit(2500)) 'abandon explicite et fermeture'
Test-Pair nettoyer
Start-TestApp
New-Card 2 Cible
Press-Control 'Bibliothèque'
Press-Control 'Enregistrer'
Press-Control 'Liste'
Request-ListDelete
Save-Proof liste
Press-Control 'Supprimer'
Confirm-Log suppression success
Test-Pair final
Press-Control 'Ouvrir Temoin'
(Get-AppWindow).GetCurrentPattern([TransformPattern]::Pattern).Resize(680,540)
Wait-Paint
Press-Control 'Enregistrer'
Press-Control 'Supprimer'
Confirm-Focus 'Annuler'
Save-Proof etroit
Send-TestKey 27
Confirm-Log suppression cancelled
Confirm-Focus 'Supprimer'
Test-Pair final
Assert-Test (!(Get-ChildItem $logs -Filter '*.jsonl' | Select-String 'Finx|Partage|Temoin|Mires|"Cible"|[A-Z]:\\')) 'traces expurgées'
