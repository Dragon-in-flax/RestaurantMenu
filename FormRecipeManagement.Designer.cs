namespace RestaurantMenu
{
    partial class FormRecipeManagement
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
            this.lstDishes = new System.Windows.Forms.ListBox();
            this.cmbIngredients = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dgvRecipe = new System.Windows.Forms.DataGridView();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblCostPrice = new System.Windows.Forms.Label();
            this.lblSellingPrice = new System.Windows.Forms.Label();
            this.btnAddIngredient = new System.Windows.Forms.Button();
            this.btnRemoveIngredient = new System.Windows.Forms.Button();
            this.btnCheckRecipe = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipe)).BeginInit();
            this.SuspendLayout();
            // 
            // lstDishes
            // 
            this.lstDishes.FormattingEnabled = true;
            this.lstDishes.ItemHeight = 20;
            this.lstDishes.Location = new System.Drawing.Point(501, 48);
            this.lstDishes.Name = "lstDishes";
            this.lstDishes.Size = new System.Drawing.Size(369, 684);
            this.lstDishes.TabIndex = 0;
            this.lstDishes.SelectedIndexChanged += new System.EventHandler(this.lstDishes_SelectedIndexChanged);
            // 
            // cmbIngredients
            // 
            this.cmbIngredients.BackColor = System.Drawing.Color.SandyBrown;
            this.cmbIngredients.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIngredients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbIngredients.Font = new System.Drawing.Font("Greengoth", 16F);
            this.cmbIngredients.FormattingEnabled = true;
            this.cmbIngredients.Location = new System.Drawing.Point(879, 48);
            this.cmbIngredients.Name = "cmbIngredients";
            this.cmbIngredients.Size = new System.Drawing.Size(337, 44);
            this.cmbIngredients.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(876, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(223, 36);
            this.label1.TabIndex = 18;
            this.label1.Text = "Выбор ингредиента";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(876, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(254, 36);
            this.label2.TabIndex = 19;
            this.label2.Text = "Количество в граммах";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(495, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(156, 36);
            this.label3.TabIndex = 20;
            this.label3.Text = "Список блюд";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(200, 36);
            this.label4.TabIndex = 21;
            this.label4.Text = "Таблица рецепта";
            // 
            // dgvRecipe
            // 
            this.dgvRecipe.AllowUserToAddRows = false;
            this.dgvRecipe.AllowUserToDeleteRows = false;
            this.dgvRecipe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecipe.Location = new System.Drawing.Point(10, 48);
            this.dgvRecipe.Name = "dgvRecipe";
            this.dgvRecipe.ReadOnly = true;
            this.dgvRecipe.RowHeadersWidth = 62;
            this.dgvRecipe.RowTemplate.Height = 28;
            this.dgvRecipe.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecipe.Size = new System.Drawing.Size(485, 684);
            this.dgvRecipe.TabIndex = 22;
            // 
            // txtQuantity
            // 
            this.txtQuantity.BackColor = System.Drawing.Color.SandyBrown;
            this.txtQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtQuantity.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantity.Location = new System.Drawing.Point(879, 134);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(337, 41);
            this.txtQuantity.TabIndex = 23;
            // 
            // lblCostPrice
            // 
            this.lblCostPrice.AutoSize = true;
            this.lblCostPrice.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCostPrice.Location = new System.Drawing.Point(873, 209);
            this.lblCostPrice.Name = "lblCostPrice";
            this.lblCostPrice.Size = new System.Drawing.Size(176, 36);
            this.lblCostPrice.TabIndex = 24;
            this.lblCostPrice.Text = "Себестоимость";
            // 
            // lblSellingPrice
            // 
            this.lblSellingPrice.AutoSize = true;
            this.lblSellingPrice.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSellingPrice.Location = new System.Drawing.Point(873, 280);
            this.lblSellingPrice.Name = "lblSellingPrice";
            this.lblSellingPrice.Size = new System.Drawing.Size(193, 36);
            this.lblSellingPrice.TabIndex = 25;
            this.lblSellingPrice.Text = "Продажная цена";
            // 
            // btnAddIngredient
            // 
            this.btnAddIngredient.BackColor = System.Drawing.Color.Brown;
            this.btnAddIngredient.FlatAppearance.BorderSize = 0;
            this.btnAddIngredient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnAddIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddIngredient.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddIngredient.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnAddIngredient.Location = new System.Drawing.Point(876, 338);
            this.btnAddIngredient.Name = "btnAddIngredient";
            this.btnAddIngredient.Size = new System.Drawing.Size(340, 81);
            this.btnAddIngredient.TabIndex = 32;
            this.btnAddIngredient.Text = "Добавить / изменить ингредиент";
            this.btnAddIngredient.UseVisualStyleBackColor = false;
            this.btnAddIngredient.Click += new System.EventHandler(this.btnAddIngredient_Click);
            // 
            // btnRemoveIngredient
            // 
            this.btnRemoveIngredient.BackColor = System.Drawing.Color.Brown;
            this.btnRemoveIngredient.FlatAppearance.BorderSize = 0;
            this.btnRemoveIngredient.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnRemoveIngredient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveIngredient.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveIngredient.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnRemoveIngredient.Location = new System.Drawing.Point(876, 437);
            this.btnRemoveIngredient.Name = "btnRemoveIngredient";
            this.btnRemoveIngredient.Size = new System.Drawing.Size(340, 59);
            this.btnRemoveIngredient.TabIndex = 33;
            this.btnRemoveIngredient.Text = "Удалить ингредиент";
            this.btnRemoveIngredient.UseVisualStyleBackColor = false;
            this.btnRemoveIngredient.Click += new System.EventHandler(this.btnRemoveIngredient_Click);
            // 
            // btnCheckRecipe
            // 
            this.btnCheckRecipe.BackColor = System.Drawing.Color.Brown;
            this.btnCheckRecipe.FlatAppearance.BorderSize = 0;
            this.btnCheckRecipe.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnCheckRecipe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckRecipe.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckRecipe.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnCheckRecipe.Location = new System.Drawing.Point(876, 512);
            this.btnCheckRecipe.Name = "btnCheckRecipe";
            this.btnCheckRecipe.Size = new System.Drawing.Size(340, 59);
            this.btnCheckRecipe.TabIndex = 34;
            this.btnCheckRecipe.Text = "Проверить рецепт";
            this.btnCheckRecipe.UseVisualStyleBackColor = false;
            this.btnCheckRecipe.Click += new System.EventHandler(this.btnCheckRecipe_Click);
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
            this.btnClose.Location = new System.Drawing.Point(876, 650);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(340, 59);
            this.btnClose.TabIndex = 35;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // FormRecipeManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 764);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCheckRecipe);
            this.Controls.Add(this.btnRemoveIngredient);
            this.Controls.Add(this.btnAddIngredient);
            this.Controls.Add(this.lblSellingPrice);
            this.Controls.Add(this.lblCostPrice);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.dgvRecipe);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbIngredients);
            this.Controls.Add(this.lstDishes);
            this.Name = "FormRecipeManagement";
            this.Text = "FormRecipeManagement";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecipe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstDishes;
        private System.Windows.Forms.ComboBox cmbIngredients;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvRecipe;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblCostPrice;
        private System.Windows.Forms.Label lblSellingPrice;
        private System.Windows.Forms.Button btnAddIngredient;
        private System.Windows.Forms.Button btnRemoveIngredient;
        private System.Windows.Forms.Button btnCheckRecipe;
        private System.Windows.Forms.Button btnClose;
    }
}