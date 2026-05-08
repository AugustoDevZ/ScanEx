using PedidoUpdate.Propiedades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Linq;

namespace PedidoUpdate.Utils
{
    public class Peso
    {
        public static string ObtenerPesoDesdeListas()
        {
            long totalBytes = 0;

            var todosLosArchivos = AppSettings.archivosTxt
                .Concat(AppSettings.carpetasTxt ?? new List<string>());

            foreach (string archivo in todosLosArchivos)
            {
                try
                {
                    if (File.Exists(archivo))
                    {
                        totalBytes += new FileInfo(archivo).Length;
                    }
                    else
                    {
                        MessageBox.Show($"No existe archivo: {archivo}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error con archivo: {archivo}\n{ex.Message}");
                }
            }

            return FormatearBytes(totalBytes);
        }


        public static long ObtenerPesoDesdeListasDouble()
        {
            long totalBytes = 0;

            var todosLosArchivos = AppSettings.archivosTxt
                .Concat(AppSettings.carpetasTxt ?? new List<string>());

            foreach (string archivo in todosLosArchivos)
            {
                try
                {
                    if (File.Exists(archivo))
                    {
                        totalBytes += new FileInfo(archivo).Length;
                    }
                    else
                    {
                        MessageBox.Show($"No existe archivo: {archivo}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error con archivo: {archivo}\n{ex.Message}");
                }
            }

            return totalBytes;
        }
        public static string FormatearBytes(long bytes)
        {
            string[] sufijos = { "bytes", "KB", "MB", "GB", "TB" };
            double tamaño = bytes;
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
