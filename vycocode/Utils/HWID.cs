using System;
using System.Management;

namespace PedidoUpdate.Utils
{
    public static class HardwareInfo
    {
        public static string GetHardwareId()
        {
            try
            {
                using (var mc = new ManagementClass("Win32_ComputerSystemProduct"))
                {
                    foreach (ManagementObject mo in mc.GetInstances())
                        return mo.Properties["UUID"].Value.ToString().Trim();
                }
            }
            catch { }

            return "UnknownUUID";
        }
    }
}