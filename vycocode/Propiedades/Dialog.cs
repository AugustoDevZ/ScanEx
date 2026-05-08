using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidoUpdate.Propiedades
{
    
    public struct To
    {
        public static short Main { get; } = 1;
        public static short Proceso { get; } = 2;
        public static short Respuestas { get; } = 3;
        public static short Setting { get; } = 4;
        public static short Archivos { get; } = 5;
        public static short Exit { get; } = 6;
    }
    
    public class Dialog
    {
        public static short ResulDialog { get; set; } = 0;
        
    }
}
