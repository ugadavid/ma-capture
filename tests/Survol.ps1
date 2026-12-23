# Depuis Mire.ps1 -Installe -Survol <profil inédit>, fenêtre normale à 96 DPI.
using namespace System.Windows.Automation
using namespace System.Drawing
using namespace System.Windows.Forms

function Save-Window($name) {
    $image = Read-Region ([Rectangle]::new($r.X,$r.Y,$r.Width,$r.Height))
    try { $image.Save("$out\$name.png",[Imaging.ImageFormat]::Png) } finally { $image.Dispose() }
}
function Measure-Usage($name) {
    $point = [Cursor]::Position
    Wait-Paint 1200
    $process.Refresh()
    $start = $process.TotalProcessorTime.TotalMilliseconds
    $clock = [Diagnostics.Stopwatch]::StartNew()
    Start-Sleep -Milliseconds 4000
    $process.Refresh()
    $cpu = $process.TotalProcessorTime.TotalMilliseconds - $start
    $elapsed = $clock.ElapsedMilliseconds
    Assert-Test (!$process.HasExited -and [Cursor]::Position -eq $point) "$name $point CPU $cpu ms / $elapsed ms"
    Save-Window $name
    return $cpu
}
& "$PSScriptRoot/bin/Release/net10.0-windows/Recette.exe" --jeu64 $profileName
if ($LASTEXITCODE) { throw 'Échec du jeu fictif' }
$process = Start-Subject
for ($i=0; $i -lt 60 -and !$process.HasExited; $i++) {
    Wait-Paint 200
    if (Find-Control 'Rectangle') { break }
}
Assert-Test (!$process.HasExited -and (Find-Control 'Rectangle')) 'bandeau visible'
$version = (Get-Item $process.Path).VersionInfo.ProductVersion
Assert-Test ($process.Path -eq "$env:LOCALAPPDATA\Programs\MaCapture\MaCapture.exe") "Installé $version PID $($process.Id)"
[void][Pointer]::SetForegroundWindow((Get-AppWindow).Current.NativeWindowHandle)
Wait-Paint
Press-Control Bibliothèque
for ($i=0; $i -lt 40 -and !$process.HasExited; $i++) {
    Wait-Paint 200
    if (Find-Control 'Recherche') { break }
}
Assert-Test (Find-Control 'Recherche') 'bibliothèque visible'
Press-Control Recherche
([AutomationElement]::FocusedElement.GetCurrentPattern([ValuePattern]::Pattern)).SetValue('Fiche 63')
Wait-Paint 500
Press-Control Tests
Press-Control Liste
Press-Control Mosaïque
Press-Control Réinitialiser
Assert-Test (Find-Control '64 résultats · Vue mosaïque') '64 fiches'
$win = Get-AppWindow
$r = $win.Current.BoundingRectangle
Assert-Test ($r.Width -eq 1198 -and $r.Height -eq 730) "Fenêtre $r"
$view = $win.FindAll([TreeScope]::Descendants, [PropertyCondition]::new([AutomationElement]::IsScrollPatternAvailableProperty, $true)) |
    ForEach-Object { $_.GetCurrentPattern([ScrollPattern]::Pattern) } | Where-Object { $_.Current.VerticallyScrollable } | Select-Object -First 1
$offset = 760*100.0/2072
$view.SetScrollPercent(-1,$offset)
Wait-Paint 600
$star = $win.FindFirst([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::AutomationIdProperty,'favori-26')).Current.BoundingRectangle
# Chercher le trait inférieur de la carte 26 sous sa ligne d’actions.
$x = [int]$star.Right
$strip = Read-Region ([Rectangle]::new($x,[int]$star.Bottom,1,65))
$edge = 0..64 | Where-Object { $strip.GetPixel(0,$_).Name -eq 'ffe2e5f0' } | Select-Object -First 1
$strip.Dispose()
Assert-Test ($null -ne $edge) "Bord inférieur détecté, étoile $star"
$y = [int]$star.Bottom + $edge
Move-Pointer $x ($y+6)
[void](Measure-Usage repos)
Move-Pointer $x ($y-6)
[void](Measure-Usage interieur)
Move-Pointer $x ($y+6)
Move-Pointer $x $y
$bottom = Measure-Usage bas
Move-Pointer $x ($y+6)
Wait-Paint 400
Save-Window sortie
$view.SetScrollPercent(-1,0)
Wait-Paint 400
Move-Pointer $x $y
Wait-Paint 400
$view.SetScrollPercent(-1,$offset)
$scroll = Measure-Usage defilement
Press-Control Liste
Assert-Test (Find-Control '64 résultats · Vue liste') '64 liste'
Press-Control Mosaïque
Assert-Test (Find-Control '64 résultats · Vue mosaïque') '64 mosaïque retour'
Press-Control Fermer
Assert-Test ($process.WaitForExit(3000) -and $process.ExitCode -eq 0) 'fermeture'
if ($version -ne 'alpha-0.1.16.0') {
    Assert-Test ([Math]::Max($bottom,$scroll) -lt 400) 'moins de 10 % sur un cœur CPU au bord'
    # Comparer la mosaïque entière, sous le curseur clignotant du champ Recherche.
    function Read-Mosaic($name) {
        $image = [Bitmap]::new("$out/$name.png")
        try { $image.Clone([Rectangle]::new(0,160,$r.Width,($r.Height-160)), $image.PixelFormat) }
        finally { $image.Dispose() }
    }
    $rest,$raised,$exit,$low,$scrolled = 'repos','interieur','sortie','bas','defilement' | ForEach-Object { Read-Mosaic $_ }
    try {
        Assert-Test (!(Compare-Bitmap $rest $raised) -and (Compare-Bitmap $rest $exit) -and
            (Compare-Bitmap $raised $low) -and (Compare-Bitmap $raised $scrolled)) 'deux états visuels reproductibles'
    } finally { foreach ($image in $rest,$raised,$exit,$low,$scrolled) { $image.Dispose() } }
}
