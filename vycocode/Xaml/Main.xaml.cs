using PedidoUpdate.Propiedades;
using PedidoUpdate.Utils;
using PedidoUpdate.xamls;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;


namespace PedidoUpdate.xamls
{
    public partial class Main : Window
    {
        private readonly DispatcherTimer _timer = new DispatcherTimer();
        private readonly DispatcherTimer _timer2 = new DispatcherTimer();
        private readonly double[] _values = new double[60];

        double usedMB;
        public Main()
        {
            InitializeComponent();
            this.Loaded += async (s, e) => await CargarDatosIniciales();
            clsMouseDown.EnableDrag(this);


            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += UpdateAppRam!;
            _timer.Start();

            _timer2.Interval = TimeSpan.FromSeconds(30);
            _timer2.Tick += ActualizarHora!;
            _timer2.Tick += async (s, e) => await ApiGet.Notificaciones(); 
            _timer2.Start();

            ActualizarHora();


            picAfrica.Visibility = Visibility.Hidden;
            picAsia.Visibility = Visibility.Hidden;
            picEuropa.Visibility = Visibility.Hidden;
            picOceania.Visibility = Visibility.Hidden;

            picAmericaSur.Visibility = Visibility.Hidden;
            picAmericaNor.Visibility = Visibility.Hidden;
            picAmericaCen.Visibility = Visibility.Hidden;

        }       

        private void ActualizarHora()
        {
            try
            {
                DateTime horaInternet = TimeAll.ObtenerHoraInternet();
                CultureInfo cultura = new CultureInfo("es-ES");
                lblHora.Content = horaInternet.ToString("dd MMMM", cultura).ToLower(); 
                lblAño.Content = horaInternet.ToString("yyyy");
            }
            catch (Exception )
            {
            }
        }
        private void ActualizarHora(object sender, EventArgs e)
        {
            
            try
            {
                DateTime horaInternet = TimeAll.ObtenerHoraInternet();
                CultureInfo cultura = new CultureInfo("es-ES");
                lblHora.Content = horaInternet.ToString("dd MMMM", cultura).ToLower();
                lblAño.Content = horaInternet.ToString("yyyy");
            }
            catch (Exception )
            {
            }
        }

        private void UpdateAppRam(object sender, EventArgs e)
        {
            var currentProcess = Process.GetCurrentProcess();
            double usedMB = currentProcess.PrivateMemorySize64 / 1024.0 / 1024.0;

            txtRamValue.Text = $"{usedMB:0.0} MB";

            for (int i = 1; i < _values.Length; i++)
                _values[i - 1] = _values[i];
            _values[_values.Length - 1] = usedMB;

            DrawGraph();
            DibujarGloboEnMapa();

            if (AppSettings.CerrarApp)
            {
                this.Close();
            }
        }

        private void DrawGraph()
        {
            ramCanvas.Children.Clear();
            double w = ramCanvas.ActualWidth;
            double h = ramCanvas.ActualHeight;
            if (w == 0 || h == 0) return;


            usedMB = _values.Last();

            double max = usedMB+100; 
            double min = 0;



            lblRamUSague.Text = $"{RamConverter.FormatearMB(Convert.ToInt64(max))}";
            lblRamUSagueDos.Text = $"{RamConverter.FormatearMB(Convert.ToInt64(max/2))}";

            PathFigure fig = new PathFigure();
            fig.StartPoint = new Point(0, h - ((_values[0] - min) / (max - min)) * h);

            double step = w / (_values.Length - 1);
            for (int i = 1; i < _values.Length; i++)
            {
                fig.Segments.Add(new LineSegment(
                    new Point(i * step, h - ((_values[i] - min) / (max - min)) * h), true));
            }

 
            PathFigure fillFig = new PathFigure();
            fillFig.StartPoint = new Point(0, h); 
            for (int i = 0; i < _values.Length; i++)
            {
                fillFig.Segments.Add(new LineSegment(
                    new Point(i * step, h - ((_values[i] - min) / (max - min)) * h), true));
            }
            fillFig.Segments.Add(new LineSegment(new Point((_values.Length - 1) * step, h), true)); 


            PathGeometry lineGeo = new PathGeometry();
            lineGeo.Figures.Add(fig);

            PathGeometry fillGeo = new PathGeometry();
            fillGeo.Figures.Add(fillFig);

            var fillPath = new Path
            {
                Data = fillGeo,
                Fill = new LinearGradientBrush(
                new GradientStopCollection
                {
                    new GradientStop(Color.FromArgb(120, 0, 180, 255), 0.0), 
                    new GradientStop(Color.FromArgb(40, 0, 100, 255), 0.4),
                    new GradientStop(Color.FromArgb(10, 0, 60, 255), 1.0) 
                },
                new Point(0.5, 0),
                new Point(0.5, 1)),
                Opacity = 0.7, 
                SnapsToDevicePixels = true
            };



            var linePath = new Path
            {
                Data = lineGeo,
                Stroke = new LinearGradientBrush(
                    Color.FromRgb(0x00, 0xDD, 0x88),
                    Color.FromRgb(0x00, 0x88, 0xFF),
                    0),
                StrokeThickness = 2.5,
                Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = Color.FromRgb(0x00, 0xAA, 0xFF),
                    BlurRadius = 25,       
                    ShadowDepth = 5,      
                    Opacity = 0.9
                },
                SnapsToDevicePixels = true
            };

            ramCanvas.Children.Add(fillPath); 
            ramCanvas.Children.Add(linePath); 
        }
        private void btnExit_Click_1(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Exit;
            this.Close();
        }



        //================================= BUTTONS PANEL ==================

        private void btnHome_Click(object sender, RoutedEventArgs e) { }
        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            Proceso proceso = new Proceso();
            this.Hide();
            proceso.ShowDialog();
            ButtonsSystem();
        }

        private void btnFiles_Click(object sender, RoutedEventArgs e)
        {
            Archives archives = new Archives();
            this.Hide();
            archives.ShowDialog();
            ButtonsSystem();
        }

        private void btnResponse_Click(object sender, RoutedEventArgs e)
        {
            Respuestas respuestas = new Respuestas();
            this.Hide();
            respuestas.ShowDialog();
            ButtonsSystem();
        }



        private void btnSettings_Click(object sender, RoutedEventArgs e)
        {
            Setting setting = new Setting();
            this.Hide();
            setting.ShowDialog();
            ButtonsSystem();
        }

        private void WriteFilesPass(object sender, RoutedEventArgs e)
        {
            if (AppSettings.archivosTxt.Count > 0 || AppSettings.carpetasTxt.Count > 0)
            {
                Proceso proceso = new Proceso();
                proceso.ShowDialog();
                ButtonsSystem();
            }
            else
            {
                Warnning wr = new Warnning("Para iniciar un proceso de búsqueda debe primero elegir al menos 1 archivo .txt", "Subir archivo", 1);
                wr.ShowDialog();
                WriteFiles.FileUp();
                btnFiles_Click(sender, e);
            }

        }
        private void ButtonsSystem()
        {
            if (Dialog.ResulDialog == To.Main)
            {
                this.Show();
                return;
      

            }
            //proceso
            if (Dialog.ResulDialog == To.Proceso)
            {
                Dialog.ResulDialog = 0;
                Proceso proceso = new Proceso();
                proceso.ShowDialog();
                ButtonsSystem();
            }

            //Resultado
            if (Dialog.ResulDialog == To.Respuestas)
            {
                Dialog.ResulDialog = 0;
                Respuestas respuestas = new Respuestas();
                respuestas.ShowDialog();
                ButtonsSystem();
            }
            //Archivos
            if (Dialog.ResulDialog == To.Archivos)
            {
                Dialog.ResulDialog = 0;
                Archives archive = new Archives();
                archive.ShowDialog();
                ButtonsSystem();
            }
            //setting
            if (Dialog.ResulDialog == To.Setting)
            {
                Dialog.ResulDialog = 0;
                Setting setting = new Setting();
                setting.ShowDialog();
                ButtonsSystem();
            }

            //Close Main
            if (Dialog.ResulDialog == To.Exit)
            {
                this.Close();
            }

            
        }

        //================== CONTROLES ACCIONES FILTRAR ================

        private void btnCorreosFiltrar_Click(object sender, RoutedEventArgs e)
        {
            
            AppSettings.AccionesArealizarNum = 1;
            AppSettings.AccionesArealizar = "Filtrar por Correos";
            WriteFilesPass(sender, e);
        }

        private void btnUsersFiltrar_Click(object sender, RoutedEventArgs e)
        {
           
            AppSettings.AccionesArealizarNum = 2;
            AppSettings.AccionesArealizar = "Filtrar por Usuarios";
            WriteFilesPass(sender, e);
        }

        private void btnDniFiltrar_Click(object sender, RoutedEventArgs e)
        {
            AppSettings.AccionesArealizarNum = 4;
            AppSettings.AccionesArealizar = "Filtrar por DNI";
            WriteFilesPass(sender, e);
        }

        private void btnPersonalizadoFiltrar_Click(object sender, RoutedEventArgs e)
        {

            AppSettings.AccionesArealizarNum = 5;
            AppSettings.AccionesArealizar = "Filtrar por Regex"; 
            WriteFilesPass(sender, e);
        }

        private void btnRucFiltrar_Click(object sender, RoutedEventArgs e)
        {
           
            AppSettings.AccionesArealizarNum = 3;
            AppSettings.AccionesArealizar = "Filtrar por Ruc";
            WriteFilesPass(sender, e);
        }
        //================ NavAR OPTIOINS
        private void btnWeb_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://vycocode.com/",
                    UseShellExecute = true
                });
            }
            catch
            {
                //MessageBox.Show("No se pudo abrir el enlace: " + ex.Message);
                Warnning warnning = new Warnning("No se pudo redireccionar a la pàgina del fabricante :c", 6);
            }
        }
        //-----------------------------------
        // ANUNCIOS Y NOTIFICACIONES
        //
        // Aqui se manejan las notificaciones y anuncios mediante la variabe visibleann
        //-----------------------------------
        private bool visibleann = false;
        private void btnApiAnuncios_Click(object sender, RoutedEventArgs e)
        {
            if (visibleann) return;
            Anuncios annuncios = new Anuncios(true);
            visibleann = true;
            annuncios.ShowDialog();
            visibleann = false;
        }


        private void btnApiNotifications_Click(object sender, RoutedEventArgs e)
        {

            if (visibleann) return;
            Anuncios annuncios = new Anuncios();
            visibleann = true;
            annuncios.ShowDialog();
            visibleann = false;
        }
        private async Task CargarDatosIniciales()
        {
            await ApiGet.Notificaciones();
            await ApiGet.Logo();
            DibujarGloboEnMapa();
            ActualizarUI();
        }

        private void DibujarGloboEnMapa()
        {

            if (AppSettings.AmericaS > 0)
            {
                picAmericaSur.Visibility = Visibility.Visible;
                picAmericaSur.ToolTip = $"Se encontraron {AppSettings.AmericaS} coincidencias";
            }

            if (AppSettings.AmericaC > 0)
            {
                
                picAmericaCen.Visibility = Visibility.Visible;
                picAmericaCen.ToolTip = $"Se encontraron {AppSettings.AmericaC} coincidencias";
            }

            if (AppSettings.AmericaN > 0)
            {
                
                picAmericaNor.Visibility = Visibility.Visible;
                picAmericaNor.ToolTip = $"Se encontraron {AppSettings.AmericaN} coincidencias";
            }

            if (AppSettings.Africa > 0)
            {
                
                picAfrica.Visibility = Visibility.Visible;
                picAfrica.ToolTip = $"Se encontraron {AppSettings.Africa} coincidencias";
            }

            if (AppSettings.Europa > 0)
            {
                picEuropa.Visibility = Visibility.Visible;
                picEuropa.ToolTip = $"Se encontraron {AppSettings.Europa} coincidencias";
            }

            if (AppSettings.Oceania > 0)
            {
                
                picOceania.Visibility = Visibility.Visible;
                picOceania.ToolTip = $"Se encontraron {AppSettings.Oceania} coincidencias";
            }

            if (AppSettings.Asia > 0)
            {

                picAsia.Visibility = Visibility.Visible;
                picAsia.ToolTip = $"Se encontraron {AppSettings.Asia} coincidencias";
            }


            
        }
        private void ActualizarUI()
        {
            tbxtext.Text = AppSettings.User;
            tbxLicencia.Text = AppSettings.Licencia;
            imgAvatar.Source = AppSettings.UserImage;
            picLogo.Source = AppSettings.Logo;
        }
    }
}
