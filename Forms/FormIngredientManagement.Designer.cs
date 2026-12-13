namespace RestaurantMenu
{
    partial class FormIngredientManagement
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabIngredients = new System.Windows.Forms.TabPage();
            this.numPricePerKilogram = new System.Windows.Forms.NumericUpDown();
            this.lblPricePerKilogram = new System.Windows.Forms.Label();
            this.btnDeleteIngredient = new System.Windows.Forms.Button();
            this.btnAddIngredient = new System.Windows.Forms.Button();
            this.dgvIngredients = new System.Windows.Forms.DataGridView();
            this.colIngredientId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIngredientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIngredientPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSearchIngredients = new System.Windows.Forms.TextBox();
            this.lblSearchIngredients = new System.Windows.Forms.Label();
            this.tabStock = new System.Windows.Forms.TabPage();
            this.grpStockOperation = new System.Windows.Forms.GroupBox();
            this.btnStockOut = new System.Windows.Forms.Button();
            this.btnStockIn = new System.Windows.Forms.Button();
            this.numStockQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblStockQuantity = new System.Windows.Forms.Label();
            this.cmbStockIngredient = new System.Windows.Forms.ComboBox();
            this.lblStockIngredient = new System.Windows.Forms.Label();
            this.dgvStock = new System.Windows.Forms.DataGridView();
            this.colStockIngredient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStockQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.dgvHistory = new System.Windows.Forms.DataGridView();
            this.colHistoryDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistoryIngredient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistoryType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHistoryQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtIngredientName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.tabControlMain.SuspendLayout();
            this.tabIngredients.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPricePerKilogram)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIngredients)).BeginInit();
            this.tabStock.SuspendLayout();
            this.grpStockOperation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).BeginInit();
            this.tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Brown;
            this.btnClose.Location = new System.Drawing.Point(935, 691);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(281, 59);
            this.btnClose.TabIndex = 38;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabIngredients);
            this.tabControlMain.Controls.Add(this.tabStock);
            this.tabControlMain.Controls.Add(this.tabHistory);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(1078, 644);
            this.tabControlMain.TabIndex = 39;
            // 
            // tabIngredients
            // 
            this.tabIngredients.BackColor = System.Drawing.Color.PeachPuff;
            this.tabIngredients.Controls.Add(this.txtIngredientName);
            this.tabIngredients.Controls.Add(this.lblName);
            this.tabIngredients.Controls.Add(this.numPricePerKilogram);
            this.tabIngredients.Controls.Add(this.lblPricePerKilogram);
            this.tabIngredients.Controls.Add(this.btnDeleteIngredient);
            this.tabIngredients.Controls.Add(this.btnAddIngredient);
            this.tabIngredients.Controls.Add(this.dgvIngredients);
            this.tabIngredients.Controls.Add(this.txtSearchIngredients);
            this.tabIngredients.Controls.Add(this.lblSearchIngredients);
            this.tabIngredients.Location = new System.Drawing.Point(4, 36);
            this.tabIngredients.Name = "tabIngredients";
            this.tabIngredients.Padding = new System.Windows.Forms.Padding(3);
            this.tabIngredients.Size = new System.Drawing.Size(1070, 604);
            this.tabIngredients.TabIndex = 0;
            this.tabIngredients.Text = "Ингредиенты";
            // 
            // numPricePerKilogram
            // 
            this.numPricePerKilogram.BackColor = System.Drawing.Color.Maroon;
            this.numPricePerKilogram.DecimalPlaces = 1;
            this.numPricePerKilogram.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numPricePerKilogram.ForeColor = System.Drawing.Color.LemonChiffon;
            this.numPricePerKilogram.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numPricePerKilogram.Location = new System.Drawing.Point(206, 444);
            this.numPricePerKilogram.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPricePerKilogram.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numPricePerKilogram.Name = "numPricePerKilogram";
            this.numPricePerKilogram.Size = new System.Drawing.Size(164, 41);
            this.numPricePerKilogram.TabIndex = 51;
            this.numPricePerKilogram.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            // 
            // lblPricePerKilogram
            // 
            this.lblPricePerKilogram.AutoSize = true;
            this.lblPricePerKilogram.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPricePerKilogram.ForeColor = System.Drawing.Color.Maroon;
            this.lblPricePerKilogram.Location = new System.Drawing.Point(17, 449);
            this.lblPricePerKilogram.Name = "lblPricePerKilogram";
            this.lblPricePerKilogram.Size = new System.Drawing.Size(130, 36);
            this.lblPricePerKilogram.TabIndex = 50;
            this.lblPricePerKilogram.Text = "Цена за кг";
            // 
            // btnDeleteIngredient
            // 
            this.btnDeleteIngredient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.btnDeleteIngredient.FlatAppearance.BorderSize = 0;
            this.btnDeleteIngredient.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnDeleteIngredient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.btnDeleteIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteIngredient.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteIngredient.ForeColor = System.Drawing.Color.Brown;
            this.btnDeleteIngredient.Location = new System.Drawing.Point(233, 537);
            this.btnDeleteIngredient.Name = "btnDeleteIngredient";
            this.btnDeleteIngredient.Size = new System.Drawing.Size(210, 59);
            this.btnDeleteIngredient.TabIndex = 49;
            this.btnDeleteIngredient.Text = "Удалить";
            this.btnDeleteIngredient.UseVisualStyleBackColor = false;
            this.btnDeleteIngredient.Click += new System.EventHandler(this.btnDeleteIngredient_Click);
            // 
            // btnAddIngredient
            // 
            this.btnAddIngredient.BackColor = System.Drawing.Color.Brown;
            this.btnAddIngredient.FlatAppearance.BorderSize = 0;
            this.btnAddIngredient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnAddIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddIngredient.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddIngredient.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnAddIngredient.Location = new System.Drawing.Point(6, 537);
            this.btnAddIngredient.Name = "btnAddIngredient";
            this.btnAddIngredient.Size = new System.Drawing.Size(210, 59);
            this.btnAddIngredient.TabIndex = 48;
            this.btnAddIngredient.Text = "Добавить";
            this.btnAddIngredient.UseVisualStyleBackColor = false;
            this.btnAddIngredient.Click += new System.EventHandler(this.btnAddIngredient_Click);
            // 
            // dgvIngredients
            // 
            this.dgvIngredients.AllowUserToAddRows = false;
            this.dgvIngredients.AllowUserToDeleteRows = false;
            this.dgvIngredients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIngredients.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvIngredients.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvIngredients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIngredients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colIngredientId,
            this.colIngredientName,
            this.colIngredientPrice});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvIngredients.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvIngredients.Location = new System.Drawing.Point(449, 20);
            this.dgvIngredients.MultiSelect = false;
            this.dgvIngredients.Name = "dgvIngredients";
            this.dgvIngredients.RowHeadersVisible = false;
            this.dgvIngredients.RowHeadersWidth = 62;
            this.dgvIngredients.RowTemplate.Height = 28;
            this.dgvIngredients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIngredients.Size = new System.Drawing.Size(618, 576);
            this.dgvIngredients.TabIndex = 47;
            this.dgvIngredients.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvIngredients_CellValueChanged);
            this.dgvIngredients.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvIngredients_CurrentCellDirtyStateChanged);
            // 
            // colIngredientId
            // 
            this.colIngredientId.HeaderText = "ID";
            this.colIngredientId.MinimumWidth = 8;
            this.colIngredientId.Name = "colIngredientId";
            this.colIngredientId.ReadOnly = true;
            // 
            // colIngredientName
            // 
            this.colIngredientName.HeaderText = "Название";
            this.colIngredientName.MinimumWidth = 8;
            this.colIngredientName.Name = "colIngredientName";
            // 
            // colIngredientPrice
            // 
            this.colIngredientPrice.HeaderText = "Цена за кг";
            this.colIngredientPrice.MinimumWidth = 8;
            this.colIngredientPrice.Name = "colIngredientPrice";
            // 
            // txtSearchIngredients
            // 
            this.txtSearchIngredients.BackColor = System.Drawing.Color.Maroon;
            this.txtSearchIngredients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchIngredients.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchIngredients.ForeColor = System.Drawing.Color.PeachPuff;
            this.txtSearchIngredients.Location = new System.Drawing.Point(104, 41);
            this.txtSearchIngredients.Name = "txtSearchIngredients";
            this.txtSearchIngredients.Size = new System.Drawing.Size(339, 41);
            this.txtSearchIngredients.TabIndex = 46;
            this.txtSearchIngredients.TextChanged += new System.EventHandler(this.txtSearchIngredients_TextChanged);
            // 
            // lblSearchIngredients
            // 
            this.lblSearchIngredients.AutoSize = true;
            this.lblSearchIngredients.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchIngredients.ForeColor = System.Drawing.Color.Maroon;
            this.lblSearchIngredients.Location = new System.Drawing.Point(18, 41);
            this.lblSearchIngredients.Name = "lblSearchIngredients";
            this.lblSearchIngredients.Size = new System.Drawing.Size(80, 36);
            this.lblSearchIngredients.TabIndex = 45;
            this.lblSearchIngredients.Text = "Поиск";
            // 
            // tabStock
            // 
            this.tabStock.BackColor = System.Drawing.Color.Brown;
            this.tabStock.Controls.Add(this.grpStockOperation);
            this.tabStock.Controls.Add(this.dgvStock);
            this.tabStock.Location = new System.Drawing.Point(4, 36);
            this.tabStock.Name = "tabStock";
            this.tabStock.Padding = new System.Windows.Forms.Padding(3);
            this.tabStock.Size = new System.Drawing.Size(1070, 604);
            this.tabStock.TabIndex = 1;
            this.tabStock.Text = "Склад";
            // 
            // grpStockOperation
            // 
            this.grpStockOperation.Controls.Add(this.btnStockOut);
            this.grpStockOperation.Controls.Add(this.btnStockIn);
            this.grpStockOperation.Controls.Add(this.numStockQuantity);
            this.grpStockOperation.Controls.Add(this.lblStockQuantity);
            this.grpStockOperation.Controls.Add(this.cmbStockIngredient);
            this.grpStockOperation.Controls.Add(this.lblStockIngredient);
            this.grpStockOperation.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpStockOperation.ForeColor = System.Drawing.Color.LemonChiffon;
            this.grpStockOperation.Location = new System.Drawing.Point(18, 21);
            this.grpStockOperation.Name = "grpStockOperation";
            this.grpStockOperation.Size = new System.Drawing.Size(515, 324);
            this.grpStockOperation.TabIndex = 49;
            this.grpStockOperation.TabStop = false;
            this.grpStockOperation.Text = "Складская операция";
            // 
            // btnStockOut
            // 
            this.btnStockOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.btnStockOut.FlatAppearance.BorderSize = 0;
            this.btnStockOut.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnStockOut.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.btnStockOut.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockOut.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStockOut.ForeColor = System.Drawing.Color.Brown;
            this.btnStockOut.Location = new System.Drawing.Point(266, 248);
            this.btnStockOut.Name = "btnStockOut";
            this.btnStockOut.Size = new System.Drawing.Size(243, 59);
            this.btnStockOut.TabIndex = 51;
            this.btnStockOut.Text = "Списание";
            this.btnStockOut.UseVisualStyleBackColor = false;
            this.btnStockOut.Click += new System.EventHandler(this.btnStockOut_Click);
            // 
            // btnStockIn
            // 
            this.btnStockIn.BackColor = System.Drawing.Color.Maroon;
            this.btnStockIn.FlatAppearance.BorderSize = 0;
            this.btnStockIn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnStockIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockIn.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStockIn.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnStockIn.Location = new System.Drawing.Point(6, 248);
            this.btnStockIn.Name = "btnStockIn";
            this.btnStockIn.Size = new System.Drawing.Size(243, 59);
            this.btnStockIn.TabIndex = 49;
            this.btnStockIn.Text = "Поступление";
            this.btnStockIn.UseVisualStyleBackColor = false;
            this.btnStockIn.Click += new System.EventHandler(this.btnStockIn_Click);
            // 
            // numStockQuantity
            // 
            this.numStockQuantity.BackColor = System.Drawing.Color.LemonChiffon;
            this.numStockQuantity.DecimalPlaces = 1;
            this.numStockQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.numStockQuantity.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numStockQuantity.Location = new System.Drawing.Point(196, 132);
            this.numStockQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numStockQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numStockQuantity.Name = "numStockQuantity";
            this.numStockQuantity.Size = new System.Drawing.Size(164, 41);
            this.numStockQuantity.TabIndex = 48;
            this.numStockQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            // 
            // lblStockQuantity
            // 
            this.lblStockQuantity.AutoSize = true;
            this.lblStockQuantity.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStockQuantity.Location = new System.Drawing.Point(7, 137);
            this.lblStockQuantity.Name = "lblStockQuantity";
            this.lblStockQuantity.Size = new System.Drawing.Size(163, 36);
            this.lblStockQuantity.TabIndex = 47;
            this.lblStockQuantity.Text = "Количество, г";
            // 
            // cmbStockIngredient
            // 
            this.cmbStockIngredient.BackColor = System.Drawing.Color.LemonChiffon;
            this.cmbStockIngredient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStockIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStockIngredient.Font = new System.Drawing.Font("Greengoth", 16F);
            this.cmbStockIngredient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.cmbStockIngredient.FormattingEnabled = true;
            this.cmbStockIngredient.Location = new System.Drawing.Point(150, 56);
            this.cmbStockIngredient.Name = "cmbStockIngredient";
            this.cmbStockIngredient.Size = new System.Drawing.Size(346, 44);
            this.cmbStockIngredient.TabIndex = 46;
            // 
            // lblStockIngredient
            // 
            this.lblStockIngredient.AutoSize = true;
            this.lblStockIngredient.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStockIngredient.Location = new System.Drawing.Point(6, 56);
            this.lblStockIngredient.Name = "lblStockIngredient";
            this.lblStockIngredient.Size = new System.Drawing.Size(138, 36);
            this.lblStockIngredient.TabIndex = 45;
            this.lblStockIngredient.Text = "Ингредиент";
            // 
            // dgvStock
            // 
            this.dgvStock.AllowUserToAddRows = false;
            this.dgvStock.AllowUserToDeleteRows = false;
            this.dgvStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStock.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStock.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStockIngredient,
            this.colStockQuantity});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvStock.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvStock.Location = new System.Drawing.Point(539, 6);
            this.dgvStock.MultiSelect = false;
            this.dgvStock.Name = "dgvStock";
            this.dgvStock.ReadOnly = true;
            this.dgvStock.RowHeadersVisible = false;
            this.dgvStock.RowHeadersWidth = 62;
            this.dgvStock.RowTemplate.Height = 28;
            this.dgvStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStock.Size = new System.Drawing.Size(523, 576);
            this.dgvStock.TabIndex = 48;
            // 
            // colStockIngredient
            // 
            this.colStockIngredient.HeaderText = "Ингредиент";
            this.colStockIngredient.MinimumWidth = 8;
            this.colStockIngredient.Name = "colStockIngredient";
            this.colStockIngredient.ReadOnly = true;
            // 
            // colStockQuantity
            // 
            this.colStockQuantity.HeaderText = "Остаток, г";
            this.colStockQuantity.MinimumWidth = 8;
            this.colStockQuantity.Name = "colStockQuantity";
            this.colStockQuantity.ReadOnly = true;
            // 
            // tabHistory
            // 
            this.tabHistory.BackColor = System.Drawing.Color.LemonChiffon;
            this.tabHistory.Controls.Add(this.dgvHistory);
            this.tabHistory.Location = new System.Drawing.Point(4, 36);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tabHistory.Size = new System.Drawing.Size(1070, 604);
            this.tabHistory.TabIndex = 2;
            this.tabHistory.Text = "История операций";
            // 
            // dgvHistory
            // 
            this.dgvHistory.AllowUserToAddRows = false;
            this.dgvHistory.AllowUserToDeleteRows = false;
            this.dgvHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistory.BackgroundColor = System.Drawing.Color.PeachPuff;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colHistoryDate,
            this.colHistoryIngredient,
            this.colHistoryType,
            this.colHistoryQuantity});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvHistory.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvHistory.Location = new System.Drawing.Point(56, 14);
            this.dgvHistory.MultiSelect = false;
            this.dgvHistory.Name = "dgvHistory";
            this.dgvHistory.ReadOnly = true;
            this.dgvHistory.RowHeadersVisible = false;
            this.dgvHistory.RowHeadersWidth = 62;
            this.dgvHistory.RowTemplate.Height = 28;
            this.dgvHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistory.Size = new System.Drawing.Size(955, 576);
            this.dgvHistory.TabIndex = 49;
            // 
            // colHistoryDate
            // 
            this.colHistoryDate.HeaderText = "Дата";
            this.colHistoryDate.MinimumWidth = 8;
            this.colHistoryDate.Name = "colHistoryDate";
            this.colHistoryDate.ReadOnly = true;
            // 
            // colHistoryIngredient
            // 
            this.colHistoryIngredient.HeaderText = "Ингредиент";
            this.colHistoryIngredient.MinimumWidth = 8;
            this.colHistoryIngredient.Name = "colHistoryIngredient";
            this.colHistoryIngredient.ReadOnly = true;
            // 
            // colHistoryType
            // 
            this.colHistoryType.HeaderText = "Тип операции";
            this.colHistoryType.MinimumWidth = 8;
            this.colHistoryType.Name = "colHistoryType";
            this.colHistoryType.ReadOnly = true;
            // 
            // colHistoryQuantity
            // 
            this.colHistoryQuantity.HeaderText = "Количество, г";
            this.colHistoryQuantity.MinimumWidth = 8;
            this.colHistoryQuantity.Name = "colHistoryQuantity";
            this.colHistoryQuantity.ReadOnly = true;
            // 
            // txtIngredientName
            // 
            this.txtIngredientName.BackColor = System.Drawing.Color.Maroon;
            this.txtIngredientName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIngredientName.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIngredientName.ForeColor = System.Drawing.Color.PeachPuff;
            this.txtIngredientName.Location = new System.Drawing.Point(137, 386);
            this.txtIngredientName.Name = "txtIngredientName";
            this.txtIngredientName.Size = new System.Drawing.Size(306, 41);
            this.txtIngredientName.TabIndex = 53;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.Maroon;
            this.lblName.Location = new System.Drawing.Point(18, 386);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(113, 36);
            this.lblName.TabIndex = 52;
            this.lblName.Text = "Название";
            // 
            // FormIngredientManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1078, 644);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.btnClose);
            this.MinimumSize = new System.Drawing.Size(950, 600);
            this.Name = "FormIngredientManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ингредиенты и склад";
            this.tabControlMain.ResumeLayout(false);
            this.tabIngredients.ResumeLayout(false);
            this.tabIngredients.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPricePerKilogram)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIngredients)).EndInit();
            this.tabStock.ResumeLayout(false);
            this.grpStockOperation.ResumeLayout(false);
            this.grpStockOperation.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).EndInit();
            this.tabHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabIngredients;
        private System.Windows.Forms.TabPage tabStock;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.Label lblSearchIngredients;
        private System.Windows.Forms.TextBox txtSearchIngredients;
        private System.Windows.Forms.DataGridView dgvIngredients;
        private System.Windows.Forms.Button btnAddIngredient;
        private System.Windows.Forms.Button btnDeleteIngredient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIngredientId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIngredientName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIngredientPrice;
        private System.Windows.Forms.GroupBox grpStockOperation;
        private System.Windows.Forms.DataGridView dgvStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockIngredient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStockQuantity;
        private System.Windows.Forms.Label lblStockIngredient;
        private System.Windows.Forms.ComboBox cmbStockIngredient;
        private System.Windows.Forms.NumericUpDown numStockQuantity;
        private System.Windows.Forms.Label lblStockQuantity;
        private System.Windows.Forms.Button btnStockIn;
        private System.Windows.Forms.Button btnStockOut;
        private System.Windows.Forms.DataGridView dgvHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryIngredient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHistoryQuantity;
        private System.Windows.Forms.NumericUpDown numPricePerKilogram;
        private System.Windows.Forms.Label lblPricePerKilogram;
        private System.Windows.Forms.TextBox txtIngredientName;
        private System.Windows.Forms.Label lblName;
    }
}