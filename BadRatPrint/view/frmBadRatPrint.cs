using BadRatPrint.model;
using BadRatPrint.view;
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

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            printerViewModel.CarregarImpressoras();
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            printerViewModel.PesquisarImpressoras(txtPesquisar.Text);
        }

        private void txtPesquisar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvImpressoras_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvImpressoras.IsCurrentCellDirty)
            {
                dgvImpressoras.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvImpressoras_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            btnDesinstalar.Enabled = dgvImpressoras.Rows.Cast<DataGridViewRow>().Any(linha => linha.Cells["colSelecionar"].Value is true);
        }

        private void btnDesinstalar_Click(object sender, EventArgs e)
        {
            dgvImpressoras.EndEdit();

            var selecionadas = dgvImpressoras.Rows
                .Cast<DataGridViewRow>()
                .Where(linha => linha.Cells["colSelecionar"].Value is true)
                .Select(linha => (PrinterInfo)linha.DataBoundItem)
                .ToList();

            if (selecionadas.Count == 0)
                return;

            if (!chkRemoverImpressora.Checked &&
                !chkRemoverDriver.Checked &&
                !chkRemoverPorta.Checked)
            {
                MessageBox.Show("Selecione uma opção de desinstalação.");
                return;
            }

            var drivers = selecionadas
                .Select(i => i.Driver)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var portas = selecionadas
                .SelectMany(i => i.Porta.Split(','))
                .Select(p => p.Trim())
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var confirmacao = MessageBox.Show(
                "Deseja executar as opções de desinstalação marcadas?",
                "Confirmar desinstalação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmacao != DialogResult.Yes)
                return;

            try
            {
                if (chkRemoverImpressora.Checked)
                {
                    foreach (var impressora in selecionadas)
                        printerViewModel.RemoverImpressora(impressora);
                }

                if (chkRemoverDriver.Checked)
                {
                    foreach (var driver in drivers)
                        printerViewModel.RemoverDriver(driver);
                }

                if (chkRemoverPorta.Checked)
                {
                    foreach (var porta in portas)
                        printerViewModel.RemoverPorta(porta);
                }

                MessageBox.Show("Desinstalação concluída com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Operação interrompida. Algumas remoções podem ter sido concluídas.\n\n" + ex.Message,
                    "Erro na desinstalação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                printerViewModel.CarregarImpressoras();
                btnDesinstalar.Enabled = false;
            }
        }

        private void btnGerenciarDrivers_Click(object sender, EventArgs e)
        {
            using var formulario = new frmDrivers();
            formulario.ShowDialog();
        }

        private void btnGerenciarPortas_Click(object sender, EventArgs e)
        {
            using var formulario = new frmPortas();
            formulario.ShowDialog();
        }
    }
}