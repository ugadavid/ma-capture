# Mire.ps1 -Classement, profil codex-mc009 initialement vide.
function Test-Catalogue($stage) {
    python -X utf8 "$PSScriptRoot\classement.py" $stage
    if ($LASTEXITCODE) { throw "Échec SQLite $stage" }
}
function Set-Field($name,$value) {
    Press-Control $name
    $field = [AutomationElement]::FocusedElement
    Assert-Test ($field.Current.Name -eq $name -and $field.Current.ProcessId -eq $process.Id) "focus $name"
    $field.GetCurrentPattern([ValuePattern]::Pattern).SetValue($value)
}
function Select-Item($name,$index) {
    Press-Control $name
    for ($i=0; $i -lt $index; $i++) { Send-TestKey 40 }
    Send-TestKey 13
}
function Find-Id($id) {
    (Get-AppWindow).FindFirst([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::AutomationIdProperty,$id))
}
function Confirm-Results([string]$ids,[string]$flags='000') {
    $controls = (Get-AppWindow).FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::ControlTypeProperty,[ControlType]::Button))
    $stars = @($controls | Where-Object { $_.Current.AutomationId -match '^favori-\d+$' })
    $actual = ($stars | ForEach-Object { $_.Current.AutomationId.Substring(7) }) -join ''
    $total = $flags.Replace('0','').Length
    $badge = Find-Id 'total-favoris'
    $view = if (Find-Control 'Aperçu') { 'liste' } else { 'mosaïque' }
    $suffix = if ($ids.Length -gt 1) { 's' } else { '' }
    $summary = "$($ids.Length) résultat$suffix · Vue $view"
    if (!$ids -and !(Find-Control $summary)) { $summary = '0 résultat · Vue liste' }
    Assert-Test ($actual -eq $ids -and (Find-Control $summary) -and (Find-Control 'Recherche') -and !(Find-Control 'Titre').Current.IsKeyboardFocusable) "$summary ID [$actual] attendu [$ids]"
    Assert-Test ($badge.Current.Name -eq "$total") "compteur favoris $total"
    foreach ($star in $stars) {
        $id = [int]$star.Current.AutomationId.Substring(7)
        $expected = if ($flags[$id-1] -eq '1') { 'Retirer des favoris' } else { 'Ajouter aux favoris' }
        Assert-Test ($star.Current.Name -eq $expected) "ID $id $expected"
    }
}
function Confirm-Both([string]$ids,[string]$flags='000') {
    Confirm-Results $ids $flags
    Press-Control Liste
    Confirm-Log 'changement de vue' success
    Confirm-Results $ids $flags
    Press-Control Mosaïque
    Confirm-Log 'changement de vue' success
    Confirm-Results $ids $flags
}
function Switch-Star($id,$issue='success') {
    $r = (Find-Id "favori-$id").Current.BoundingRectangle
    Invoke-Click ($r.X+15) ($r.Y+14)
    Confirm-Log favori $issue
}
Press-Control Bibliothèque
if ($Relance) {
    Test-Catalogue final
    Confirm-Both 321 '101'
    Select-Item Tags 3 # Océan
    Confirm-Both 321 '101'
    Press-Control 'À classer'
    Confirm-Both 2 '101'
    Press-Control Planète
    Confirm-Both 31 '101'
    Press-Control 'Renommer la catégorie'
    Save-Proof dialogue-relance
    Send-TestKey 27
    Confirm-Log 'renommage catégorie' cancelled
    Test-Catalogue final
    Press-Control Favoris
    Press-Control Liste
    Confirm-Results 31 '101'
    Save-Proof relance
    Press-Control 'Ouvrir Aurore'
    Assert-Test ((Find-Control 'Capture enregistrée') -and (Find-Control 'Planète')) 'réouverture ID 3'
    return
}
Test-Catalogue vide
foreach ($name in 'Atelier','Studio') {
    Press-Control 'Nouvelle catégorie'
    Set-Field 'Nom de la catégorie' $name
    Press-Control Ajouter
    Confirm-Log 'création catégorie' success
}
Select-Item Tags 1
Set-Field 'Nom du tag' 'Bleu'
Press-Control Ajouter
Confirm-Log 'création tag' success
foreach ($i in 1..3) {
    Press-Control 'Nouvelle capture'
    Press-Control Rectangle
    $area = switch ($i) {
        1 { $left.Bounds }
        2 { $right.Bounds }
        3 { [Rectangle]::new(180,260,400,205) }
    }
    Invoke-Click $area.X $area.Y $area.Width $area.Height
    Confirm-Image Rectangle $area "editeur$i"
    Copy-Item $png "$out\prise$i.png" -Force
    Set-Field Titre $(if ($i -eq 3) {'Aurore'} else {'Étoile boréale'})
    if ($i -ne 2) { Select-Item Catégorie 2 }
    Set-Field Tags $(if ($i -eq 3) {'Bleu'} else {'Bleu, Corail, Bleu'})
    if ($i -eq 1) { Set-Field Description Quartz }
    if ($i -eq 2) { Set-Field Commentaire Saphir }
    Press-Control Bibliothèque
    Press-Control Enregistrer
    Confirm-Log enregistrement success
}
Select-Item Tags 3
Set-Field 'Nom du tag' Jade
Press-Control Ajouter
Confirm-Log 'création tag' success
Test-Catalogue '000'
Confirm-Both 321
foreach ($case in @(@('  ÉTOILE boré  ','21'),@('quartz','1'),@('Saphir','2'),@('etoile',''),@('Bleu',''),@('introuvable',''))) {
    Set-Field Recherche $case[0]
    Send-TestKey 13
    Confirm-Log recherche success
    Confirm-Both $case[1]
}
Save-Proof vide
Press-Control Réinitialiser
Select-Item Tri 1
Confirm-Both 123
Select-Item Tri 3
Confirm-Both 213
Select-Item Tri 2
Confirm-Both 312
Select-Item Tags 2 # Corail
Confirm-Both 12
Press-Control 'À classer'
Confirm-Both 2
Press-Control Atelier
Set-Field Recherche 'quartz'
Press-Control Aide
foreach ($key in 49,50,51,52,27) { Send-TestKey $key }
Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Recherche') 'retour aide 1 à 4'
Confirm-Both 1
Save-Proof combinaison
Press-Control Réinitialiser
Confirm-Log réinitialisation success
Confirm-Both 321
Switch-Star 3
Switch-Star 2
Test-Catalogue '011'
Confirm-Results 321 '011'
Save-Proof mosaique
Press-Control Liste
Press-Control Favoris
Confirm-Results 32 '011'
Switch-Star 2
Confirm-Results 3 '001'
Test-Catalogue '001'
Save-Proof retrait
Press-Control Réinitialiser
foreach ($fault in 'ignore','annule','refus') {
    Test-Catalogue $fault
    try {
        Switch-Star 1 error
        Assert-Test (Find-Control 'Modification du favori non confirmée. Dernier état vérifié affiché.') "message $fault"
        Confirm-Results 321 '001'
        if ($fault -eq 'ignore') { Save-Proof erreur }
        Test-Catalogue '001'
    } finally { Test-Catalogue retirer }
}
Switch-Star 1
Test-Catalogue '101'
Press-Control Mosaïque
Press-Control Favoris
Select-Item Tags 2
Confirm-Both 1 '101'
Press-Control Réinitialiser
Press-Control Atelier
Press-Control 'Renommer la catégorie'
Set-Field 'Nom de la catégorie' 'Annulé'
Send-TestKey 27
Confirm-Log 'renommage catégorie' cancelled
Test-Catalogue '101'
Press-Control 'Renommer la catégorie'
Set-Field 'Nom de la catégorie' Studio
Press-Control Renommer
Confirm-Log 'renommage catégorie' error
Assert-Test (Find-Control 'Ce nom existe déjà. Choisis un autre nom. Aucune fusion effectuée.') 'collision visible'
Save-Proof collision
Test-Catalogue '101'
Select-Item Tags 1
Select-Item Tags 5
Set-Field 'Nom du tag' Corail
Press-Control Renommer
Confirm-Log 'renommage tag' error
Test-Catalogue '101'
Press-Control 'Renommer la catégorie'
Set-Field 'Nom de la catégorie' Planète
Save-Proof dialogue
Press-Control Renommer
Confirm-Log 'renommage catégorie' success
Select-Item Tags 5
Set-Field 'Nom du tag' Océan
Press-Control Renommer
Confirm-Log 'renommage tag' success
Test-Catalogue renomme
Confirm-Both 31 '101'
Press-Control Édition
Assert-Test ((Find-Control 'Planète') -and (Find-Control 'Océan')) 'classement de la fiche active'
Set-Field Description Sauvé
Press-Control Enregistrer
Confirm-Log enregistrement success
Press-Control Bibliothèque
Confirm-Results 31 '101'
Test-Catalogue final
$events = Get-ChildItem $logs -Filter '*.jsonl' | Get-Content | ConvertFrom-Json
$session = $events[-1].session
$current = @($events | Where-Object session -eq $session)
$built = git rev-list -1 HEAD -- src global.json MaCapture.ps1
Assert-Test (!($current | Where-Object { $_.mode -ne 'Normal' -or $_.revision -ne $built -or $_.version -ne 'alpha-0.1.9.0' })) 'identité du diagnostic'
Assert-Test (@($current | Where-Object result -eq 'error').Count -eq 5) 'trois pannes et deux collisions seules'
Assert-Test (!(Get-ChildItem $logs -Filter '*.jsonl' | Select-String 'Étoile|Aurore|boréale|Quartz|Saphir|Bleu|Océan|Corail|Jade|Planète|introuvable|[A-Z]:\\')) 'diagnostic expurgé'
