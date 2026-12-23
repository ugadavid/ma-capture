# Scénario de Mire.ps1 -Annotations. Profil fictif codex-mc016-mc004 initialement vide.
function Test-Drawing {
    python -X utf8 "$PSScriptRoot\annotations.py" @args
    if ($LASTEXITCODE) { throw "Échec de la vérification $args" }
}
function Read-Draft { Get-Content -Raw $json | ConvertFrom-Json }
function Select-Width($index) {
    Press-Control 'Épaisseur'
    for ($i=0; $i -lt $index; $i++) { Send-TestKey 40 }
    Send-TestKey 13
}
function Enter-Text($text) {
    $field = Find-Control "Texte sur l’image"
    Assert-Test ($field -and $field.Current.HasKeyboardFocus) 'saisie sur la prise'
    $field.GetCurrentPattern([ValuePattern]::Pattern).SetValue($text)
    Wait-Paint
}
function Invoke-Mark($x,$y,[int]$dx=0,[int]$dy=0,$zoom=1,[switch]$Return) {
    $scale = 645 / 540 * $zoom
    Invoke-Click ([int]($r.X+505+($x-270)*$scale)) ([int]($r.Y+397+($y-165)*$scale)) ([int]($dx*$scale)) ([int]($dy*$scale)) -Return:$Return
}
function Confirm-Saved {
    Wait-Paint 550
    Assert-Test ((Find-Control 'Capture enregistrée') -and !(Get-ChildItem -Force $dir)) 'enregistrée sans provisoire'
    Confirm-Log 'enregistrement' success
}
Test-Drawing vide
Press-Control 'Rectangle'
Invoke-Click 110 192 540 330
Confirm-Image 'Rectangle' $left.Bounds 'avant'
Copy-Item $png "$out\original.png"
$title = (Read-Draft).titre
$r = (Get-AppWindow).Current.BoundingRectangle
Press-Control 'Rectangle'
Invoke-Mark 360 142 -302 -79
Wait-Paint
Assert-Test ((Read-Draft).annotations.Count -eq 1) 'rectangle inversé'
Press-Control 'Ellipse'
Press-Control 'Couleur #20b6a7'
Select-Width 2
Invoke-Mark 464 138 -84 -72
Wait-Paint
Assert-Test ((Read-Draft).annotations[1].width -eq 7) 'épaisseur avant tracé'
Press-Control 'Flèche'
Press-Control 'Couleur #e3ab33'
Press-Control 'Taille réelle (100 %)'
Press-Control 'Zoom arrière'
Invoke-Mark 421 210 -103 -60 (0.8 * 540 / 645)
Save-Proof 'zoom'
Press-Control 'Adapter'
Press-Control 'Ligne'
Select-Width 0
Invoke-Mark 391 267 -310 0
Press-Control 'Texte'
Select-Width 1
Invoke-Mark 72 211
Enter-Text 'MBolo, où est passé le café '
Send-TestKey 112
foreach ($key in 49,50,51,52,27) { Send-TestKey $key }
Assert-Test ((Find-Control "Texte sur l’image").Current.HasKeyboardFocus) 'F1 puis retour à la saisie'
Enter-Text 'MBolo, où est passé le café ?'
Save-Proof 'saisie'
Send-TestKey 13
Wait-Paint 490
Confirm-Log 'annotation' success
Copy-Item $json "$out\initial.json"
Save-Proof 'apres'
Test-Drawing initial
Send-TestKey 83 -Ctrl
Confirm-Saved
Test-Drawing premier
Press-Control 'Fermer'
Assert-Test ($process.WaitForExit(2500)) 'fermeture normale'
Start-TestApp
Press-Control 'Bibliothèque'
Save-Proof 'bibliotheque'
Press-Control "Ouvrir $title"
Save-Proof 'rouverture'
Press-Control 'Aide'
Assert-Test (Find-Control 'Présentation') 'aide par le bouton'
Send-TestKey 27
Press-Control 'Sélection'
Invoke-Mark 58 98
Press-Control 'Couleur #e34a65'
Select-Width 1
Press-Control 'Ligne'
Invoke-Mark 43 90
Invoke-Mark 110 90 60 30 -Return
Press-Control 'Rectangle'
Move-Pointer ($r.X+420) ($r.Y+401)
[Pointer]::mouse_event(2)
try {
    Move-Pointer ($r.X+610) ($r.Y+475)
    Send-TestKey 27
} finally { [Pointer]::mouse_event(4) }
Confirm-Log 'annotation' cancelled
Press-Control 'Texte'
Invoke-Mark 130 171
Enter-Text 'Essai à annuler'
Send-TestKey 27
Confirm-Log 'annotation' cancelled
Invoke-Mark 140 175
Enter-Text '   '
Send-TestKey 13
Wait-Paint 500
Assert-Test ((Find-Control 'Capture enregistrée') -and !(Test-Path $json)) 'sélection, même style, clic et abandons sans modification'
Press-Control 'Sélection'
Invoke-Mark 422 66
Press-Control 'Couleur #2a85d6'
Select-Width 5
Wait-Paint 480
Assert-Test ((Read-Draft).annotations[1].width -eq 20) '20 px sur sélection'
Send-TestKey 90 -Ctrl
Wait-Paint 480
Assert-Test ((Read-Draft).annotations[1].width -eq 7) 'annulation à 7 px'
Send-TestKey 89 -Ctrl
Wait-Paint 480
Assert-Test ((Read-Draft).capture_id -eq 1 -and !(Test-Path $png)) 'JSON seul sur une fiche archivée'
Copy-Item $json "$out\modifie.json"
Test-Drawing attente
foreach ($fault in 'ignorer','alterer') {
    Test-Drawing $fault
    try {
        Send-TestKey 83 -Ctrl
        Confirm-Log 'enregistrement' error
        Assert-Test ((Find-Control 'Modifications non enregistrées') -and (Find-Control 'Image vérifiée. Écriture de la fiche non confirmée. Réessaie Enregistrer.')) 'échec visible, brouillon ouvert'
        Save-Proof 'echec'
        Test-Drawing attente
    } finally { Test-Drawing retirer }
}
$process.Kill()
$process.WaitForExit()
Start-TestApp
Assert-Test ((Find-Control 'Capture retrouvée') -and (Test-Path $json)) 'reprise malgré le même titre'
Save-Proof 'reprise'
Press-Control 'Annuler'
Confirm-Log 'annulation navigation' cancelled
Save-Proof 'repris'
Test-Drawing attente
Press-Control 'Enregistrer'
Confirm-Saved
Test-Drawing final
Press-Control 'Bibliothèque'
Press-Control "Ouvrir $title"
Save-Proof 'final'
Test-Drawing pixels

# Décaler les deux axes puis dessiner près du repère inférieur droit.
Press-Control 'Taille réelle (100 %)'
Press-Control 'Zoom avant'
Press-Control 'Zoom avant'
Press-Control 'Zoom avant'
Press-Control 'Ligne'
Select-Width 6
$view = (Get-AppWindow).FindAll([TreeScope]::Descendants, [PropertyCondition]::new(
    [AutomationElement]::IsScrollPatternAvailableProperty, $true)) |
    ForEach-Object { $_.GetCurrentPattern([ScrollPattern]::Pattern) } |
    Where-Object { $_.Current.HorizontallyScrollable -and $_.Current.VerticallyScrollable } | Select-Object -First 1
$view.SetScrollPercent(100,100)
Wait-Paint
Save-Proof 'decale'
$corner = [Drawing.Bitmap]::new("$out\decale.png")
try {
    # Trouver le coin de la mire violette indépendamment de la transformation WPF.
    $x = 840
    $y = 635
    while ($x -gt 700 -and $corner.GetPixel($x,560).R -ne 218) { $x-- }
    while ($y -gt 520 -and $corner.GetPixel(772,$y).R -ne 218) { $y-- }
    Assert-Test ($x -gt 700 -and $y -gt 520) "coin de la mire $x $y"
} finally { $corner.Dispose() }
Invoke-Click ($r.X+$x-32) ($r.Y+$y-32) -96 -48
Wait-Paint 460
$line = (Read-Draft).annotations[5]
Assert-Test ($line.tool -eq 'Ligne' -and $line.width -eq 30 -and [Math]::Abs($line.a.x-520) -lt 2 -and [Math]::Abs($line.a.y-310) -lt 2 -and
    [Math]::Abs($line.b.x-460) -lt 2 -and [Math]::Abs($line.b.y-280) -lt 2) 'coordonnées originales à 160 % après défilement'
Press-Control 'Adapter'
Press-Control 'Texte'
Invoke-Mark 95 164
Enter-Text 'Été, déjà ! '
Send-TestKey 35
Send-TestKey 70
Press-Control 'Sélection'
Wait-Paint 500
Assert-Test ((Read-Draft).annotations[6].text -ceq 'Été, déjà ! f') "frappe et validation au changement d’outil"
Press-Control 'Bibliothèque'
Press-Control 'Ne pas enregistrer'
Test-Drawing final
