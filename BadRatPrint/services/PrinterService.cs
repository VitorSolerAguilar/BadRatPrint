using System.Management;
using BadRatPrint.model;

namespace BadRatPrint.Services
{
    internal class PrinterService
    {
        public List<PrinterInfo> ListarImpressoras()
        {
            var impressoras = new List<PrinterInfo>();

            using var consulta = new ManagementObjectSearcher("SELECT * FROM Win32_Printer");

            using var resultado = consulta.Get();

            foreach (ManagementObject item in resultado)
            {
                using var registro = item;

                string nome = item["Name"]?.ToString() ?? "";

                if (nome.Contains("OneNote", StringComparison.OrdinalIgnoreCase) ||
                    nome.Contains("Microsoft XPS", StringComparison.OrdinalIgnoreCase) ||
                    nome.Contains("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase) ||
                    nome.Contains("AnyDesk Printer", StringComparison.OrdinalIgnoreCase) ||
                    nome.Equals("Fax", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                impressoras.Add(new PrinterInfo
                {
                    Nome = item["Name"]?.ToString() ?? "",
                    Porta = item["PortName"]?.ToString() ?? "",
                    Driver = item["DriverName"]?.ToString() ?? ""
                });
            }

            return impressoras;
        }
    }
}