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

        public void RemoverImpressora(string nome)
        {
            using var consulta = new ManagementObjectSearcher("SELECT * FROM Win32_Printer");

            using var resultado = consulta.Get();

            foreach (ManagementObject item in resultado)
            {
                using var registro = item;

                if (item["Name"]?.ToString() == nome)
                {
                    item.Delete();
                    return;
                }
            }

            throw new InvalidOperationException("Impressora não encontrada.");
        }

        public void RemoverDriver(string nomeDriver)
        {
            using var consulta = new ManagementObjectSearcher("SELECT * FROM Win32_Printer");

            using var resultado = consulta.Get();

            foreach (ManagementObject item in resultado)
            {
                using var registro = item;

                string driver = item["DriverName"]?.ToString() ?? "";

                if (string.Equals(driver, nomeDriver,
                    StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("O driver ainda está sendo utilizado por uma impressora.");
                }
            }

            var configuracao = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -NonInteractive -Command \"Remove-PrinterDriver -Name $env:BADRAT_DRIVER -ErrorAction Stop\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            };

            configuracao.EnvironmentVariables["BADRAT_DRIVER"] = nomeDriver;

            using var processo = System.Diagnostics.Process.Start(configuracao)?? throw new InvalidOperationException("Falha ao iniciar o PowerShell.");

            string erro = processo.StandardError.ReadToEnd();

            processo.WaitForExit();

            if (processo.ExitCode != 0)
                throw new InvalidOperationException(erro);
        }

        public List<string> ListarDrivers()
        {
            var drivers = new List<string>();

            using var consulta = new ManagementObjectSearcher("SELECT * FROM Win32_PrinterDriver");

            using var resultado = consulta.Get();

            foreach (ManagementObject item in resultado)
            {
                using var registro = item;

                string nome = item["Name"]?.ToString() ?? "";

                if (!string.IsNullOrWhiteSpace(nome))
                {
                    drivers.Add(nome.Split(',')[0]);
                }
            }

            return drivers.Distinct(
                StringComparer.OrdinalIgnoreCase).OrderBy(nome => nome).ToList();
        }
    }
}