# Depuis Mire.ps1 -Raccourci, sur le seul bureau fictif à 96 DPI.
using namespace System.Windows.Automation
Add-Type -ReferencedAssemblies System.Windows.Forms,System.Windows.Forms.Primitives @'
using System.Runtime.InteropServices;
using System.Windows.Forms;
public sealed class Temoin : NativeWindow {
    [DllImport("user32")] public static extern nint GetForegroundWindow();
    [DllImport("user32")] public static extern bool ShowWindow(nint hwnd,int command);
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
    $other = & .\MaCapture.ps1 -Profil $profileName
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
    Press-Control Liste
    Set-TestValue Recherche 'Temoin Iris'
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
    [void][Temoin]::ShowWindow($library,6)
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
    Send-TestKey 112
    foreach ($code in 49..52) { Send-TestKey $code }
    Send-TestKey 27
    Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq 'Commentaire') 'retour de F1 au commentaire'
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
Press-Control Texte
$r = (Get-AppWindow).Current.BoundingRectangle
Invoke-Click ($r.Left+385) ($r.Top+420)
Set-TestValue "Texte sur l’image" 'Texte Iris'
Test-Recall
Send-TestKey 27
Test-Value "Texte sur l’image" 'Texte Iris'
Assert-Test ([AutomationElement]::FocusedElement.Current.Name -eq "Texte sur l’image") 'focus de saisie retrouvé'
Test-Recall
Press-Control Bibliothèque
Press-Control Annuler
Test-Value "Texte sur l’image" 'Texte Iris'
Test-Recall
Press-Control Fermer
Press-Control 'Ne pas enregistrer'
Assert-Test ($process.WaitForExit(3000) -and !(Test-Path $json)) 'sortie protégée depuis le bandeau'
Confirm-Log 'libération du raccourci' success
