using Paste_As_Typing.Classes;

namespace Paste_As_Typing;

public partial class MainForm : Form
{
    public Hotkey StartHotkey = new();
    public Hotkey EndHotkey = new();
    public bool Pause;
    public bool Typing;

    public MainForm()
    {
        InitializeComponent();
    }

    #region Events

    private void MainForm_Load(object sender, EventArgs e)
    {
        LoadSettings();
        RegisterHotKeys();
    }

    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (StartHotkey.Registered) UnregisterHotKeys();
    }

    private void MainForm_Resize(object sender, EventArgs e)
    {
        ToggleTrayIcon();
    }

    private void niMain_MouseDoubleClick(object sender, MouseEventArgs e)
    {
        RestoreFromTray();
    }

    private void nudKeystrokeDelay_ValueChanged(object sender, EventArgs e)
    {
        SaveSettings((int)nudKeystrokeDelay.Value);
    }

    #endregion

    #region Methods

    private void LoadSettings()
    {
        nudKeystrokeDelay.Value = Properties.Settings.Default.KeystrokeDelay;
    }

    private static void SaveSettings(int delay)
    {
        Properties.Settings.Default.KeystrokeDelay = delay;
        Properties.Settings.Default.Save();
    }

    private void RegisterHotKeys()
    {
        StartHotkey.KeyCode = Keys.Insert;
        StartHotkey.Pressed += delegate
        {
            Thread.Sleep(500);
            _ = TypeClipboardText();
        };
        StartHotkey.Register(this);

        EndHotkey.KeyCode = Keys.Pause;
        EndHotkey.Pressed += delegate
        {
            Pause = !Pause;
            UpdateTitle();
        };
        EndHotkey.Register(this);
    }

    private void UnregisterHotKeys()
    {
        StartHotkey.Unregister();
    }

    private void UpdateTitle()
    {
        Text = Pause ? "Paste As Typing - Paused" : "Paste As Typing";
    }

    private async Task TypeClipboardText()
    {
        if (Clipboard.ContainsText() && !Typing)
        {
            Typing = true;
            var cb = Clipboard.GetText();
            foreach (var key in cb.Select(c => (int)c switch
                     {
                         9 => "{TAB}",
                         13 => "",
                         10 => "{ENTER}",
                         32 => " ",
                         _ => "{" + c + "}"
                     }))
            {
                while (Pause)
                {
                    await Task.Delay(1000);
                }
                TypeKeyValue(key);
                Thread.Sleep(Properties.Settings.Default.KeystrokeDelay);
            }
            Typing = false;
        }
    }

    private static void TypeKeyValue(string keyValue)
    {
        SendKeys.SendWait(keyValue);
    }

    private void ToggleTrayIcon()
    {
        switch (WindowState)
        {
            case FormWindowState.Minimized:
                Hide();
                niMain.Visible = true;
                niMain.ShowBalloonTip(250, "Paste As Typing", "Minimized to notification tray.", ToolTipIcon.Info);
                break;
            case FormWindowState.Normal:
                niMain.Visible = false;
                break;
            case FormWindowState.Maximized:
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void RestoreFromTray()
    {
        Show();
        WindowState = FormWindowState.Normal;
    }

    #endregion
}