namespace RestaurantMenu
{
    partial class FormEmployeeManagement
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnAddEmployee = new System.Windows.Forms.Button();
            this.btnDeleteEmployee = new System.Windows.Forms.Button();
            this.pnlEmployees = new System.Windows.Forms.Panel();
            this.pnlHistory = new System.Windows.Forms.Panel();
            this.dgvEmployees = new System.Windows.Forms.DataGridView();
            this.colEmployeeId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmployeeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmployeeRole = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colSubscribeMenu = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colSubscribeHR = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblHistoryTitle = new System.Windows.Forms.Label();
            this.rtbHistory = new System.Windows.Forms.RichTextBox();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnExportHistory = new System.Windows.Forms.Button();
            this.pnlEmployees.SuspendLayout();
            this.pnlHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAddEmployee
            // 
            this.btnAddEmployee.BackColor = System.Drawing.Color.Brown;
            this.btnAddEmployee.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddEmployee.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnAddEmployee.Location = new System.Drawing.Point(3, 595);
            this.btnAddEmployee.Name = "btnAddEmployee";
            this.btnAddEmployee.Size = new System.Drawing.Size(281, 59);
            this.btnAddEmployee.TabIndex = 29;
            this.btnAddEmployee.Text = "Нанять";
            this.btnAddEmployee.UseVisualStyleBackColor = false;
            this.btnAddEmployee.Click += new System.EventHandler(this.btnAddEmployee_Click);
            // 
            // btnDeleteEmployee
            // 
            this.btnDeleteEmployee.BackColor = System.Drawing.Color.Brown;
            this.btnDeleteEmployee.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteEmployee.ForeColor = System.Drawing.Color.LemonChiffon;
            this.btnDeleteEmployee.Location = new System.Drawing.Point(312, 595);
            this.btnDeleteEmployee.Name = "btnDeleteEmployee";
            this.btnDeleteEmployee.Size = new System.Drawing.Size(281, 59);
            this.btnDeleteEmployee.TabIndex = 30;
            this.btnDeleteEmployee.Text = "Уволить";
            this.btnDeleteEmployee.UseVisualStyleBackColor = false;
            this.btnDeleteEmployee.Click += new System.EventHandler(this.btnDeleteEmployee_Click);
            // 
            // pnlEmployees
            // 
            this.pnlEmployees.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEmployees.Controls.Add(this.dgvEmployees);
            this.pnlEmployees.Controls.Add(this.btnAddEmployee);
            this.pnlEmployees.Controls.Add(this.btnDeleteEmployee);
            this.pnlEmployees.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlEmployees.ForeColor = System.Drawing.Color.Maroon;
            this.pnlEmployees.Location = new System.Drawing.Point(12, 12);
            this.pnlEmployees.Name = "pnlEmployees";
            this.pnlEmployees.Size = new System.Drawing.Size(608, 670);
            this.pnlEmployees.TabIndex = 33;
            // 
            // pnlHistory
            // 
            this.pnlHistory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHistory.Controls.Add(this.btnExportHistory);
            this.pnlHistory.Controls.Add(this.btnShowAll);
            this.pnlHistory.Controls.Add(this.lblHistoryTitle);
            this.pnlHistory.Controls.Add(this.rtbHistory);
            this.pnlHistory.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlHistory.ForeColor = System.Drawing.Color.Maroon;
            this.pnlHistory.Location = new System.Drawing.Point(626, 12);
            this.pnlHistory.Name = "pnlHistory";
            this.pnlHistory.Size = new System.Drawing.Size(540, 670);
            this.pnlHistory.TabIndex = 34;
            // 
            // dgvEmployees
            // 
            this.dgvEmployees.AllowUserToAddRows = false;
            this.dgvEmployees.AllowUserToDeleteRows = false;
            this.dgvEmployees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployees.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Greengoth", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEmployees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmployees.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEmployeeId,
            this.colEmployeeName,
            this.colEmployeeRole,
            this.colSubscribeMenu,
            this.colSubscribeHR});
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Maroon;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.Info;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvEmployees.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgvEmployees.Location = new System.Drawing.Point(12, 29);
            this.dgvEmployees.MultiSelect = false;
            this.dgvEmployees.Name = "dgvEmployees";
            this.dgvEmployees.RowHeadersVisible = false;
            this.dgvEmployees.RowHeadersWidth = 62;
            this.dgvEmployees.RowTemplate.Height = 28;
            this.dgvEmployees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployees.Size = new System.Drawing.Size(581, 560);
            this.dgvEmployees.TabIndex = 49;
            this.dgvEmployees.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvEmployees_CellValueChanged);
            this.dgvEmployees.CurrentCellDirtyStateChanged += new System.EventHandler(this.dgvEmployees_CurrentCellDirtyStateChanged);
            this.dgvEmployees.SelectionChanged += new System.EventHandler(this.dgvEmployees_SelectionChanged);
            // 
            // colEmployeeId
            // 
            this.colEmployeeId.HeaderText = "ID";
            this.colEmployeeId.MinimumWidth = 8;
            this.colEmployeeId.Name = "colEmployeeId";
            this.colEmployeeId.ReadOnly = true;
            // 
            // colEmployeeName
            // 
            this.colEmployeeName.HeaderText = "Имя";
            this.colEmployeeName.MinimumWidth = 8;
            this.colEmployeeName.Name = "colEmployeeName";
            // 
            // colEmployeeRole
            // 
            this.colEmployeeRole.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.colEmployeeRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colEmployeeRole.HeaderText = "Роль";
            this.colEmployeeRole.MinimumWidth = 8;
            this.colEmployeeRole.Name = "colEmployeeRole";
            // 
            // colSubscribeMenu
            // 
            this.colSubscribeMenu.HeaderText = "Уведомления меню";
            this.colSubscribeMenu.MinimumWidth = 8;
            this.colSubscribeMenu.Name = "colSubscribeMenu";
            // 
            // colSubscribeHR
            // 
            this.colSubscribeHR.HeaderText = "Уведомления отдела кадров";
            this.colSubscribeHR.MinimumWidth = 8;
            this.colSubscribeHR.Name = "colSubscribeHR";
            // 
            // lblHistoryTitle
            // 
            this.lblHistoryTitle.AutoSize = true;
            this.lblHistoryTitle.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHistoryTitle.Location = new System.Drawing.Point(8, 10);
            this.lblHistoryTitle.Name = "lblHistoryTitle";
            this.lblHistoryTitle.Size = new System.Drawing.Size(248, 36);
            this.lblHistoryTitle.TabIndex = 35;
            this.lblHistoryTitle.Text = "История уведомлений";
            // 
            // rtbHistory
            // 
            this.rtbHistory.BackColor = System.Drawing.Color.LemonChiffon;
            this.rtbHistory.Location = new System.Drawing.Point(14, 49);
            this.rtbHistory.Name = "rtbHistory";
            this.rtbHistory.ReadOnly = true;
            this.rtbHistory.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbHistory.Size = new System.Drawing.Size(510, 540);
            this.rtbHistory.TabIndex = 36;
            this.rtbHistory.Text = "";
            // 
            // btnShowAll
            // 
            this.btnShowAll.BackColor = System.Drawing.Color.LightSalmon;
            this.btnShowAll.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnShowAll.FlatAppearance.BorderSize = 0;
            this.btnShowAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.OrangeRed;
            this.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAll.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAll.ForeColor = System.Drawing.Color.Maroon;
            this.btnShowAll.Location = new System.Drawing.Point(14, 595);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(225, 59);
            this.btnShowAll.TabIndex = 50;
            this.btnShowAll.Text = "Показать все";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnExportHistory
            // 
            this.btnExportHistory.BackColor = System.Drawing.Color.LightSalmon;
            this.btnExportHistory.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnExportHistory.FlatAppearance.BorderSize = 0;
            this.btnExportHistory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.OrangeRed;
            this.btnExportHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportHistory.Font = new System.Drawing.Font("Greengoth", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportHistory.ForeColor = System.Drawing.Color.Maroon;
            this.btnExportHistory.Location = new System.Drawing.Point(299, 595);
            this.btnExportHistory.Name = "btnExportHistory";
            this.btnExportHistory.Size = new System.Drawing.Size(225, 59);
            this.btnExportHistory.TabIndex = 51;
            this.btnExportHistory.Text = "Экспорт истории";
            this.btnExportHistory.UseVisualStyleBackColor = false;
            this.btnExportHistory.Click += new System.EventHandler(this.btnExportHistory_Click);
            // 
            // FormEmployeeManagement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1178, 694);
            this.Controls.Add(this.pnlHistory);
            this.Controls.Add(this.pnlEmployees);
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "FormEmployeeManagement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Управление сотрудниками";
            this.pnlEmployees.ResumeLayout(false);
            this.pnlHistory.ResumeLayout(false);
            this.pnlHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnAddEmployee;
        private System.Windows.Forms.Button btnDeleteEmployee;
        private System.Windows.Forms.Panel pnlEmployees;
        private System.Windows.Forms.Panel pnlHistory;
        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployeeId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmployeeName;
        private System.Windows.Forms.DataGridViewComboBoxColumn colEmployeeRole;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSubscribeMenu;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSubscribeHR;
        private System.Windows.Forms.RichTextBox rtbHistory;
        private System.Windows.Forms.Label lblHistoryTitle;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnExportHistory;
    }
}