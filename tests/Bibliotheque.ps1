# Mire.ps1 -Bibliotheque, bureau fictif à 96 DPI, profil codex-mc008 vide.
function Test-Library($stage) {
    python -X utf8 "$PSScriptRoot\bibliotheque.py" $stage
    if ($LASTEXITCODE) { throw "Échec SQLite $stage" }
}
function Set-Field($name,$value) {
    Press-Control $name
    $field = [AutomationElement]::FocusedElement
    Assert-Test ($field.Current.Name -eq $name -and $field.Current.ProcessId -eq $process.Id) "focus $name"
    $field.GetCurrentPattern([ValuePattern]::Pattern).SetValue($value)
}
function Confirm-Card($n) {
    $field = (Get-AppWindow).FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::NameProperty,'Description')) |
        Where-Object { $_.Current.ControlType -eq [ControlType]::Edit } | Select-Object -First 1
    Assert-Test ($field.GetCurrentPattern([ValuePattern]::Pattern).Current.Value -eq "Mire $n" -and
        (Find-Control 'Capture enregistrée')) "éditeur ID $n"
    Confirm-Log navigation success
}
function Get-ButtonRect($name,$index) {
    $controls = (Get-AppWindow).FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::NameProperty,$name))
    $buttons = @($controls | Where-Object { $_.Current.ControlType -eq [ControlType]::Button })
    $buttons[$index].Current.BoundingRectangle
}
function Invoke-Twice($x,$y) {
    Move-Pointer $x $y
    foreach ($i in 1,2) {
        [Pointer]::mouse_event(2)
        Wait-Paint 45
        [Pointer]::mouse_event(4)
        Wait-Paint 80
    }
    Wait-Paint 380
}
function Invoke-Action($index,[int]$deleteId=0) {
    $b = Get-ButtonRect 'Actions' $index
    Invoke-Click ($b.Left+15) ($b.Top+15)
    if ($deleteId) { Send-TestKey 40 }
    Send-TestKey 13
    if ($deleteId) {
        $names = (Get-AppWindow).FindAll([TreeScope]::Descendants,[Condition]::TrueCondition) | ForEach-Object { $_.Current.Name }
        Assert-Test ((Find-Control 'Supprimer cette capture ?') -and ($names -match "n° $deleteId") -and
            [AutomationElement]::FocusedElement.Current.Name -eq 'Annuler') "confirmation ID $deleteId"
    }
}
function Move-Mark($x,$dx) {
    Press-Control 'Taille réelle (100 %)'
    $r = (Get-AppWindow).Current.BoundingRectangle
    Invoke-Click ($r.X+235+$x) ($r.Y+232+120) $dx 0
    Wait-Paint 420
    Assert-Test ((Get-Content $json -Raw | ConvertFrom-Json).annotations[0].a.x -eq ($x+$dx)) 'rectangle réédité'
}
if ($Relance) {
    Press-Control 'Bibliothèque'
    Assert-Test (Find-Control 'Bibliothèque — 1 capture') 'singulier à la relance'
    Press-Control 'Liste'
    Press-Control 'Ouvrir Homonymes'
    Confirm-Card 1
    Test-Library final
    Save-Proof relance
    return
}
Test-Library vide
Press-Control 'Bibliothèque'
Assert-Test (Find-Control 'Aucune capture dans la bibliothèque.') 'vide'
foreach ($i in 1..3) {
    Press-Control 'Nouvelle capture'
    Press-Control 'Rectangle'
    $area = switch ($i) {
        1 { $left.Bounds }
        2 { $right.Bounds }
        3 { [Rectangle]::new(180,260,400,205) }
    }
    Invoke-Click $area.X $area.Y $area.Width $area.Height
    Confirm-Image Rectangle $area "editeur$i"
    Copy-Item $png "$out\prise$i.png" -Force
    Set-Field 'Titre' Homonymes
    Set-Field 'Description' "Mire $i"
    Set-Field 'Tags' 'Commun'
    if ($i -eq 1) {
        Press-Control 'Aide'
        foreach ($key in 49,50,51,52,27) { Send-TestKey $key }
        Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Tags') 'aide 1 à 4 et retour aux tags'
        Press-Control 'Taille réelle (100 %)'
        Press-Control 'Rectangle'
        $r = (Get-AppWindow).Current.BoundingRectangle
        Invoke-Click ($r.X+275) ($r.Y+282) 310 160
    }
    Press-Control 'Bibliothèque'
    Press-Control 'Enregistrer'
    Confirm-Log enregistrement success
    if ($i -eq 1) {
        Assert-Test (Find-Control 'Bibliothèque — 1 capture') 'singulier'
        Test-Library une
    }
}
Test-Library trois
Save-Proof mosaique
$star = Get-ButtonRect 'Ajouter aux favoris' 1
Invoke-Twice ($star.X+15) ($star.Y+14)
Assert-Test ((Find-Control 'Recherche') -and !(Find-Control 'Titre')) 'étoile inactive sans ouverture'
$menu = Get-ButtonRect 'Actions' 1
Invoke-Twice ($menu.X-90) ($menu.Y+15)
Confirm-Card 2
Press-Control 'Bibliothèque'
Invoke-Action 0 3
Save-Proof carte
Send-TestKey 27
Confirm-Log suppression cancelled
Test-Library trois
Invoke-Action 0 3
Press-Control 'Supprimer'
Confirm-Log suppression success
Test-Library deux
Press-Control 'Édition'
Confirm-Card 2
Press-Control 'Bibliothèque'
Press-Control 'Liste'
Confirm-Log 'changement de vue' success
$line = Get-ButtonRect 'Actions' 1
Invoke-Twice ($line.X-270) ($line.Y+15)
Confirm-Card 1
Move-Mark 40 70
Press-Control 'Bibliothèque'
Press-Control 'Annuler'
Confirm-Log 'annulation navigation' cancelled
Press-Control 'Enregistrer'
Press-Control 'Bibliothèque'
Test-Library sauve
Save-Proof liste
Invoke-Action 1
Confirm-Card 1
Move-Mark 110 40
Press-Control 'Bibliothèque'
Press-Control 'Ne pas enregistrer'
Confirm-Log abandon success
Test-Library abandon
Press-Control 'Mosaïque'
Save-Proof modifiee
Invoke-Action 1
Confirm-Card 1
Press-Control 'Bibliothèque'
Press-Control 'Liste'
Invoke-Action 0 2
Save-Proof ligne
Press-Control 'Annuler'
Confirm-Log suppression cancelled
Test-Library abandon
Test-Library panne
try {
    Invoke-Action 0 2
    Press-Control 'Supprimer'
    Confirm-Log suppression error
    Assert-Test (Find-Control "Suppression de l’image non confirmée. La fiche reste dans le catalogue.") 'échec silencieux détecté'
    Save-Proof erreur
    Test-Library abandon
} finally { Test-Library retirer }
Invoke-Action 0 2
Press-Control 'Supprimer'
Confirm-Log suppression success
Test-Library final
Assert-Test (Find-Control 'Bibliothèque — 1 capture') 'une seule fiche'
Press-Control 'Édition'
Confirm-Card 1
Press-Control 'Bibliothèque'
$thumb = Get-ButtonRect 'Ouvrir Homonymes' 0
Invoke-Twice ($thumb.X+20) ($thumb.Y+20)
Confirm-Card 1
Assert-Test (!(Get-ChildItem $logs -Filter '*.jsonl' | Select-String 'Homonymes|Mire [123]|Commun|[A-Z]:\\')) 'diagnostic expurgé'
