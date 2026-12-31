using BadRatPrint.model;
using BadRatPrint.Services;
using System.ComponentModel;

namespace BadRatPrint.ViewModels
{
    internal class PrinterViewModel
    {
        private readonly PrinterService printerService = new();
        private List<PrinterInfo> todasImpressoras = new();
        private string pesquisa = "";


        public BindingList<PrinterInfo> Impressoras { get; } = new();




        public void CarregarImpressoras()
        {
            todasImpressoras = printerService.ListarImpressoras();
            PesquisarImpressoras(pesquisa);
        }

        public void PesquisarImpressoras(string texto)
        {
            pesquisa = texto.Trim();

            Impressoras.Clear();

            foreach (var impressora in todasImpressoras)
            {
                if (impressora.Nome.Contains(pesquisa,
                    StringComparison.OrdinalIgnoreCase))
                {
                    Impressoras.Add(impressora);
                }
            }
        }

        public void RemoverImpressora(PrinterInfo impressora)
        {
            printerService.RemoverImpressora(impressora.Nome);

            CarregarImpressoras();
        }

        public void RemoverDriver(string nomeDriver)
        {
            printerService.RemoverDriver(nomeDriver);
            CarregarImpressoras();
        }

        public List<string> ListarDrivers()
        {
            return printerService.ListarDrivers();
        }

        public List<(string Nome, string Tipo)> ListarPortas()
        {
            return printerService.ListarPortas();
        }

        public void RemoverPorta(string nomePorta)
        {
            printerService.RemoverPorta(nomePorta);
        }

        public HashSet<string> ListarPortasEmUso()
        {
            return printerService.ListarPortasEmUso();
        }
    }
}