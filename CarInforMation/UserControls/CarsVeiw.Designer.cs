namespace CarInforMation.UserControls
{
    partial class CarsVeiw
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
            txtSearch = new TextBox();
            btnPrint = new AntdUI.Button();
            btnRemove = new AntdUI.Button();
            btnEdit = new AntdUI.Button();
            btnAddCars = new AntdUI.Button();
            lblCars = new AntdUI.Label();
            panelDataGridView = new AntdUI.Panel();
            DgvCars = new DataGridView();
            panelHeader.SuspendLayout();
            panelDataGridView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvCars).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelHeader.Controls.Add(txtSearch);
            panelHeader.Controls.Add(btnPrint);
            panelHeader.Controls.Add(btnRemove);
            panelHeader.Controls.Add(btnEdit);
            panelHeader.Controls.Add(btnAddCars);
            panelHeader.Controls.Add(lblCars);
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(992, 153);
            panelHeader.TabIndex = 0;
            panelHeader.Text = "panel1";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 13F);
            txtSearch.Location = new Point(0, 117);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "جستجو";
            txtSearch.RightToLeft = RightToLeft.Yes;
            txtSearch.Size = new Size(992, 36);
            txtSearch.TabIndex = 18;
            // 
            // btnPrint
            // 
            btnPrint.DefaultBorderColor = Color.LightGreen;
            btnPrint.Location = new Point(178, 64);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(150, 45);
            btnPrint.TabIndex = 17;
            btnPrint.Text = "پرینت";
            btnPrint.Type = AntdUI.TTypeMini.Primary;
            btnPrint.Click += BtnPrint_Click;
            // 
            // btnRemove
            // 
            btnRemove.DefaultBorderColor = Color.LightGreen;
            btnRemove.Location = new Point(22, 64);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(150, 45);
            btnRemove.TabIndex = 16;
            btnRemove.Text = "حذف";
            btnRemove.Type = AntdUI.TTypeMini.Error;
            // 
            // btnEdit
            // 
            btnEdit.DefaultBorderColor = Color.LightGreen;
            btnEdit.LoadingWaveColor = Color.FromArgb(255, 87, 34);
            btnEdit.LoadingWaveCount = 2;
            btnEdit.LoadingWaveValue = 0.3F;
            btnEdit.LoadingWaveVertical = true;
            btnEdit.Location = new Point(178, 13);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(150, 45);
            btnEdit.TabIndex = 15;
            btnEdit.Text = "ویرایش";
            btnEdit.Type = AntdUI.TTypeMini.Warn;
            btnEdit.WaveSize = 0;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAddCars
            // 
            btnAddCars.DefaultBorderColor = Color.LightGreen;
            btnAddCars.Location = new Point(22, 13);
            btnAddCars.Name = "btnAddCars";
            btnAddCars.Size = new Size(150, 45);
            btnAddCars.TabIndex = 14;
            btnAddCars.Text = "افزودن خودرو";
            btnAddCars.Type = AntdUI.TTypeMini.Success;
            btnAddCars.Click += btnAddCars_Click;
            // 
            // lblCars
            // 
            lblCars.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCars.Location = new Point(781, 26);
            lblCars.Name = "lblCars";
            lblCars.RightToLeft = RightToLeft.Yes;
            lblCars.Size = new Size(190, 74);
            lblCars.TabIndex = 0;
            lblCars.TabStop = false;
            lblCars.Text = "لیست ماشین ها";
            lblCars.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelDataGridView
            // 
            panelDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDataGridView.Controls.Add(DgvCars);
            panelDataGridView.Location = new Point(0, 153);
            panelDataGridView.Name = "panelDataGridView";
            panelDataGridView.Size = new Size(992, 497);
            panelDataGridView.TabIndex = 1;
            panelDataGridView.Text = "panel1";
            // 
            // DgvCars
            // 
            DgvCars.AllowUserToAddRows = false;
            DgvCars.AllowUserToDeleteRows = false;
            DgvCars.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DgvCars.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvCars.Location = new Point(0, 0);
            DgvCars.Name = "DgvCars";
            DgvCars.ReadOnly = true;
            DgvCars.RowHeadersWidth = 51;
            DgvCars.Size = new Size(992, 497);
            DgvCars.TabIndex = 0;
            // 
            // CarsVeiw
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(panelDataGridView);
            Controls.Add(panelHeader);
            Name = "CarsVeiw";
            Size = new Size(992, 650);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelDataGridView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvCars).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel panelHeader;
        private AntdUI.Label lblCars;
        private AntdUI.Button btnPrint;
        private AntdUI.Button btnRemove;
        private AntdUI.Button btnEdit;
        private AntdUI.Button btnAddCars;
        private TextBox txtSearch;
        private AntdUI.Panel panelDataGridView;
        private DataGridView DgvCars;
    }
}
