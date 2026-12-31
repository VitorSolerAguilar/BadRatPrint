namespace BadRatPrint.view
{
    partial class frmPortas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPortas));
            dgvPortas = new DataGridView();
            colSelecionar = new DataGridViewCheckBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colPorta = new DataGridViewTextBoxColumn();
            colTipo = new DataGridViewTextBoxColumn();
            pnlCabecalho = new Panel();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            btnFechar = new Button();
            btnRemoverPorta = new Button();
            btnAtualizar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPortas).BeginInit();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dgvPortas
            // 
            dgvPortas.AllowUserToAddRows = false;
            dgvPortas.BackgroundColor = Color.White;
            dgvPortas.BorderStyle = BorderStyle.None;
            dgvPortas.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvPortas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvPortas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPortas.Columns.AddRange(new DataGridViewColumn[] { colSelecionar, colStatus, colPorta, colTipo });
            dgvPortas.EnableHeadersVisualStyles = false;
            dgvPortas.Location = new Point(12, 86);
            dgvPortas.Name = "dgvPortas";
            dgvPortas.RowHeadersVisible = false;
            dgvPortas.Size = new Size(760, 305);
            dgvPortas.TabIndex = 7;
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
            // colStatus
            // 
            colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            // 
            // colPorta
            // 
            colPorta.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPorta.HeaderText = "Portas";
            colPorta.Name = "colPorta";
            // 
            // colTipo
            // 
            colTipo.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTipo.HeaderText = "Tipo";
            colTipo.Name = "colTipo";
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.BackColor = Color.FromArgb(23, 42, 67);
            pnlCabecalho.Controls.Add(pictureBox1);
            pnlCabecalho.Controls.Add(label2);
            pnlCabecalho.Controls.Add(label1);
            pnlCabecalho.Location = new Point(0, 1);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(800, 79);
            pnlCabecalho.TabIndex = 6;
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
            label2.Size = new Size(261, 19);
            label2.TabIndex = 1;
            label2.Text = "Identifique e remova portas no Windows.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(119, 9);
            label1.Name = "label1";
            label1.Size = new Size(160, 19);
            label1.TabIndex = 0;
            label1.Text = "Gerenciador de portas";
            // 
            // btnFechar
            // 
            btnFechar.BackColor = Color.White;
            btnFechar.FlatStyle = FlatStyle.Flat;
            btnFechar.ForeColor = SystemColors.ControlText;
            btnFechar.Location = new Point(592, 397);
            btnFechar.Name = "btnFechar";
            btnFechar.Size = new Size(180, 53);
            btnFechar.TabIndex = 10;
            btnFechar.Text = "Fechar";
            btnFechar.UseVisualStyleBackColor = false;
            btnFechar.Click += btnFechar_Click;
            // 
            // btnRemoverPorta
            // 
            btnRemoverPorta.BackColor = Color.FromArgb(220, 38, 38);
            btnRemoverPorta.FlatStyle = FlatStyle.Flat;
            btnRemoverPorta.ForeColor = Color.White;
            btnRemoverPorta.Image = (Image)resources.GetObject("btnRemoverPorta.Image");
            btnRemoverPorta.ImageAlign = ContentAlignment.MiddleLeft;
            btnRemoverPorta.Location = new Point(285, 397);
            btnRemoverPorta.Name = "btnRemoverPorta";
            btnRemoverPorta.Size = new Size(180, 53);
            btnRemoverPorta.TabIndex = 9;
            btnRemoverPorta.Text = "Remover porta";
            btnRemoverPorta.UseVisualStyleBackColor = false;
            btnRemoverPorta.Click += btnRemoverPorta_Click_1;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.White;
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.Image = (Image)resources.GetObject("btnAtualizar.Image");
            btnAtualizar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAtualizar.Location = new Point(12, 397);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(180, 53);
            btnAtualizar.TabIndex = 8;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // frmPortas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(dgvPortas);
            Controls.Add(pnlCabecalho);
            Controls.Add(btnFechar);
            Controls.Add(btnRemoverPorta);
            Controls.Add(btnAtualizar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmPortas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bad Rat Print";
            ((System.ComponentModel.ISupportInitialize)dgvPortas).EndInit();
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvPortas;
        private Panel pnlCabecalho;
        private PictureBox pictureBox1;
        private Label label2;
        private Label label1;
        private Button btnFechar;
        private Button btnRemoverPorta;
        private Button btnAtualizar;
        private DataGridViewCheckBoxColumn colSelecionar;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colPorta;
        private DataGridViewTextBoxColumn colTipo;
    }
}