namespace BadRatPrint.view
{
    partial class frmDrivers
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDrivers));
            pnlCabecalho = new Panel();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            dgvDrivers = new DataGridView();
            colSelecionar = new DataGridViewCheckBoxColumn();
            colDriver = new DataGridViewTextBoxColumn();
            btnAtualizar = new Button();
            btnRemoverDriver = new Button();
            btnFechar = new Button();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDrivers).BeginInit();
            SuspendLayout();
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.BackColor = Color.FromArgb(23, 42, 67);
            pnlCabecalho.Controls.Add(pictureBox1);
            pnlCabecalho.Controls.Add(label2);
            pnlCabecalho.Controls.Add(label1);
            pnlCabecalho.Location = new Point(0, 0);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(800, 79);
            pnlCabecalho.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 50);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.White;
            label2.Location = new Point(137, 39);
            label2.Name = "label2";
            label2.Size = new Size(328, 19);
            label2.TabIndex = 1;
            label2.Text = "Identifique e remova drivers instalados no Windows.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(119, 9);
            label1.Name = "label1";
            label1.Size = new Size(165, 19);
            label1.TabIndex = 0;
            label1.Text = "Gerenciador de Drivers";
            // 
            // dgvDrivers
            // 
            dgvDrivers.AllowUserToAddRows = false;
            dgvDrivers.BackgroundColor = Color.White;
            dgvDrivers.BorderStyle = BorderStyle.None;
            dgvDrivers.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvDrivers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvDrivers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDrivers.Columns.AddRange(new DataGridViewColumn[] { colSelecionar, colDriver });
            dgvDrivers.EnableHeadersVisualStyles = false;
            dgvDrivers.Location = new Point(12, 85);
            dgvDrivers.Name = "dgvDrivers";
            dgvDrivers.Size = new Size(760, 305);
            dgvDrivers.TabIndex = 2;
            // 
            // colSelecionar
            // 
            colSelecionar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colSelecionar.HeaderText = "";
            colSelecionar.Name = "colSelecionar";
            colSelecionar.Resizable = DataGridViewTriState.True;
            colSelecionar.SortMode = DataGridViewColumnSortMode.Automatic;
            colSelecionar.Width = 40;
            // 
            // colDriver
            // 
            colDriver.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDriver.HeaderText = "Driver";
            colDriver.Name = "colDriver";
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.White;
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.Image = (Image)resources.GetObject("btnAtualizar.Image");
            btnAtualizar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAtualizar.Location = new Point(12, 396);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(180, 53);
            btnAtualizar.TabIndex = 3;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // btnRemoverDriver
            // 
            btnRemoverDriver.BackColor = Color.FromArgb(220, 38, 38);
            btnRemoverDriver.FlatStyle = FlatStyle.Flat;
            btnRemoverDriver.ForeColor = Color.White;
            btnRemoverDriver.Image = (Image)resources.GetObject("btnRemoverDriver.Image");
            btnRemoverDriver.ImageAlign = ContentAlignment.MiddleLeft;
            btnRemoverDriver.Location = new Point(285, 396);
            btnRemoverDriver.Name = "btnRemoverDriver";
            btnRemoverDriver.Size = new Size(180, 53);
            btnRemoverDriver.TabIndex = 4;
            btnRemoverDriver.Text = "Remover driver";
            btnRemoverDriver.UseVisualStyleBackColor = false;
            btnRemoverDriver.Click += btnRemoverDriver_Click;
            // 
            // btnFechar
            // 
            btnFechar.BackColor = Color.White;
            btnFechar.FlatStyle = FlatStyle.Flat;
            btnFechar.ForeColor = SystemColors.ControlText;
            btnFechar.Location = new Point(592, 396);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(180, 53);
            btnFechar.TabIndex = 5;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = false;
            btnFechar.Click += btnFechar_Click;
            // 
            // frmDrivers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(btnFechar);
            Controls.Add(btnRemoverDriver);
            Controls.Add(btnAtualizar);
            Controls.Add(dgvDrivers);
            Controls.Add(pnlCabecalho);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmDrivers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bad Rat Print";
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDrivers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
        private DataGridView dgvDrivers;
        private Button btnAtualizar;
        private Button btnRemoverDriver;
        private Button btnFechar;
        private DataGridViewCheckBoxColumn colSelecionar;
        private DataGridViewTextBoxColumn colDriver;
    }
}