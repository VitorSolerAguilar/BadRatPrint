using BadRatPrint.ViewModels;

namespace BadRatPrint
{
    public partial class frmPrincipal : Form
    {
        private readonly PrinterViewModel printerViewModel = new();

        public frmPrincipal()
        {
            InitializeComponent();

            dgvImpressoras.AutoGenerateColumns = false;
            dgvImpressoras.DataSource = printerViewModel.Impressoras;

            printerViewModel.CarregarImpressoras();
        }

        private void dgvImpressoras_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}