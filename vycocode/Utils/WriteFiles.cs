using Microsoft.Win32;
using Ookii.Dialogs.Wpf;
using PedidoUpdate.Propiedades;
using PedidoUpdate.xamls;
using System;
using System.Buffers;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Navigation;
using System.Threading.Channels;
namespace PedidoUpdate.Utils
{
    
    class WriteFiles
    {
        static int batchSize = 50_000;
        static List<string> buffer2 = new List<string>(batchSize);

        private static readonly int BufferSize = 500;
        private static List<string> buffer = new List<string>(BufferSize);
        private static StreamWriter? writer;
        

        
        public static readonly string CorreosFile = Path.Combine(AppSettings.CarpetaDescargas, $"Respuestas {AppSettings.AccionesArealizar}.txt");

        
        public static void ArchiveUp()
        {
            try
            {

                var dialog = new VistaFolderBrowserDialog
                {
                    Description = "Selecciona una carpeta que contenga tus archivos de texto",
                    UseDescriptionForTitle = true, 
                    ShowNewFolderButton = true 
                };

                bool? result = dialog.ShowDialog();

                if (result == true && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    string carpetaSeleccionada = dialog.SelectedPath;

                    var newArchives = Directory.GetFiles(carpetaSeleccionada, "*.txt").ToList();

                    if (newArchives.Count == 0)
                    {
                        string message = "La carpeta seleccionada no contiene archivos de formato .txt.";
                        Warnning wnn = new Warnning(message, "ok", 3);
                        wnn.ShowDialog();
                        return;
                    }

                    var archivosNoRepetidos = newArchives
                        .Where(a => !AppSettings.carpetasTxt.Contains(a))
                        .ToList();

                    AppSettings.carpetasTxt.AddRange(archivosNoRepetidos);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ocurrió un error al cargar los archivos:\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
        public static void FileUp()
        {
            try
            {
                //AppSettings.resetVar();

                var openFile = new OpenFileDialog
                {
                    Filter = "Archivos de texto (*.txt)|*.txt",
                    Title = "Selecciona uno o varios archivos de texto",
                    Multiselect = true 
                };

                bool? resultado = openFile.ShowDialog();

                if (resultado == true)
                {
                    foreach (string archivo in openFile.FileNames)
                    {
                        if (File.Exists(archivo) && !AppSettings.archivosTxt.Contains(archivo))
                        {
                            AppSettings.archivosTxt.Add(archivo);
                        }
                    }

                    if (openFile.FileNames.Length == 0)
                    {
                        MessageBox.Show(
                            "No se seleccionaron archivos de texto.",
                            "Advertencia",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning
                        );
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al cargar los archivos:\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        //========================================= busqueda de datos================================
        public static string SpeakSearch()
        {
            string MessageForm;
            
            if (AppSettings.AccionesArealizarNum == 5)
            {
                MessageForm = "Ingrese su regex para iniciar la búsqueda";
            }
            else
            {
                MessageForm = "Ingrese la palabra clave para realizar la búsqueda";
            }
            return MessageForm;
        }
        public static void Search (string palabra)
        {
            try
            {
                AppSettings.Connsoles.Add($"[INFO :] Iniciando búsqueda con {palabra}...");

                if (AppSettings.AccionesArealizarNum == 5)
                {
                    Task.Run(async () => {
                        await ScanFilesRegex(palabra);
                    });
                }
                else
                {
                   Task.Run(async () => {
                        await ScanFiles(palabra); 
                    });

                }
                
            }
            catch (Exception )
            {

                //MessageBox.Show(e.Message);
            }
            

        }
        //===================================================================================
        private static bool UnirList()
        {
            try
            {
                var unidas = AppSettings.archivosTxt.Concat(AppSettings.carpetasTxt).ToList();
                var grupos = unidas.GroupBy(x => x);

                AppSettings.Dupliencontrados = grupos
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .ToList();

                AppSettings.NoDupliencontrados = grupos
                    .Where(g => g.Count() == 1)
                    .Select(g => g.Key)
                    .ToList();
                
                return true;
            }
            catch (Exception)
            {
                return false;
            }            
        }
        
        public static async Task ScanFilesRegex(string palabra)
        {
            Verificar();
            try
            {
                Directory.CreateDirectory(AppSettings.CarpetaDescargas);
                if (File.Exists(CorreosFile))
                {
                    File.Delete(CorreosFile);
                }
                writer = new StreamWriter(CorreosFile, true);
            }
            catch (Exception e)
            {
                AppSettings.Connsoles.Add($"[Error] No se pudo crear archivo de salida");
                MessageBox.Show(e.ToString());
                return;
            }

           
            try
            {
                foreach (string archivo in AppSettings.NoDupliencontrados)
                {
                    string archivoname = Path.GetFileName(archivo);
                    AppSettings.Connsoles.Add($"Iniciando lectura de '{archivoname}'...");
                    AppSettings.ArchivosLeidos.Add(archivoname);
                    AppSettings.CantidadProcesadas++;

                    buffer2.Clear();
                    List<Task> tareas = new List<Task>();
                    var totalBytes = new FileInfo(archivo).Length;

                    foreach (var linea in File.ReadLines(archivo))
                    {

                        AppSettings.LineasProcesadas++;
                        if (AppSettings.finishProcess)
                        {
                            writer.Close();
                            return;
                        }

                        while (AppSettings.stopProcess)
                            await Task.Delay(1500);

                        buffer2.Add(linea);
                        AppSettings.bytesLeidos += Encoding.UTF8.GetByteCount(linea) + Environment.NewLine.Length;
                        if (buffer2.Count >= batchSize)
                        {
                            var bloque = new List<string>(buffer2);
                            buffer2.Clear();

                            tareas.Add(Task.Run(async () =>
                            {
                                foreach (var l in bloque)
                                {
                                    await ProcesarLineaRegex(l,palabra);
                                }
                            }));
                        }


                    }
                    
                    if (buffer2.Count > 0)
                    {
                        var bloqueFinal = new List<string>(buffer2);
                        buffer2.Clear();

                        tareas.Add(Task.Run(async () =>
                        {
                            foreach (var l in bloqueFinal)
                            {
                                await ProcesarLineaRegex(l, palabra);
                            }
                        }));
                    }

                    await Task.WhenAll(tareas);

                    AppSettings.Connsoles.Add($"Finalizó con éxito la lectura de '{archivoname}' true");

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }

            EscribirConsol();
            AppSettings.TiempoQueda = "0.0s";
            AppSettings.En_proceso = false;
            writer.Close();
        }
        private static async Task ProcesarLineaRegex(string linea, string palabra)
        {
            Regex regex = new Regex(palabra, RegexOptions.IgnoreCase | RegexOptions.Compiled);

            
            Match m = regex.Match(linea);
            if (m.Success)
            {
                AppSettings.Siencontrados++;
                PaisHelper.ObtenerPaisPorDominio(linea);
                await WriteArchiveRegex(m.Value);
            }
            else
            {
                AppSettings.Noencontrados++;
            }

           
           
        }
        private static void Verificar()
        {
            if (!UnirList())
            {
                MessageBox.Show("Error al procesar unión de list");
                return;
            }

            if (AppSettings.AccionesArealizarNum == 0 && AppSettings.AccionesArealizarNum > 5)
            {
                Warnning warnning = new Warnning("No puede iniciar una búsqueda si no se asigno una acción a realizar", 1);
                warnning.ShowDialog();
                return;
            }

            if (AppSettings.NoDupliencontrados.Count <= 0)
            {
                Warnning warnning = new Warnning("No se procesó la unión de archivos para procesar, error 2U", 1);
                warnning.ShowDialog();
                return;
            }
        }

        private static void EscribirConsol()
        {
            AppSettings.Connsoles.Add($"[Checker] ===================================");
            AppSettings.Connsoles.Add($"[Checker] ========= Lectura de archivos terminada =======");
            AppSettings.Connsoles.Add($"[Checker] ===================================");
            AppSettings.Connsoles.Add($"[Checker] Iniciando proceso de visualización...");
        }

        public static async Task ScanFiles(string palabra)
        {
            Verificar();
            AppSettings.TiempoQueda = "Calculando..";
            try
            {
                Directory.CreateDirectory(AppSettings.CarpetaDescargas);
                File.WriteAllText(CorreosFile, "");
                writer = new StreamWriter(CorreosFile, true);
            }
            catch (Exception e)
            {
                AppSettings.Connsoles.Add($"[Error] No se pudo crear archivo de salida");
                MessageBox.Show(e.ToString());
                return;
            }
            try
            {

                foreach (string archivo in AppSettings.NoDupliencontrados)
                {
                    string archivoname = Path.GetFileName(archivo);
                    AppSettings.Connsoles.Add($"Iniciando lectura de '{archivoname}'...");
                    AppSettings.ArchivosLeidos.Add(archivoname);
                    AppSettings.CantidadProcesadas++;

                    buffer2.Clear();
                    List<Task> tareas = new List<Task>();
                    var totalBytes = new FileInfo(archivo).Length;

                    foreach (string linea in File.ReadLines(archivo))
                    {

                        AppSettings.LineasProcesadas++;
                        if (AppSettings.finishProcess)
                        {
                            writer.Close();
                            return;
                        }

                        while (AppSettings.stopProcess)
                            await Task.Delay(1500);
                        //filestream
                        //usar SQL para lectura de archivo
                        if (linea.Contains(palabra))
                        {
                            buffer2.Add(linea);
                        }
                        else
                        {
                            AppSettings.DupliInválidas++;
                        }

                        AppSettings.bytesLeidos += linea.Length;
                        if (buffer2.Count >= batchSize)
                        {
                            var bloque = new List<string>(buffer2);
                            buffer2.Clear();

                            tareas.Add(Task.Run(async () =>
                            {
                                foreach (var l in bloque)
                                {
                                    await ProcesarLinea(l);
                                }
                            }));
                        }
                    }

                    if (buffer2.Count > 0)
                    {
                        var bloqueFinal = new List<string>(buffer2);
                        buffer2.Clear();

                        tareas.Add(Task.Run(async () =>
                        {
                            foreach (var l in bloqueFinal)
                            {
                                await ProcesarLinea(l);
                            }
                        }));
                    }

                    await Task.WhenAll(tareas);

                    AppSettings.Connsoles.Add($"Finalizó co néxito la lectura de '{archivoname}' true");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }

            EscribirConsol();
            AppSettings.TiempoQueda = "0.0s";
            AppSettings.En_proceso = false;

            writer.Close();
        }


        private static readonly Regex regex4 = new Regex(@"([a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,})(:[^:\s]+)+", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex regex3 = new Regex(@"(?<=login[^\/\n]*\/+)\s*(?![a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,})([^\s:]+)\s*:\s*([^\s]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex regex2 = new Regex(@"\b([A-Z]{0,3}[_-]?(?:ruc|vat|cif|taxid|siret|piva)?[_-]?\d{8,15})\s*:\s*([^\r\n]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex regex = new Regex(@"\b([A-Z]?\d{6,12}[A-Z]?)\s*:\s*([^\s]+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static async Task ProcesarLinea(string linea)
        {
            switch (AppSettings.AccionesArealizarNum)
            {
                case 1:
                    
                    Match match = regex4.Match(linea);
                    if (match.Success)
                    {
                        AppSettings.Siencontrados++;
                        PaisHelper.ObtenerPaisPorDominio(linea);
                        SeparePasswordOters(match.Value);
                    }
                    else
                    {
                        AppSettings.Noencontrados++;
                    }
                    return;

                case 2:
                    
                    Match match2 = regex3.Match(linea);
                    if (match2.Success)
                    {
                        AppSettings.Siencontrados++;
                        PaisHelper.ObtenerPaisPorDominio(linea);
                        SeparePasswordOters(match2.Value);
                    }
                    else
                    {
                        AppSettings.Noencontrados++;
                    }
                    return;

                case 3:

                    

                    Match match3 = regex2.Match(linea);
                    if (match3.Success)
                    {
                        AppSettings.Siencontrados++;
                        PaisHelper.ObtenerPaisPorDominio(linea);
                        SeparePasswordOters(match3.Value);
                    }
                    else
                    {
                        AppSettings.Noencontrados++;
                    }
                    return;

                case 4:


                    Match match4 = regex.Match(linea);
                    if (match4.Success)
                    {
                        AppSettings.Siencontrados++;
                        PaisHelper.ObtenerPaisPorDominio(linea);
                        SeparePasswordOters(match4.Value);
                        AppSettings.pais.Clear();
                    }
                    else
                    {
                        AppSettings.Noencontrados++;
                    }
                    return; 
            }
     

        }

        private static readonly object lockBuffer = new object();

        private static async Task WriteArchiveRegex(string item)
        {
            
            lock (lockBuffer)
            {
                buffer.Add($"{item}");
            }
            

            bool debeEscribir = false;
            List<string> copia = null;

            lock (lockBuffer)
            {
                if (buffer.Count >= BufferSize)
                {
                    copia = new List<string>(buffer);
                    buffer.Clear();
                    debeEscribir = true;
                }
            }
            if (debeEscribir && copia != null)
            {
                await writer.WriteLineAsync(string.Join(Environment.NewLine, copia));
            }
        }

        private static readonly object lockWrite = new object();
        private static void SeparePasswordOters(string item)
        {
            int idx = item.IndexOf(':');
            if (idx <= 0) return;

            string user = item.Substring(0, idx);
            string pass = item.Substring(idx + 1);

            var sb = new StringBuilder(64);
            sb.Append(user);
            sb.Append(":´:");
            sb.Append(pass);
            string linea = sb.ToString();

            List<string> copia = null!;

            lock (lockBuffer)
            {
                buffer.Add(linea);

                if (buffer.Count >= BufferSize)
                {
                    copia = new List<string>(buffer);
                    buffer.Clear();
                }
            }

            if (copia != null)
            {
                lock (lockWrite) 
                {
                    foreach (var l in copia)
                        writer.WriteLine(l);

                    writer.Flush();
                }
            }
        }

    }
}
