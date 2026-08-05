namespace CarInforMation.UserControls
{
    partial class Reports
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelHeader = new AntdUI.Panel();
            selectAmaliat = new AntdUI.Select();
            lblAmaliat = new AntdUI.Label();
            btnFilter = new AntdUI.ButtonShadow();
            dateTimePicker2 = new DateTimePicker();
            lblTime2 = new AntdUI.Label();
            lblTime1 = new AntdUI.Label();
            dateTimePicker1 = new DateTimePicker();
            btnRemove = new AntdUI.ButtonShadow();
            txtSearch = new TextBox();
            lblReports = new AntdUI.Label();
            panelMain = new AntdUI.Panel();
            DgvReports = new DataGridView();
            panelHeader.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvReports).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelHeader.Controls.Add(selectAmaliat);
            panelHeader.Controls.Add(lblAmaliat);
            panelHeader.Controls.Add(btnFilter);
            panelHeader.Controls.Add(dateTimePicker2);
            panelHeader.Controls.Add(lblTime2);
            panelHeader.Controls.Add(lblTime1);
            panelHeader.Controls.Add(dateTimePicker1);
            panelHeader.Controls.Add(btnRemove);
            panelHeader.Controls.Add(txtSearch);
            panelHeader.Controls.Add(lblReports);
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(992, 172);
            panelHeader.TabIndex = 0;
            panelHeader.Text = "panel1";
            // 
            // selectAmaliat
            // 
            selectAmaliat.Items.AddRange(new object[] { "all", "Insert", "delete", "update" });
            selectAmaliat.Location = new Point(89, 12);
            selectAmaliat.Name = "selectAmaliat";
            selectAmaliat.Size = new Size(180, 27);
            selectAmaliat.TabIndex = 28;
            selectAmaliat.Text = "all";
            // 
            // lblAmaliat
            // 
            lblAmaliat.Location = new Point(16, 12);
            lblAmaliat.Name = "lblAmaliat";
            lblAmaliat.RightToLeft = RightToLeft.Yes;
            lblAmaliat.Size = new Size(58, 27);
            lblAmaliat.TabIndex = 27;
            lblAmaliat.Text = "عملیات";
            lblAmaliat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(668, 93);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(81, 37);
            btnFilter.TabIndex = 26;
            btnFilter.Text = "فیلتر";
            btnFilter.Type = AntdUI.TTypeMini.Primary;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(431, 55);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(318, 27);
            dateTimePicker2.TabIndex = 24;
            // 
            // lblTime2
            // 
            lblTime2.Location = new Point(393, 55);
            lblTime2.Name = "lblTime2";
            lblTime2.RightToLeft = RightToLeft.Yes;
            lblTime2.Size = new Size(32, 27);
            lblTime2.TabIndex = 23;
            lblTime2.Text = "تا";
            lblTime2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTime1
            // 
            lblTime1.Location = new Point(16, 55);
            lblTime1.Name = "lblTime1";
            lblTime1.RightToLeft = RightToLeft.Yes;
            lblTime1.Size = new Size(58, 27);
            lblTime1.TabIndex = 22;
            lblTime1.Text = "تاریخ";
            lblTime1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(80, 55);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(307, 27);
            dateTimePicker1.TabIndex = 21;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(3, 93);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(81, 37);
            btnRemove.TabIndex = 20;
            btnRemove.Text = "حذف";
            btnRemove.Type = AntdUI.TTypeMini.Error;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Bottom;
            txtSearch.Font = new Font("Segoe UI", 13F);
            txtSearch.Location = new Point(0, 136);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "جستجو";
            txtSearch.RightToLeft = RightToLeft.Yes;
            txtSearch.Size = new Size(992, 36);
            txtSearch.TabIndex = 19;
            // 
            // lblReports
            // 
            lblReports.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblReports.Location = new Point(787, 23);
            lblReports.Name = "lblReports";
            lblReports.RightToLeft = RightToLeft.Yes;
            lblReports.Size = new Size(190, 74);
            lblReports.TabIndex = 1;
            lblReports.TabStop = false;
            lblReports.Text = "گزارش ها";
            lblReports.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelMain.Controls.Add(DgvReports);
            panelMain.Location = new Point(0, 172);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(992, 478);
            panelMain.TabIndex = 1;
            panelMain.Text = "panel1";
            // 
            // DgvReports
            // 
            DgvReports.AllowUserToAddRows = false;
            DgvReports.AllowUserToDeleteRows = false;
            DgvReports.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DgvReports.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvReports.Location = new Point(0, 0);
            DgvReports.Name = "DgvReports";
            DgvReports.ReadOnly = true;
            DgvReports.RowHeadersWidth = 51;
            DgvReports.Size = new Size(992, 478);
            DgvReports.TabIndex = 0;
            // 
            // Reports
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Name = "Reports";
            Size = new Size(992, 650);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvReports).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel panelHeader;
        private AntdUI.Label lblReports;
        private AntdUI.ButtonShadow btnRemove;
        private TextBox txtSearch;
        private AntdUI.Label lblTime1;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private AntdUI.Label lblTime2;
        private AntdUI.Select selectAmaliat;
        private AntdUI.Label lblAmaliat;
        private AntdUI.ButtonShadow btnFilter;
        private AntdUI.Panel panelMain;
        private DataGridView DgvReports;
    }
}
