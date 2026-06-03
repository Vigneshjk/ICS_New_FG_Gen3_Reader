using System;
using System.Windows.Forms;

namespace _2CQR
{
    public class HotKey
    {
        // Import Register/Unregister Hot Key
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        // To register Hot Key
        public void RegisterHotKeyFunc(Control control, int id)
        {
            RegisterHotKey(control.Handle, 0, 0, Convert.ToInt16((Keys)Enum.Parse(typeof(Keys), "F1", true)));
            RegisterHotKey(control.Handle, 1, 0, Convert.ToInt16((Keys)Enum.Parse(typeof(Keys), "F2", true)));
            RegisterHotKey(control.Handle, 2, 0, Convert.ToInt16((Keys)Enum.Parse(typeof(Keys), "F3", true)));

            //   RegisterHotKey(control.Handle, 0, 16385, 70);
        }

        // To unregister HotKey
        public void UnRegisterHotKeyFunc(Control control, int id)
        {
            UnregisterHotKey(control.Handle, id);
        }

    }
}
