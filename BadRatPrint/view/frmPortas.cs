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
    public partial class frmPortas : Form
    {
        private readonly PrinterViewModel printerViewModel = new();

        public frmPortas()
        {
            InitializeComponent();
            CarregarPortas();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CarregarPortas()
        {
            dgvPortas.Rows.Clear();

            var portas = printerViewModel.ListarPortas();
            var portasEmUso = printerViewModel.ListarPortasEmUso();

            foreach (var porta in portas)
            {
                bool emUso = portasEmUso.Contains(porta.Nome);

                int indice = dgvPortas.Rows.Add();
                var linha = dgvPortas.Rows[indice];

                linha.Cells["colSelecionar"].Value = false;
                linha.Cells["colPorta"].Value = porta.Nome;
                linha.Cells["colTipo"].Value = porta.Tipo;
                linha.Cells["colStatus"].Value =
                    emUso ? "Em uso" : "Disponível";

                linha.Cells["colTipo"].Style.ForeColor =
                    emUso ? Color.Red : Color.Green;
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarPortas();
        }

        private void btnRemoverPorta_Click(object sender, EventArgs e)
        {
            dgvPortas.EndEdit();

            var selecionadas = dgvPortas.Rows
                .Cast<DataGridViewRow>()
                .Where(linha => linha.Cells["colSelecionar"].Value is true)
                .Select(linha => linha.Cells["colPorta"].Value.ToString())
                .ToList();

            if (selecionadas.Count == 0)
            {
                MessageBox.Show("Selecione pelo menos uma porta.");
                return;
            }

            var confirmacao = MessageBox.Show(
                "Deseja remover as portas selecionadas?",
                "Confirmar remoção",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmacao != DialogResult.Yes)
                return;

            foreach (var porta in selecionadas)
            {
                try
                {
                    printerViewModel.RemoverPorta(porta);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{porta}: {ex.Message}");
                }
            }

            CarregarPortas();
        }

        private void btnRemoverPorta_Click_1(object sender, EventArgs e)
        {
            dgvPortas.EndEdit();

            var selecionadas = dgvPortas.Rows
                .Cast<DataGridViewRow>()
                .Where(linha => linha.Cells["colSelecionar"].Value is true)
                .Select(linha => linha.Cells["colPorta"].Value.ToString())
                .ToList();

            if (selecionadas.Count == 0)
            {
                MessageBox.Show("Selecione pelo menos uma porta.");
                return;
            }

            var confirmacao = MessageBox.Show(
                "Deseja remover as portas selecionadas?",
                "Confirmar remoção",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirmacao != DialogResult.Yes)
                return;

            foreach (var porta in selecionadas)
            {
                try
                {
                    printerViewModel.RemoverPorta(porta);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{porta}: {ex.Message}");
                }
            }

            CarregarPortas();
        }
    }
}
