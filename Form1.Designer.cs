namespace RestaurantMenu
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtOutput = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnManageIngredients = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtComposition = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lstDishes = new System.Windows.Forms.ListBox();
            this.cmbFormat = new System.Windows.Forms.ComboBox();
            this.textBox = new System.Windows.Forms.TextBox();
            this.pictureBox = new System.Windows.Forms.PictureBox();
            this.btnOpenSubscribers = new System.Windows.Forms.Button();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.btnManageMenu = new System.Windows.Forms.Button();
            this.btnManageRecipes = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // txtOutput
            // 
            this.txtOutput.BackColor = System.Drawing.Color.PeachPuff;
            this.txtOutput.FlatAppearance.BorderSize = 0;
            this.txtOutput.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.txtOutput.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.txtOutput.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.txtOutput.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOutput.ForeColor = System.Drawing.Color.Brown;
            this.txtOutput.Location = new System.Drawing.Point(804, 391);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.Size = new System.Drawing.Size(395, 59);
            this.txtOutput.TabIndex = 0;
            this.txtOutput.Text = "Сформировать список блюд";
            this.txtOutput.UseVisualStyleBackColor = false;
            this.txtOutput.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.PeachPuff;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.ForeColor = System.Drawing.Color.Brown;
            this.btnAdd.Location = new System.Drawing.Point(20, 693);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(395, 59);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Добавить блюдо";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(14, 352);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 36);
            this.label1.TabIndex = 2;
            this.label1.Text = "Название";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(14, 435);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 36);
            this.label2.TabIndex = 3;
            this.label2.Text = "Категория";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(14, 518);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 36);
            this.label3.TabIndex = 4;
            this.label3.Text = "Состав";
            // 
            // btnManageIngredients
            // 
            this.btnManageIngredients.BackColor = System.Drawing.Color.PeachPuff;
            this.btnManageIngredients.FlatAppearance.BorderSize = 0;
            this.btnManageIngredients.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnManageIngredients.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.btnManageIngredients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageIngredients.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageIngredients.ForeColor = System.Drawing.Color.Brown;
            this.btnManageIngredients.Location = new System.Drawing.Point(804, 22);
            this.btnManageIngredients.Name = "btnManageIngredients";
            this.btnManageIngredients.Size = new System.Drawing.Size(395, 59);
            this.btnManageIngredients.TabIndex = 5;
            this.btnManageIngredients.Text = "Ингредиенты";
            this.btnManageIngredients.UseVisualStyleBackColor = false;
            this.btnManageIngredients.Click += new System.EventHandler(this.btnManageIngredients_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(14, 601);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 36);
            this.label4.TabIndex = 6;
            this.label4.Text = "Цена";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.SandyBrown;
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(20, 391);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(417, 41);
            this.txtName.TabIndex = 7;
            // 
            // txtComposition
            // 
            this.txtComposition.BackColor = System.Drawing.Color.SandyBrown;
            this.txtComposition.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComposition.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComposition.Location = new System.Drawing.Point(20, 557);
            this.txtComposition.Name = "txtComposition";
            this.txtComposition.Size = new System.Drawing.Size(417, 41);
            this.txtComposition.TabIndex = 9;
            // 
            // txtPrice
            // 
            this.txtPrice.BackColor = System.Drawing.Color.SandyBrown;
            this.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrice.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrice.Location = new System.Drawing.Point(20, 640);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(417, 41);
            this.txtPrice.TabIndex = 10;
            // 
            // lstDishes
            // 
            this.lstDishes.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.lstDishes.Font = new System.Drawing.Font("1 Blackmoor LET", 16F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lstDishes.FormattingEnabled = true;
            this.lstDishes.ItemHeight = 35;
            this.lstDishes.Location = new System.Drawing.Point(16, 21);
            this.lstDishes.Name = "lstDishes";
            this.lstDishes.Size = new System.Drawing.Size(421, 319);
            this.lstDishes.TabIndex = 11;
            // 
            // cmbFormat
            // 
            this.cmbFormat.BackColor = System.Drawing.Color.PeachPuff;
            this.cmbFormat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFormat.FormattingEnabled = true;
            this.cmbFormat.Location = new System.Drawing.Point(804, 456);
            this.cmbFormat.Name = "cmbFormat";
            this.cmbFormat.Size = new System.Drawing.Size(395, 28);
            this.cmbFormat.TabIndex = 12;
            // 
            // textBox
            // 
            this.textBox.BackColor = System.Drawing.Color.Brown;
            this.textBox.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox.ForeColor = System.Drawing.Color.Bisque;
            this.textBox.Location = new System.Drawing.Point(554, 490);
            this.textBox.Multiline = true;
            this.textBox.Name = "textBox";
            this.textBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox.Size = new System.Drawing.Size(645, 259);
            this.textBox.TabIndex = 13;
            // 
            // pictureBox
            // 
            this.pictureBox.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox.Image")));
            this.pictureBox.Location = new System.Drawing.Point(458, 21);
            this.pictureBox.Name = "pictureBox";
            this.pictureBox.Size = new System.Drawing.Size(323, 319);
            this.pictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox.TabIndex = 14;
            this.pictureBox.TabStop = false;
            // 
            // btnOpenSubscribers
            // 
            this.btnOpenSubscribers.BackColor = System.Drawing.Color.PeachPuff;
            this.btnOpenSubscribers.FlatAppearance.BorderSize = 0;
            this.btnOpenSubscribers.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnOpenSubscribers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.btnOpenSubscribers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenSubscribers.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenSubscribers.ForeColor = System.Drawing.Color.Brown;
            this.btnOpenSubscribers.Location = new System.Drawing.Point(804, 109);
            this.btnOpenSubscribers.Name = "btnOpenSubscribers";
            this.btnOpenSubscribers.Size = new System.Drawing.Size(395, 59);
            this.btnOpenSubscribers.TabIndex = 15;
            this.btnOpenSubscribers.Text = "Управление подписчиками";
            this.btnOpenSubscribers.UseVisualStyleBackColor = false;
            this.btnOpenSubscribers.Click += new System.EventHandler(this.btnOpenSubscribers_Click);
            // 
            // cmbCategory
            // 
            this.cmbCategory.BackColor = System.Drawing.Color.SandyBrown;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCategory.Font = new System.Drawing.Font("Greengoth", 16F);
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(20, 474);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(417, 44);
            this.cmbCategory.TabIndex = 16;
            // 
            // btnManageMenu
            // 
            this.btnManageMenu.BackColor = System.Drawing.Color.PeachPuff;
            this.btnManageMenu.FlatAppearance.BorderSize = 0;
            this.btnManageMenu.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnManageMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.btnManageMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageMenu.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageMenu.ForeColor = System.Drawing.Color.Brown;
            this.btnManageMenu.Location = new System.Drawing.Point(804, 191);
            this.btnManageMenu.Name = "btnManageMenu";
            this.btnManageMenu.Size = new System.Drawing.Size(395, 59);
            this.btnManageMenu.TabIndex = 17;
            this.btnManageMenu.Text = "Управление меню";
            this.btnManageMenu.UseVisualStyleBackColor = false;
            this.btnManageMenu.Click += new System.EventHandler(this.btnManageMenu_Click);
            // 
            // btnManageRecipes
            // 
            this.btnManageRecipes.BackColor = System.Drawing.Color.PeachPuff;
            this.btnManageRecipes.FlatAppearance.BorderSize = 0;
            this.btnManageRecipes.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gold;
            this.btnManageRecipes.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gold;
            this.btnManageRecipes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageRecipes.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageRecipes.ForeColor = System.Drawing.Color.Brown;
            this.btnManageRecipes.Location = new System.Drawing.Point(804, 281);
            this.btnManageRecipes.Name = "btnManageRecipes";
            this.btnManageRecipes.Size = new System.Drawing.Size(395, 59);
            this.btnManageRecipes.TabIndex = 18;
            this.btnManageRecipes.Text = "Управление рецептами";
            this.btnManageRecipes.UseVisualStyleBackColor = false;
            this.btnManageRecipes.Click += new System.EventHandler(this.btnManageRecipes_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1228, 764);
            this.Controls.Add(this.btnManageRecipes);
            this.Controls.Add(this.btnManageMenu);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.btnOpenSubscribers);
            this.Controls.Add(this.pictureBox);
            this.Controls.Add(this.textBox);
            this.Controls.Add(this.cmbFormat);
            this.Controls.Add(this.lstDishes);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtComposition);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnManageIngredients);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtOutput);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button txtOutput;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnManageIngredients;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtComposition;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.ListBox lstDishes;
        private System.Windows.Forms.ComboBox cmbFormat;
        private System.Windows.Forms.TextBox textBox;
        private System.Windows.Forms.PictureBox pictureBox;
        private System.Windows.Forms.Button btnOpenSubscribers;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Button btnManageMenu;
        private System.Windows.Forms.Button btnManageRecipes;
    }
}

