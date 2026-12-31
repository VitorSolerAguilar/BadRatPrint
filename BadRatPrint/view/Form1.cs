using BadRatPrint.model;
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
            var selecionadas = dgvImpressoras.Rows.Cast<DataGridViewRow>().Where(linha => linha.Cells["colSelecionar"].Value is true)
                .Select(linha => (PrinterInfo)linha.DataBoundItem).ToList();

            if (selecionadas.Count == 0)
                return;

            if (!chkRemoverImpressora.Checked)
            {
                MessageBox.Show("Marque a opção de remover impressora.");
                return;
            }

            string nomes = string.Join("\n", selecionadas.Select(impressora => impressora.Nome));

            var confirmacao = MessageBox.Show($"Deseja remover as seguintes impressoras?\n\n{nomes}", "Confirmar desinstalação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (confirmacao != DialogResult.Yes)
                return;

            try
            {
                foreach (var impressora in selecionadas)
                {
                    printerViewModel.RemoverImpressora(impressora);
                }

                MessageBox.Show("Impressoras removidas com sucesso!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erro na desinstalação",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnDesinstalar.Enabled = false;
            }
        }


    }
}