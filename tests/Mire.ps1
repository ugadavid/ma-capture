# PowerShell 7 sur le bureau interactif de recette à 100 %. Fermer Ma Capture avant ce test.
using namespace System.Windows.Automation
using namespace System.Drawing
using namespace System.Windows.Forms
param([switch]$Demo, [switch]$Stockage, [switch]$Annotations, [switch]$Relance, [switch]$Edition, [switch]$Fiche, [switch]$Navigation, [switch]$Bibliotheque, [switch]$Classement, [switch]$Export, [switch]$Reprise, [switch]$Zip, [switch]$Raccourci, [switch]$Installe, [ValidatePattern('\A(?:dot|codex)-[a-z0-9_-]{1,25}\z')][string]$Survol)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms,System.Drawing,UIAutomationClient,UIAutomationTypes
Add-Type @'
using System.Runtime.InteropServices;
public static class Pointer {
    [DllImport("user32")] public static extern bool SetForegroundWindow(nint hwnd);
    [DllImport("user32")] public static extern void mouse_event(int flags,int x=0,int y=0,int data=0,int extra=0);
    [DllImport("user32")] public static extern bool SetCursorPos(int x,int y);
    [DllImport("user32")] public static extern void keybd_event(byte key,byte scan,int flags,int extra);
}
'@
if ($Bibliotheque -and ($Demo -or $Navigation -or $Fiche -or $Edition -or $Stockage -or $Annotations)) { throw 'Choisir une seule recette' }
if ($Export -and ($Demo -or $Classement -or $Bibliotheque -or $Navigation -or $Fiche -or $Edition -or $Stockage -or $Annotations)) { throw 'Choisir une seule recette' }
if ($Classement -and ($Demo -or $Bibliotheque -or $Navigation -or $Fiche -or $Edition -or $Stockage -or $Annotations)) { throw 'Choisir une seule recette' }
if ($Relance -and ((!$Zip -and !$Reprise -and !$Export -and !$Classement -and !$Bibliotheque -and !$Annotations -and !$Edition -and !$Fiche -and !$Navigation) -or $Demo)) { throw 'Relance exige -Annotations, -Edition, -Fiche, -Navigation, -Bibliotheque, -Classement, -Export, -Zip ou -Reprise en mode normal' }
if ($Navigation -and ($Demo -or $Fiche -or $Edition -or $Stockage -or $Annotations)) { throw 'Choisir une seule recette' }
if (($Fiche -and ($Edition -or $Stockage -or $Annotations)) -or ($Stockage -and $Annotations) -or ($Edition -and ($Stockage -or $Annotations))) { throw 'Choisir une seule recette' }
if ($Reprise -and ($Demo -or $Stockage -or $Annotations -or $Edition -or $Fiche -or $Navigation -or $Bibliotheque -or $Classement -or $Export)) { throw 'Choisir une seule recette' }
if ($Zip -and ($PSBoundParameters.Keys | Where-Object { $_ -notin 'Relance','Zip' })) { throw 'Choisir une seule recette' }
if ($Raccourci -and ($PSBoundParameters.Keys | Where-Object { $_ -notin 'Raccourci','Installe' })) { throw 'Choisir une seule recette' }
$mission = if ($Raccourci) { 'mc016-r' } elseif ($Zip) { 'mc012' } elseif ($Reprise) { 'mc011' } elseif ($Export) { 'mc010' } elseif ($Classement) { 'mc009' } elseif ($Bibliotheque) { 'mc008' } elseif ($Navigation) { 'mc007' } elseif ($Fiche) { 'mc006' } elseif ($Edition) { 'mc005' } elseif ($Annotations) { 'mc004' } elseif ($Stockage -or $Demo) { 'mc003' } else { 'mc016' }
if ($Annotations -or $Edition -or $Navigation -or $Export) { $mission = "mc016-$mission" }
$profileName = "codex-$mission"
if ($mission -in 'mc016','mc016-r') { $profileName += "-$PID" }
if ($Survol) {
    if (!$Installe -or $PSBoundParameters.Count -ne 2) { throw 'Utiliser -Installe -Survol <profil inédit>' }
    $profileName = $Survol
    $mission = "survol-$Survol"
    if (Test-Path "tests/obj/$mission") { throw 'Répertoire de preuves déjà présent' }
}
function Start-Subject {
    if (!$Installe) { return & .\MaCapture.ps1 -Profil $profileName -Demo:$Demo }
    $options = @("--profile=$profileName")
    if ($Demo) { $options += '--demo' }
    Start-Process "$env:LOCALAPPDATA\Programs\MaCapture\MaCapture.exe" -ArgumentList $options -PassThru
}
Write-Host "Profil $profileName"
$dir = Join-Path $env:LOCALAPPDATA "McSkys\MaCapture\profil-$profileName\travail"
$png = Join-Path $dir 'capture-en-cours.png'
$json = [IO.Path]::ChangeExtension($png,'json')
$mode = if ($Demo) { 'demo' } else { 'normal' }
$logs = Join-Path $env:LOCALAPPDATA "McSkys\Logs\MaCapture\profil-$profileName\$mode"
$out = (New-Item -ItemType Directory -Force tests/obj/$mission).FullName
$screen = if ($Raccourci) { [Screen]::PrimaryScreen.WorkingArea } else { [Screen]::PrimaryScreen.Bounds }
if ((Get-Process MaCapture -ErrorAction SilentlyContinue) -or (Test-Path $png) -or (Test-Path $json)) { throw 'Instance ou travail déjà présent' }
function Wait-Paint([int]$ms=220) {
    $clock = [Diagnostics.Stopwatch]::StartNew()
    do { [Application]::DoEvents(); Start-Sleep -Milliseconds 15 } while ($clock.ElapsedMilliseconds -lt $ms)
}
function Assert-Test($ok,$name) {
    if (!$ok) { throw $name }
    Write-Host "OK $name"
}
function Get-AppWindow {
    $condition = [PropertyCondition]::new([AutomationElement]::ProcessIdProperty,[int]$process.Id)
    [AutomationElement]::RootElement.FindFirst([TreeScope]::Children,$condition)
}
function Find-Control($name) {
    $win = Get-AppWindow
    if ($win) { $win.FindFirst([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::NameProperty,$name)) }
}
function Start-TestApp {
    Invoke-Click 855 310
    $script:process = Start-Subject
    for ($i=0; $i -lt 50 -and !$process.HasExited; $i++) {
        Wait-Paint 180
        if ((Find-Control 'Rectangle') -or (Find-Control 'Capture retrouvée') -or (Find-Control 'Retour au bandeau')) { break }
    }
    Wait-Paint
    Assert-Test (!$process.HasExited -and (Get-AppWindow)) "processus $($process.Id)"
    if ($Installe) { Assert-Test ($process.Path -eq "$env:LOCALAPPDATA\Programs\MaCapture\MaCapture.exe") 'exécutable installé' }
    [void][Pointer]::SetForegroundWindow((Get-AppWindow).Current.NativeWindowHandle)
    Wait-Paint 450
    Assert-Test ([AutomationElement]::FocusedElement.Current.ProcessId -eq $process.Id) 'focus avant F1'
    Send-TestKey 112
    Wait-Paint 400
    Send-TestKey 51
    $version = (Get-Item $process.Path).VersionInfo.ProductVersion
    $revision = git rev-list -1 HEAD -- src global.json MaCapture.ps1
    $lines = (Get-AppWindow).FindAll([TreeScope]::Descendants,[Condition]::TrueCondition) | ForEach-Object { $_.Current.Name }
    Assert-Test ($lines -match [regex]::Escape($version)) "F1 $version"
    Assert-Test ($lines -match $revision) "F1 $revision"
    Send-TestKey 27
}
function Move-Pointer($x,$y) {
    [void][Pointer]::SetCursorPos($x,$y)
    Wait-Paint 75
}
function Invoke-Click($x,$y,$dx=0,$dy=0,[switch]$Return) {
    Move-Pointer $x $y
    [Pointer]::mouse_event(2)
    Wait-Paint 75
    if ($dx -or $dy) { Move-Pointer ($x+$dx) ($y+$dy) }
    if ($Return) { Move-Pointer $x $y }
    [Pointer]::mouse_event(4)
    Wait-Paint 360
}
function Press-Control($name) {
    $controls = (Get-AppWindow).FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::NameProperty,$name))
    $control = $controls | Where-Object { $_.Current.IsEnabled -and $_.Current.ControlType -in [ControlType]::Button,[ControlType]::Edit } | Select-Object -Last 1
    if (!$control -or !$control.Current.IsEnabled) { throw "Commande absente $name" }
    $r = $control.Current.BoundingRectangle
    $x = [int]($r.X+$r.Width/2)
    $y = [int]($r.Y+$r.Height/2)
    if ([AutomationElement]::FromPoint([System.Windows.Point]::new($x,$y)).Current.ProcessId -ne $process.Id) { throw "Commande masquée $name" }
    Invoke-Click $x $y
}
function Send-TestKey([byte]$code,[switch]$Ctrl) {
    if ($Ctrl) { [Pointer]::keybd_event(17,0,0,0) }
    [Pointer]::keybd_event($code,0,0,0)
    [Pointer]::keybd_event($code,0,2,0)
    if ($Ctrl) { [Pointer]::keybd_event(17,0,2,0) }
    Wait-Paint
}
function Read-Region([Rectangle]$r) {
    $b = [Bitmap]::new($r.Width,$r.Height)
    $g = [Graphics]::FromImage($b)
    $g.CopyFromScreen($r.Location,[Point]::Empty,$r.Size)
    $g.Dispose()
    return $b
}
function Save-Proof($name) {
    Move-Pointer 5 5
    $win = Get-AppWindow
    $r = $win.Current.BoundingRectangle
    $image = Read-Region ([Rectangle]::new($r.X,$r.Y,$r.Width,$r.Height))
    $image.Save("$out\$name.png",[Imaging.ImageFormat]::Png)
    $image.Dispose()
}
function Confirm-Log($action,$result) {
    $line = Get-ChildItem $logs -Filter '*.jsonl' | Sort-Object LastWriteTime | Select-Object -Last 1 |
        Get-Content -Tail 10 | ConvertFrom-Json | Where-Object action -eq $action | Select-Object -Last 1
    Assert-Test ($line.result -eq $result -and $line.severity -eq $(if ($result -eq 'error') {'error'} else {'info'})) "$action $result"
}
function New-Witness($x,$y,$w,$h,$color,$name) {
    $form = [Form]::new()
    $form.FormBorderStyle = 'None'
    $form.StartPosition = 'Manual'
    $form.Bounds = [Rectangle]::new($x,$y,$w,$h)
    $form.Text = $name
    $image = [Bitmap]::new($w,$h)
    $g = [Graphics]::FromImage($image)
    $g.Clear([ColorTranslator]::FromHtml($color))
    $g.FillRectangle([Brushes]::Coral,0,0,60,60)
    $g.FillRectangle([Brushes]::Gold,($w-60),0,60,60)
    $g.FillRectangle([Brushes]::Turquoise,0,($h-60),60,60)
    $g.FillRectangle([Brushes]::Orchid,($w-60),($h-60),60,60)
    if ($mission -in 'mc016','mc016-r') { $g.FillRectangle([Brushes]::SkyBlue,($w/2-9),($h/2-9),18,18) }
    $font = [Font]::new('Segoe UI',26,[FontStyle]::Bold)
    $g.DrawString($name,$font,[Brushes]::White,75,78)
    $font.Dispose()
    $g.Dispose()
    $form.BackgroundImage = $image
    $form.Show()
    Wait-Paint
    return $form
}
function Compare-Bitmap($image,$reference) {
    $a = [IO.MemoryStream]::new()
    $b = [IO.MemoryStream]::new()
    foreach ($pair in @(@($image,$a),@($reference,$b))) {
        $copy = $pair[0].Clone([Rectangle]::new(0,0,$pair[0].Width,$pair[0].Height),[Imaging.PixelFormat]::Format24bppRgb)
        $copy.Save($pair[1],[Imaging.ImageFormat]::Bmp)
        $copy.Dispose()
    }
    # Ignorer l’en-tête BMP (résolution des décodeurs), comparer la totalité des pixels.
    $same = [Linq.Enumerable]::SequenceEqual[byte](
        [Linq.Enumerable]::Skip[byte]($a.ToArray(),54),[Linq.Enumerable]::Skip[byte]($b.ToArray(),54))
    $a.Dispose()
    $b.Dispose()
    return $same
}
function Confirm-Image($mode,$area,$name) {
    Wait-Paint
    $expected = $pattern.Clone($area,[Imaging.PixelFormat]::Format24bppRgb)
    $result = [Bitmap]::new($png)
    try {
        Assert-Test ($result.Size -eq $area.Size) "$name $($result.Width) × $($result.Height)"
        Assert-Test (Compare-Bitmap $result $expected) 'tous les pixels de la mire, bords inclus'
    } finally { $expected.Dispose(); $result.Dispose() }
    Assert-Test ((Find-Control 'Titre') -and (Find-Control 'Enregistrer').Current.IsEnabled -and (Test-Path $json)) 'titre, JSON et archivage disponibles'
    Confirm-Log "capture $mode" success
    Save-Proof $name
    # Zone utile G-03, 1198 × 726 à 96 DPI. Vérification indépendante du bitmap affiché.
    $editor = [Bitmap]::new("$out\$name.png")
    try {
        $fit = [Math]::Min(645 / $area.Width, 475 / $area.Height)
        foreach ($sx in -1,1) {
            foreach ($sy in -1,1) {
                $x = 505 + $sx * ($area.Width/2 - 25) * $fit
                $y = 397 + $sy * ($area.Height/2 - 25) * $fit
                $actual = $editor.GetPixel($x,$y)
                $wanted = $pattern.GetPixel(($area.X + $area.Width/2 + $sx * ($area.Width/2 - 25)),
                    ($area.Y + $area.Height/2 + $sy * ($area.Height/2 - 25)))
                if ($actual.ToArgb() -ne $wanted.ToArgb()) { throw "Pixel éditeur inattendu $name $x $y $actual $wanted" }
            }
        }
        Write-Host "OK quatre repères de l’éditeur"
    } finally { $editor.Dispose() }
}
function Test-Incident {
    Send-TestKey 112
    Send-TestKey 52
    Press-Control "Quelque chose n’a pas fonctionné"
    $preview = (Find-Control 'Contenu exact').GetCurrentPattern([ValuePattern]::Pattern)
    $snapshot = $preview.Current.Value
    $timestamp = [regex]::Match($snapshot,'Traces avant ([0-9T:.Z-]+)').Groups[1].Value
    $until = [DateTimeOffset]::Parse($timestamp)
    $events = @(($snapshot -split '\r?\n') | Where-Object { $_.StartsWith('{') } | ConvertFrom-Json)
    $times = @($events | Where-Object { $_.utc -gt $until.UtcDateTime -or $_.utc -lt $until.AddMinutes(-2).UtcDateTime })
    Assert-Test (!$times.Count -and ($events.observed -contains 'La fenêtre a disparu, a bougé ou est masquée.') -and
        $snapshot -notmatch 'Zone A|Cadre B|Surface C|Users\\') 'incident expurgé dans les deux minutes'
    $box = Find-Control 'Inclure les deux minutes précédant le clic'
    $box.GetCurrentPattern([TogglePattern]::Pattern).Toggle()
    Wait-Paint
    $clean = $preview.Current.Value
    Assert-Test ($clean -notmatch 'Traces avant|session') 'retrait des traces'
    $old = [Clipboard]::GetDataObject()
    try {
        Press-Control 'Copier le signalement'
        Confirm-Log 'copie technique' success
        Assert-Test ([Clipboard]::GetText() -eq $clean) 'copie volontaire conforme'
    } finally {
        if ($old) { [Clipboard]::SetDataObject($old,$true) } else { [Clipboard]::Clear() }
    }
    Press-Control Annuler
    Confirm-Log 'annulation signalement' cancelled
    Send-TestKey 27
}
function Save-Reopen($title) {
    $field = (Get-AppWindow).FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::NameProperty,'Titre')) |
        Where-Object { $_.Current.ControlType -eq [ControlType]::Edit } | Select-Object -First 1
    $field.GetCurrentPattern([ValuePattern]::Pattern).SetValue($title)
    $hash = (Get-FileHash $png).Hash
    Send-TestKey 83 -Ctrl
    Confirm-Log enregistrement success
    Press-Control Bibliothèque
    Press-Control "Ouvrir $title"
    Assert-Test (Find-Control 'Capture enregistrée') "réouverture $title $hash"
    Send-TestKey 78 -Ctrl
}
function Exit-Editor {
    Press-Control 'Bibliothèque'
    Press-Control 'Ne pas enregistrer'
    Assert-Test (!(Test-Path $png)) 'suppression après abandon explicite'
    Press-Control 'Nouvelle capture'
}
$process = $null
$windows = @()
$cursor = [Cursor]::Position
try {
    if ($Survol) { . "$PSScriptRoot/Survol.ps1"; return }
    $desk = New-Witness 0 0 $screen.Width $screen.Height '#1c3455' 'MC-002    /    ÉCRAN'
    $windows += $desk
    $phrase = if ($Annotations -or $Edition -or $Fiche) { 'Le café est prêt !' } else { 'A    /    RECTANGLE' }
    $left = New-Witness 110 192 540 330 '#08786d' $phrase
    $windows += $left
    $right = New-Witness 740 216 460 380 '#60429e' 'B    /    FENÊTRE'
    $windows += $right
    Assert-Test ($desk.DeviceDpi -eq 96) "DPI $($desk.DeviceDpi)"
    $pattern = $desk.BackgroundImage.Clone()
    $g = [Graphics]::FromImage($pattern)
    foreach ($form in @($left,$right)) { $g.DrawImageUnscaled($form.BackgroundImage,$form.Location) }
    $g.Dispose()
    foreach ($win in $windows) { $win.TopMost=$true; $win.BringToFront(); $win.Refresh(); Wait-Paint 100 }
    foreach ($win in $windows) { $win.TopMost=$false; $win.Activate(); Wait-Paint 100 }
    Wait-Paint 400
    Write-Host "Écrans $([Screen]::AllScreens.Count) $screen"
    # Masquer uniquement la bande système sous une mire sans modifier le shell.
    $bottom = [Screen]::PrimaryScreen.WorkingArea.Bottom
    if (!$Raccourci -and $bottom -lt $screen.Height) {
        $strip = New-Witness 0 $bottom $screen.Width ($screen.Height-$bottom) '#1c3455' ''
        $windows += $strip
        $strip.BackgroundImage = $pattern.Clone($strip.Bounds,[Imaging.PixelFormat]::Format24bppRgb)
        $strip.TopMost = $true
        Wait-Paint 400
    }
    Move-Pointer 410 410
    Wait-Paint 500
    $visible = Read-Region $screen
    Assert-Test (Compare-Bitmap $visible $pattern) 'bureau entièrement fictif'
    $visible.Dispose()
    if ($Raccourci) {
        . "$PSScriptRoot\Raccourci.ps1"
        return
    }
    Start-TestApp
    if ($Zip) {
        . "$PSScriptRoot\Zip.ps1"
    } elseif ($Reprise) {
        . "$PSScriptRoot\Reprise.ps1"
    } elseif ($Export) {
        $old = [Clipboard]::GetDataObject()
        try { . "$PSScriptRoot\Export.ps1" }
        finally {
            if ($old) { [Clipboard]::SetDataObject($old,$true) } else { [Clipboard]::Clear() }
        }
    } elseif ($Classement) {
        . "$PSScriptRoot\Classement.ps1"
    } elseif ($Bibliotheque) {
        . "$PSScriptRoot\Bibliotheque.ps1"
    } elseif ($Navigation) {
        . "$PSScriptRoot\Navigation.ps1"
    } elseif ($Fiche -and !$Demo) {
        . "$PSScriptRoot\Fiche.ps1"
    } elseif ($Edition -and !$Demo) {
        . "$PSScriptRoot\Edition.ps1"
    } elseif ($Relance) {
        Press-Control 'Bibliothèque'
        $title = (Get-Content "$out\initial.json" -Raw | ConvertFrom-Json).titre
        Press-Control "Ouvrir $title"
        Assert-Test (Find-Control 'Capture enregistrée') 'fiche rouverte après nettoyage'
        Save-Proof 'relance'
        python -X utf8 "$PSScriptRoot\annotations.py" relance
        if ($LASTEXITCODE) { throw 'Contrôle de relance' }
    } elseif ($Annotations -and !$Demo) {
        . "$PSScriptRoot\Annotations.ps1"
    } elseif ($Stockage) {
        . "$PSScriptRoot\Stockage.ps1"
    } elseif ($Demo) {
        Press-Control 'Bibliothèque'
        Press-Control 'Ouvrir Mon Bureau — Commandes'
        Press-Control 'Sélection'
        $r = (Get-AppWindow).Current.BoundingRectangle
        $x = $r.X + 368
        $y = $r.Y + 350
        function Test-Mark($offset,$dirty) {
            $label = if ($dirty) { 'Modifications non enregistrées' } else { 'Capture enregistrée' }
            Assert-Test (Find-Control $label) $label
            $strip = Read-Region ([Rectangle]::new(($x+$offset-3),($y+40),7,1))
            $red = 0..6 | Where-Object { $p = $strip.GetPixel($_,0); $p.R -gt 190 -and $p.G -lt 125 -and $p.B -lt 150 }
            $strip.Dispose()
            Assert-Test ($null -ne $red) "bord rouge décalé de $offset px"
        }
        Invoke-Click $x $y
        Test-Mark 0 $false
        Save-Proof 'propre'
        Invoke-Click $x $y 65 7 -Return
        Send-TestKey 90 -Ctrl
        Test-Mark 0 $false
        Press-Control 'Bibliothèque'
        Assert-Test (Find-Control 'Nouvelle capture') 'sortie directe'
        Press-Control 'Ouvrir Mon Bureau — Commandes'
        Invoke-Click $x $y 70 0
        Test-Mark 70 $true
        Press-Control 'Bibliothèque'
        Assert-Test (Find-Control 'Ne pas enregistrer') 'avertissement'
        Send-TestKey 27
        Invoke-Click ($x+70) $y
        Invoke-Click ($x+70) $y -45 15 -Return
        Test-Mark 70 $true
        Save-Proof 'modifie'
        Send-TestKey 90 -Ctrl
        Test-Mark 0 $false
        Invoke-Click $x $y
        Invoke-Click $x $y 19 23 -Return
        Send-TestKey 89 -Ctrl
        Test-Mark 70 $true
        Press-Control 'Bibliothèque'
        Press-Control 'Ne pas enregistrer'
        Press-Control 'Nouvelle capture'
        foreach ($choice in 'Rectangle','Plein écran','Fenêtre') {
            Press-Control $choice
            Assert-Test ((Find-Control '800 × 500 px · Démonstration') -and !(Test-Path $png)) "$choice simulé"
            Exit-Editor
        }
    } else {
        Press-Control 'Rectangle'
        Send-TestKey 27
        Assert-Test (!(Test-Path $png) -and (Find-Control 'Rectangle')) 'Échap sans PNG'
        Confirm-Log 'capture Rectangle' cancelled
        Save-Proof 'annulation'
        $script:passed = 0
        $left.Add_MouseDown({ $script:passed++ })
        $left.Add_MouseUp({ $script:passed++ })
        Press-Control 'Rectangle'
        Move-Pointer 280 250
        [Pointer]::mouse_event(8)
        Wait-Paint
        [Pointer]::mouse_event(16)
        Wait-Paint
        Assert-Test ($script:passed -eq 0 -and !(Test-Path $png) -and (Find-Control 'Rectangle')) 'clic droit sans transmission'
        Confirm-Log 'capture Rectangle' cancelled
        Press-Control 'Rectangle'
        Invoke-Click 280 250
        Confirm-Log 'capture Rectangle' error
        Assert-Test (!(Test-Path $png)) 'zone vide sans PNG'
        Press-Control 'Retour au bandeau'
        Press-Control 'Rectangle'
        Invoke-Click 110 192 540 330
        Confirm-Image 'Rectangle' $left.Bounds 'rectangle'
        $hash = (Get-FileHash $png).Hash
        Press-Control 'Titre'
        Send-TestKey 65 -Ctrl
        Send-TestKey 70
        Wait-Paint 500
        Assert-Test ((Find-Control 'f') -and (Get-Content $json -Raw | ConvertFrom-Json).titre -eq 'f') 'titre modifié et protégé'
        Press-Control 'Bibliothèque'
        Save-Proof 'refus'
        Press-Control 'Annuler'
        Confirm-Log 'annulation navigation' cancelled
        Assert-Test ((Get-FileHash $png).Hash -eq $hash) 'refus intact'
        $process.Kill()
        $process.WaitForExit()
        Start-TestApp
        Assert-Test ((Find-Control 'Capture retrouvée') -and (Get-FileHash $png).Hash -eq $hash) 'reprise intacte'
        Press-Control 'Annuler'
        Confirm-Log 'annulation navigation' cancelled
        Press-Control 'Fermer'
        Send-TestKey 27
        Assert-Test ((Get-FileHash $png).Hash -eq $hash) 'relance et double refus intacts'
        $process.Kill()
        $process.WaitForExit()
        Start-TestApp
        Press-Control 'Ne pas enregistrer'
        Assert-Test ((Find-Control 'Rectangle') -and !(Test-Path $png)) 'abandon direct à la reprise'
        Press-Control 'Rectangle'
        Invoke-Click 650 522 -540 -330
        Confirm-Image 'Rectangle' $left.Bounds 'inverse'
        Save-Reopen 'Zone A'
        Press-Control 'Fenêtre'
        Invoke-Click 850 310
        Confirm-Image 'Fenêtre' $right.Bounds 'fenetre'
        Save-Reopen 'Cadre B'
        Press-Control 'Plein écran'
        Confirm-Image 'Plein écran' $screen 'ecran'
        Save-Reopen 'Surface C'
        Press-Control 'Fenêtre'
        Move-Pointer 850 310
        [Pointer]::mouse_event(2)
        Wait-Paint
        $right.Hide()
        Wait-Paint
        [Pointer]::mouse_event(4)
        Wait-Paint
        Assert-Test ((Find-Control 'Retour au bandeau') -and !(Test-Path $png)) 'fenêtre disparue sans création'
        Confirm-Log 'capture Fenêtre' error
        Press-Control 'Retour au bandeau'
        Test-Incident
        Press-Control 'Rectangle'
        $block = New-Item -ItemType Directory -Path $png
        try {
            Invoke-Click 180 260 400 205
            Confirm-Log 'capture Rectangle' error
            Assert-Test ((Find-Control 'Réessayer') -and (Test-Path $png -PathType Container)) 'destination indisponible, reprise proposée'
            Save-Proof 'erreur'
        } finally { [IO.Directory]::Delete($block.FullName) }
        Press-Control 'Réessayer'
        Confirm-Image 'Rectangle' ([Rectangle]::new(180,260,400,205)) 'reessai'
        Exit-Editor
    }
    Press-Control 'Fermer'
    Assert-Test ($process.WaitForExit(2500) -and !(Test-Path $png) -and !(Test-Path $json)) 'fermeture sans résidu'
} finally {
    if ($process -and !$process.HasExited) { $process.Kill(); $process.WaitForExit() }
    foreach ($form in $windows) { $form.Close(); $form.Dispose() }
    [Cursor]::Position = $cursor
}
