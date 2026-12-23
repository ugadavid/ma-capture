# Mire.ps1 -Edition sur le profil fictif codex-mc016-mc005, 96 DPI.
function Test-Storage($stage) {
    python -X utf8 "$PSScriptRoot\edition.py" $stage
    if ($LASTEXITCODE) { throw "Échec de la vérification $stage" }
}
function Read-State {
    Wait-Paint 420
    Get-Content -Raw $json | ConvertFrom-Json
}
function Confirm-Clean {
    Wait-Paint 410
    Assert-Test ((Find-Control 'Capture enregistrée') -and !(Test-Path $json) -and !(Test-Path $png)) 'état propre sans provisoire'
}
function Set-Field($name,$value) {
    $field = [AutomationElement]::FocusedElement
    Assert-Test ($field.Current.Name -eq $name -and $field.Current.ProcessId -eq $process.Id) "focus $name"
    $field.GetCurrentPattern([ValuePattern]::Pattern).SetValue($value)
    Wait-Paint
}
function Get-Text {
    (Find-Control "Texte sur l’image").GetCurrentPattern([ValuePattern]::Pattern).Current.Value
}
function Invoke-Source($x,$y,$dx=0,$dy=0,[switch]$Return) {
    Invoke-Click ($r.X+235+$x) ($r.Y+232+$y) $dx $dy -Return:$Return
}
function Edit-Label {
    Move-Pointer ($r.X+690) ($r.Y+536)
    foreach ($i in 1,2) {
        [Pointer]::mouse_event(2)
        Wait-Paint 50
        [Pointer]::mouse_event(4)
        Wait-Paint 80
    }
    Wait-Paint
}
function Resize-Window($width,$height) {
    (Get-AppWindow).GetCurrentPattern([TransformPattern]::Pattern).Resize($width,$height)
    Wait-Paint 480
}
$title = 'Mire MC-005'
if ($Relance) {
    Press-Control 'Bibliothèque'
    Press-Control "Ouvrir $title"
    Confirm-Clean
    Save-Proof 'relance'
    Test-Storage relance
    return
}
Test-Storage vide
Press-Control 'Rectangle'
Invoke-Click 110 192 540 330
Confirm-Image 'Rectangle' $left.Bounds 'avant'
Copy-Item $png "$out\original.png"
$r = (Get-AppWindow).Current.BoundingRectangle
Press-Control 'Taille réelle (100 %)'
Confirm-Log zoom success
Save-Proof 'reel'
Press-Control 'Rectangle'
Invoke-Source 25 25 490 280
Press-Control 'Ellipse'
Invoke-Source 400 130 -95 -70
Press-Control 'Flèche'
Invoke-Source 270 165 -105 60
Press-Control 'Ligne'
Invoke-Source 25 305 490 -280
Press-Control 'Texte'
Invoke-Source 522 315
$first = 'Texte au bord droit'
Set-Field "Texte sur l’image" $first
Send-TestKey 13
Press-Control 'Titre'
Set-Field 'Titre' 'Témoin MC-005'
Wait-Paint 500
Copy-Item $json "$out\initial.json"
Send-TestKey 83 -Ctrl
Confirm-Clean
Test-Storage premier
Press-Control 'Bibliothèque'
Press-Control 'Ouvrir Témoin MC-005'
Press-Control 'Taille réelle (100 %)'
Send-TestKey 90 -Ctrl
Confirm-Clean
Save-Proof 'origine'
Invoke-Source 25 80
Invoke-Source 25 80 40 20 -Return
Press-Control 'Couleur #e34a65'
Confirm-Clean
Save-Proof 'poignees'
Invoke-Source 25 80 10 5
Assert-Test ([Math]::Abs((Read-State).annotations[0].a.x - 35) -le 1) 'rectangle déplacé'
Send-TestKey 90 -Ctrl
Confirm-Log annuler success
Confirm-Clean
Invoke-Source 25 80
Move-Pointer ($r.X+260) ($r.Y+257)
[Pointer]::mouse_event(2)
try {
    Move-Pointer ($r.X+300) ($r.Y+311)
    Send-TestKey 27
} finally { [Pointer]::mouse_event(4) }
Confirm-Log annotation cancelled
Confirm-Clean
Send-TestKey 89 -Ctrl
Confirm-Log rétablir success
Assert-Test ([Math]::Abs((Read-State).annotations[0].a.x - 35) -le 1) 'rétablissement après sélection et Échap'
Invoke-Source 35 80
Invoke-Source 35 30 10 10
Press-Control 'Couleur #7961d4'
Send-TestKey 46
Assert-Test ((Read-State).annotations.Count -eq 4) 'Suppr objet seul'
Send-TestKey 90 -Ctrl
Assert-Test ((Read-State).annotations[0].color -eq '#7961d4') 'annulation suppression'
Send-TestKey 89 -Ctrl
Assert-Test ((Read-State).annotations.Count -eq 4) 'rétablissement suppression'
Send-TestKey 90 -Ctrl
Invoke-Source 270 165 0 -18
Send-TestKey 89 -Ctrl
$marks = (Read-State).annotations
Assert-Test ($marks.Count -eq 5 -and [Math]::Abs($marks[3].a.y - 287) -le 1 -and [Math]::Abs($marks[2].a.y - 165) -le 1) 'dernière ligne devant flèche, nouvelle branche'
Invoke-Source 25 287 10 -15
Invoke-Source 270 165 -10 15
Invoke-Source 155 240 12 -5
Invoke-Source 350 60
Invoke-Source 305 60 -12 -10
Invoke-Source 350 50 0 10
Edit-Label
Assert-Test ((Get-Text) -ceq $first) 'texte rouvert'
Send-TestKey 65 -Ctrl
Send-TestKey 46
Assert-Test ((Get-Text) -ceq '') 'Suppr natif'
Send-TestKey 90 -Ctrl
Assert-Test ((Get-Text) -ceq $first) 'Ctrl Z natif'
Send-TestKey 27
Confirm-Log annotation cancelled
Edit-Label
$long = 'Réédition de la légende au bord de la prise'
Set-Field "Texte sur l’image" $long
Send-TestKey 112
foreach ($key in 49,50,51,52,27) { Send-TestKey $key }
Assert-Test ((Find-Control "Texte sur l’image").Current.HasKeyboardFocus) 'retour de F1'
Save-Proof 'saisie'
Send-TestKey 13
Save-Proof 'texte'
Assert-Test ((Read-State).annotations[4].text -ceq $long) 'texte long validé'
Send-TestKey 90 -Ctrl
Assert-Test ((Read-State).annotations[4].text -ceq $first) 'réédition en une action'
Send-TestKey 89 -Ctrl
Press-Control 'Titre'
Send-TestKey 65 -Ctrl
Send-TestKey 46
Send-TestKey 90 -Ctrl
Assert-Test ((Read-State).titre -ceq 'Témoin MC-005') 'édition native du titre'
Set-Field 'Titre' $title
Wait-Paint 500
Copy-Item $json "$out\modifie.json"
Test-Storage attente
Test-Storage ignorer
try {
    Send-TestKey 83 -Ctrl
    Confirm-Log enregistrement error
    Assert-Test (Find-Control 'Image vérifiée. Écriture de la fiche non confirmée. Réessaie Enregistrer.') 'échec visible'
    Test-Storage attente
} finally { Test-Storage retirer }
Send-TestKey 83 -Ctrl
Confirm-Log enregistrement success
Confirm-Clean
Test-Storage final
# Après sauvegarde, l’historique de la séance reste disponible.
Press-Control 'Sélection'
Send-TestKey 90 -Ctrl
Assert-Test ((Read-State).annotations[4].text -ceq $first) 'retour avant sauvegarde'
Send-TestKey 89 -Ctrl
Confirm-Clean
Edit-Label
Assert-Test ((Get-Text) -ceq $long) 'double-clic sans perte de la légende'
Set-Field "Texte sur l’image" ($long + ' — dernière partie plus large que la prise')
Resize-Window 800 540
Assert-Test ((Get-Text).EndsWith('plus large que la prise')) 'saisie préservée après réduction'
Send-TestKey 27
Resize-Window 1198 726
Confirm-Clean
Invoke-Source 450 310 -30 -42
$label = (Read-State).annotations[4]
Assert-Test ($label.a.y -lt 265 -and $label.text -ceq $long) 'déplacement du texte'
Invoke-Source 509 287 -65 -8
$size = (Read-State).annotations[4].text_size
Assert-Test ($size -lt 23 -and $size -ge 8) "poignée du texte $size px"
Send-TestKey 83 -Ctrl
Confirm-Clean
Test-Storage taille
Send-TestKey 90 -Ctrl
Send-TestKey 90 -Ctrl
Send-TestKey 83 -Ctrl
Confirm-Clean
Press-Control 'Bibliothèque'
Press-Control "Ouvrir $title"
Send-TestKey 90 -Ctrl
Send-TestKey 89 -Ctrl
Confirm-Clean
Save-Proof 'final'
function Invoke-Wheel([int]$delta,[int]$modifier=0) {
    if ($modifier) { [Pointer]::keybd_event($modifier,0,0,0) }
    try { [Pointer]::mouse_event(2048,0,0,$delta); Wait-Paint }
    finally { if ($modifier) { [Pointer]::keybd_event($modifier,0,2,0) } }
    Wait-Paint 100
}
Press-Control 'Taille réelle (100 %)'
Move-Pointer ($r.X+505) ($r.Y+397)
foreach ($key in 0,18) {
    Invoke-Wheel -120 $key
    Invoke-Wheel 120 $key
    Assert-Test (Find-Control '100 %') "image entièrement visible, sans zoom touche $key"
}
Invoke-Wheel 120 17
Assert-Test (Find-Control '120 %') 'Ctrl molette avant'
Invoke-Wheel -120 17
Assert-Test (Find-Control '100 %') 'Ctrl molette arrière'
Confirm-Clean
Save-Proof 'molette'
Press-Control 'Taille réelle (100 %)'
Press-Control 'Zoom avant'
Press-Control 'Zoom avant'
Press-Control 'Zoom avant'
Resize-Window 800 540
$view = (Get-AppWindow).FindAll([TreeScope]::Descendants, [PropertyCondition]::new(
    [AutomationElement]::IsScrollPatternAvailableProperty, $true)) |
    ForEach-Object { $_.GetCurrentPattern([ScrollPattern]::Pattern) } |
    Where-Object { $_.Current.HorizontallyScrollable -and $_.Current.VerticallyScrollable } | Select-Object -First 1
function Read-Offsets($zoom) {
    $s = $view.Current
    $x = [math]::Round($s.HorizontalScrollPercent,3)
    $y = [math]::Round($s.VerticalScrollPercent,3)
    Assert-Test (Find-Control "$zoom %") "zoom $zoom %, décalages en % X=$x Y=$y"
    return @($x,$y)
}
$view.SetScrollPercent(50,50)
Wait-Paint
Move-Pointer ($r.X+320) ($r.Y+280)
$initial = Read-Offsets 160
foreach ($key in 0,18) {
    $axis = [int]($key -eq 0)
    $focus = [AutomationElement]::FocusedElement.Current.Name
    Invoke-Wheel -120 $key
    $after = Read-Offsets 160
    Assert-Test ($after[$axis] -gt $initial[$axis] -and $after[1-$axis] -eq $initial[1-$axis]) "axe $axis seul"
    Invoke-Wheel 120 $key
    $back = Read-Offsets 160
    Assert-Test (($back -join ',') -eq ($initial -join ',') -and [AutomationElement]::FocusedElement.Current.Name -eq $focus) 'retour et focus'
}
Invoke-Wheel 120 17
$larger = Read-Offsets 180
Invoke-Wheel -120 17
$back = Read-Offsets 160
Assert-Test ([math]::Abs($back[0]-$initial[0]) -lt 1 -and [math]::Abs($back[1]-$initial[1]) -lt 1) 'ancrage aller-retour'
$view.SetScrollPercent(100,100)
Wait-Paint
foreach ($key in 0,18) {
    Invoke-Wheel -120 $key
    $limit = Read-Offsets 160
    Assert-Test ($limit[0] -eq 100 -and $limit[1] -eq 100) 'butée sans autre action'
}
Confirm-Clean
Save-Proof 'decale'
$corner = [Drawing.Bitmap]::new("$out\decale.png")
try {
    $x = 510
    $y = 433
    while ($x -gt 300 -and $corner.GetPixel($x,350).R -ne 218) { $x-- }
    while ($y -gt 300 -and $corner.GetPixel(($x-10),$y).R -ne 218) { $y-- }
    Assert-Test ($x -gt 300 -and $y -gt 300) "coin de la mire $x $y"
} finally { $corner.Dispose() }
Invoke-Click ($r.X+$x-40) ($r.Y+$y-20) -80 -48
$label = (Read-State).annotations[4]
Assert-Test ([Math]::Abs($label.a.y - 269.4) -lt 1 -and $label.text -ceq $long) "déplacement après défilement $($label.a.x),$($label.a.y)"
Press-Control 'Adapter'
Save-Proof 'etroit'
Send-TestKey 90 -Ctrl
Confirm-Clean
# Largeur 480. Le bord droit limite la translation horizontale à 15 pixels source.
Invoke-Click ($r.X+182) ($r.Y+229) 18 12
$rect = (Read-State).annotations[0]
Assert-Test ([Math]::Abs($rect.a.x - 60) -le 1 -and $rect.b.x -eq 540 -and [Math]::Abs($rect.a.y - 60) -le 2) "déplacement en vue adaptée $($rect.a.x),$($rect.a.y)"
Press-Control 'Bibliothèque'
Assert-Test (Find-Control 'Ne pas enregistrer') 'alerte sur brouillon modifié'
Send-TestKey 27
Confirm-Log 'annulation navigation' cancelled
Send-TestKey 90 -Ctrl
Confirm-Clean
Test-Storage final
