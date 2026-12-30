using System;
using System.Collections.Generic;
using System.Text;

namespace BadRatPrint.model
{
    internal class PrinterInfo
    {
        public string Nome { get; set; } = "";
        public string Fabricante { get; set; } = "";
        public string Porta { get; set; } = "";
        public string Driver { get; set; } = "";
        public string Status { get; set; } = "Desconhecido";
    }
}
