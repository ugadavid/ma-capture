# Mire.ps1 -Fiche sur le seul profil fictif codex-mc006 initialement vide.
function Test-Fiche($stage) {
    python -X utf8 "$PSScriptRoot\fiche.py" $stage
    if ($LASTEXITCODE) { throw "Échec SQLite $stage" }
}
function Set-Field($name,$value) {
    Press-Control $name
    $field = [AutomationElement]::FocusedElement
    Assert-Test ($field.Current.Name -eq $name -and $field.Current.ProcessId -eq $process.Id) "focus $name"
    $field.GetCurrentPattern([ValuePattern]::Pattern).SetValue($value)
}
function Select-Category([int]$index) {
    Press-Control 'Catégorie'
    for ($i=0; $i -lt $index; $i++) { Send-TestKey 40 }
    Send-TestKey 13
}
function New-Category($name) {
    Select-Category 1
    Set-Field 'Nom de la catégorie' $name
    Press-Control 'Ajouter'
}
function Confirm-Save($stage) {
    Wait-Paint 460
    Confirm-Log enregistrement success
    Assert-Test ((Find-Control 'Capture enregistrée') -and !(Test-Path $json) -and !(Test-Path $png)) 'sauvegarde sans résidu'
    Test-Fiche $stage
}
function Restart-TestApp {
    $process.Kill()
    $process.WaitForExit()
    Start-TestApp
}
function Open-Fiche {
    Press-Control 'Bibliothèque'
    Press-Control "Ouvrir $title"
    Assert-Test (Find-Control 'Capture enregistrée') 'réouverture'
}
$title = 'Éclair à Grenoble'
if ($Relance) {
    Open-Fiche
    Save-Proof 'relance'
    Test-Fiche final
    $bounds = (Get-AppWindow).Current.BoundingRectangle
    $width = (Find-Control 'Catégorie').Current.BoundingRectangle.Width
    Invoke-Click ($bounds.X+845) ($bounds.Y+300) -80 0
    Assert-Test ((Find-Control 'Catégorie').Current.BoundingRectangle.Width -ge $width+75) 'séparateur déplacé'
    # Changement de catégorie seul, sans modification du titre, des objets ou des tags.
    Select-Category 2
    Wait-Paint 460
    Assert-Test ((Get-Content $json -Raw | ConvertFrom-Json).categorie -ceq 'Isère') 'catégorie protégée'
    Restart-TestApp
    Assert-Test (Find-Control 'Capture retrouvée') 'reprise de la catégorie seule'
    Press-Control 'Annuler'
    Confirm-Log 'annulation navigation' cancelled
    Assert-Test (Find-Control 'Isère') 'catégorie retrouvée dans la fiche'
    Press-Control 'Bibliothèque'
    Press-Control 'Ne pas enregistrer'
    Confirm-Log abandon success
    Press-Control 'Édition'
    Assert-Test ((Find-Control "L'été") -and (Find-Control 'Capture enregistrée')) 'retour à la fiche enregistrée'
    Test-Fiche final
    return
}
Test-Fiche vide
Press-Control 'Rectangle'
Invoke-Click 110 192 540 330
Confirm-Image 'Rectangle' $left.Bounds 'avant'
Copy-Item $png "$out\original.png"
Copy-Item $json "$out\prise.json"
$auto = (Get-Content $json -Raw | ConvertFrom-Json).titre
Press-Control 'Enregistrer'
Confirm-Save initial
Press-Control 'Fermer'
Assert-Test ($process.WaitForExit(2500)) 'fermeture'
Test-Fiche favori
Start-TestApp
Press-Control 'Bibliothèque'
Press-Control "Ouvrir $auto"
Set-Field 'Titre' '   '
Send-TestKey 83 -Ctrl
Confirm-Save automatique
$r = (Get-AppWindow).Current.BoundingRectangle
Press-Control 'Texte'
Invoke-Click ($r.X+322) ($r.Y+425)
Set-Field "Texte sur l’image" 'À servir chaud !'
Send-TestKey 13
Set-Field 'Titre' $title
New-Category "  L'été  "
Set-Field 'Tags' " L'été, Éclair, , L'été "
Set-Field 'Description' "Goûter à deux$([Environment]::NewLine)Près de l'eau"
Set-Field 'Commentaire' "L'avis de Léa$([Environment]::NewLine)Café"
Send-TestKey 35 -Ctrl
Send-TestKey 112
Assert-Test ((Get-Content $json -Raw | ConvertFrom-Json).commentaire.EndsWith('Café')) 'commentaire protégé pendant F1'
Send-TestKey 27
Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Commentaire') 'retour au commentaire'
[Pointer]::keybd_event(83,0,0,0)
[Pointer]::keybd_event(83,0,2,0)
Send-TestKey 83 -Ctrl
Confirm-Save document
Restart-TestApp
Open-Fiche
Save-Proof 'fiche'
Press-Control 'Infos'
Save-Proof 'infos'
Press-Control 'Documentation'
New-Category 'Isère'
Send-TestKey 83 -Ctrl
Confirm-Save changement
Select-Category 0
Send-TestKey 83 -Ctrl
Confirm-Save retrait
Set-Field 'Tags' 'Éclair'
Send-TestKey 83 -Ctrl
Confirm-Save simple
# Seuls les tags diffèrent lors de la reprise.
Press-Control 'Tags'
Send-TestKey 40
Send-TestKey 13
Wait-Paint 510
Test-Fiche brouillon
Restart-TestApp
Assert-Test (Find-Control 'Capture retrouvée') 'reprise des tags seuls'
Press-Control 'Annuler'
Confirm-Log 'annulation navigation' cancelled
Test-Fiche brouillon
Select-Category 3
Send-TestKey 83 -Ctrl
Confirm-Save reprise
New-Category " L'été "
Assert-Test (Find-Control 'Catégorie existante sélectionnée.') 'réutilisation explicite'
Set-Field 'Tags' "Éclair, L'été, éclair, Eclair"
Send-TestKey 83 -Ctrl
Confirm-Save distinct
Open-Fiche
Press-Control 'Ligne'
Invoke-Click ($r.X+300) ($r.Y+300) 285 125
New-Category 'Orage'
Set-Field 'Titre' 'Essai de panne'
Set-Field 'Description' 'Essai à annuler'
Set-Field 'Tags' 'Pluie, Vent'
foreach ($fault in 'bloquer','ignorer') {
    Test-Fiche $fault
    try {
        Send-TestKey 83 -Ctrl
        Confirm-Log enregistrement error
        Assert-Test (Find-Control 'Image vérifiée. Écriture de la fiche non confirmée. Réessaie Enregistrer.') 'erreur affichée'
        Save-Proof $fault
        Test-Fiche rollback
    } finally { Test-Fiche retirer }
}
Press-Control 'Bibliothèque'
Press-Control 'Annuler'
Confirm-Log 'annulation navigation' cancelled
Test-Fiche rollback
Press-Control 'Bibliothèque'
Press-Control 'Ne pas enregistrer'
Confirm-Log abandon success
Press-Control "Ouvrir $title"
Test-Fiche distinct
Set-Field 'Tags' "Éclair, L'été"
Send-TestKey 83 -Ctrl
Confirm-Save final
(Get-AppWindow).GetCurrentPattern([TransformPattern]::Pattern).Resize(740,540)
Wait-Paint 500
Press-Control 'Titre'
foreach ($i in 1..4) { Send-TestKey 9 }
Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Commentaire') 'panneau étroit au clavier'
Save-Proof 'etroit'
