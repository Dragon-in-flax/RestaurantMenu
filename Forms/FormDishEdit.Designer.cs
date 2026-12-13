namespace RestaurantMenu
{
    partial class FormDishEdit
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtName = new System.Windows.Forms.TextBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.pnlDishInfo = new System.Windows.Forms.Panel();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.lblDishInfoTitle = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.pnlRecipe = new System.Windows.Forms.Panel();
            this.btnRemoveIngredient = new System.Windows.Forms.Button();
            this.dgvRecipe = new System.Windows.Forms.DataGridView();
            this.colRecipeIngredient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecipeQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecipePrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRecipeCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAddIngredient = new System.Windows.Forms.Button();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.cmbIngredient = new System.Windows.Forms.ComboBox();
            this.lblIngredient = new System.Windows.Forms.Label();
            this.lblRecipeTitle = new System.Windows.Forms.Label();
            this.lblCostPriceTitle = new System.Windows.Forms.Label();
            this.lblCostPrice = new System.Windows.Forms.Label();
            this.pnlDishInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            this.pnlRecipe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Brown;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnSave.Location = new System.Drawing.Point(10, 583);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(243, 59);
            this.btnSave.TabIndex = 31;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.btnCancel.Location = new System.Drawing.Point(267, 583);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(243, 59);
            this.btnCancel.TabIndex = 32;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.Maroon;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.ForeColor = System.Drawing.SystemColors.Menu;
            this.txtName.Location = new System.Drawing.Point(126, 64);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(346, 41);
            this.txtName.TabIndex = 34;
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.Maroon;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategory.Font = new System.Drawing.Font("Greengoth", 16F);
            this.cmbCategory.ForeColor = System.Drawing.SystemColors.Menu;
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(126, 137);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(346, 44);
            this.cmbCategory.TabIndex = 41;
            // 
            // txtDescription
            // 
            this.txtDescription.BackColor = System.Drawing.Color.Maroon;
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.ForeColor = System.Drawing.SystemColors.Menu;
            this.txtDescription.Location = new System.Drawing.Point(126, 281);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(346, 122);
            this.txtDescription.TabIndex = 40;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.Location = new System.Drawing.Point(4, 281);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(117, 36);
            this.lblDescription.TabIndex = 37;
            this.lblDescription.Text = "Описание";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.Location = new System.Drawing.Point(4, 145);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(124, 36);
            this.lblCategory.TabIndex = 36;
            this.lblCategory.Text = "Категория";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(3, 69);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(113, 36);
            this.lblName.TabIndex = 35;
            this.lblName.Text = "Название";
            // 
            // pnlDishInfo
            // 
            this.pnlDishInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDishInfo.Controls.Add(this.numPrice);
            this.pnlDishInfo.Controls.Add(this.lblDishInfoTitle);
            this.pnlDishInfo.Controls.Add(this.lblName);
            this.pnlDishInfo.Controls.Add(this.txtName);
            this.pnlDishInfo.Controls.Add(this.cmbCategory);
            this.pnlDishInfo.Controls.Add(this.lblPrice);
            this.pnlDishInfo.Controls.Add(this.txtDescription);
            this.pnlDishInfo.Controls.Add(this.lblDescription);
            this.pnlDishInfo.Controls.Add(this.lblCategory);
            this.pnlDishInfo.Font = new System.Drawing.Font("Greengoth", 16F);
            this.pnlDishInfo.ForeColor = System.Drawing.Color.Brown;
            this.pnlDishInfo.Location = new System.Drawing.Point(10, 12);
            this.pnlDishInfo.Name = "pnlDishInfo";
            this.pnlDishInfo.Size = new System.Drawing.Size(500, 408);
            this.pnlDishInfo.TabIndex = 42;
            // 
            // numPrice
            // 
            this.numPrice.BackColor = System.Drawing.Color.Maroon;
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.ForeColor = System.Drawing.SystemColors.Menu;
            this.numPrice.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numPrice.Location = new System.Drawing.Point(193, 207);
            this.numPrice.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(164, 41);
            this.numPrice.TabIndex = 43;
            // 
            // lblDishInfoTitle
            // 
            this.lblDishInfoTitle.AutoSize = true;
            this.lblDishInfoTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDishInfoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblDishInfoTitle.Location = new System.Drawing.Point(1, 0);
            this.lblDishInfoTitle.Name = "lblDishInfoTitle";
            this.lblDishInfoTitle.Size = new System.Drawing.Size(258, 36);
            this.lblDishInfoTitle.TabIndex = 42;
            this.lblDishInfoTitle.Text = "Основная информация";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.Location = new System.Drawing.Point(4, 212);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(169, 36);
            this.lblPrice.TabIndex = 38;
            this.lblPrice.Text = "Цена продажи";
            // 
            // pnlRecipe
            // 
            this.pnlRecipe.BackColor = System.Drawing.Color.PeachPuff;
            this.pnlRecipe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRecipe.Controls.Add(this.btnRemoveIngredient);
            this.pnlRecipe.Controls.Add(this.dgvRecipe);
            this.pnlRecipe.Controls.Add(this.btnAddIngredient);
            this.pnlRecipe.Controls.Add(this.numQuantity);
            this.pnlRecipe.Controls.Add(this.lblQuantity);
            this.pnlRecipe.Controls.Add(this.cmbIngredient);
            this.pnlRecipe.Controls.Add(this.lblIngredient);
            this.pnlRecipe.Controls.Add(this.lblRecipeTitle);
            this.pnlRecipe.Font = new System.Drawing.Font("Greengoth", 16F);
            this.pnlRecipe.ForeColor = System.Drawing.Color.Maroon;
            this.pnlRecipe.Location = new System.Drawing.Point(516, 12);
            this.pnlRecipe.Name = "pnlRecipe";
            this.pnlRecipe.Size = new System.Drawing.Size(550, 630);
            this.pnlRecipe.TabIndex = 43;
            // 
            // btnRemoveIngredient
            // 
            this.btnRemoveIngredient.BackColor = System.Drawing.Color.Brown;
            this.btnRemoveIngredient.FlatAppearance.BorderSize = 0;
            this.btnRemoveIngredient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnRemoveIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveIngredient.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveIngredient.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnRemoveIngredient.Location = new System.Drawing.Point(9, 560);
            this.btnRemoveIngredient.Name = "btnRemoveIngredient";
            this.btnRemoveIngredient.Size = new System.Drawing.Size(379, 59);
            this.btnRemoveIngredient.TabIndex = 47;
            this.btnRemoveIngredient.Text = "Удалить выбранный ингредиент";
            this.btnRemoveIngredient.UseVisualStyleBackColor = false;
            this.btnRemoveIngredient.Click += new System.EventHandler(this.btnRemoveIngredient_Click);
            // 
            // dgvRecipe
            // 
            this.dgvRecipe.AllowUserToAddRows = false;
            this.dgvRecipe.AllowUserToDeleteRows = false;
            this.dgvRecipe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecipe.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Greengoth", 16F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRecipe.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvRecipe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecipe.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRecipeIngredient,
            this.colRecipeQuantity,
            this.colRecipePrice,
            this.colRecipeCost});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Greengoth", 16F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRecipe.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvRecipe.Location = new System.Drawing.Point(9, 212);
            this.dgvRecipe.MultiSelect = false;
            this.dgvRecipe.Name = "dgvRecipe";
            this.dgvRecipe.ReadOnly = true;
            this.dgvRecipe.RowHeadersVisible = false;
            this.dgvRecipe.RowHeadersWidth = 62;
            this.dgvRecipe.RowTemplate.Height = 28;
            this.dgvRecipe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecipe.Size = new System.Drawing.Size(528, 336);
            this.dgvRecipe.TabIndex = 46;
            // 
            // colRecipeIngredient
            // 
            this.colRecipeIngredient.HeaderText = "Ингредиент";
            this.colRecipeIngredient.MinimumWidth = 8;
            this.colRecipeIngredient.Name = "colRecipeIngredient";
            this.colRecipeIngredient.ReadOnly = true;
            // 
            // colRecipeQuantity
            // 
            this.colRecipeQuantity.HeaderText = "Количество, г";
            this.colRecipeQuantity.MinimumWidth = 8;
            this.colRecipeQuantity.Name = "colRecipeQuantity";
            this.colRecipeQuantity.ReadOnly = true;
            // 
            // colRecipePrice
            // 
            this.colRecipePrice.HeaderText = "Цена за кг";
            this.colRecipePrice.MinimumWidth = 8;
            this.colRecipePrice.Name = "colRecipePrice";
            this.colRecipePrice.ReadOnly = true;
            // 
            // colRecipeCost
            // 
            this.colRecipeCost.HeaderText = "Стоимость";
            this.colRecipeCost.MinimumWidth = 8;
            this.colRecipeCost.Name = "colRecipeCost";
            this.colRecipeCost.ReadOnly = true;
            // 
            // btnAddIngredient
            // 
            this.btnAddIngredient.BackColor = System.Drawing.Color.Brown;
            this.btnAddIngredient.FlatAppearance.BorderSize = 0;
            this.btnAddIngredient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnAddIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddIngredient.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddIngredient.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnAddIngredient.Location = new System.Drawing.Point(9, 145);
            this.btnAddIngredient.Name = "btnAddIngredient";
            this.btnAddIngredient.Size = new System.Drawing.Size(281, 59);
            this.btnAddIngredient.TabIndex = 44;
            this.btnAddIngredient.Text = "Добавить";
            this.btnAddIngredient.UseVisualStyleBackColor = false;
            this.btnAddIngredient.Click += new System.EventHandler(this.btnAddIngredient_Click);
            // 
            // numQuantity
            // 
            this.numQuantity.BackColor = System.Drawing.Color.Coral;
            this.numQuantity.DecimalPlaces = 1;
            this.numQuantity.ForeColor = System.Drawing.Color.DarkRed;
            this.numQuantity.Increment = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numQuantity.Location = new System.Drawing.Point(190, 89);
            this.numQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(164, 41);
            this.numQuantity.TabIndex = 44;
            this.numQuantity.Value = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.Location = new System.Drawing.Point(6, 91);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(163, 36);
            this.lblQuantity.TabIndex = 45;
            this.lblQuantity.Text = "Количество, г";
            // 
            // cmbIngredient
            // 
            this.cmbIngredient.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbIngredient.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbIngredient.BackColor = System.Drawing.Color.Coral;
            this.cmbIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbIngredient.Font = new System.Drawing.Font("Greengoth", 16F);
            this.cmbIngredient.ForeColor = System.Drawing.Color.DarkRed;
            this.cmbIngredient.FormattingEnabled = true;
            this.cmbIngredient.Location = new System.Drawing.Point(149, 39);
            this.cmbIngredient.Name = "cmbIngredient";
            this.cmbIngredient.Size = new System.Drawing.Size(346, 44);
            this.cmbIngredient.TabIndex = 44;
            this.cmbIngredient.TextUpdate += new System.EventHandler(this.cmbIngredient_TextUpdate);
            // 
            // lblIngredient
            // 
            this.lblIngredient.AutoSize = true;
            this.lblIngredient.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIngredient.Location = new System.Drawing.Point(5, 42);
            this.lblIngredient.Name = "lblIngredient";
            this.lblIngredient.Size = new System.Drawing.Size(138, 36);
            this.lblIngredient.TabIndex = 44;
            this.lblIngredient.Text = "Ингредиент";
            // 
            // lblRecipeTitle
            // 
            this.lblRecipeTitle.AutoSize = true;
            this.lblRecipeTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecipeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblRecipeTitle.Location = new System.Drawing.Point(3, 0);
            this.lblRecipeTitle.Name = "lblRecipeTitle";
            this.lblRecipeTitle.Size = new System.Drawing.Size(167, 36);
            this.lblRecipeTitle.TabIndex = 44;
            this.lblRecipeTitle.Text = "Рецепт блюда";
            // 
            // lblCostPriceTitle
            // 
            this.lblCostPriceTitle.AutoSize = true;
            this.lblCostPriceTitle.Font = new System.Drawing.Font("Greengoth", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCostPriceTitle.Location = new System.Drawing.Point(4, 478);
            this.lblCostPriceTitle.Name = "lblCostPriceTitle";
            this.lblCostPriceTitle.Size = new System.Drawing.Size(309, 44);
            this.lblCostPriceTitle.TabIndex = 48;
            this.lblCostPriceTitle.Text = "Себестоимость блюда";
            // 
            // lblCostPrice
            // 
            this.lblCostPrice.AutoSize = true;
            this.lblCostPrice.Font = new System.Drawing.Font("Greengoth", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCostPrice.ForeColor = System.Drawing.Color.DarkRed;
            this.lblCostPrice.Location = new System.Drawing.Point(319, 478);
            this.lblCostPrice.Name = "lblCostPrice";
            this.lblCostPrice.Size = new System.Drawing.Size(85, 44);
            this.lblCostPrice.TabIndex = 49;
            this.lblCostPrice.Text = "0,00";
            // 
            // FormDishEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(198)))), ((int)(((byte)(204)))));
            this.ClientSize = new System.Drawing.Size(1078, 644);
            this.Controls.Add(this.lblCostPrice);
            this.Controls.Add(this.lblCostPriceTitle);
            this.Controls.Add(this.pnlRecipe);
            this.Controls.Add(this.pnlDishInfo);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.MinimumSize = new System.Drawing.Size(950, 600);
            this.Name = "FormDishEdit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Создание / редактирование блюда";
            this.pnlDishInfo.ResumeLayout(false);
            this.pnlDishInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            this.pnlRecipe.ResumeLayout(false);
            this.pnlRecipe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Panel pnlDishInfo;
        private System.Windows.Forms.Panel pnlRecipe;
        private System.Windows.Forms.Label lblDishInfoTitle;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.ComboBox cmbIngredient;
        private System.Windows.Forms.Label lblIngredient;
        private System.Windows.Forms.Label lblRecipeTitle;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.DataGridView dgvRecipe;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecipeIngredient;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecipeQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecipePrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRecipeCost;
        private System.Windows.Forms.Button btnAddIngredient;
        private System.Windows.Forms.Button btnRemoveIngredient;
        private System.Windows.Forms.Label lblCostPriceTitle;
        private System.Windows.Forms.Label lblCostPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Label lblPrice;
    }
}