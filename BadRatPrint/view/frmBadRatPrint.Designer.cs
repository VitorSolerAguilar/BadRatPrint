namespace BadRatPrint
{
    partial class frmPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            pnlCabecalho = new Panel();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            txtPesquisar = new TextBox();
            btnAtualizar = new Button();
            label3 = new Label();
            label4 = new Label();
            cmbFabricante = new ComboBox();
            dgvImpressoras = new DataGridView();
            colSelecionar = new DataGridViewCheckBoxColumn();
            Impressora = new DataGridViewTextBoxColumn();
            Porta = new DataGridViewTextBoxColumn();
            Driver = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            label5 = new Label();
            btnDesinstalar = new Button();
            button2 = new Button();
            chkRemoverImpressora = new CheckBox();
            chkRemoverDriver = new CheckBox();
            dataGridView2 = new DataGridView();
            chkRemoverPorta = new CheckBox();
            btnGerenciarDrivers = new Button();
            btnGerenciarPortas = new Button();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvImpressoras).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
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
            pnlCabecalho.Size = new Size(983, 79);
            pnlCabecalho.TabIndex = 0;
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
            label2.Size = new Size(359, 19);
            label2.TabIndex = 1;
            label2.Text = "Identifique e remova impressoras instaladas no Windows.";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(119, 9);
            label1.Name = "label1";
            label1.Size = new Size(198, 19);
            label1.TabIndex = 0;
            label1.Text = "Gerenciador de impressoras";
            // 
            // txtPesquisar
            // 
            txtPesquisar.Font = new Font("Segoe UI", 10F);
            txtPesquisar.Location = new Point(30, 124);
            txtPesquisar.Name = "txtPesquisar";
            txtPesquisar.Size = new Size(350, 25);
            txtPesquisar.TabIndex = 1;
            txtPesquisar.Text = "Nome ou modelo...";
            txtPesquisar.TextChanged += txtPesquisar_TextChanged;
            txtPesquisar.KeyDown += txtPesquisar_KeyDown;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.FromArgb(226, 232, 240);
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.Image = (Image)resources.GetObject("btnAtualizar.Image");
            btnAtualizar.ImageAlign = ContentAlignment.MiddleLeft;
            btnAtualizar.Location = new Point(797, 117);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(84, 37);
            btnAtualizar.TabIndex = 3;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.TextAlign = ContentAlignment.MiddleRight;
            btnAtualizar.UseVisualStyleBackColor = false;
            btnAtualizar.Click += btnAtualizar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 101);
            label3.Name = "label3";
            label3.Size = new Size(134, 17);
            label3.TabIndex = 4;
            label3.Text = "Pesquisar impressora";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(407, 101);
            label4.Name = "label4";
            label4.Size = new Size(68, 17);
            label4.TabIndex = 5;
            label4.Text = "Fabricante";
            // 
            // cmbFabricante
            // 
            cmbFabricante.FormattingEnabled = true;
            cmbFabricante.Location = new Point(424, 124);
            cmbFabricante.Name = "cmbFabricante";
            cmbFabricante.Size = new Size(350, 25);
            cmbFabricante.TabIndex = 6;
            cmbFabricante.Text = "Todos";
            // 
            // dgvImpressoras
            // 
            dgvImpressoras.AllowUserToAddRows = false;
            dgvImpressoras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvImpressoras.BackgroundColor = Color.White;
            dgvImpressoras.BorderStyle = BorderStyle.None;
            dgvImpressoras.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvImpressoras.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvImpressoras.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvImpressoras.Columns.AddRange(new DataGridViewColumn[] { colSelecionar, Impressora, Porta, Driver, Status });
            dgvImpressoras.EnableHeadersVisualStyles = false;
            dgvImpressoras.GridColor = Color.White;
            dgvImpressoras.Location = new Point(12, 175);
            dgvImpressoras.Name = "dgvImpressoras";
            dgvImpressoras.RowHeadersVisible = false;
            dgvImpressoras.Size = new Size(959, 288);
            dgvImpressoras.TabIndex = 7;
            dgvImpressoras.CellContentClick += dgvImpressoras_CellContentClick;
            dgvImpressoras.CellValueChanged += dgvImpressoras_CellValueChanged;
            dgvImpressoras.CurrentCellDirtyStateChanged += dgvImpressoras_CurrentCellDirtyStateChanged;
            // 
            // colSelecionar
            // 
            colSelecionar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colSelecionar.HeaderText = "";
            colSelecionar.Name = "colSelecionar";
            colSelecionar.Width = 30;
            // 
            // Impressora
            // 
            Impressora.DataPropertyName = "Nome";
            Impressora.HeaderText = "Impressora";
            Impressora.Name = "Impressora";
            // 
            // Porta
            // 
            Porta.DataPropertyName = "Porta";
            Porta.HeaderText = "Porta";
            Porta.Name = "Porta";
            // 
            // Driver
            // 
            Driver.DataPropertyName = "Driver";
            Driver.HeaderText = "Driver";
            Driver.Name = "Driver";
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.HeaderText = "Status";
            Status.Name = "Status";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(30, 477);
            label5.Name = "label5";
            label5.Size = new Size(159, 17);
            label5.TabIndex = 9;
            label5.Text = "Opções de desinstalação";
            // 
            // btnDesinstalar
            // 
            btnDesinstalar.BackColor = Color.FromArgb(220, 38, 38);
            btnDesinstalar.Enabled = false;
            btnDesinstalar.FlatAppearance.BorderSize = 0;
            btnDesinstalar.FlatStyle = FlatStyle.Flat;
            btnDesinstalar.ForeColor = Color.White;
            btnDesinstalar.Image = (Image)resources.GetObject("btnDesinstalar.Image");
            btnDesinstalar.ImageAlign = ContentAlignment.MiddleLeft;
            btnDesinstalar.Location = new Point(12, 597);
            btnDesinstalar.Margin = new Padding(0);
            btnDesinstalar.Name = "btnDesinstalar";
            btnDesinstalar.Size = new Size(180, 53);
            btnDesinstalar.TabIndex = 11;
            btnDesinstalar.Text = "Desinstalar selecionadas";
            btnDesinstalar.TextAlign = ContentAlignment.MiddleRight;
            btnDesinstalar.UseVisualStyleBackColor = false;
            btnDesinstalar.Click += btnDesinstalar_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.White;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(896, 597);
            button2.Margin = new Padding(0);
            button2.Name = "button2";
            button2.Size = new Size(75, 53);
            button2.TabIndex = 12;
            button2.Text = "Fechar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // chkRemoverImpressora
            // 
            chkRemoverImpressora.AutoSize = true;
            chkRemoverImpressora.BackColor = Color.White;
            chkRemoverImpressora.Location = new Point(58, 497);
            chkRemoverImpressora.Name = "chkRemoverImpressora";
            chkRemoverImpressora.Size = new Size(222, 21);
            chkRemoverImpressora.TabIndex = 13;
            chkRemoverImpressora.Text = "Remover impressora selecionada";
            chkRemoverImpressora.UseVisualStyleBackColor = false;
            // 
            // chkRemoverDriver
            // 
            chkRemoverDriver.AutoSize = true;
            chkRemoverDriver.BackColor = Color.White;
            chkRemoverDriver.Location = new Point(58, 524);
            chkRemoverDriver.Name = "chkRemoverDriver";
            chkRemoverDriver.Size = new Size(252, 21);
            chkRemoverDriver.TabIndex = 14;
            chkRemoverDriver.Text = "Remover driver, se não estiver em uso";
            chkRemoverDriver.UseVisualStyleBackColor = false;
            // 
            // dataGridView2
            // 
            dataGridView2.BackgroundColor = Color.White;
            dataGridView2.BorderStyle = BorderStyle.None;
            dataGridView2.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(12, 469);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(959, 113);
            dataGridView2.TabIndex = 8;
            // 
            // chkRemoverPorta
            // 
            chkRemoverPorta.AutoSize = true;
            chkRemoverPorta.BackColor = Color.White;
            chkRemoverPorta.Location = new Point(58, 551);
            chkRemoverPorta.Name = "chkRemoverPorta";
            chkRemoverPorta.Size = new Size(250, 21);
            chkRemoverPorta.TabIndex = 15;
            chkRemoverPorta.Text = "Remover porta, se não estiver em uso";
            chkRemoverPorta.UseVisualStyleBackColor = false;
            // 
            // btnGerenciarDrivers
            // 
            btnGerenciarDrivers.BackColor = Color.FromArgb(23, 42, 67);
            btnGerenciarDrivers.FlatAppearance.BorderSize = 0;
            btnGerenciarDrivers.FlatStyle = FlatStyle.Flat;
            btnGerenciarDrivers.ForeColor = Color.White;
            btnGerenciarDrivers.Image = (Image)resources.GetObject("btnGerenciarDrivers.Image");
            btnGerenciarDrivers.ImageAlign = ContentAlignment.MiddleLeft;
            btnGerenciarDrivers.Location = new Point(200, 597);
            btnGerenciarDrivers.Margin = new Padding(0);
            btnGerenciarDrivers.Name = "btnGerenciarDrivers";
            btnGerenciarDrivers.Size = new Size(155, 53);
            btnGerenciarDrivers.TabIndex = 16;
            btnGerenciarDrivers.Text = "Gerenciar drivers";
            btnGerenciarDrivers.TextAlign = ContentAlignment.MiddleRight;
            btnGerenciarDrivers.UseVisualStyleBackColor = false;
            btnGerenciarDrivers.Click += btnGerenciarDrivers_Click;
            // 
            // btnGerenciarPortas
            // 
            btnGerenciarPortas.BackColor = Color.FromArgb(23, 42, 67);
            btnGerenciarPortas.FlatAppearance.BorderSize = 0;
            btnGerenciarPortas.FlatStyle = FlatStyle.Flat;
            btnGerenciarPortas.ForeColor = Color.White;
            btnGerenciarPortas.Image = (Image)resources.GetObject("btnGerenciarPortas.Image");
            btnGerenciarPortas.ImageAlign = ContentAlignment.MiddleLeft;
            btnGerenciarPortas.Location = new Point(364, 597);
            btnGerenciarPortas.Margin = new Padding(0);
            btnGerenciarPortas.Name = "btnGerenciarPortas";
            btnGerenciarPortas.Size = new Size(155, 53);
            btnGerenciarPortas.TabIndex = 17;
            btnGerenciarPortas.Text = "Gerenciar Portas";
            btnGerenciarPortas.TextAlign = ContentAlignment.MiddleRight;
            btnGerenciarPortas.UseVisualStyleBackColor = false;
            btnGerenciarPortas.Click += btnGerenciarPortas_Click;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(983, 677);
            Controls.Add(btnGerenciarPortas);
            Controls.Add(btnGerenciarDrivers);
            Controls.Add(chkRemoverPorta);
            Controls.Add(chkRemoverDriver);
            Controls.Add(chkRemoverImpressora);
            Controls.Add(button2);
            Controls.Add(btnDesinstalar);
            Controls.Add(label5);
            Controls.Add(dataGridView2);
            Controls.Add(dgvImpressoras);
            Controls.Add(cmbFabricante);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnAtualizar);
            Controls.Add(txtPesquisar);
            Controls.Add(pnlCabecalho);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimumSize = new Size(850, 675);
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bad Rat Print";
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvImpressoras).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlCabecalho;
        private Label label1;
        private Label label2;
        private TextBox txtPesquisar;
        private Button btnAtualizar;
        private Label label3;
        private Label label4;
        private ComboBox cmbFabricante;
        private DataGridView dgvImpressoras;
        private Label label5;
        private CheckedListBox checkedListBox1;
        private Button btnDesinstalar;
        private Button button2;
        private PictureBox pictureBox1;
        private DataGridViewCheckBoxColumn colSelecionar;
        private DataGridViewTextBoxColumn Impressora;
        private DataGridViewTextBoxColumn Porta;
        private DataGridViewTextBoxColumn Driver;
        private DataGridViewTextBoxColumn Status;
        private CheckBox chkRemoverImpressora;
        private CheckBox chkRemoverDriver;
        private DataGridView dataGridView2;
        private CheckBox chkRemoverPorta;
        private Button btnGerenciarDrivers;
        private Button btnGerenciarPortas;
    }
}
