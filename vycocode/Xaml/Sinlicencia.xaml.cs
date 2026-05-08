using PedidoUpdate.Propiedades;
using PedidoUpdate.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PedidoUpdate.xamls
{
    /// <summary>
    /// Lógica de interacción para Sinlicencia.xaml
    /// </summary>
    public partial class Sinlicencia : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        public Sinlicencia()
        {
            InitializeComponent();
            this.Topmost = true;
            clsMouseDown.EnableDrag(this);
        }
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            AppSettings.CerrarApp = true;
            this.Close();
        }
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            AppSettings.CerrarApp = true;
        }

        private void btnShop_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://vycocode.com/",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir el enlace: " + ex.Message);
            }
        }
    }
}
