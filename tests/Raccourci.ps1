# Depuis Mire.ps1 -Raccourci, sur le seul bureau fictif à 96 DPI.
using namespace System.Windows.Automation
Add-Type -ReferencedAssemblies System.Windows.Forms,System.Windows.Forms.Primitives @'
using System.Runtime.InteropServices;
using System.Windows.Forms;
public sealed class Temoin : NativeWindow {
    [DllImport("user32")] public static extern nint GetForegroundWindow();
    [DllImport("user32")] public static extern bool IsZoomed(nint hwnd);
    [DllImport("user32")] public static extern bool GetClientRect(nint h,[Out]int[] r);
    [DllImport("user32")] public static extern bool ClientToScreen(nint h,[In,Out]int[] p);
    [DllImport("user32")] public static extern uint GetDpiForWindow(nint h);
    [DllImport("user32")] public static extern bool IsIconic(nint hwnd);
    [DllImport("user32")] static extern bool RegisterHotKey(nint window,int id,uint mods,uint key);
    [DllImport("user32")] static extern bool UnregisterHotKey(nint window,int id);
    public int Count;
    public bool Reserve() => RegisterHotKey(Handle,13,0x4003,67);
    public bool Release() => UnregisterHotKey(Handle,13);
    protected override void WndProc(ref Message m) {
        if (m.Msg == 0x312 && m.WParam == 13) Count++;
        base.WndProc(ref m);
    }
}
'@
function Send-Shortcut([switch]$Repeat) {
    foreach ($key in 17,18,67) { [Pointer]::keybd_event($key,0,0,0) }
    if ($Repeat) { 1..4 | ForEach-Object { [Pointer]::keybd_event(67,0,0,0) } }
    foreach ($key in 67,18,17) { [Pointer]::keybd_event($key,0,2,0) }
    Wait-Paint 400
}
function Test-WindowCount($expected) {
    $apps = @(Get-Process MaCapture)
    $condition = [PropertyCondition]::new([AutomationElement]::ProcessIdProperty,[int]$process.Id)
    $count = [AutomationElement]::RootElement.FindAll([TreeScope]::Children,$condition).Count
    Assert-Test ($apps.Count -eq 1 -and $apps[0].Id -eq $process.Id -and $count -eq $expected) "PID $($process.Id) unique, fenêtres UIA $count"
}
function Get-Fingerprint {
    (Get-ChildItem (Split-Path $dir) -File -Recurse | Sort-Object FullName | ForEach-Object {
        "$($_.Name) $($_.LastWriteTimeUtc.Ticks) $((Get-FileHash $_.FullName).Hash)"
    }) -join '|'
}
function Show-Witness {
    $right.Activate()
    Wait-Paint
    Assert-Test ([Temoin]::GetForegroundWindow() -eq $right.Handle) 'focus autre processus sur la mire B'
}
function Test-Recall {
    Show-Witness
    Test-WindowCount 1
    $before = Get-Fingerprint
    Send-Shortcut -Repeat
    Send-Shortcut
    Wait-Paint 500
    Test-WindowCount 1
    Assert-Test ((Find-Control Rectangle) -and [Temoin]::GetForegroundWindow() -eq $barHandle) 'même bandeau au premier plan'
    Assert-Test ((Get-Fingerprint) -eq $before) 'aucune écriture des bases ou du travail'
    Confirm-Log 'rappel du bandeau' success
}
function Test-Footer($proof) {
    $h = (Get-AppWindow).Current.NativeWindowHandle
    $s = [System.Windows.Forms.Screen]::FromHandle($h)
    $r = [int[]]::new(4)
    $p = [int[]]::new(2)
    Assert-Test ([Temoin]::GetClientRect($h,$r) -and [Temoin]::ClientToScreen($h,$p)) 'client en pixels du bureau'
    $client = [System.Drawing.Rectangle]::new($p[0],$p[1],$r[2],$r[3])
    $b = (Find-Control 'Nouvelle capture').Current.BoundingRectangle
    Write-Host "$proof écran $($s.Bounds) travail $($s.WorkingArea) DPI $([Temoin]::GetDpiForWindow($h)) client $client bouton $b"
    Assert-Test ($client -eq $s.WorkingArea -and $b.Left -ge $client.Left -and $b.Bottom -le $client.Bottom -and
        $b.Right -le $client.Right -and $b.Height -eq 37 -and (Find-Control Restaurer)) 'pied dans la zone de travail'
    Move-Pointer 5 5
    $b = Read-Region $s.Bounds
    $b.Save("$out\$proof.png",[System.Drawing.Imaging.ImageFormat]::Png)
    $b.Dispose()
}
function Test-Minimize([int]$key=0,[switch]$Recall) {
    $hwnd = [Temoin]::GetForegroundWindow()
    $max = [Temoin]::IsZoomed($hwnd)
    $state = Get-Fingerprint
    if ($key) {
        $previous = if ($hwnd -eq $barHandle) { 'Bibliothèque' } else { 'Aide' }
        (Find-Control $previous).SetFocus()
        Send-TestKey 9
        Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Réduire') 'Tab vers Réduire'
        Send-TestKey $key
    } else { Press-Control Réduire }
    Wait-Paint 450
    Assert-Test ([Temoin]::IsIconic($hwnd)) "IsIconic après réduction touche $key (0 = clic)"
    Confirm-Log réduction success
    Test-WindowCount 1
    if ($Recall) {
        Test-Recall
        if ($hwnd -ne $barHandle) {
            Send-TestKey 27
            Confirm-Log 'retour du bandeau' success
        }
    } else {
        $tray = [AutomationElement]::RootElement.FindFirst([TreeScope]::Children,
            [PropertyCondition]::new([AutomationElement]::ClassNameProperty,'Shell_TrayWnd'))
        $buttons = @($tray.FindAll([TreeScope]::Descendants,[Condition]::TrueCondition) |
            Where-Object { $_.Current.Name -match 'Ma ?Capture' -and $_.Current.ControlType -eq [ControlType]::Button })
        Assert-Test ($buttons.Count -eq 1) "barre des tâches, boutons Ma Capture $($buttons.Count)"
        $b = $buttons[0].Current.BoundingRectangle
        Write-Host "Bouton Windows $b"
        Invoke-Click ($b.X+$b.Width/2) ($b.Y+$b.Height/2)
        Wait-Paint 400
    }
    Assert-Test (![Temoin]::IsIconic($hwnd)) 'fenêtre restaurée'
    Assert-Test ([Temoin]::GetForegroundWindow() -eq $hwnd) 'retour au premier plan'
    Assert-Test ([Temoin]::IsZoomed($hwnd) -eq $max) "agrandi $max"
    Assert-Test ((Get-Fingerprint) -eq $state) 'restauration sans écriture'
}
function Set-TestValue($name,$value) {
    Press-Control $name
    $edit = [AutomationElement]::FocusedElement
    Assert-Test ($edit.Current.Name -eq $name -and $edit.Current.ProcessId -eq $process.Id) "focus $name"
    $edit.GetCurrentPattern([ValuePattern]::Pattern).SetValue($value)
    Wait-Paint 500
}
function Test-Value($name,$value) {
    $field = (Get-AppWindow).FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::NameProperty,$name)) |
        Where-Object { $_.Current.ControlType -eq [ControlType]::Edit } | Select-Object -First 1
    Assert-Test ($field.GetCurrentPattern([ValuePattern]::Pattern).Current.Value -eq $value) "saisie conservée $name"
}
function Close-TestApp {
    Press-Control Fermer
    Assert-Test ($process.WaitForExit(3000) -and !(Test-Path $png) -and !(Test-Path $json)) 'sortie sans travail résiduel'
}
function Test-Help($status,$proof) {
    Send-TestKey 112
    Send-TestKey 50
    $help = [Temoin]::GetForegroundWindow()
    Send-Shortcut
    Test-WindowCount 2
    $names = (Get-AppWindow).FindAll([TreeScope]::Descendants,[Condition]::TrueCondition) | ForEach-Object { $_.Current.Name }
    Assert-Test ($help -eq [Temoin]::GetForegroundWindow() -and ($names -match [regex]::Escape($status))) "aide maintenue, $status"
    Save-Proof $proof
    Send-TestKey 27
}
$holder = [Temoin]::new()
$holder.AssignHandle($right.Handle)
try {
    Assert-Test ($holder.Reserve()) 'réservation témoin WinForms'
    Start-TestApp
    Confirm-Log 'réservation du raccourci' error
    Assert-Test (Find-Control 'Ctrl+Alt+C inactif') 'avertissement discret'
    Save-Proof conflit
    Test-Help 'déjà réservé' 'aide-conflit'
    Assert-Test ($holder.Count -eq 1) 'raccourci reçu par le témoin'
    Press-Control Rectangle
    Send-TestKey 27
    Confirm-Log 'capture Rectangle' cancelled
    Close-TestApp
    Assert-Test ($holder.Release()) 'libération témoin'
    $Demo = $true
    Start-TestApp
    Assert-Test ($holder.Reserve()) 'raccourci libre en démonstration'
    Assert-Test ($holder.Release()) 'sonde retirée'
    Close-TestApp
    $Demo = $false
    Start-TestApp
    Confirm-Log 'réservation du raccourci' success
    $barHandle = [Temoin]::GetForegroundWindow()
    Assert-Test (!$holder.Reserve()) 'raccourci bien réservé par Ma Capture'
    Test-Help 'est actif' 'aide-active'
    Test-Recall
    Save-Proof bandeau
    Test-Minimize
    Test-Minimize 13 -Recall
    $other = Start-Subject
    Assert-Test ($other.WaitForExit(3000)) "seconde invocation $($other.Id) terminée"
    Test-WindowCount 1
    Assert-Test (!(Test-Path $png) -and !(Test-Path $json)) 'aucune prise'
    Press-Control Rectangle
    $selection = [Temoin]::GetForegroundWindow()
    Send-Shortcut
    Assert-Test ($selection -eq [Temoin]::GetForegroundWindow() -and !(Find-Control Rectangle)) 'sélection maintenue'
    Send-TestKey 27
    Confirm-Log 'capture Rectangle' cancelled
    Press-Control Bibliothèque
    $r = (Get-AppWindow).Current.BoundingRectangle
    Invoke-Click ($r.Left+660) ($r.Top+34) 35 27
    $moved = (Get-AppWindow).Current.BoundingRectangle
    Assert-Test ($moved.Left -eq $r.Left+35 -and $moved.Top -eq $r.Top+27) 'glissement'
    Move-Pointer ($moved.Left+660) ($moved.Top+34)
    1..2 | ForEach-Object { [Pointer]::mouse_event(2); [Pointer]::mouse_event(4); Wait-Paint 75 }
    Wait-Paint 500
    Test-Footer mosaique
    Press-Control 'Nouvelle capture'
    Assert-Test ((Find-Control Rectangle) -and !(Test-Path $png)) 'clic réel mosaïque'
    Press-Control Bibliothèque
    Press-Control Liste
    Test-Footer liste
    Press-Control 'Nouvelle capture'
    Assert-Test (Find-Control Rectangle) 'clic réel liste'
    Press-Control Bibliothèque
    Press-Control Édition
    Test-Footer vide
    Press-Control 'Nouvelle capture'
    Assert-Test ((Find-Control Rectangle) -and !(Test-Path $png)) 'clic réel éditeur vide'
    Press-Control Bibliothèque
    (Find-Control Restaurer).SetFocus()
    Send-TestKey 13
    Wait-Paint 400
    Assert-Test ((Get-AppWindow).Current.BoundingRectangle -eq $moved -and (Find-Control Agrandir)) 'position et dimensions restaurées'
    (Find-Control Agrandir).SetFocus()
    Send-TestKey 32
    Wait-Paint 400
    Test-Footer clavier
    Press-Control Restaurer
    Press-Control Mosaïque
    Test-Minimize
    Test-Minimize 32 -Recall
    Press-Control Liste
    Set-TestValue Recherche 'Temoin Iris'
    Test-Minimize
    Test-Minimize 13 -Recall
    Test-Value Recherche 'Temoin Iris'
    Test-Recall
    Send-TestKey 27
    Test-Value Recherche 'Temoin Iris'
    Press-Control ZIP
    Send-TestKey 40
    Send-TestKey 13
    Wait-Paint 500
    $dialog = [Temoin]::GetForegroundWindow()
    Send-Shortcut
    Assert-Test ($dialog -eq [Temoin]::GetForegroundWindow() -and [AutomationElement]::FocusedElement.Current.ControlType -eq [ControlType]::Edit) 'sélecteur de restauration maintenu'
    Send-TestKey 27
    Confirm-Log 'restauration ZIP' cancelled
    Test-Recall
    Press-Control Bibliothèque
    Test-Value Recherche 'Temoin Iris'
    Set-TestValue Recherche ''
    $library = [Temoin]::GetForegroundWindow()
    Press-Control Réduire
    Wait-Paint 450
    Assert-Test ([Temoin]::IsIconic($library)) 'bibliothèque réduite'
    Test-Recall
    Press-Control Rectangle
    Invoke-Click 110 192 540 330
    Assert-Test (![Temoin]::IsIconic($library) -and [Temoin]::GetForegroundWindow() -eq $library) 'éditeur restauré au premier plan'
    Confirm-Image Rectangle $left.Bounds 'prise'
    $hash = (Get-FileHash $png).Hash
    Write-Host "Original SHA-256 $hash"
    Set-TestValue Titre 'Temoin Iris'
    Set-TestValue Commentaire 'Note Iris'
    Press-Control 'Taille réelle (100 %)'
    Press-Control Flèche
    $editor = (Get-AppWindow).Current.BoundingRectangle
    Invoke-Click ($editor.X+355) ($editor.Y+400) 160 60
    Wait-Paint 500
    Test-Minimize
    Test-Minimize 32 -Recall
    Assert-Test ((Find-Control '100 %') -and (Find-Control 'Annuler').Current.IsEnabled) 'zoom et historique conservés'
    Send-TestKey 90 -Ctrl
    Confirm-Log annuler success
    Send-TestKey 89 -Ctrl
    Confirm-Log rétablir success
    Wait-Paint 600
    Press-Control Commentaire
    Press-Control Aide
    Assert-Test (Find-Control Présentation) 'bouton aide'
    Send-TestKey 27
    Send-TestKey 112
    foreach ($code in 49..52) { Send-TestKey $code }
    Send-TestKey 27
    Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Commentaire') 'retour de F1 au commentaire'
    [Pointer]::keybd_event(18,0,0,0)
    Send-TestKey 115
    [Pointer]::keybd_event(18,0,2,0)
    Wait-Paint 400
    Assert-Test (Find-Control 'Ne pas enregistrer') 'Alt + F4 protégé'
    Send-TestKey 27
    Confirm-Log 'annulation navigation' cancelled
    $workBefore = Get-Fingerprint
    Test-Recall
    Press-Control Rectangle
    Assert-Test (Find-Control 'Ne pas enregistrer') 'trois choix avant prise'
    $mainHandle = [Temoin]::GetForegroundWindow()
    Send-Shortcut
    Test-WindowCount 1
    Assert-Test ($mainHandle -eq [Temoin]::GetForegroundWindow() -and (Find-Control 'Ne pas enregistrer')) 'dialogue maintenu'
    Save-Proof choix
    Press-Control Annuler
    Confirm-Log 'annulation navigation' cancelled
    Test-Value Commentaire 'Note Iris'
    Assert-Test ((Get-Fingerprint) -eq $workBefore) 'PNG, JSON et bases intacts'
    Test-Recall
    Press-Control Rectangle
    Press-Control Enregistrer
    Confirm-Log enregistrement success
    Send-TestKey 27
    Confirm-Log 'capture Rectangle' cancelled
    Press-Control Bibliothèque
    Press-Control 'Ouvrir Temoin Iris'
    Test-Value Commentaire 'Note Iris'
    Set-TestValue Commentaire 'Note rejetée'
    Test-Recall
    Press-Control Rectangle
    Press-Control 'Ne pas enregistrer'
    Confirm-Log abandon success
    Send-TestKey 27
    Confirm-Log 'capture Rectangle' cancelled
    Press-Control Bibliothèque
    Press-Control 'Ouvrir Temoin Iris'
    Test-Value Commentaire 'Note Iris'
    Close-TestApp
    Confirm-Log 'libération du raccourci' success
    Assert-Test ($holder.Reserve()) 'réservation possible après fermeture'
    Assert-Test ($holder.Release()) 'sonde retirée'
} finally {
    $holder.ReleaseHandle()
}
Start-TestApp
$barHandle = [Temoin]::GetForegroundWindow()
Press-Control Bibliothèque
Press-Control 'Ouvrir Temoin Iris'
Test-Value Commentaire 'Note Iris'
$r = (Get-AppWindow).Current.BoundingRectangle
Move-Pointer ($r.Left+660) ($r.Top+34)
1..2 | ForEach-Object { [Pointer]::mouse_event(2); [Pointer]::mouse_event(4); Wait-Paint 75 }
Wait-Paint 550
Assert-Test ([Temoin]::IsZoomed([Temoin]::GetForegroundWindow())) 'double-clic agrandit'
Press-Control Texte
$r = (Get-AppWindow).Current.BoundingRectangle
Invoke-Click ($r.Left+$r.Width/2-110) ($r.Top+$r.Height/2)
Set-TestValue "Texte sur l’image" 'Texte Iris'
Press-Control Restaurer
(Get-AppWindow).GetCurrentPattern([TransformPattern]::Pattern).Resize(680,540)
Wait-Paint 450
Save-Proof etroit
Press-Control Agrandir
Test-Value "Texte sur l’image" 'Texte Iris'
Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq "Texte sur l’image") 'saisie active après changement de largeur'
Test-Footer editeur
Test-Minimize
Test-Value "Texte sur l’image" 'Texte Iris'
Test-Minimize 32 -Recall
Test-Recall
Send-TestKey 27
Test-Value "Texte sur l’image" 'Texte Iris'
Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq "Texte sur l’image") 'focus de saisie retrouvé'
Test-Recall
Press-Control Bibliothèque
Press-Control Annuler
Test-Value "Texte sur l’image" 'Texte Iris'
Send-TestKey 83 -Ctrl
Confirm-Log enregistrement success
Set-TestValue Commentaire 'Modification à abandonner'
Test-Recall
Press-Control Fermer
Press-Control 'Ne pas enregistrer'
Assert-Test ($process.WaitForExit(3000) -and !(Test-Path $json)) 'sortie protégée depuis le bandeau'
Confirm-Log 'libération du raccourci' success
