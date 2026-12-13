namespace RestaurantMenu.Forms
{
    partial class FormChef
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
            this.btnExit = new System.Windows.Forms.Button();
            this.btnOpenKitchen = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWaitingTitle = new System.Windows.Forms.Label();
            this.lblWaitingOrders = new System.Windows.Forms.Label();
            this.lblCookingOrders = new System.Windows.Forms.Label();
            this.lblCookingTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.AutoSize = true;
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnExit.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.Brown;
            this.btnExit.Location = new System.Drawing.Point(195, 373);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(281, 59);
            this.btnExit.TabIndex = 50;
            this.btnExit.Text = "Выйти";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnOpenKitchen
            // 
            this.btnOpenKitchen.BackColor = System.Drawing.Color.Brown;
            this.btnOpenKitchen.FlatAppearance.BorderSize = 0;
            this.btnOpenKitchen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.btnOpenKitchen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenKitchen.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenKitchen.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnOpenKitchen.Location = new System.Drawing.Point(195, 260);
            this.btnOpenKitchen.Name = "btnOpenKitchen";
            this.btnOpenKitchen.Size = new System.Drawing.Size(281, 59);
            this.btnOpenKitchen.TabIndex = 49;
            this.btnOpenKitchen.Text = "Открыть кухню";
            this.btnOpenKitchen.UseVisualStyleBackColor = false;
            this.btnOpenKitchen.Click += new System.EventHandler(this.btnOpenKitchen_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblTitle.Location = new System.Drawing.Point(173, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(303, 36);
            this.lblTitle.TabIndex = 48;
            this.lblTitle.Text = "РАБОЧЕЕ МЕСТО ПОВАРА";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWaitingTitle
            // 
            this.lblWaitingTitle.AutoSize = true;
            this.lblWaitingTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWaitingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblWaitingTitle.Location = new System.Drawing.Point(12, 105);
            this.lblWaitingTitle.Name = "lblWaitingTitle";
            this.lblWaitingTitle.Size = new System.Drawing.Size(288, 36);
            this.lblWaitingTitle.TabIndex = 51;
            this.lblWaitingTitle.Text = "Ожидают приготовления:";
            this.lblWaitingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWaitingOrders
            // 
            this.lblWaitingOrders.AutoSize = true;
            this.lblWaitingOrders.Font = new System.Drawing.Font("Greengoth", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWaitingOrders.ForeColor = System.Drawing.Color.Maroon;
            this.lblWaitingOrders.Location = new System.Drawing.Point(306, 105);
            this.lblWaitingOrders.Name = "lblWaitingOrders";
            this.lblWaitingOrders.Size = new System.Drawing.Size(38, 44);
            this.lblWaitingOrders.TabIndex = 52;
            this.lblWaitingOrders.Text = "0";
            this.lblWaitingOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCookingOrders
            // 
            this.lblCookingOrders.AutoSize = true;
            this.lblCookingOrders.Font = new System.Drawing.Font("Greengoth", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCookingOrders.ForeColor = System.Drawing.Color.Maroon;
            this.lblCookingOrders.Location = new System.Drawing.Point(306, 169);
            this.lblCookingOrders.Name = "lblCookingOrders";
            this.lblCookingOrders.Size = new System.Drawing.Size(38, 44);
            this.lblCookingOrders.TabIndex = 54;
            this.lblCookingOrders.Text = "0";
            this.lblCookingOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCookingTitle
            // 
            this.lblCookingTitle.AutoSize = true;
            this.lblCookingTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCookingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblCookingTitle.Location = new System.Drawing.Point(170, 169);
            this.lblCookingTitle.Name = "lblCookingTitle";
            this.lblCookingTitle.Size = new System.Drawing.Size(130, 36);
            this.lblCookingTitle.TabIndex = 53;
            this.lblCookingTitle.Text = "Готовятся:";
            this.lblCookingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormChef
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(678, 444);
            this.Controls.Add(this.lblCookingOrders);
            this.Controls.Add(this.lblCookingTitle);
            this.Controls.Add(this.lblWaitingOrders);
            this.Controls.Add(this.lblWaitingTitle);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnOpenKitchen);
            this.Controls.Add(this.lblTitle);
            this.MaximizeBox = false;
            this.Name = "FormChef";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Рабочее место повара";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnOpenKitchen;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWaitingTitle;
        private System.Windows.Forms.Label lblWaitingOrders;
        private System.Windows.Forms.Label lblCookingOrders;
        private System.Windows.Forms.Label lblCookingTitle;
    }
}