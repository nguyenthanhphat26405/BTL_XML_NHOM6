using System.Windows.Forms;

namespace CuoiKyXML
{
    /// <summary>
    /// Simple helper to swap screens without spawning extra taskbar tabs.
    /// Hides the current form, shows the target, and re-shows the original
    /// when the target is closed.
    /// </summary>
    public static class NavigationHelper
    {
        public static void Navigate(Form current, Form next)
        {
            if (current == null || next == null) return;

            // keep navigation inside one taskbar tab by hiding current and showing target as owned dialog
            next.ShowInTaskbar = false;
            next.Owner = current;
            next.StartPosition = FormStartPosition.Manual;
            next.Location = current.Location;
            next.FormClosed += (s, e) =>
            {
                if (!current.IsDisposed)
                {
                    current.Location = next.Location;
                    current.Show();
                }
            };

            current.Hide();
            // modal to avoid new taskbar/alt-tab entry
            next.ShowDialog(current);
        }

        public static void Navigate<TForm>(Form current) where TForm : Form, new()
        {
            Navigate(current, new TForm());
        }
    }
}
