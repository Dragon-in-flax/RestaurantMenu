namespace RestaurantMenu.Forms
{
    partial class OrderCard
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
            this.lblOrderNumber = new System.Windows.Forms.Label();
            this.lblOrderTime = new System.Windows.Forms.Label();
            this.lblOrderStatus = new System.Windows.Forms.Label();
            this.lblDishesTitle = new System.Windows.Forms.Label();
            this.rtbDishes = new System.Windows.Forms.RichTextBox();
            this.lblCommentTitle = new System.Windows.Forms.Label();
            this.lblComment = new System.Windows.Forms.Label();
            this.lblAllergiesTitle = new System.Windows.Forms.Label();
            this.lblAllergies = new System.Windows.Forms.Label();
            this.btnStartCooking = new System.Windows.Forms.Button();
            this.btnMarkReady = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblOrderNumber
            // 
            this.lblOrderNumber.AutoSize = true;
            this.lblOrderNumber.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblOrderNumber.Location = new System.Drawing.Point(93, 13);
            this.lblOrderNumber.Name = "lblOrderNumber";
            this.lblOrderNumber.Size = new System.Drawing.Size(161, 36);
            this.lblOrderNumber.TabIndex = 52;
            this.lblOrderNumber.Text = "Заказ №000";
            this.lblOrderNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrderTime
            // 
            this.lblOrderTime.AutoSize = true;
            this.lblOrderTime.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblOrderTime.Location = new System.Drawing.Point(3, 65);
            this.lblOrderTime.Name = "lblOrderTime";
            this.lblOrderTime.Size = new System.Drawing.Size(87, 36);
            this.lblOrderTime.TabIndex = 53;
            this.lblOrderTime.Text = "Время:";
            this.lblOrderTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblOrderStatus
            // 
            this.lblOrderStatus.AutoSize = true;
            this.lblOrderStatus.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOrderStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblOrderStatus.Location = new System.Drawing.Point(3, 101);
            this.lblOrderStatus.Name = "lblOrderStatus";
            this.lblOrderStatus.Size = new System.Drawing.Size(274, 36);
            this.lblOrderStatus.TabIndex = 54;
            this.lblOrderStatus.Text = "Ожидает приготовления";
            this.lblOrderStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDishesTitle
            // 
            this.lblDishesTitle.AutoSize = true;
            this.lblDishesTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDishesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblDishesTitle.Location = new System.Drawing.Point(3, 137);
            this.lblDishesTitle.Name = "lblDishesTitle";
            this.lblDishesTitle.Size = new System.Drawing.Size(92, 36);
            this.lblDishesTitle.TabIndex = 55;
            this.lblDishesTitle.Text = "Блюда:";
            this.lblDishesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rtbDishes
            // 
            this.rtbDishes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rtbDishes.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbDishes.Location = new System.Drawing.Point(101, 145);
            this.rtbDishes.Name = "rtbDishes";
            this.rtbDishes.ReadOnly = true;
            this.rtbDishes.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbDishes.Size = new System.Drawing.Size(244, 28);
            this.rtbDishes.TabIndex = 56;
            this.rtbDishes.Text = "пусто";
            // 
            // lblCommentTitle
            // 
            this.lblCommentTitle.AutoSize = true;
            this.lblCommentTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCommentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblCommentTitle.Location = new System.Drawing.Point(3, 198);
            this.lblCommentTitle.Name = "lblCommentTitle";
            this.lblCommentTitle.Size = new System.Drawing.Size(165, 36);
            this.lblCommentTitle.TabIndex = 57;
            this.lblCommentTitle.Text = "Комментарий:";
            this.lblCommentTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblComment
            // 
            this.lblComment.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComment.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblComment.Location = new System.Drawing.Point(37, 234);
            this.lblComment.Name = "lblComment";
            this.lblComment.Size = new System.Drawing.Size(53, 36);
            this.lblComment.TabIndex = 58;
            this.lblComment.Text = "Нет";
            this.lblComment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAllergiesTitle
            // 
            this.lblAllergiesTitle.AutoSize = true;
            this.lblAllergiesTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAllergiesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblAllergiesTitle.Location = new System.Drawing.Point(3, 270);
            this.lblAllergiesTitle.Name = "lblAllergiesTitle";
            this.lblAllergiesTitle.Size = new System.Drawing.Size(122, 36);
            this.lblAllergiesTitle.TabIndex = 59;
            this.lblAllergiesTitle.Text = "Аллергии:";
            this.lblAllergiesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAllergies
            // 
            this.lblAllergies.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAllergies.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblAllergies.Location = new System.Drawing.Point(37, 306);
            this.lblAllergies.Name = "lblAllergies";
            this.lblAllergies.Size = new System.Drawing.Size(139, 36);
            this.lblAllergies.TabIndex = 60;
            this.lblAllergies.Text = "Не указаны";
            this.lblAllergies.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStartCooking
            // 
            this.btnStartCooking.BackColor = System.Drawing.Color.LightSalmon;
            this.btnStartCooking.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnStartCooking.FlatAppearance.BorderSize = 0;
            this.btnStartCooking.FlatAppearance.MouseOverBackColor = System.Drawing.Color.OrangeRed;
            this.btnStartCooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartCooking.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartCooking.ForeColor = System.Drawing.Color.Maroon;
            this.btnStartCooking.Location = new System.Drawing.Point(9, 360);
            this.btnStartCooking.Name = "btnStartCooking";
            this.btnStartCooking.Size = new System.Drawing.Size(205, 36);
            this.btnStartCooking.TabIndex = 61;
            this.btnStartCooking.Text = "Начать приготовление";
            this.btnStartCooking.UseVisualStyleBackColor = false;
            this.btnStartCooking.Click += new System.EventHandler(this.btnStartCooking_Click);
            // 
            // btnMarkReady
            // 
            this.btnMarkReady.BackColor = System.Drawing.Color.LightSalmon;
            this.btnMarkReady.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnMarkReady.FlatAppearance.BorderSize = 0;
            this.btnMarkReady.FlatAppearance.MouseOverBackColor = System.Drawing.Color.OrangeRed;
            this.btnMarkReady.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkReady.Font = new System.Drawing.Font("Greengoth", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarkReady.ForeColor = System.Drawing.Color.Maroon;
            this.btnMarkReady.Location = new System.Drawing.Point(9, 414);
            this.btnMarkReady.Name = "btnMarkReady";
            this.btnMarkReady.Size = new System.Drawing.Size(205, 36);
            this.btnMarkReady.TabIndex = 62;
            this.btnMarkReady.Text = "Отметить как готовый";
            this.btnMarkReady.UseVisualStyleBackColor = false;
            this.btnMarkReady.Click += new System.EventHandler(this.btnMarkReady_Click);
            // 
            // OrderCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnMarkReady);
            this.Controls.Add(this.btnStartCooking);
            this.Controls.Add(this.lblAllergies);
            this.Controls.Add(this.lblAllergiesTitle);
            this.Controls.Add(this.lblComment);
            this.Controls.Add(this.lblCommentTitle);
            this.Controls.Add(this.rtbDishes);
            this.Controls.Add(this.lblDishesTitle);
            this.Controls.Add(this.lblOrderStatus);
            this.Controls.Add(this.lblOrderTime);
            this.Controls.Add(this.lblOrderNumber);
            this.MinimumSize = new System.Drawing.Size(300, 280);
            this.Name = "OrderCard";
            this.Size = new System.Drawing.Size(348, 463);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblOrderNumber;
        private System.Windows.Forms.Label lblOrderTime;
        private System.Windows.Forms.Label lblOrderStatus;
        private System.Windows.Forms.Label lblDishesTitle;
        private System.Windows.Forms.RichTextBox rtbDishes;
        private System.Windows.Forms.Label lblCommentTitle;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.Label lblAllergiesTitle;
        private System.Windows.Forms.Label lblAllergies;
        private System.Windows.Forms.Button btnStartCooking;
        private System.Windows.Forms.Button btnMarkReady;
    }
}
