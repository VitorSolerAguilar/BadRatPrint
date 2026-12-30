using BadRatPrint.model;
using BadRatPrint.Services;
using System.ComponentModel;

namespace BadRatPrint.ViewModels
{
    internal class PrinterViewModel
    {
        private readonly PrinterService printerService = new();

        public BindingList<PrinterInfo> Impressoras { get; } = new();

        public void CarregarImpressoras()
        {
            Impressoras.Clear();

            foreach (var impressora in printerService.ListarImpressoras())
            {
                Impressoras.Add(impressora);
            }
        }
    }
}