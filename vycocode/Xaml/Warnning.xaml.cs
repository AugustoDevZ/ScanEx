using PedidoUpdate.Propiedades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Diagnostics;

namespace PedidoUpdate.xamls
{
    /// <summary>
    /// Lógica de interacción para Warnning.xaml
    /// </summary>
    public partial class Warnning : Window
    {
        public string retornar { get; private set; } = "";

        public Warnning(string msg, short type)
        {
            InitializeComponent();
            switch (type)
            {
                case 1: //warn
                    txtBusqueda.Visibility = Visibility.Hidden;
                    break;
                case 2: //
                    txtBusqueda.Visibility = Visibility.Hidden;
                    break;
                case 3:
                    break;
                case 4: //Search busqueda palabra or regex
                    tbk.Text = msg;
                    break;
                case 6: 
                    tbk.Text = msg;
                    txtBusqueda.Visibility = Visibility.Hidden;
                    break;
            }
        }
        public Warnning(string msg, string btn, short abierto)
        {
            InitializeComponent();
            tbkButton.Text = btn;
            txtBusqueda.Visibility = Visibility.Hidden;
            tbk.Text = msg;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            EnableBlur();
            SetWindowRoundedCorners();
        }
        private void EnableBlur()
        {
            var windowHelper = new WindowInteropHelper(this);

            var accent = new AccentPolicy();
            accent.AccentState = AccentState.ACCENT_ENABLE_BLURBEHIND;

            var accentStructSize = Marshal.SizeOf(accent);
            var accentPtr = Marshal.AllocHGlobal(accentStructSize);
            Marshal.StructureToPtr(accent, accentPtr, false);

            var data = new WindowCompositionAttributeData();
            data.Attribute = WindowCompositionAttribute.WCA_ACCENT_POLICY;
            data.SizeOfData = accentStructSize;
            data.Data = accentPtr;

            SetWindowCompositionAttribute(windowHelper.Handle, ref data);

            Marshal.FreeHGlobal(accentPtr);
        }

        #region Win32 Interop
        [DllImport("user32.dll")]
        internal static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);

        internal enum AccentState
        {
            ACCENT_DISABLED = 0,
            ACCENT_ENABLE_GRADIENT = 1,
            ACCENT_ENABLE_TRANSPARENTGRADIENT = 2,
            ACCENT_ENABLE_BLURBEHIND = 3,
            ACCENT_ENABLE_ACRYLICBLURBEHIND = 1,
            ACCENT_ENABLE_HOSTBACKDROP = 3
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct AccentPolicy
        {
            public AccentState AccentState;
            public int AccentFlags;
            public int GradientColor;
            public int AnimationId;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct WindowCompositionAttributeData
        {
            public WindowCompositionAttribute Attribute;
            public IntPtr Data;
            public int SizeOfData;
        }
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref int pvAttribute, int cbAttribute);

        private void SetWindowRoundedCorners()
        {
            var hwnd = new WindowInteropHelper(this).Handle;

            int preference = 2;
            DwmSetWindowAttribute(hwnd, 33, ref preference, sizeof(int));
        }
        internal enum WindowCompositionAttribute
        {
            WCA_ACCENT_POLICY = 19
        }
        #endregion
        

        

        private void btnBuscar_Click(object sender, RoutedEventArgs e)
        {
            if (txtBusqueda.Text != "" || txtBusqueda.Text != null)
            {
                retornar = txtBusqueda.Text;
                this.Close();
            }
        }
    }

}
