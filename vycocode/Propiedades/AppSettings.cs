using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using System.Windows.Media;

namespace PedidoUpdate.Propiedades
{
    public class AppSettings
    {
        public static string Version = "2025.2.56.66";

        public static bool ann = false;
        
        public static List<string> archivosTxt = new List<string>(); 
        public static List<string> carpetasTxt = new List<string>();

        public static List<string> correos = new List<string>();
        public static List<string> dni = new List<string>();
        public static List<string> user_name = new List<string>();
        public static List<string> ruc = new List<string>();
        public static List<string> regex = new List<string>();

        public static List<string> correos_password = new List<string>();
        public static List<string> dni_password = new List<string>();
        public static List<string> user_name_password = new List<string>();
        public static List<string> ruc_password = new List<string>();

        public static List<string> correos_c = new List<string>();
        public static List<string> dni_c = new List<string>();
        public static List<string> user_name_c = new List<string>();
        public static List<string> ruc_c = new List<string>();

        public static long Noencontrados = 0;
        public static long Siencontrados = 0;
        public static long DupliInválidas = 0;
        public static List<string> Dupliencontrados = new List<string>();
        public static List<string> NoDupliencontrados = new List<string>();

        public static long CantidadProcesadas = 0;
        public static long LineasProcesadas = 0;

        public static long AmericaS = 0;
        public static long AmericaN = 0;
        public static long AmericaC = 0;
        public static long Africa = 0;
        public static long Oceania = 0;
        public static long Asia = 0;
        public static long Europa = 0;
        public static List<string> Notificaciones { get; set; } = new List<string>();
        public static string Licencia { get; set; } = "Sin licencia :C";
        public static string User { get; set; } = "No tienes cuenta";
        public static BitmapImage UserImage { get; set; }
        public static BitmapImage Logo { get; set; }

        public static string AccionesArealizar = "No definida";
        public static string regexSet = "";
        public static int AccionesArealizarNum;
        public static long Time;

        public static List<string> pais = new List<string>();

        public static volatile bool finishProcess = false;
        public static volatile bool En_proceso = false;
        public static volatile bool stopProcess = false;
        public static volatile bool CerrarApp = false;
        public static List<string> ArchivosLeidos = new List<string>();
        public static double bytesLeidos = 0;

        public static volatile List<string> Connsoles = new List<string>();

        public static string TiempoTranscurrido = "Sin iniciar";

        public static string TiempoQueda = "Calculando..", TiempoXLinea = "Calculando...";

        public static string CarpetaDescargas { get; } =
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads\\vycocode";
        //-----------------
        // Email: 1
        // User: 2
        //Ruc: 3
        //Dni: 4
        // Regex: 5
        //-------------------------

        public static void ResetStatusProcess()
        {
            finishProcess = false;
            En_proceso = false;
            stopProcess = false;
            CerrarApp = false;
        }
        public static void ResetAntesDelProceso()
        {

            AmericaS = 0;
            AmericaN = 0;
            AmericaC = 0;
            Africa = 0;
            Oceania = 0;
            Asia = 0;
            Europa = 0;

            CantidadProcesadas = 0;
            LineasProcesadas = 0;

            bytesLeidos = 0;
            pais.Clear();

            NoDupliencontrados.Clear();
            Dupliencontrados.Clear();

            Siencontrados = 0;
            Noencontrados = 0;
            DupliInválidas = 0;

            Connsoles.Clear();
            TiempoTranscurrido = "Sin iniciar";
            TiempoQueda = "Calculando..";
            TiempoXLinea = "Calculando...";
        }
        public static void resetAllBackendProcess()
        {
            CantidadProcesadas = 0;
            LineasProcesadas = 0;

            AmericaS = 0;
            AmericaN = 0;
            AmericaC = 0;
            Africa = 0;
            Oceania = 0;
            Asia = 0;
            Europa = 0;

            regexSet = "";


            pais.Clear();

            NoDupliencontrados.Clear();
            Dupliencontrados.Clear();

            Siencontrados = 0;
            Noencontrados = 0;
            DupliInválidas = 0;

            Connsoles.Clear();
            TiempoTranscurrido = "Sin iniciar";
            TiempoQueda = "Calculando..";
            TiempoXLinea = "Calculando...";
        }
        public static void resetContenLinesSeparesRegex()
        {
            correos.Clear();
            correos_password.Clear();
            correos_c.Clear();

            dni.Clear();
            dni_password.Clear();
            dni_c.Clear();

            user_name.Clear();
            user_name_password.Clear();
            user_name_c.Clear();

            ruc.Clear();
            ruc_password.Clear();
            ruc_c.Clear();

            regex.Clear();
        }
        public static void ClearAllArchivos()
        {
            archivosTxt.Clear();
            carpetasTxt.Clear();
        }
    }
}
