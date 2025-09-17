
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace MainUI.Procedure
{
    public partial class BaseForm : UIForm
    {
        public BaseForm()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.None;
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(0, 0);
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // 设置允许点击穿透
            int exStyle = (int)User32.GetWindowLong(Handle, User32.GWL_EXSTYLE);
            User32.SetWindowLong(Handle, User32.GWL_EXSTYLE, exStyle | User32.WS_EX_TRANSPARENT);
        }

        private static class User32
        {
            public const int GWL_EXSTYLE = -20;
            public const int WS_EX_TRANSPARENT = 0x00000020;

            [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
            public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

            [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
            public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
        }

    }
}
