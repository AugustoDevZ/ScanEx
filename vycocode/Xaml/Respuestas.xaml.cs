using PedidoUpdate.Propiedades;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Shapes;


namespace PedidoUpdate.xamls
{
    /// <summary>
    /// Lógica de interacción para Respuestas.xaml
    /// </summary>
    public partial class Respuestas : Window
    {
        public Respuestas()
        {
            InitializeComponent();
            clsMouseDown.EnableDrag(this);
            lblCargando.Visibility = Visibility.Visible;
            _ = CargarDatosAsync();
            picLogo.Source = AppSettings.Logo;
        }

        public class UserData
        {
            public string Usuario { get; set; }
            public string Password { get; set; }
        }
        private async Task CargarDatosAsync()
        {
            ObservableCollection<UserData> tablaUsuarios = new ObservableCollection<UserData>();
            dgvTabla1.ItemsSource = tablaUsuarios;

            string rutapath = System.IO.Path.Combine(AppSettings.CarpetaDescargas, $"Respuestas {AppSettings.AccionesArealizar}.txt");

            if (!File.Exists(rutapath))
            {
                lblCargando.Visibility = Visibility.Hidden;
                return;
            }
            try
            {
                string[] lineas = await Task.Run(() => File.ReadAllLines(rutapath));

                var datos = await Task.Run(() =>
                {
                    var lista = new List<UserData>();
                    foreach (string line in lineas)
                    {
                        string[] partes = line.Split(new string[] { ":´:" }, StringSplitOptions.RemoveEmptyEntries);
                        if (partes.Length >= 2)
                        {
                            lista.Add(new UserData
                            {
                                Usuario = partes[0],
                                Password = partes[1]
                            });
                        }
                    }
                    return lista;
                });

                foreach (var item in datos)
                    tablaUsuarios.Add(item);

                lblCargando.Visibility = Visibility.Hidden;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSettings_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Setting;
            this.Close();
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

        private void btnResponse_Click(object sender, RoutedEventArgs e) { }

        private void btnFiles_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Archivos;
            this.Close();
        }

        private void btnExit_Click_1(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Exit;
            this.Close();
        }

        private void btnListSearch_Click(object sender, RoutedEventArgs e)
        {
            lblEncontrado.Text = "";
            if (string.IsNullOrWhiteSpace(txtDateInput.Text))
            {
                return;
            }
            
            string rutapath = System.IO.Path.Combine(AppSettings.CarpetaDescargas, $"Respuestas {AppSettings.AccionesArealizar}.txt");

            if (!File.Exists(rutapath))
            {
                return;
            }

            foreach (string linea in File.ReadLines(rutapath))
            {

                if (linea.IndexOf(txtDateInput.Text, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    string[] partes = linea.Split(new string[] { ":´:" }, StringSplitOptions.RemoveEmptyEntries);
                    if (partes.Length >= 2)
                    {
                        lblEncontrado.Text = $"{lblEncontrado.Text}{Environment.NewLine}Tu dato fue encontrado {partes[0]} con contraseña {partes[1]}"; ;
                    }
                    else
                    {
                        lblEncontrado.Text = $"{lblEncontrado.Text}{Environment.NewLine}Tu dato fue encontrado con la linea {linea}";
                    }
                }
            }
        }

        private void txtDateInput_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            txtDateInput.Tag = "";
        }

        private void txtDateInput_LostFocus(object sender, RoutedEventArgs e)
        {
            if (txtDateInput.Text == "")
            {
                txtDateInput.Tag = "Ingresa un dato en particular...";
            }
        }
    }
}
