using PedidoUpdate.Propiedades;
using PedidoUpdate.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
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
    /// Lógica de interacción para Proceso.xaml
    /// </summary>
    public partial class Proceso : Window
    {
        private readonly DispatcherTimer timer = new DispatcherTimer();

        static long lineasProcesadasPrevias = 0;
        static double segundosPrevios = 0;
        long segundosActuales;
        public Proceso()
        {
            InitializeComponent();
            clsMouseDown.EnableDrag(this);
            crbx.Document.Blocks.Clear();
            ActualizarProgreso();

            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += RamUpdate;
            timer.Start();
            picLogo.Source = AppSettings.Logo;
            
            lblAccionesArealizar.Content = $"{AppSettings.AccionesArealizar}";
            if (AppSettings.AccionesArealizarNum != 0)
            {
                lblAccionesPorRealizar.Content = "1";
                lblTotalAcciones.Content = "1";
                return;
            }

        }
        //------------------------
        //
        // Método para poder escribir tipo consola
        // al leer u narchivo y linea e informar
        // si se encontró o no lo que buscas
        //
        //-------------------------
        public void ActualizarProgreso()
        {
            if (!Dispatcher.CheckAccess()) 
            {
                Dispatcher.Invoke(ActualizarProgreso); 
                return;
            }


            if (AppSettings.NoDupliencontrados.Count == 0)
            {
                cbarEstadoProcess.Value = 0;
                cbarEstadoProcess.Minimum = 0;
                cbarEstadoProcess.Maximum = 100;
                return;
            }


            double porcentaje = AppSettings.bytesLeidos / Peso.ObtenerPesoDesdeListasDouble() * 100;
            
            cbarEstadoProcess.Value = (int)Math.Min(porcentaje, 98);
            lblLinesProgress.Content = $"{porcentaje:F1}% completado";
            lblEstadoProcess.Content = $"{porcentaje:F1}%";


            if (AppSettings.TiempoQueda == "0.0s")
            {
                porcentaje = 100.0;
                cbarEstadoProcess.Value = 100;
                segundosActuales = 0;
                
            }

            if (porcentaje == 100.0)
            {
                lblLinesProgress.Foreground = new SolidColorBrush(Color.FromRgb(128, 255, 128));
                lblAccionesPorRealizar.Content = "0";
                lblAccionesRealizadas.Content = "1";
                lblEstadoProcess.Foreground = new SolidColorBrush(Color.FromRgb(128, 255, 128));
                lblEstadoProcess.Content = $"Completado";
                lblLinesProgress.Content = $"Completado";
                lblLinesTermina.Content = "Finalizado";

                btnStartProccess.IsEnabled = true;
                btnStopProccess.IsEnabled = false;
                btnAbortProccess.IsEnabled = false;
                lblButtonStart.Text = "Iniciar";

                btnFiles.IsEnabled = true;
                btnSettings.IsEnabled = true;
                btnDetails.IsEnabled = true;
                btnUpFIlesARchives.IsEnabled = true;
                btnEditActions.IsEnabled = true;
                btnHome.IsEnabled = true;
                btnResponse.IsEnabled = true;


            }

            
            LineasXsecond();

            lblLineasProcesadas.Content = AppSettings.LineasProcesadas;
            lblLineasTrueRegex.Content = AppSettings.Siencontrados;
            lblLineasDuplicadas.Content = AppSettings.DupliInválidas;
            lblLineasFalseRegex.Content = AppSettings.Noencontrados;

            

        }
        private void LineasXsecond()
        {

            segundosActuales++;

            long lineasEnEsteSegundo = AppSettings.LineasProcesadas - lineasProcesadasPrevias;
            double segundosTranscurridos = segundosActuales - segundosPrevios;

            if (segundosTranscurridos > 0)
            {
                lblLinesxSecond.Content = $"{(lineasEnEsteSegundo / segundosTranscurridos):F0}/s";
                
            }
            lineasProcesadasPrevias = AppSettings.LineasProcesadas;
            segundosPrevios = segundosActuales;
            lblLinesTiempoTranscurrido.Content = $"{segundosActuales} segundos";
            double promedio = segundosActuales / (double)AppSettings.CantidadProcesadas;
            double velocidad = AppSettings.bytesLeidos / segundosActuales;
            double bytesrestantes = Peso.ObtenerPesoDesdeListasDouble() - AppSettings.bytesLeidos;
            lblLinesTermina.Content = $"{(bytesrestantes / velocidad):F1} segundos";
        }

        private void btnHome_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Main;
            this.Close();
        }

        private void btnDetails_Click(object sender, RoutedEventArgs e) { }
        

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

        private void btnSettings_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Setting;
            this.Close();
        }

        private void btnExit_Click_1(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Exit;
            this.Close();
        }

        private void btnStartProccess_Click(object sender, RoutedEventArgs e)
        {
            if (lblButtonStart.Text == "Reanudar")
            {
                AppSettings.stopProcess = false;
                AppSettings.finishProcess = false;
                lblButtonStart.Text = "Procesando..";
                btnStartProccess.IsEnabled = false;
                btnStopProccess.IsEnabled = true;
                btnAbortProccess.IsEnabled = true;

                btnFiles.IsEnabled = false;
                btnSettings.IsEnabled = false;
                btnDetails.IsEnabled = false;
                btnUpFIlesARchives.IsEnabled = false;
                btnEditActions.IsEnabled = false;
                btnHome.IsEnabled = false;
                btnResponse.IsEnabled = false;
                return;
            }

            if (AppSettings.En_proceso)
            {
                return;
            }

            if (AppSettings.archivosTxt.Count == 0 && AppSettings.carpetasTxt.Count == 0)
            {
                Warnning wr = new Warnning("Para iniciar un proceso debes elegir al menos 1 archivo .txt", "Subir archivo", 3);
                wr.ShowDialog();
                WriteFiles.FileUp();
                Dialog.ResulDialog = To.Archivos;
                this.Close();
                return;
                

            }
            if (AppSettings.AccionesArealizarNum == 0 || AppSettings.AccionesArealizarNum > 5)
            {
                Warnning wr = new Warnning("Debe elegir una acción a realizar", "Ok", 3);
                wr.ShowDialog();
                return;
            }



            cbarEstadoProcess.Value = 0;
            AppSettings.ResetAntesDelProceso();
            AppSettings.resetAllBackendProcess();
            AppSettings.ResetStatusProcess();

            AppSettings.En_proceso = true;
            AppSettings.finishProcess = false;

            lblButtonStart.Text = "Procesando..";
            btnStartProccess.IsEnabled = false;
            btnStopProccess.IsEnabled = true;
            btnAbortProccess.IsEnabled = true;

            btnFiles.IsEnabled = false;
            btnSettings.IsEnabled = false;
            btnDetails.IsEnabled = false;
            btnUpFIlesARchives.IsEnabled = false;
            btnEditActions.IsEnabled = false;
            btnHome.IsEnabled = false;
            btnResponse.IsEnabled = false;

            string response = WriteFiles.SpeakSearch();

            Warnning s = new Warnning(response, 4);
            s.ShowDialog();
            if (s.retornar is "" or null)
            {
                AppSettings.Connsoles.Add($"[Checker] Búsqueda detenida, ningún valor asignado...");
                btnAbortProccess_Click(sender, e);
                return;
            }
            WriteFiles.Search(s.retornar);
        }
        private void btnStopProccess_Click(object sender, RoutedEventArgs e)
        {
            AppSettings.stopProcess = true;
            lblButtonStart.Text = "Reanudar";
            btnStartProccess.IsEnabled = true;
            btnStopProccess.IsEnabled = false;
            btnAbortProccess.IsEnabled = true;

            btnFiles.IsEnabled = true;
            btnSettings.IsEnabled = true;
            btnDetails.IsEnabled = true;
            btnUpFIlesARchives.IsEnabled = true;
            btnEditActions.IsEnabled = true;
            btnHome.IsEnabled = true;
            btnResponse.IsEnabled = true;
        }

        private void btnAbortProccess_Click(object sender, RoutedEventArgs e)
        {
            AppSettings.finishProcess = true;
            
            btnStartProccess.IsEnabled = true;
            btnStopProccess.IsEnabled = false;
            btnAbortProccess.IsEnabled = false;
            lblButtonStart.Text = "Iniciar";

            btnFiles.IsEnabled = true;
            btnSettings.IsEnabled = true;
            btnDetails.IsEnabled = true;
            btnUpFIlesARchives.IsEnabled = true;
            btnEditActions.IsEnabled = true;
            btnHome.IsEnabled = true;
            btnResponse.IsEnabled = true;

            lineasProcesadasPrevias = 0;
            segundosPrevios = 0;
            segundosActuales = 0;

            AppSettings.resetAllBackendProcess();
            AppSettings.ResetStatusProcess();
            

        }
        long cantidad = 0;
        long cantidad2 = 0;
        private void RamUpdate(object sender, EventArgs e)
        {
            Process proceso = Process.GetCurrentProcess();

            double ramUsada = Math.Round(proceso.PrivateMemorySize64 / (1024.0 * 1024.0), 0);

            string strramUsada = ramUsada > 1000
                ? $"{ramUsada / 1000.0:F2} GB"
                : $"{ramUsada} MB";

            lblRamUtilize.Content = strramUsada;
            lblArchivesWeigh.Content = $"{Peso.ObtenerPesoDesdeListas()}";
            lblArchivesTotal.Content = $"{AppSettings.archivosTxt.Count + AppSettings.carpetasTxt.Count}";
            ActualizarProgreso();

            if (AppSettings.Connsoles.Count <= cantidad)
            {
                return;
            }

            crbx.Document.Blocks.Clear();

            foreach (var item in AppSettings.Connsoles)
            {
                string hora = DateTime.Now.ToString("HH:mm"); 
                string mensaje = item;

                bool terminaEnTrue = mensaje.EndsWith("true", StringComparison.OrdinalIgnoreCase);
                string textoPrincipal = terminaEnTrue
                    ? mensaje.Substring(0, mensaje.Length - 4).TrimEnd()
                    : mensaje;

                Run runHora = new Run($"{hora} ")
                {
                    Foreground = Brushes.Gray
                };

                Run runTexto = new Run($"{textoPrincipal} ")
                {
                    Foreground = Brushes.DeepSkyBlue
                };

                Run runTrue = new Run("Leido correctamente")
                {
                    Foreground = Brushes.LimeGreen
                };

                Paragraph p = new Paragraph();
                p.Margin = new Thickness(0);

                p.Inlines.Add(runHora);
                

                if (terminaEnTrue)
                    p.Inlines.Add(runTrue);

                p.Inlines.Add(runTexto);

                crbx.Document.Blocks.Add(p);
            }

            cantidad = AppSettings.Connsoles.Count;
            crbx.ScrollToEnd();


            if (AppSettings.ArchivosLeidos.Count >= cantidad2)
            {
                return;
            }

            rtbxArchivosleidos.Document.Blocks.Clear();
            foreach (var item in AppSettings.ArchivosLeidos)
            {
                rtbxArchivosleidos.AppendText(item + Environment.NewLine);
            }
            cantidad2 = AppSettings.ArchivosLeidos.Count;
        }
        private void btnUpFIlesARchives_Click_1(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Archivos;
            this.Close();
        }

        private void btnEditActions_Click(object sender, RoutedEventArgs e)
        {
            Dialog.ResulDialog = To.Main;
            this.Close();
        }
    }
}
