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
    public partial class Start : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        int times = 0;
        public Start()
        {
            InitializeComponent();
            clsMouseDown.EnableDrag(this);

            this.Loaded += async (s, e) => await ApiGet.DatosUser();

            _timer.Interval = TimeSpan.FromSeconds(0.1);
            _timer.Tick += Licencia!;
            _timer.Start();

            
        }

        int cantidad = 0;
        private void Licencia(object sender, EventArgs e)
        {
            if (Dialog.ResulDialog == To.Exit)
            {
                this.Close();
            }


            if (cantidad > 0)
            {
                return;
            }

            times++;
            if (AppSettings.Licencia == "Licencia Activa")
            {
                
                this.Hide();
                Main mainWindow = new Main();
                cantidad = 1;
                mainWindow.ShowDialog();
                
            }
            if (AppSettings.Licencia == "Licencia inválida")
            {
                
                Sinlicencia sinlicencia = new Sinlicencia();
                this.Hide();
                sinlicencia.ShowDialog();
                this.Close();
            }


            if (times == 70)
            {
                MessageBox.Show($"Error al  conectar con la api , intente de nuevo", "Conexión Api");
                this.Close();
            }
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
