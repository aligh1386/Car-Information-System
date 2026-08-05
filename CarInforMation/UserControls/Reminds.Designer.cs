namespace CarInforMation.UserControls
{
    partial class Reminds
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
            dateTimePicker1 = new DateTimePicker();
            dropdownOlaviat = new AntdUI.Dropdown();
            dropdownCategory = new AntdUI.Dropdown();
            textBox1 = new TextBox();
            txtOnvan = new TextBox();
            lblTarikhYadAvari = new AntdUI.Label();
            lblOlaviat = new AntdUI.Label();
            lblDasteBandi = new AntdUI.Label();
            lblTozihat = new AntdUI.Label();
            lblOnvan = new AntdUI.Label();
            buttonShadow1 = new AntdUI.ButtonShadow();
            btnRemove = new AntdUI.ButtonShadow();
            txtSearch = new TextBox();
            lblReminds = new AntdUI.Label();
            panel1 = new AntdUI.Panel();
            DgvReminds = new DataGridView();
            panelHeader.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvReminds).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelHeader.Controls.Add(dateTimePicker1);
            panelHeader.Controls.Add(dropdownOlaviat);
            panelHeader.Controls.Add(dropdownCategory);
            panelHeader.Controls.Add(textBox1);
            panelHeader.Controls.Add(txtOnvan);
            panelHeader.Controls.Add(lblTarikhYadAvari);
            panelHeader.Controls.Add(lblOlaviat);
            panelHeader.Controls.Add(lblDasteBandi);
            panelHeader.Controls.Add(lblTozihat);
            panelHeader.Controls.Add(lblOnvan);
            panelHeader.Controls.Add(buttonShadow1);
            panelHeader.Controls.Add(btnRemove);
            panelHeader.Controls.Add(txtSearch);
            panelHeader.Controls.Add(lblReminds);
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(992, 215);
            panelHeader.TabIndex = 0;
            panelHeader.Text = "panel1";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(434, 103);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(296, 27);
            dateTimePicker1.TabIndex = 32;
            // 
            // dropdownOlaviat
            // 
            dropdownOlaviat.DefaultBack = Color.PeachPuff;
            dropdownOlaviat.Items.AddRange(new object[] { "بالا", "متوسط", "پایین" });
            dropdownOlaviat.Location = new Point(89, 129);
            dropdownOlaviat.Name = "dropdownOlaviat";
            dropdownOlaviat.Radius = 4;
            dropdownOlaviat.ShowArrow = true;
            dropdownOlaviat.Size = new Size(126, 33);
            dropdownOlaviat.TabIndex = 31;
            dropdownOlaviat.Text = "انتخاب کنید";
            dropdownOlaviat.SelectedValueChanged += SelectedValueText;
            // 
            // dropdownCategory
            // 
            dropdownCategory.DefaultBack = Color.PeachPuff;
            dropdownCategory.Items.AddRange(new object[] { "عمومی", "شخصی", "کاری", "مهم" });
            dropdownCategory.Location = new Point(113, 59);
            dropdownCategory.Name = "dropdownCategory";
            dropdownCategory.Radius = 4;
            dropdownCategory.ShowArrow = true;
            dropdownCategory.Size = new Size(126, 33);
            dropdownCategory.TabIndex = 30;
            dropdownCategory.Text = "انتخاب کنید";
            dropdownCategory.SelectedValueChanged += SelectedValueText;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(427, 15);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.RightToLeft = RightToLeft.Yes;
            textBox1.Size = new Size(303, 77);
            textBox1.TabIndex = 29;
            // 
            // txtOnvan
            // 
            txtOnvan.Font = new Font("Segoe UI", 10F);
            txtOnvan.Location = new Point(89, 15);
            txtOnvan.Name = "txtOnvan";
            txtOnvan.RightToLeft = RightToLeft.Yes;
            txtOnvan.Size = new Size(196, 30);
            txtOnvan.TabIndex = 28;
            // 
            // lblTarikhYadAvari
            // 
            lblTarikhYadAvari.Location = new Point(335, 97);
            lblTarikhYadAvari.Name = "lblTarikhYadAvari";
            lblTarikhYadAvari.RightToLeft = RightToLeft.Yes;
            lblTarikhYadAvari.Size = new Size(86, 33);
            lblTarikhYadAvari.TabIndex = 27;
            lblTarikhYadAvari.Text = "تاریخ یادآوری";
            lblTarikhYadAvari.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOlaviat
            // 
            lblOlaviat.Location = new Point(19, 129);
            lblOlaviat.Name = "lblOlaviat";
            lblOlaviat.RightToLeft = RightToLeft.Yes;
            lblOlaviat.Size = new Size(64, 33);
            lblOlaviat.TabIndex = 26;
            lblOlaviat.Text = "اولویت";
            lblOlaviat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDasteBandi
            // 
            lblDasteBandi.Location = new Point(19, 59);
            lblDasteBandi.Name = "lblDasteBandi";
            lblDasteBandi.RightToLeft = RightToLeft.Yes;
            lblDasteBandi.Size = new Size(81, 33);
            lblDasteBandi.TabIndex = 25;
            lblDasteBandi.Text = "دسته بندی";
            lblDasteBandi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTozihat
            // 
            lblTozihat.Location = new Point(335, 12);
            lblTozihat.Name = "lblTozihat";
            lblTozihat.RightToLeft = RightToLeft.Yes;
            lblTozihat.Size = new Size(86, 33);
            lblTozihat.TabIndex = 24;
            lblTozihat.Text = "توضیحات";
            lblTozihat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblOnvan
            // 
            lblOnvan.Location = new Point(19, 12);
            lblOnvan.Name = "lblOnvan";
            lblOnvan.RightToLeft = RightToLeft.Yes;
            lblOnvan.Size = new Size(64, 33);
            lblOnvan.TabIndex = 23;
            lblOnvan.Text = "عنوان";
            lblOnvan.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonShadow1
            // 
            buttonShadow1.Location = new Point(335, 136);
            buttonShadow1.Name = "buttonShadow1";
            buttonShadow1.Size = new Size(77, 37);
            buttonShadow1.TabIndex = 22;
            buttonShadow1.Text = "ذخیره";
            buttonShadow1.Type = AntdUI.TTypeMini.Success;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(427, 136);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(82, 37);
            btnRemove.TabIndex = 21;
            btnRemove.Text = "حذف";
            btnRemove.Type = AntdUI.TTypeMini.Error;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Bottom;
            txtSearch.Font = new Font("Segoe UI", 13F);
            txtSearch.Location = new Point(0, 179);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "جستجو";
            txtSearch.RightToLeft = RightToLeft.Yes;
            txtSearch.Size = new Size(992, 36);
            txtSearch.TabIndex = 20;
            // 
            // lblReminds
            // 
            lblReminds.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblReminds.Location = new Point(788, 18);
            lblReminds.Name = "lblReminds";
            lblReminds.RightToLeft = RightToLeft.Yes;
            lblReminds.Size = new Size(190, 74);
            lblReminds.TabIndex = 2;
            lblReminds.TabStop = false;
            lblReminds.Text = "یادآورها";
            lblReminds.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(DgvReminds);
            panel1.Location = new Point(0, 215);
            panel1.Name = "panel1";
            panel1.Size = new Size(992, 435);
            panel1.TabIndex = 1;
            panel1.Text = "panel1";
            // 
            // DgvReminds
            // 
            DgvReminds.AllowUserToAddRows = false;
            DgvReminds.AllowUserToDeleteRows = false;
            DgvReminds.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            DgvReminds.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvReminds.Location = new Point(0, 0);
            DgvReminds.Name = "DgvReminds";
            DgvReminds.ReadOnly = true;
            DgvReminds.RowHeadersWidth = 51;
            DgvReminds.Size = new Size(992, 435);
            DgvReminds.TabIndex = 0;
            // 
            // Reminds
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(panel1);
            Controls.Add(panelHeader);
            Name = "Reminds";
            Size = new Size(992, 650);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvReminds).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel panelHeader;
        private AntdUI.Label lblReminds;
        private TextBox txtSearch;
        private AntdUI.ButtonShadow buttonShadow1;
        private AntdUI.ButtonShadow btnRemove;
        private TextBox textBox1;
        private TextBox txtOnvan;
        private AntdUI.Label lblTarikhYadAvari;
        private AntdUI.Label lblOlaviat;
        private AntdUI.Label lblDasteBandi;
        private AntdUI.Label lblTozihat;
        private AntdUI.Label lblOnvan;
        private AntdUI.Dropdown dropdownOlaviat;
        private AntdUI.Dropdown dropdownCategory;
        private DateTimePicker dateTimePicker1;
        private AntdUI.Panel panel1;
        private DataGridView DgvReminds;
    }
}
