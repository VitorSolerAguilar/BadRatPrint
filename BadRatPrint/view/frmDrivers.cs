using BadRatPrint.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BadRatPrint.view
{
    public partial class frmDrivers : Form
    {
        private readonly PrinterViewModel printerViewModel = new();

        public frmDrivers()
        {
            InitializeComponent();
            CarregarDrivers();
        }

        private void CarregarDrivers()
        {
            dgvDrivers.Rows.Clear();

            var drivers = printerViewModel.ListarDrivers();

            foreach (var driver in drivers)
            {
                dgvDrivers.Rows.Add(false, driver);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarDrivers();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnRemoverDriver_Click(object sender, EventArgs e)
        {
            dgvDrivers.EndEdit();

            var selecionados = dgvDrivers.Rows.Cast<DataGridViewRow>().Where(linha => linha.Cells["colSelecionar"].Value is true)
                .Select(linha => linha.Cells["colDriver"].Value.ToString()).ToList();

            if (selecionados.Count == 0)
            {
                MessageBox.Show("Selecione pelo menos um driver.");
                return;
            }

            var confirmacao = MessageBox.Show(
                "Deseja remover os drivers selecionados?\n\n" +string.Join("\n", selecionados),"Confirmar remoção",MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2);

            if (confirmacao != DialogResult.Yes)
                return;

            foreach (var driver in selecionados)
            {
                try
                {
                    printerViewModel.RemoverDriver(driver);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{driver}: {ex.Message}","Erro na remoção",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
            }

            CarregarDrivers();
        }
    }
}
