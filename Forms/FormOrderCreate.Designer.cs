namespace RestaurantMenu.Forms
{
    partial class FormOrderCreate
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
            this.pnlCatalog = new System.Windows.Forms.Panel();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblCatalogTitle = new System.Windows.Forms.Label();
            this.lblDishSearch = new System.Windows.Forms.Label();
            this.txtDishSearch = new System.Windows.Forms.TextBox();
            this.cmbDishCategory = new System.Windows.Forms.ComboBox();
            this.lblDishCategory = new System.Windows.Forms.Label();
            this.flpDishes = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlDishSettings = new System.Windows.Forms.Panel();
            this.lblSelectedDishTitle = new System.Windows.Forms.Label();
            this.lblSelectedDishName = new System.Windows.Forms.Label();
            this.lblIngredientsTitle = new System.Windows.Forms.Label();
            this.txtComment = new System.Windows.Forms.TextBox();
            this.dgvOrderIngredients = new System.Windows.Forms.DataGridView();
            this.lblPortions = new System.Windows.Forms.Label();
            this.lblComment = new System.Windows.Forms.Label();
            this.lblAllergies = new System.Windows.Forms.Label();
            this.txtAllergies = new System.Windows.Forms.TextBox();
            this.colOrderIngredientName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOriginalQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIngredientMultiplier = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colFinalQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExcludeIngredient = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblCartTitle = new System.Windows.Forms.Label();
            this.dgvOrderItems = new System.Windows.Forms.DataGridView();
            this.btnRemoveOrderItem = new System.Windows.Forms.Button();
            this.btnClearOrder = new System.Windows.Forms.Button();
            this.lblTotalPriceTitle = new System.Windows.Forms.Label();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.colCartDishName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartSum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCatalog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.pnlDishSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderIngredients)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCatalog
            // 
            this.pnlCatalog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCatalog.Controls.Add(this.flpDishes);
            this.pnlCatalog.Controls.Add(this.lblCatalogTitle);
            this.pnlCatalog.Controls.Add(this.lblDishSearch);
            this.pnlCatalog.Controls.Add(this.lblDishCategory);
            this.pnlCatalog.Controls.Add(this.txtDishSearch);
            this.pnlCatalog.Controls.Add(this.cmbDishCategory);
            this.pnlCatalog.Font = new System.Drawing.Font("Greengoth", 16F);
            this.pnlCatalog.ForeColor = System.Drawing.Color.Brown;
            this.pnlCatalog.Location = new System.Drawing.Point(12, 12);
            this.pnlCatalog.Name = "pnlCatalog";
            this.pnlCatalog.Size = new System.Drawing.Size(500, 770);
            this.pnlCatalog.TabIndex = 43;
            // 
            // numPrice
            // 
            this.numPrice.BackColor = System.Drawing.Color.Maroon;
            this.numPrice.ForeColor = System.Drawing.SystemColors.Menu;
            this.numPrice.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numPrice.Location = new System.Drawing.Point(244, 481);
            this.numPrice.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(164, 41);
            this.numPrice.TabIndex = 43;
            this.numPrice.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPrice.ValueChanged += new System.EventHandler(this.numPortions_ValueChanged);
            // 
            // lblCatalogTitle
            // 
            this.lblCatalogTitle.AutoSize = true;
            this.lblCatalogTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCatalogTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblCatalogTitle.Location = new System.Drawing.Point(3, 0);
            this.lblCatalogTitle.Name = "lblCatalogTitle";
            this.lblCatalogTitle.Size = new System.Drawing.Size(77, 36);
            this.lblCatalogTitle.TabIndex = 42;
            this.lblCatalogTitle.Text = "Меню";
            // 
            // lblDishSearch
            // 
            this.lblDishSearch.AutoSize = true;
            this.lblDishSearch.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDishSearch.Location = new System.Drawing.Point(4, 36);
            this.lblDishSearch.Name = "lblDishSearch";
            this.lblDishSearch.Size = new System.Drawing.Size(80, 36);
            this.lblDishSearch.TabIndex = 35;
            this.lblDishSearch.Text = "Поиск";
            // 
            // txtDishSearch
            // 
            this.txtDishSearch.BackColor = System.Drawing.Color.Maroon;
            this.txtDishSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDishSearch.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDishSearch.ForeColor = System.Drawing.SystemColors.Menu;
            this.txtDishSearch.Location = new System.Drawing.Point(131, 31);
            this.txtDishSearch.Name = "txtDishSearch";
            this.txtDishSearch.Size = new System.Drawing.Size(346, 41);
            this.txtDishSearch.TabIndex = 34;
            this.txtDishSearch.TextChanged += new System.EventHandler(this.txtDishSearch_TextChanged);
            // 
            // cmbDishCategory
            // 
            this.cmbDishCategory.BackColor = System.Drawing.Color.Maroon;
            this.cmbDishCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDishCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbDishCategory.Font = new System.Drawing.Font("Greengoth", 16F);
            this.cmbDishCategory.ForeColor = System.Drawing.SystemColors.Menu;
            this.cmbDishCategory.FormattingEnabled = true;
            this.cmbDishCategory.Location = new System.Drawing.Point(131, 91);
            this.cmbDishCategory.Name = "cmbDishCategory";
            this.cmbDishCategory.Size = new System.Drawing.Size(346, 44);
            this.cmbDishCategory.TabIndex = 41;
            this.cmbDishCategory.SelectedIndexChanged += new System.EventHandler(this.cmbDishCategory_SelectedIndexChanged);
            // 
            // lblDishCategory
            // 
            this.lblDishCategory.AutoSize = true;
            this.lblDishCategory.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDishCategory.Location = new System.Drawing.Point(4, 99);
            this.lblDishCategory.Name = "lblDishCategory";
            this.lblDishCategory.Size = new System.Drawing.Size(124, 36);
            this.lblDishCategory.TabIndex = 36;
            this.lblDishCategory.Text = "Категория";
            // 
            // flpDishes
            // 
            this.flpDishes.AutoScroll = true;
            this.flpDishes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpDishes.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpDishes.Location = new System.Drawing.Point(0, 141);
            this.flpDishes.Name = "flpDishes";
            this.flpDishes.Size = new System.Drawing.Size(498, 627);
            this.flpDishes.TabIndex = 43;
            this.flpDishes.WrapContents = false;
            // 
            // pnlDishSettings
            // 
            this.pnlDishSettings.BackColor = System.Drawing.Color.LemonChiffon;
            this.pnlDishSettings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDishSettings.Controls.Add(this.txtAllergies);
            this.pnlDishSettings.Controls.Add(this.lblAllergies);
            this.pnlDishSettings.Controls.Add(this.lblComment);
            this.pnlDishSettings.Controls.Add(this.lblPortions);
            this.pnlDishSettings.Controls.Add(this.dgvOrderIngredients);
            this.pnlDishSettings.Controls.Add(this.lblSelectedDishTitle);
            this.pnlDishSettings.Controls.Add(this.numPrice);
            this.pnlDishSettings.Controls.Add(this.lblSelectedDishName);
            this.pnlDishSettings.Controls.Add(this.lblIngredientsTitle);
            this.pnlDishSettings.Controls.Add(this.txtComment);
            this.pnlDishSettings.Font = new System.Drawing.Font("Greengoth", 16F);
            this.pnlDishSettings.ForeColor = System.Drawing.Color.Brown;
            this.pnlDishSettings.Location = new System.Drawing.Point(518, 11);
            this.pnlDishSettings.Name = "pnlDishSettings";
            this.pnlDishSettings.Size = new System.Drawing.Size(500, 770);
            this.pnlDishSettings.TabIndex = 44;
            // 
            // lblSelectedDishTitle
            // 
            this.lblSelectedDishTitle.AutoSize = true;
            this.lblSelectedDishTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedDishTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblSelectedDishTitle.Location = new System.Drawing.Point(3, 0);
            this.lblSelectedDishTitle.Name = "lblSelectedDishTitle";
            this.lblSelectedDishTitle.Size = new System.Drawing.Size(207, 36);
            this.lblSelectedDishTitle.TabIndex = 42;
            this.lblSelectedDishTitle.Text = "Выбранное блюдо";
            // 
            // lblSelectedDishName
            // 
            this.lblSelectedDishName.AutoSize = true;
            this.lblSelectedDishName.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectedDishName.Location = new System.Drawing.Point(57, 37);
            this.lblSelectedDishName.Name = "lblSelectedDishName";
            this.lblSelectedDishName.Size = new System.Drawing.Size(214, 36);
            this.lblSelectedDishName.TabIndex = 35;
            this.lblSelectedDishName.Text = "Блюдо не выбрано";
            // 
            // lblIngredientsTitle
            // 
            this.lblIngredientsTitle.AutoSize = true;
            this.lblIngredientsTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIngredientsTitle.Location = new System.Drawing.Point(3, 92);
            this.lblIngredientsTitle.Name = "lblIngredientsTitle";
            this.lblIngredientsTitle.Size = new System.Drawing.Size(164, 36);
            this.lblIngredientsTitle.TabIndex = 36;
            this.lblIngredientsTitle.Text = "Состав блюда";
            // 
            // txtComment
            // 
            this.txtComment.BackColor = System.Drawing.Color.Maroon;
            this.txtComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComment.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComment.ForeColor = System.Drawing.SystemColors.Menu;
            this.txtComment.Location = new System.Drawing.Point(167, 546);
            this.txtComment.Multiline = true;
            this.txtComment.Name = "txtComment";
            this.txtComment.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtComment.Size = new System.Drawing.Size(328, 95);
            this.txtComment.TabIndex = 34;
            // 
            // dgvOrderIngredients
            // 
            this.dgvOrderIngredients.AllowUserToAddRows = false;
            this.dgvOrderIngredients.AllowUserToDeleteRows = false;
            this.dgvOrderIngredients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderIngredients.BackgroundColor = System.Drawing.Color.LemonChiffon;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Greengoth", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrderIngredients.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrderIngredients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrderIngredients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrderIngredientName,
            this.colOriginalQuantity,
            this.colIngredientMultiplier,
            this.colFinalQuantity,
            this.colExcludeIngredient});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Greengoth", 16F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Brown;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOrderIngredients.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOrderIngredients.Location = new System.Drawing.Point(3, 131);
            this.dgvOrderIngredients.MultiSelect = false;
            this.dgvOrderIngredients.Name = "dgvOrderIngredients";
            this.dgvOrderIngredients.RowHeadersVisible = false;
            this.dgvOrderIngredients.RowHeadersWidth = 62;
            this.dgvOrderIngredients.RowTemplate.Height = 28;
            this.dgvOrderIngredients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderIngredients.Size = new System.Drawing.Size(492, 336);
            this.dgvOrderIngredients.TabIndex = 47;
            this.dgvOrderIngredients.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrderIngredients_CellValueChanged);
            // 
            // lblPortions
            // 
            this.lblPortions.AutoSize = true;
            this.lblPortions.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPortions.Location = new System.Drawing.Point(3, 481);
            this.lblPortions.Name = "lblPortions";
            this.lblPortions.Size = new System.Drawing.Size(224, 36);
            this.lblPortions.TabIndex = 48;
            this.lblPortions.Text = "Количество порций";
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblComment.Location = new System.Drawing.Point(3, 546);
            this.lblComment.Name = "lblComment";
            this.lblComment.Size = new System.Drawing.Size(158, 36);
            this.lblComment.TabIndex = 49;
            this.lblComment.Text = "Комментарий";
            // 
            // lblAllergies
            // 
            this.lblAllergies.AutoSize = true;
            this.lblAllergies.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAllergies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblAllergies.Location = new System.Drawing.Point(3, 662);
            this.lblAllergies.Name = "lblAllergies";
            this.lblAllergies.Size = new System.Drawing.Size(115, 36);
            this.lblAllergies.TabIndex = 51;
            this.lblAllergies.Text = "Аллергии";
            // 
            // txtAllergies
            // 
            this.txtAllergies.BackColor = System.Drawing.Color.Maroon;
            this.txtAllergies.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAllergies.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAllergies.ForeColor = System.Drawing.SystemColors.Menu;
            this.txtAllergies.Location = new System.Drawing.Point(167, 662);
            this.txtAllergies.Multiline = true;
            this.txtAllergies.Name = "txtAllergies";
            this.txtAllergies.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAllergies.Size = new System.Drawing.Size(328, 95);
            this.txtAllergies.TabIndex = 50;
            // 
            // colOrderIngredientName
            // 
            this.colOrderIngredientName.HeaderText = "Ингредиент";
            this.colOrderIngredientName.MinimumWidth = 8;
            this.colOrderIngredientName.Name = "colOrderIngredientName";
            this.colOrderIngredientName.ReadOnly = true;
            // 
            // colOriginalQuantity
            // 
            this.colOriginalQuantity.HeaderText = "Исходное количество, г";
            this.colOriginalQuantity.MinimumWidth = 8;
            this.colOriginalQuantity.Name = "colOriginalQuantity";
            this.colOriginalQuantity.ReadOnly = true;
            // 
            // colIngredientMultiplier
            // 
            this.colIngredientMultiplier.HeaderText = "Множитель";
            this.colIngredientMultiplier.MinimumWidth = 8;
            this.colIngredientMultiplier.Name = "colIngredientMultiplier";
            // 
            // colFinalQuantity
            // 
            this.colFinalQuantity.HeaderText = "Итоговое количество, г";
            this.colFinalQuantity.MinimumWidth = 8;
            this.colFinalQuantity.Name = "colFinalQuantity";
            this.colFinalQuantity.ReadOnly = true;
            // 
            // colExcludeIngredient
            // 
            this.colExcludeIngredient.HeaderText = "Исключить";
            this.colExcludeIngredient.MinimumWidth = 8;
            this.colExcludeIngredient.Name = "colExcludeIngredient";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.PeachPuff;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnCancel);
            this.panel1.Controls.Add(this.btnCreateOrder);
            this.panel1.Controls.Add(this.lblTotalPrice);
            this.panel1.Controls.Add(this.lblTotalPriceTitle);
            this.panel1.Controls.Add(this.btnClearOrder);
            this.panel1.Controls.Add(this.btnRemoveOrderItem);
            this.panel1.Controls.Add(this.dgvOrderItems);
            this.panel1.Controls.Add(this.lblCartTitle);
            this.panel1.Font = new System.Drawing.Font("Greengoth", 16F);
            this.panel1.ForeColor = System.Drawing.Color.Brown;
            this.panel1.Location = new System.Drawing.Point(1024, 11);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(398, 771);
            this.panel1.TabIndex = 52;
            // 
            // lblCartTitle
            // 
            this.lblCartTitle.AutoSize = true;
            this.lblCartTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblCartTitle.Location = new System.Drawing.Point(3, 10);
            this.lblCartTitle.Name = "lblCartTitle";
            this.lblCartTitle.Size = new System.Drawing.Size(182, 36);
            this.lblCartTitle.TabIndex = 52;
            this.lblCartTitle.Text = "Корзина заказа";
            // 
            // dgvOrderItems
            // 
            this.dgvOrderItems.AllowUserToAddRows = false;
            this.dgvOrderItems.AllowUserToDeleteRows = false;
            this.dgvOrderItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOrderItems.BackgroundColor = System.Drawing.Color.PeachPuff;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Greengoth", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrderItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOrderItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrderItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCartDishName,
            this.colCartQuantity,
            this.colCartPrice,
            this.colCartSum});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Greengoth", 16F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Brown;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOrderItems.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvOrderItems.Location = new System.Drawing.Point(9, 49);
            this.dgvOrderItems.MultiSelect = false;
            this.dgvOrderItems.Name = "dgvOrderItems";
            this.dgvOrderItems.ReadOnly = true;
            this.dgvOrderItems.RowHeadersVisible = false;
            this.dgvOrderItems.RowHeadersWidth = 62;
            this.dgvOrderItems.RowTemplate.Height = 28;
            this.dgvOrderItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderItems.Size = new System.Drawing.Size(382, 393);
            this.dgvOrderItems.TabIndex = 52;
            this.dgvOrderItems.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvOrderIngredients_CurrentCellDirtyStateChanged);
            // 
            // btnRemoveOrderItem
            // 
            this.btnRemoveOrderItem.BackColor = System.Drawing.Color.Maroon;
            this.btnRemoveOrderItem.FlatAppearance.BorderSize = 0;
            this.btnRemoveOrderItem.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnRemoveOrderItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveOrderItem.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveOrderItem.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnRemoveOrderItem.Location = new System.Drawing.Point(9, 448);
            this.btnRemoveOrderItem.Name = "btnRemoveOrderItem";
            this.btnRemoveOrderItem.Size = new System.Drawing.Size(382, 59);
            this.btnRemoveOrderItem.TabIndex = 53;
            this.btnRemoveOrderItem.Text = "Удалить позицию";
            this.btnRemoveOrderItem.UseVisualStyleBackColor = false;
            this.btnRemoveOrderItem.Click += new System.EventHandler(this.btnRemoveOrderItem_Click);
            // 
            // btnClearOrder
            // 
            this.btnClearOrder.BackColor = System.Drawing.Color.Maroon;
            this.btnClearOrder.FlatAppearance.BorderSize = 0;
            this.btnClearOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnClearOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearOrder.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClearOrder.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnClearOrder.Location = new System.Drawing.Point(9, 513);
            this.btnClearOrder.Name = "btnClearOrder";
            this.btnClearOrder.Size = new System.Drawing.Size(382, 59);
            this.btnClearOrder.TabIndex = 54;
            this.btnClearOrder.Text = "Очистить заказ";
            this.btnClearOrder.UseVisualStyleBackColor = false;
            this.btnClearOrder.Click += new System.EventHandler(this.btnClearOrder_Click);
            // 
            // lblTotalPriceTitle
            // 
            this.lblTotalPriceTitle.AutoSize = true;
            this.lblTotalPriceTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPriceTitle.Location = new System.Drawing.Point(13, 592);
            this.lblTotalPriceTitle.Name = "lblTotalPriceTitle";
            this.lblTotalPriceTitle.Size = new System.Drawing.Size(77, 36);
            this.lblTotalPriceTitle.TabIndex = 52;
            this.lblTotalPriceTitle.Text = "Итого";
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Greengoth", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblTotalPrice.Location = new System.Drawing.Point(175, 585);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(148, 44);
            this.lblTotalPrice.TabIndex = 55;
            this.lblTotalPrice.Text = "0,00 руб.";
            // 
            // btnCreateOrder
            // 
            this.btnCreateOrder.BackColor = System.Drawing.Color.Maroon;
            this.btnCreateOrder.FlatAppearance.BorderSize = 0;
            this.btnCreateOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnCreateOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateOrder.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateOrder.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnCreateOrder.Location = new System.Drawing.Point(9, 643);
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.Size = new System.Drawing.Size(382, 59);
            this.btnCreateOrder.TabIndex = 56;
            this.btnCreateOrder.Text = "Оформить заказ";
            this.btnCreateOrder.UseVisualStyleBackColor = false;
            this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnCancel.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.Brown;
            this.btnCancel.Location = new System.Drawing.Point(9, 707);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(382, 59);
            this.btnCancel.TabIndex = 57;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // colCartDishName
            // 
            this.colCartDishName.HeaderText = "Блюдо";
            this.colCartDishName.MinimumWidth = 8;
            this.colCartDishName.Name = "colCartDishName";
            this.colCartDishName.ReadOnly = true;
            // 
            // colCartQuantity
            // 
            this.colCartQuantity.HeaderText = "Количество";
            this.colCartQuantity.MinimumWidth = 8;
            this.colCartQuantity.Name = "colCartQuantity";
            this.colCartQuantity.ReadOnly = true;
            // 
            // colCartPrice
            // 
            this.colCartPrice.HeaderText = "Цена";
            this.colCartPrice.MinimumWidth = 8;
            this.colCartPrice.Name = "colCartPrice";
            this.colCartPrice.ReadOnly = true;
            // 
            // colCartSum
            // 
            this.colCartSum.HeaderText = "Сумма";
            this.colCartSum.MinimumWidth = 8;
            this.colCartSum.Name = "colCartSum";
            this.colCartSum.ReadOnly = true;
            // 
            // FormOrderCreate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1428, 794);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlDishSettings);
            this.Controls.Add(this.pnlCatalog);
            this.MinimumSize = new System.Drawing.Size(1150, 700);
            this.Name = "FormOrderCreate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Создание заказа";
            this.pnlCatalog.ResumeLayout(false);
            this.pnlCatalog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            this.pnlDishSettings.ResumeLayout(false);
            this.pnlDishSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderIngredients)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCatalog;
        private System.Windows.Forms.Label lblCatalogTitle;
        private System.Windows.Forms.Label lblDishSearch;
        private System.Windows.Forms.TextBox txtDishSearch;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.ComboBox cmbDishCategory;
        private System.Windows.Forms.Label lblDishCategory;
        private System.Windows.Forms.FlowLayoutPanel flpDishes;
        private System.Windows.Forms.Panel pnlDishSettings;
        private System.Windows.Forms.Label lblSelectedDishTitle;
        private System.Windows.Forms.Label lblSelectedDishName;
        private System.Windows.Forms.Label lblIngredientsTitle;
        private System.Windows.Forms.TextBox txtComment;
        private System.Windows.Forms.DataGridView dgvOrderIngredients;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.Label lblPortions;
        private System.Windows.Forms.TextBox txtAllergies;
        private System.Windows.Forms.Label lblAllergies;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderIngredientName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOriginalQuantity;
        private System.Windows.Forms.DataGridViewComboBoxColumn colIngredientMultiplier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFinalQuantity;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colExcludeIngredient;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvOrderItems;
        private System.Windows.Forms.Label lblCartTitle;
        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Label lblTotalPriceTitle;
        private System.Windows.Forms.Button btnClearOrder;
        private System.Windows.Forms.Button btnRemoveOrderItem;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartDishName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartSum;
    }
}