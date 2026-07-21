using System.ComponentModel;
using System.Xml.Serialization;
using System.Runtime.InteropServices;

namespace Paste_As_Typing.Classes;

public partial class Hotkey : IMessageFilter
{
    #region Interop

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial int RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, Keys vk);

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial int UnregisterHotKey(IntPtr hWnd, int id);

    private const uint WmHotkey = 0x312;

    private const uint ModAlt = 0x1;
    private const uint ModControl = 0x2;
    private const uint ModShift = 0x4;
    private const uint ModWin = 0x8;

    private const uint ErrorHotkeyAlreadyRegistered = 1409;

    #endregion

    private static int _currentId;
    private const int MaximumId = 0xBFFF;

    private Keys _keyCode;

    [XmlIgnore]
    private int _id;

    [XmlIgnore]
    private Control _windowControl;

    public event EventHandler<HandledEventArgs> Pressed;

    public Hotkey() : this(Keys.None, false, false, false, false) { }

    public Hotkey(Keys keyCode, bool shift, bool control, bool alt, bool windows)
    {
        KeyCode = keyCode;
        Shift = shift;
        Control = control;
        Alt = alt;
        Windows = windows;

        Application.AddMessageFilter(this);
    }

    public bool Register(Control windowControl)
    {
        if (Registered) throw new NotSupportedException("You cannot register a hotkey that is already registered");

        if (Empty) throw new NotSupportedException("You cannot register an empty hotkey");

        _id = _currentId;
        _currentId += 1 % MaximumId;

        var modifiers = (Alt ? ModAlt : 0) | (Control ? ModControl : 0) | (Shift ? ModShift : 0) | (Windows ? ModWin : 0);

        if (RegisterHotKey(windowControl.Handle, _id, modifiers, _keyCode) == 0)
        {
            return Marshal.GetLastWin32Error() == ErrorHotkeyAlreadyRegistered ? false : throw new Win32Exception();
        }

        Registered = true;
        _windowControl = windowControl;

        return true;
    }

    public void Unregister()
    {
        if (!Registered) throw new NotSupportedException("You cannot unregister a hotkey that is not registered");

        if (!_windowControl.IsDisposed && UnregisterHotKey(_windowControl.Handle, _id) == 0) throw new Win32Exception();

        Registered = false;
        _windowControl = null;
    }

    private void Reregister()
    {
        if (!Registered) return;

        var windowControl = _windowControl;

        Unregister();
        Register(windowControl);
    }

    public bool PreFilterMessage(ref Message message)
    {
        if (message.Msg != WmHotkey) return false;

        if (Registered && message.WParam.ToInt32() == _id) return OnPressed();

        return false;
    }

    private bool OnPressed()
    {
        var handledEventArgs = new HandledEventArgs(false);
        Pressed?.Invoke(this, handledEventArgs);

        return handledEventArgs.Handled;
    }

    public bool Empty => _keyCode == Keys.None;

    [field: XmlIgnore]
    public bool Registered { get; private set; }

    public Keys KeyCode
    {
        get => _keyCode;
        set
        {
            _keyCode = value;
            Reregister();
        }
    }

    public bool Shift
    {
        get;
        set
        {
            field = value;
            Reregister();
        }
    }

    public bool Control
    {
        get;
        set
        {
            field = value;
            Reregister();
        }
    }

    public bool Alt
    {
        get;
        set
        {
            field = value;
            Reregister();
        }
    }

    public bool Windows
    {
        get;
        set
        {
            field = value;
            Reregister();
        }
    }
}