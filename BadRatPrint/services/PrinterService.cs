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

        public void RemoverDriver(string nomeDriver, bool tentarNovamente = true)
        {
            using var consulta = new ManagementObjectSearcher(
                "SELECT DriverName FROM Win32_Printer");

            using var resultado = consulta.Get();

            foreach (ManagementObject item in resultado)
            {
                using var registro = item;

                if (string.Equals(item["DriverName"]?.ToString(),
                    nomeDriver, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "O driver ainda está sendo utilizado.");
                }
            }

            var script = @"
    $ErrorActionPreference = 'Stop'

    $driver = @(Get-PrinterDriver |
        Where-Object { $_.Name -eq $env:BADRAT_DRIVER })

    if ($driver.Count -ne 1) {
        throw 'Driver não identificado com segurança.'
    }

    $inf = $driver[0].InfPath

    if ([string]::IsNullOrWhiteSpace($inf)) {

    Remove-PrinterDriver -Name $driver.Name -ErrorAction Stop

    $restante = @(Get-PrinterDriver |
        Where-Object { $_.Name -eq $env:BADRAT_DRIVER })

    if ($restante.Count -gt 0) {
        throw 'Não foi possível remover o driver.'
    }

    exit 2
}

    $pacotes = @(Get-WindowsDriver -Online |
        Where-Object { $_.OriginalFileName -eq $inf })

    if ($pacotes.Count -ne 1) {
        throw 'Pacote INF não identificado com segurança.'
    }

    $pacote = $pacotes[0].Driver

    if ($pacote -notmatch '^oem\d+\.inf$') {
        throw 'Pacote INF inválido.'
    }

    Remove-PrinterDriver -Name $driver[0].Name -ErrorAction Stop

    $compartilhado = Get-PrinterDriver |
        Where-Object { $_.InfPath -eq $inf }

    if ($compartilhado) {
        throw 'Pacote compartilhado com outro driver.'
    }

    $resposta = & pnputil.exe /delete-driver $pacote 2>&1
    $codigo = $LASTEXITCODE

    if ($codigo -ne 0) {
        throw ($resposta | Out-String)
    }

    $restante = @(Get-WindowsDriver -Online |
        Where-Object { $_.Driver -eq $pacote })

    if ($restante.Count -gt 0) {
        throw ('O pacote ' + $pacote + ' permanece no Driver Store.')
    }

    exit 0
";

            var configuracao = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "powershell.exe",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            };

            configuracao.ArgumentList.Add("-NoProfile");
            configuracao.ArgumentList.Add("-NonInteractive");
            configuracao.ArgumentList.Add("-Command");
            configuracao.ArgumentList.Add(script);

            configuracao.EnvironmentVariables["BADRAT_DRIVER"] = nomeDriver;

            using var processo =
                System.Diagnostics.Process.Start(configuracao)
                ?? throw new InvalidOperationException(
                    "Falha ao iniciar o PowerShell.");

            string erro = processo.StandardError.ReadToEnd();

            processo.WaitForExit();

            if (processo.ExitCode == 2)
            {
                throw new InvalidOperationException("Driver removido do Spooler, mas não foi possível verificar o pacote INF.");
            }

            if (processo.ExitCode != 0)
            {
                if (tentarNovamente &&
                    erro.Contains("0x80070bb9",StringComparison.OrdinalIgnoreCase))
                {
                    ReiniciarSpooler();
                    RemoverDriver(nomeDriver, false);
                    return;
                }

                throw new InvalidOperationException(erro);
            }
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

            return drivers
                .Where(nome =>
                !nome.Contains("Microsoft", StringComparison.OrdinalIgnoreCase) &&
                !nome.Contains("OneNote", StringComparison.OrdinalIgnoreCase) &&
                !nome.Contains("AnyDesk", StringComparison.OrdinalIgnoreCase) &&
                !nome.Equals("Fax", StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(nome => nome)
                .ToList();
        }

        private void ReiniciarSpooler()
        {
            using var consulta = new ManagementObjectSearcher("SELECT * FROM Win32_PrintJob");

            using var trabalhos = consulta.Get();

            if (trabalhos.Count > 0)
            {
                throw new InvalidOperationException(
                    "Existem impressões pendentes.");
            }

            var configuracao = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -NonInteractive -Command \"Restart-Service -Name Spooler -ErrorAction Stop\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            };

            using var processo = System.Diagnostics.Process.Start(configuracao)
                ?? throw new InvalidOperationException("Falha ao iniciar o PowerShell.");

            string erro = processo.StandardError.ReadToEnd();

            processo.WaitForExit();

            if (processo.ExitCode != 0)
            {
                throw new InvalidOperationException(erro);
            }
        }

        public List<(string Nome, string Tipo)> ListarPortas()
        {
            var portas = new List<(string Nome, string Tipo)>();

            var configuracao = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -Command \"Get-PrinterPort | ForEach-Object { '{0}|{1}' -f $_.Name, $_.PortMonitor }\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true
            };

            using var processo = System.Diagnostics.Process.Start(configuracao)
                ?? throw new InvalidOperationException("Falha ao listar portas.");

            while (!processo.StandardOutput.EndOfStream)
            {
                var linha = processo.StandardOutput.ReadLine();
                var dados = linha?.Split('|');

                if (dados?.Length == 2)
                {
                    portas.Add((dados[0], dados[1]));
                }
            }

            processo.WaitForExit();

            if (processo.ExitCode != 0)
                throw new InvalidOperationException("Falha ao listar portas.");

            return portas.OrderBy(p => p.Nome).ToList();
        }

        public void RemoverPorta(string nomePorta)
        {
            if (ListarPortasEmUso().Contains(nomePorta))
            {
                throw new InvalidOperationException(
                    "Esta porta está sendo utilizada por uma impressora.");
            }

            if (nomePorta.StartsWith("LPT", StringComparison.OrdinalIgnoreCase) ||
                nomePorta.StartsWith("COM", StringComparison.OrdinalIgnoreCase) ||
                nomePorta.Equals("FILE:", StringComparison.OrdinalIgnoreCase) ||
                nomePorta.Equals("PORTPROMPT:", StringComparison.OrdinalIgnoreCase) ||
                nomePorta.Equals("NUL:", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Esta porta é protegida e não pode ser removida.");
            }            

            var configuracao = new System.Diagnostics.ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = "-NoProfile -NonInteractive -Command \"Remove-PrinterPort -Name $env:BADRAT_PORTA -ErrorAction Stop\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            };

            configuracao.EnvironmentVariables["BADRAT_PORTA"] = nomePorta;

            using var processo = System.Diagnostics.Process.Start(configuracao)
                ?? throw new InvalidOperationException("Falha ao iniciar o PowerShell.");

            string erro = processo.StandardError.ReadToEnd();

            processo.WaitForExit();

            if (processo.ExitCode != 0)
                throw new InvalidOperationException(erro);
        }

        public HashSet<string> ListarPortasEmUso()
        {

            var portas = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            using var consulta = new ManagementObjectSearcher("SELECT PortName FROM Win32_Printer");

            using var resultado = consulta.Get();

            foreach (ManagementObject item in resultado)
            {
                using var registro = item;

                string nome = item["PortName"]?.ToString() ?? "";

                foreach (var porta in nome.Split(','))
                {
                    if (!string.IsNullOrWhiteSpace(porta))
                        portas.Add(porta.Trim());
                }
            }

            return portas;
        }
    }
}