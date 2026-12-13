namespace RestaurantMenu.Forms
{
    partial class DishCard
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDishName = new System.Windows.Forms.Label();
            this.lblDishComposition = new System.Windows.Forms.Label();
            this.lblDishPrice = new System.Windows.Forms.Label();
            this.lblDishAvailability = new System.Windows.Forms.Label();
            this.btnAddDish = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblDishName
            // 
            this.lblDishName.AutoSize = true;
            this.lblDishName.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDishName.ForeColor = System.Drawing.Color.Maroon;
            this.lblDishName.Location = new System.Drawing.Point(3, 0);
            this.lblDishName.Name = "lblDishName";
            this.lblDishName.Size = new System.Drawing.Size(188, 36);
            this.lblDishName.TabIndex = 43;
            this.lblDishName.Text = "Название блюда";
            // 
            // lblDishComposition
            // 
            this.lblDishComposition.AutoEllipsis = true;
            this.lblDishComposition.Font = new System.Drawing.Font("Greengoth", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDishComposition.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblDishComposition.Location = new System.Drawing.Point(3, 36);
            this.lblDishComposition.Name = "lblDishComposition";
            this.lblDishComposition.Size = new System.Drawing.Size(281, 36);
            this.lblDishComposition.TabIndex = 44;
            this.lblDishComposition.Text = "Состав";
            // 
            // lblDishPrice
            // 
            this.lblDishPrice.AutoSize = true;
            this.lblDishPrice.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDishPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblDishPrice.Location = new System.Drawing.Point(3, 72);
            this.lblDishPrice.Name = "lblDishPrice";
            this.lblDishPrice.Size = new System.Drawing.Size(68, 36);
            this.lblDishPrice.TabIndex = 45;
            this.lblDishPrice.Text = "Цена";
            // 
            // lblDishAvailability
            // 
            this.lblDishAvailability.AutoSize = true;
            this.lblDishAvailability.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDishAvailability.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblDishAvailability.Location = new System.Drawing.Point(3, 108);
            this.lblDishAvailability.Name = "lblDishAvailability";
            this.lblDishAvailability.Size = new System.Drawing.Size(119, 36);
            this.lblDishAvailability.TabIndex = 46;
            this.lblDishAvailability.Text = "Доступно";
            // 
            // btnAddDish
            // 
            this.btnAddDish.BackColor = System.Drawing.Color.LightSalmon;
            this.btnAddDish.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddDish.FlatAppearance.BorderSize = 0;
            this.btnAddDish.FlatAppearance.MouseOverBackColor = System.Drawing.Color.OrangeRed;
            this.btnAddDish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDish.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddDish.ForeColor = System.Drawing.Color.Maroon;
            this.btnAddDish.Location = new System.Drawing.Point(159, 108);
            this.btnAddDish.Name = "btnAddDish";
            this.btnAddDish.Size = new System.Drawing.Size(125, 36);
            this.btnAddDish.TabIndex = 50;
            this.btnAddDish.Text = "Добавить";
            this.btnAddDish.UseVisualStyleBackColor = false;
            this.btnAddDish.Click += new System.EventHandler(this.btnAddDish_Click);
            // 
            // DishCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnAddDish);
            this.Controls.Add(this.lblDishAvailability);
            this.Controls.Add(this.lblDishPrice);
            this.Controls.Add(this.lblDishComposition);
            this.Controls.Add(this.lblDishName);
            this.MinimumSize = new System.Drawing.Size(250, 140);
            this.Name = "DishCard";
            this.Size = new System.Drawing.Size(298, 158);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDishName;
        private System.Windows.Forms.Label lblDishComposition;
        private System.Windows.Forms.Label lblDishPrice;
        private System.Windows.Forms.Label lblDishAvailability;
        private System.Windows.Forms.Button btnAddDish;
    }
}
