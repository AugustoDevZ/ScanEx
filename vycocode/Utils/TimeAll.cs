using System;
using System.Net;
using System.Net.Sockets;
using System.Windows;

public class TimeAll
{
    public static DateTime ObtenerHoraInternet(string servidorNTP = "pool.ntp.org")
    {
        const int puerto = 123;
        byte[] buffer = new byte[48];
        buffer[0] = 0x1B;

        try
        {

            IPAddress[] direcciones = Dns.GetHostAddresses(servidorNTP);
            IPEndPoint puntoRemoto = new IPEndPoint(direcciones[0], puerto);


            using (UdpClient cliente = new UdpClient())
            {
                cliente.Connect(puntoRemoto);
                cliente.Send(buffer, buffer.Length);

                cliente.Client.ReceiveTimeout = 3000;

                IPEndPoint origen = null;
                byte[] respuesta = cliente.Receive(ref origen);


                ulong intPart = BitConverter.ToUInt32(respuesta, 40);
                ulong fractPart = BitConverter.ToUInt32(respuesta, 44);

                intPart = SwapEndianness(intPart);
                fractPart = SwapEndianness(fractPart);


                ulong milisegundos = (intPart * 1000UL) + ((fractPart * 1000UL) / 0x100000000UL);
                DateTime fecha = new DateTime(1900, 1, 1).AddMilliseconds((long)milisegundos);

                DateTime horaLocal = fecha.ToLocalTime();

                return horaLocal;
            }
        }
        catch (Exception ex)
        {
            return DateTime.Now; 
        }
    }

    private static uint SwapEndianness(ulong x)
    {
        return (uint)(((x & 0x000000ff) << 24) +
                      ((x & 0x0000ff00) << 8) +
                      ((x & 0x00ff0000) >> 8) +
                      ((x & 0xff000000) >> 24));
    }
}
