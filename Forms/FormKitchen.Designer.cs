namespace RestaurantMenu.Forms
{
    partial class FormKitchen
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
            this.lblKitchenTitle = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlWaiting = new System.Windows.Forms.Panel();
            this.flpWaiting = new System.Windows.Forms.FlowLayoutPanel();
            this.lblWaiting = new System.Windows.Forms.Label();
            this.pnlCooking = new System.Windows.Forms.Panel();
            this.flpCooking = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCooking = new System.Windows.Forms.Label();
            this.pnlReady = new System.Windows.Forms.Panel();
            this.flpReady = new System.Windows.Forms.FlowLayoutPanel();
            this.lblReady = new System.Windows.Forms.Label();
            this.pnlWaiting.SuspendLayout();
            this.pnlCooking.SuspendLayout();
            this.pnlReady.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblKitchenTitle
            // 
            this.lblKitchenTitle.AutoSize = true;
            this.lblKitchenTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKitchenTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.lblKitchenTitle.Location = new System.Drawing.Point(12, 9);
            this.lblKitchenTitle.Name = "lblKitchenTitle";
            this.lblKitchenTitle.Size = new System.Drawing.Size(231, 36);
            this.lblKitchenTitle.TabIndex = 49;
            this.lblKitchenTitle.Text = "ЗАКАЗЫ НА КУХНЕ";
            this.lblKitchenTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBack
            // 
            this.btnBack.AutoSize = true;
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.btnBack.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(65)))), ((int)(((byte)(65)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.Brown;
            this.btnBack.Location = new System.Drawing.Point(18, 723);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(281, 59);
            this.btnBack.TabIndex = 51;
            this.btnBack.Text = "Назад";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pnlWaiting
            // 
            this.pnlWaiting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlWaiting.Controls.Add(this.flpWaiting);
            this.pnlWaiting.Controls.Add(this.lblWaiting);
            this.pnlWaiting.Font = new System.Drawing.Font("Greengoth", 16F);
            this.pnlWaiting.ForeColor = System.Drawing.Color.Brown;
            this.pnlWaiting.Location = new System.Drawing.Point(99, 44);
            this.pnlWaiting.Name = "pnlWaiting";
            this.pnlWaiting.Size = new System.Drawing.Size(400, 672);
            this.pnlWaiting.TabIndex = 52;
            // 
            // flpWaiting
            // 
            this.flpWaiting.AutoScroll = true;
            this.flpWaiting.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpWaiting.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpWaiting.Location = new System.Drawing.Point(0, 43);
            this.flpWaiting.Name = "flpWaiting";
            this.flpWaiting.Size = new System.Drawing.Size(398, 627);
            this.flpWaiting.TabIndex = 44;
            this.flpWaiting.WrapContents = false;
            // 
            // lblWaiting
            // 
            this.lblWaiting.AutoSize = true;
            this.lblWaiting.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWaiting.Location = new System.Drawing.Point(3, 4);
            this.lblWaiting.Name = "lblWaiting";
            this.lblWaiting.Size = new System.Drawing.Size(138, 36);
            this.lblWaiting.TabIndex = 35;
            this.lblWaiting.Text = "ОЖИДАЮТ";
            // 
            // pnlCooking
            // 
            this.pnlCooking.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCooking.Controls.Add(this.flpCooking);
            this.pnlCooking.Controls.Add(this.lblCooking);
            this.pnlCooking.Font = new System.Drawing.Font("Greengoth", 16F);
            this.pnlCooking.ForeColor = System.Drawing.Color.Brown;
            this.pnlCooking.Location = new System.Drawing.Point(504, 44);
            this.pnlCooking.Name = "pnlCooking";
            this.pnlCooking.Size = new System.Drawing.Size(400, 672);
            this.pnlCooking.TabIndex = 53;
            // 
            // flpCooking
            // 
            this.flpCooking.AutoScroll = true;
            this.flpCooking.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpCooking.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpCooking.Location = new System.Drawing.Point(0, 43);
            this.flpCooking.Name = "flpCooking";
            this.flpCooking.Size = new System.Drawing.Size(398, 627);
            this.flpCooking.TabIndex = 44;
            this.flpCooking.WrapContents = false;
            // 
            // lblCooking
            // 
            this.lblCooking.AutoSize = true;
            this.lblCooking.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCooking.Location = new System.Drawing.Point(3, 4);
            this.lblCooking.Name = "lblCooking";
            this.lblCooking.Size = new System.Drawing.Size(148, 36);
            this.lblCooking.TabIndex = 35;
            this.lblCooking.Text = "ГОТОВЯТСЯ";
            // 
            // pnlReady
            // 
            this.pnlReady.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlReady.Controls.Add(this.flpReady);
            this.pnlReady.Controls.Add(this.lblReady);
            this.pnlReady.Font = new System.Drawing.Font("Greengoth", 16F);
            this.pnlReady.ForeColor = System.Drawing.Color.Brown;
            this.pnlReady.Location = new System.Drawing.Point(910, 43);
            this.pnlReady.Name = "pnlReady";
            this.pnlReady.Size = new System.Drawing.Size(400, 672);
            this.pnlReady.TabIndex = 54;
            // 
            // flpReady
            // 
            this.flpReady.AutoScroll = true;
            this.flpReady.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpReady.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpReady.Location = new System.Drawing.Point(0, 43);
            this.flpReady.Name = "flpReady";
            this.flpReady.Size = new System.Drawing.Size(398, 627);
            this.flpReady.TabIndex = 44;
            this.flpReady.WrapContents = false;
            // 
            // lblReady
            // 
            this.lblReady.AutoSize = true;
            this.lblReady.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReady.Location = new System.Drawing.Point(3, 4);
            this.lblReady.Name = "lblReady";
            this.lblReady.Size = new System.Drawing.Size(108, 36);
            this.lblReady.TabIndex = 35;
            this.lblReady.Text = "ГОТОВЫ";
            // 
            // FormKitchen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1378, 794);
            this.Controls.Add(this.pnlReady);
            this.Controls.Add(this.pnlCooking);
            this.Controls.Add(this.pnlWaiting);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblKitchenTitle);
            this.MinimumSize = new System.Drawing.Size(1100, 650);
            this.Name = "FormKitchen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Кухня – текущие заказы";
            this.pnlWaiting.ResumeLayout(false);
            this.pnlWaiting.PerformLayout();
            this.pnlCooking.ResumeLayout(false);
            this.pnlCooking.PerformLayout();
            this.pnlReady.ResumeLayout(false);
            this.pnlReady.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKitchenTitle;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel pnlWaiting;
        private System.Windows.Forms.Label lblWaiting;
        private System.Windows.Forms.FlowLayoutPanel flpWaiting;
        private System.Windows.Forms.Panel pnlCooking;
        private System.Windows.Forms.FlowLayoutPanel flpCooking;
        private System.Windows.Forms.Label lblCooking;
        private System.Windows.Forms.Panel pnlReady;
        private System.Windows.Forms.FlowLayoutPanel flpReady;
        private System.Windows.Forms.Label lblReady;
    }
}