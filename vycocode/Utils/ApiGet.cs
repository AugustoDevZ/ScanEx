using PedidoUpdate.Propiedades;
using PedidoUpdate.xamls;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace PedidoUpdate.Utils
{
    public class ApiResponse
    {
        public bool STATUS { get; set; }
        public long TIME { get; set; }
        public string USER { get; set; }
        public string AVATAR { get; set; }

    }
    public class ApiLogo
    {
        public string LOGO { get; set; }
    }
    public class AnuncioResponse
    {
        public bool success { get; set; }
        public string anuncio { get; set; } = string.Empty;
    }

    public class ApiGet
    {
        private static readonly HttpClient http = new HttpClient()
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        public static async Task DatosUser()
        {
            string hwid = HardwareInfo.GetHardwareId();
            string url = $"http://api.vycocode.com/hwidchecking={hwid}";
           
            try
            {
                HttpResponseMessage res;

                try
                {
                    http.Timeout = TimeSpan.FromSeconds(20); 
                    res = await http.GetAsync(url);
                }
                catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
                {
                    MessageBox.Show("Servidor no responde (timeout)", "Conexión Api");
                    return;
                }
                catch (Exception)
                {
                    MessageBox.Show("Error de red o servidor fuera de línea", "Conexión Api");
                    return;
                }

                if (!res.IsSuccessStatusCode)
                {
                    AppSettings.Licencia = "Licencia inválida";
                    return;
                }

                string json = await res.Content.ReadAsStringAsync();

                ApiResponse data = JsonSerializer.Deserialize<ApiResponse>(json);

                if (data == null || !data.STATUS)
                {
                    AppSettings.Licencia = "Licencia inválida";
                    return;
                }

                AppSettings.Licencia = "Licencia Activa";

                if (!string.IsNullOrEmpty(data.USER))
                    AppSettings.User = data.USER;

                AppSettings.Time = data.TIME;


                if (!string.IsNullOrEmpty(data.AVATAR))
                {
                    byte[] bytes = Convert.FromBase64String(data.AVATAR);

                    using (var ms = new System.IO.MemoryStream(bytes))
                    {
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.StreamSource = ms;
                        bitmap.EndInit();
                        bitmap.Freeze();
                        AppSettings.UserImage = bitmap;
                    }
                }

            }
            catch 
            {
                MessageBox.Show("Sin conexión al servidor", "Conexión Api"); 
            }
        }

        public static async Task Logo()
        {
            string url = "http://api.vycocode.com/hwidchecking=vyComBotoolFASTv5";

            try
            {
                using (HttpClient client = new HttpClient())
                {

                    var response = await client.GetStringAsync(url);
                    ApiLogo data = JsonSerializer.Deserialize<ApiLogo>(response);
                    
                    if (!string.IsNullOrEmpty(data.LOGO))
                    {
                        byte[] bytes = Convert.FromBase64String(data.LOGO);
                        using (var ms = new System.IO.MemoryStream(bytes))
                        {
                            BitmapImage bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.StreamSource = ms;
                            bitmap.EndInit();
                            bitmap.Freeze();
                            AppSettings.Logo = bitmap;
                        }
                    }
                    else
                    {
                        var uri = new Uri("pack://application:,,,/Resources/logo.png", UriKind.Absolute);
                        BitmapImage bitmap = new BitmapImage(uri);
                        AppSettings.Logo = bitmap;
                    }
                    

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        //==============================================================================================================================
        //================================ CALL METHOD ANNOUNCE ============================
        //================================================================
        public static async Task Notificaciones()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = "http://api.vycocode.com/anuncios?anuncios=ComboTool";

                    var response = await client.GetStringAsync(url);

                    AnuncioResponse data = JsonSerializer.Deserialize<AnuncioResponse>(response);

                    if (data != null && data.success && !string.IsNullOrEmpty(data.anuncio))
                    {
                        AppSettings.Notificaciones.Add(data.anuncio);
                        
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar: {ex.Message}");
            }
        }


    }
}
