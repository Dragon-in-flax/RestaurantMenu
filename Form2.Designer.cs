namespace RestaurantMenu
{
    partial class Form2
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
            this.chkWaiter = new System.Windows.Forms.CheckBox();
            this.chkChef = new System.Windows.Forms.CheckBox();
            this.cmbSelectEmployee = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chkSubMenu = new System.Windows.Forms.CheckBox();
            this.chkSubHR = new System.Windows.Forms.CheckBox();
            this.btnHire = new System.Windows.Forms.Button();
            this.btnFire = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.rtbHistory = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // chkWaiter
            // 
            this.chkWaiter.AutoSize = true;
            this.chkWaiter.BackColor = System.Drawing.Color.DarkRed;
            this.chkWaiter.Font = new System.Drawing.Font("CyrillicGothSHA", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkWaiter.ForeColor = System.Drawing.Color.SeaShell;
            this.chkWaiter.Location = new System.Drawing.Point(52, 86);
            this.chkWaiter.Name = "chkWaiter";
            this.chkWaiter.Size = new System.Drawing.Size(212, 45);
            this.chkWaiter.TabIndex = 0;
            this.chkWaiter.Text = "Официанты";
            this.chkWaiter.UseVisualStyleBackColor = false;
            this.chkWaiter.CheckedChanged += new System.EventHandler(this.chkGroup_CheckedChanged);
            // 
            // chkChef
            // 
            this.chkChef.AutoSize = true;
            this.chkChef.BackColor = System.Drawing.Color.DarkRed;
            this.chkChef.Font = new System.Drawing.Font("CyrillicGothSHA", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkChef.ForeColor = System.Drawing.Color.SeaShell;
            this.chkChef.Location = new System.Drawing.Point(52, 137);
            this.chkChef.Name = "chkChef";
            this.chkChef.Size = new System.Drawing.Size(141, 45);
            this.chkChef.TabIndex = 1;
            this.chkChef.Text = "Повара";
            this.chkChef.UseVisualStyleBackColor = false;
            this.chkChef.CheckedChanged += new System.EventHandler(this.chkGroup_CheckedChanged);
            // 
            // cmbSelectEmployee
            // 
            this.cmbSelectEmployee.BackColor = System.Drawing.Color.PeachPuff;
            this.cmbSelectEmployee.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSelectEmployee.FormattingEnabled = true;
            this.cmbSelectEmployee.Location = new System.Drawing.Point(52, 307);
            this.cmbSelectEmployee.Name = "cmbSelectEmployee";
            this.cmbSelectEmployee.Size = new System.Drawing.Size(423, 44);
            this.cmbSelectEmployee.TabIndex = 2;
            this.cmbSelectEmployee.SelectedIndexChanged += new System.EventHandler(this.cmbSelectEmployee_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(46, 47);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(420, 36);
            this.label5.TabIndex = 17;
            this.label5.Text = "Просмотр уведомлений (группы лиц)";
            // 
            // btnShowAll
            // 
            this.btnShowAll.BackColor = System.Drawing.Color.PeachPuff;
            this.btnShowAll.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAll.ForeColor = System.Drawing.Color.Brown;
            this.btnShowAll.Location = new System.Drawing.Point(52, 188);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(395, 59);
            this.btnShowAll.TabIndex = 18;
            this.btnShowAll.Text = "Показать уведомления";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 259);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(375, 36);
            this.label1.TabIndex = 19;
            this.label1.Text = "Просмотр отдельного сотрудника";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Greengoth", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkRed;
            this.label2.Location = new System.Drawing.Point(47, 490);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(177, 44);
            this.label2.TabIndex = 20;
            this.label2.Text = "Сотрудники";
            // 
            // txtName
            // 
            this.txtName.BackColor = System.Drawing.Color.Coral;
            this.txtName.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtName.Location = new System.Drawing.Point(49, 578);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(426, 41);
            this.txtName.TabIndex = 21;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(46, 539);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 36);
            this.label3.TabIndex = 22;
            this.label3.Text = "Имя:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(49, 621);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 36);
            this.label4.TabIndex = 24;
            this.label4.Text = "Роль:";
            // 
            // cmbRole
            // 
            this.cmbRole.BackColor = System.Drawing.Color.Coral;
            this.cmbRole.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Location = new System.Drawing.Point(52, 660);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(423, 44);
            this.cmbRole.TabIndex = 25;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(531, 578);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(293, 36);
            this.label6.TabIndex = 26;
            this.label6.Text = "Подписка на уведомления";
            // 
            // chkSubMenu
            // 
            this.chkSubMenu.AutoSize = true;
            this.chkSubMenu.BackColor = System.Drawing.Color.Brown;
            this.chkSubMenu.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSubMenu.ForeColor = System.Drawing.Color.LemonChiffon;
            this.chkSubMenu.Location = new System.Drawing.Point(537, 667);
            this.chkSubMenu.Name = "chkSubMenu";
            this.chkSubMenu.Size = new System.Drawing.Size(230, 40);
            this.chkSubMenu.TabIndex = 28;
            this.chkSubMenu.Text = "Обновление меню";
            this.chkSubMenu.UseVisualStyleBackColor = false;
            this.chkSubMenu.CheckedChanged += new System.EventHandler(this.chkSubMenu_CheckedChanged);
            // 
            // chkSubHR
            // 
            this.chkSubHR.AutoSize = true;
            this.chkSubHR.BackColor = System.Drawing.Color.Brown;
            this.chkSubHR.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkSubHR.ForeColor = System.Drawing.Color.LemonChiffon;
            this.chkSubHR.Location = new System.Drawing.Point(537, 616);
            this.chkSubHR.Name = "chkSubHR";
            this.chkSubHR.Size = new System.Drawing.Size(186, 40);
            this.chkSubHR.TabIndex = 27;
            this.chkSubHR.Text = "Отдел Кадров";
            this.chkSubHR.UseVisualStyleBackColor = false;
            this.chkSubHR.CheckedChanged += new System.EventHandler(this.chkSubHR_CheckedChanged);
            // 
            // btnHire
            // 
            this.btnHire.BackColor = System.Drawing.Color.Brown;
            this.btnHire.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHire.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnHire.Location = new System.Drawing.Point(914, 597);
            this.btnHire.Name = "btnHire";
            this.btnHire.Size = new System.Drawing.Size(281, 59);
            this.btnHire.TabIndex = 29;
            this.btnHire.Text = "Нанять";
            this.btnHire.UseVisualStyleBackColor = false;
            this.btnHire.Click += new System.EventHandler(this.btnHire_Click);
            // 
            // btnFire
            // 
            this.btnFire.BackColor = System.Drawing.Color.Brown;
            this.btnFire.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFire.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnFire.Location = new System.Drawing.Point(914, 667);
            this.btnFire.Name = "btnFire";
            this.btnFire.Size = new System.Drawing.Size(281, 59);
            this.btnFire.TabIndex = 30;
            this.btnFire.Text = "Уволить";
            this.btnFire.UseVisualStyleBackColor = false;
            this.btnFire.Click += new System.EventHandler(this.btnFire_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.PeachPuff;
            this.btnExport.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExport.ForeColor = System.Drawing.Color.Brown;
            this.btnExport.Location = new System.Drawing.Point(537, 507);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(151, 49);
            this.btnExport.TabIndex = 31;
            this.btnExport.Text = "Экспорт";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // rtbHistory
            // 
            this.rtbHistory.BackColor = System.Drawing.Color.LightGoldenrodYellow;
            this.rtbHistory.Font = new System.Drawing.Font("Greengoth", 12F);
            this.rtbHistory.Location = new System.Drawing.Point(537, 47);
            this.rtbHistory.Name = "rtbHistory";
            this.rtbHistory.ReadOnly = true;
            this.rtbHistory.Size = new System.Drawing.Size(658, 463);
            this.rtbHistory.TabIndex = 32;
            this.rtbHistory.Text = "";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1228, 764);
            this.Controls.Add(this.rtbHistory);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnFire);
            this.Controls.Add(this.btnHire);
            this.Controls.Add(this.chkSubMenu);
            this.Controls.Add(this.chkSubHR);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbRole);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbSelectEmployee);
            this.Controls.Add(this.chkChef);
            this.Controls.Add(this.chkWaiter);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox chkWaiter;
        private System.Windows.Forms.CheckBox chkChef;
        private System.Windows.Forms.ComboBox cmbSelectEmployee;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chkSubMenu;
        private System.Windows.Forms.CheckBox chkSubHR;
        private System.Windows.Forms.Button btnHire;
        private System.Windows.Forms.Button btnFire;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.RichTextBox rtbHistory;
    }
}