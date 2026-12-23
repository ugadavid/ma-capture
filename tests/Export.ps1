# Mire.ps1 -Export, bureau de test et profil codex-mc016-mc010 exclusivement.
Add-Type @"
using System.Runtime.InteropServices;
public static class ClipboardTest {
    [DllImport("user32")] public static extern bool OpenClipboard(nint owner);
    [DllImport("user32")] public static extern bool CloseClipboard();
    [DllImport("user32")] public static extern nint GetClipboardOwner();
    [DllImport("user32")] public static extern nint GetClipboardData(uint format);
    [DllImport("kernel32")] public static extern nint GlobalLock(nint memory);
    [DllImport("kernel32")] public static extern bool GlobalUnlock(nint memory);
    [DllImport("kernel32")] public static extern nuint GlobalSize(nint memory);
}
"@
function Test-Output($stage) {
    python -X utf8 "$PSScriptRoot\export.py" $stage
    if ($LASTEXITCODE) { throw "Échec de la vérification $stage" }
}
function Set-Field($name,$value) {
    $field = [AutomationElement]::FocusedElement
    Assert-Test ($field.Current.Name -eq $name -and $field.Current.ProcessId -eq $process.Id) "focus $name"
    $field.GetCurrentPattern([ValuePattern]::Pattern).SetValue($value)
}
function Open-Choice($index) {
    Press-Control Exporter
    for ($i=0; $i -lt $index; $i++) { Send-TestKey 40 }
    Send-TestKey 13
    Wait-Paint 550
}
function Export-Image($file,$answer='new') {
    $jpg = $file.EndsWith('.jpg')
    $format = if ($jpg) { 'JPEG' } else { 'PNG' }
    $ext = if ($jpg) { 'jpg' } else { 'png' }
    Open-Choice ([int]$jpg)
    $edit = [AutomationElement]::FocusedElement
    Assert-Test ($edit.Current.ProcessId -eq $process.Id -and $edit.Current.ControlType -eq [ControlType]::Edit) "champ Windows $format"
    $value = $edit.GetCurrentPattern([ValuePattern]::Pattern)
    Assert-Test ($value.Current.Value -ceq "Éclair idée.$ext") "suggestion Éclair idée.$ext"
    # Uniquement le champ dont la valeur fictive vient d’être vérifiée.
    $rect = $edit.Current.BoundingRectangle
    if ($rect.Width -lt 900 -and $rect.Height -lt 60) {
        $proof = Read-Region ([Rectangle]::new($rect.X,$rect.Y,$rect.Width,$rect.Height))
        $proof.Save("$out\nom-$ext.png",[Imaging.ImageFormat]::Png)
        $proof.Dispose()
    }
    $path = Join-Path $out $file
    if ($answer -eq 'cancel') { Send-TestKey 27 }
    else {
        $value.SetValue($path)
        Send-TestKey 13
        Wait-Paint 400
        if ($answer -ne 'new') {
            $prompt = Get-AppWindow
            $id = if ($answer -eq 'no') { '7' } else { '6' }
            $button = $prompt.FindFirst([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::AutomationIdProperty,$id))
            Assert-Test ($button -and $button.Current.ControlType -eq [ControlType]::Button) "confirmation Windows $answer"
            if ($answer -eq 'lock') { $lock = [IO.File]::OpenRead($path) }
            try {
                $button.GetCurrentPattern([InvokePattern]::Pattern).Invoke()
                Wait-Paint 550
                if ($answer -eq 'no') {
                    Assert-Test ([AutomationElement]::FocusedElement.Current.ProcessId -eq $process.Id) 'retour au dialogue'
                    Send-TestKey 27
                }
            } finally { if ($answer -eq 'lock') { $lock.Dispose() } }
        }
    }
    Wait-Paint 350
    $result = switch ($answer) { 'lock' {'error'} 'cancel' {'cancelled'} 'no' {'cancelled'} default {'success'} }
    $message = switch ($result) {
        'success' { "Image $format exportée." }
        'cancelled' { 'Export annulé.' }
        'error' { "Export non confirmé. Vérifie le format et l’accès au fichier." }
    }
    Confirm-Log "export $format" $result
    Assert-Test (Find-Control $message) $message
}
function Copy-Image($name,[switch]$Menu) {
    if ($Menu) { Open-Choice 2 } else { Press-Control "Copier l’image annotée" }
    Confirm-Log 'copie image' success
    Assert-Test (Find-Control 'Image copiée dans le presse-papiers.') 'message de copie'
    $owner = (Get-AppWindow).Current.NativeWindowHandle
    Assert-Test ([ClipboardTest]::OpenClipboard(0)) 'verrou de lecture'
    try {
        Assert-Test ($owner -and [ClipboardTest]::GetClipboardOwner() -eq $owner) 'seule la fenêtre test est propriétaire'
        $h = [ClipboardTest]::GetClipboardData(8)
        $data = [byte[]]::new([ClipboardTest]::GlobalSize($h).ToUInt32())
        $ptr = [ClipboardTest]::GlobalLock($h)
        try { [Runtime.InteropServices.Marshal]::Copy($ptr,$data,0,$data.Length) }
        finally { [void][ClipboardTest]::GlobalUnlock($h) }
        [IO.File]::WriteAllBytes("$out\$name.dib",$data)
    } finally { [void][ClipboardTest]::CloseClipboard() }
}
$title = 'Éclair : idée ?'
if ($Relance) {
    Press-Control Bibliothèque
    Test-Output final
    Press-Control "Ouvrir $title"
    Assert-Test (Find-Control 'Capture enregistrée') 'fiche relue'
    Save-Proof relance
    Copy-Image relance
    Test-Output relance
    return
}
Press-Control Rectangle
Invoke-Click 110 192 540 330
Confirm-Image Rectangle $left.Bounds original-editeur
Copy-Item $png "$out\original.png" -Force
$r = (Get-AppWindow).Current.BoundingRectangle
Press-Control 'Taille réelle (100 %)'
Press-Control Titre
Set-Field Titre $title
Press-Control Commentaire
Set-Field Commentaire 'Hors image'
Press-Control Texte
Invoke-Click ($r.X+315) ($r.Y+400)
Set-Field "Texte sur l’image" 'Mire dix'
Send-TestKey 112
foreach ($key in 49,50,51,52,27) { Send-TestKey $key }
Assert-Test ((Find-Control "Texte sur l’image").Current.HasKeyboardFocus) 'aide 1 à 4 et retour à la saisie'
Save-Proof saisie
Export-Image neuf.png
Assert-Test (!(Find-Control "Texte sur l’image")) 'texte finalisé par Exporter'
$hash = (Get-FileHash $json).Hash
Copy-Image neuf
Export-Image neuf.jpg
Export-Image annule.png cancel
Assert-Test (!(Test-Path "$out\annule.png")) 'aucune création'
[IO.File]::WriteAllText("$out\precedent.png",'ancien')
foreach ($answer in 'no','lock') {
    Export-Image precedent.png $answer
    Assert-Test ([IO.File]::ReadAllText("$out\precedent.png") -ceq 'ancien') "ancien intact $answer"
}
Save-Proof verrou
Export-Image precedent.png yes
Assert-Test ((Get-FileHash $json).Hash -eq $hash -and (Find-Control 'Capture non enregistrée')) 'brouillon intact'
Test-Output neuf
Send-TestKey 90 -Ctrl
Wait-Paint 450
Assert-Test ((Get-Content $json -Raw | ConvertFrom-Json).annotations.Count -eq 0) 'une seule annulation pour le texte'
Send-TestKey 89 -Ctrl
Press-Control Enregistrer
Confirm-Log enregistrement success
Press-Control Bibliothèque
Wait-Paint 2600
Save-Proof avant
Test-Output avant
Press-Control "Ouvrir $title"
Press-Control 'Taille réelle (100 %)'
Press-Control Flèche
Press-Control Épaisseur
1..5 | ForEach-Object { Send-TestKey 40 }
Send-TestKey 13
Invoke-Click ($r.X+375) ($r.Y+262) -130 0
Press-Control Sélection
Invoke-Click ($r.X+335) ($r.Y+262)
Wait-Paint 500
$hash = (Get-FileHash $json).Hash
Save-Proof selection
Press-Control Exporter
$pic = Read-Region ([Rectangle]::new($r.X,$r.Y,$r.Width,$r.Height))
$pic.Save("$out\menu.png",[Imaging.ImageFormat]::Png)
$pic.Dispose()
Send-TestKey 27
Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Exporter') 'Échap rend le focus'
Export-Image plein.png
Assert-Test ([ClipboardTest]::OpenClipboard(0)) 'réservation sans lire ni vider'
try {
    Press-Control "Copier l’image annotée"
    Confirm-Log 'copie image' error
    Assert-Test (Find-Control "Copie non confirmée. Réessaie quand le presse-papiers est libre.") 'échec visible'
    Save-Proof occupe
} finally { [void][ClipboardTest]::CloseClipboard() }
foreach ($i in 1..4) { Press-Control 'Zoom avant' }
(Get-AppWindow).GetCurrentPattern([TransformPattern]::Pattern).Resize(800,540)
Wait-Paint 500
$view = (Get-AppWindow).FindAll([TreeScope]::Descendants, [PropertyCondition]::new(
    [AutomationElement]::IsScrollPatternAvailableProperty, $true)) |
    ForEach-Object { $_.GetCurrentPattern([ScrollPattern]::Pattern) } |
    Where-Object { $_.Current.HorizontallyScrollable -and $_.Current.VerticallyScrollable } | Select-Object -First 1
$view.SetScrollPercent(100,100)
Wait-Paint
Assert-Test ($view.Current.HorizontalScrollPercent -gt 99 -and $view.Current.VerticalScrollPercent -gt 99) 'défilement sur les deux axes'
Save-Proof decale-editeur
Export-Image decale.png
Export-Image plein.jpg
Copy-Image plein -Menu
Assert-Test ((Get-FileHash $json).Hash -eq $hash -and !(Test-Path $png) -and (Find-Control 'Modifications non enregistrées')) 'provisoire et état inchangés'
Test-Output final
# Tracer sur le repère violet après déplacement, puis comparer le PNG et le rendu à 100 %.
$corner = [Drawing.Bitmap]::new("$out\decale-editeur.png")
try {
    $x = 510
    $y = 433
    while ($x -gt 300 -and $corner.GetPixel($x,350).R -ne 218) { $x-- }
    while ($y -gt 300 -and $corner.GetPixel(($x-10),$y).R -ne 218) { $y-- }
    Assert-Test ($x -gt 300 -and $y -gt 300) "repère inférieur droit $x $y"
} finally { $corner.Dispose() }
Press-Control Ligne
Invoke-Click ($r.X+$x-36) ($r.Y+$y-36) -108 0
Wait-Paint 450
$mark = (Get-Content $json -Raw | ConvertFrom-Json).annotations[-1]
Assert-Test ($mark.width -eq 20 -and [math]::Abs($mark.a.x-520) -lt 2 -and [math]::Abs($mark.a.y-310) -lt 2) "ligne à 180 % ($($mark.a.x),$($mark.a.y))"
Export-Image repere.png
(Get-AppWindow).GetCurrentPattern([TransformPattern]::Pattern).Resize(1198,726)
Wait-Paint 500
Press-Control 'Taille réelle (100 %)'
Save-Proof repere-reel
Test-Output repere
Send-TestKey 90 -Ctrl
Wait-Paint 450
Send-TestKey 90 -Ctrl
Wait-Paint 450
Assert-Test ((Find-Control 'Capture enregistrée') -and !(Test-Path $json)) 'annulation de la seule flèche'
Copy-Image sans
Send-TestKey 89 -Ctrl
Wait-Paint 450
Assert-Test ((Get-FileHash $json).Hash -eq $hash) 'rétablir après copie'
(Get-AppWindow).GetCurrentPattern([TransformPattern]::Pattern).Resize(1198,726)
Wait-Paint 450
Press-Control Bibliothèque
Press-Control 'Ne pas enregistrer'
Wait-Paint 2600
Save-Proof apres
Test-Output abandon
$events = Get-ChildItem $logs -Filter '*.jsonl' | Get-Content | ConvertFrom-Json
$current = @($events | Where-Object session -eq $events[-1].session)
$built = git rev-list -1 HEAD -- src global.json MaCapture.ps1
Assert-Test (!($current | Where-Object { $_.mode -ne 'Normal' -or $_.revision -ne $built -or $_.version -ne (Get-Item $process.Path).VersionInfo.ProductVersion })) 'identité du diagnostic'
Assert-Test (@($current | Where-Object result -eq 'error').Count -eq 2) 'uniquement les deux verrous'
Assert-Test (!(Get-ChildItem $logs -Filter '*.jsonl' | Select-String 'Éclair|Mire dix|Hors image|precedent|[A-Z]:\\')) 'diagnostic expurgé'
