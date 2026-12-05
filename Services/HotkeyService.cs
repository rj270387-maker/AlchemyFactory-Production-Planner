using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace AlchemyFactoryPlanner.Services
{
    public class HotkeyService : IDisposable
    {
        private const int WM_HOTKEY = 0x0312;
        private const int HOTKEY_ID = 9001;
        public const uint VK_F8 = 0x77;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private HwndSource? _source;
        private IntPtr _windowHandle;
        private Action? _onHotkeyPressed;

        public bool Register(Window window, uint virtualKey, Action callback)
        {
            _onHotkeyPressed = callback;
            var helper = new WindowInteropHelper(window);
            _windowHandle = helper.EnsureHandle();

            _source = HwndSource.FromHwnd(_windowHandle);
            _source?.AddHook(HwndHook);

            return RegisterHotKey(_windowHandle, HOTKEY_ID, 0x0000, virtualKey);
        }

        private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
            {
                _onHotkeyPressed?.Invoke();
                handled = true;
            }
            return IntPtr.Zero;
        }

        public void Dispose()
        {
            if (_windowHandle != IntPtr.Zero)
                UnregisterHotKey(_windowHandle, HOTKEY_ID);
            _source?.RemoveHook(HwndHook);
        }
    }
}
