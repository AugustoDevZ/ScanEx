using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PedidoUpdate.Utils
{
    public class RamConverter
    {
        public static string FormatearMB(double mb)
        {
            string[] sufijos = { "MB", "GB", "TB" };
            double tamaño = mb;
            int orden = 0;

            while (tamaño >= 1024 && orden < sufijos.Length - 1)
            {
                orden++;
                tamaño /= 1024;
            }
            return $"{tamaño:0.##} {sufijos[orden]}";
        }
    }
}
