using PedidoUpdate.Propiedades;
using System;
using System.Collections.Generic;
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

namespace PedidoUpdate.xamls
{
    /// <summary>
    /// Lógica de interacción para Setting.xaml
    /// </summary>
    public partial class Setting : Window
    {
        public Setting()
        {
            InitializeComponent();
            clsMouseDown.EnableDrag(this);
            picLogo.Source = AppSettings.Logo;
        }

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Main;
            this.Close();
        }

        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Proceso;
            this.Close();
        }

        private void btnResponse_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Respuestas;
            this.Close();
        }

        private void btnFiles_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Archivos;
            this.Close();
        }

        private void btnSettings_Click(object sender, RoutedEventArgs e) { }

        private void btnExit_Click_1(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Exit;
            this.Close();
        }
    }
}
