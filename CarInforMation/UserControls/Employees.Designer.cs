namespace CarInforMation.UserControls
{
    partial class Employees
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
            buttonShadow1 = new AntdUI.ButtonShadow();
            btnRemove = new AntdUI.ButtonShadow();
            dropdownMadrak = new AntdUI.Dropdown();
            lblMadrak = new AntdUI.Label();
            dropdownPayanKhedmat = new AntdUI.Dropdown();
            lblPayanKhedmat = new AntdUI.Label();
            dropdownVaziatEzdevaj = new AntdUI.Dropdown();
            lblVaziatEzdevaj = new AntdUI.Label();
            txtAddress = new TextBox();
            lblAddress = new AntdUI.Label();
            txtSabeqe = new TextBox();
            lblSabeqe = new AntdUI.Label();
            txtHoqoq = new TextBox();
            lblHoqoq = new AntdUI.Label();
            txtCodeMelii = new TextBox();
            lblCodeMelli = new AntdUI.Label();
            txtAge = new TextBox();
            lblAge = new AntdUI.Label();
            txtLname = new TextBox();
            lblLname = new AntdUI.Label();
            txtFname = new TextBox();
            lblFname = new AntdUI.Label();
            txtSearch = new TextBox();
            lblEmployees = new AntdUI.Label();
            panelMain = new AntdUI.Panel();
            dataGridView1 = new DataGridView();
            panelHeader.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelHeader.Controls.Add(buttonShadow1);
            panelHeader.Controls.Add(btnRemove);
            panelHeader.Controls.Add(dropdownMadrak);
            panelHeader.Controls.Add(lblMadrak);
            panelHeader.Controls.Add(dropdownPayanKhedmat);
            panelHeader.Controls.Add(lblPayanKhedmat);
            panelHeader.Controls.Add(dropdownVaziatEzdevaj);
            panelHeader.Controls.Add(lblVaziatEzdevaj);
            panelHeader.Controls.Add(txtAddress);
            panelHeader.Controls.Add(lblAddress);
            panelHeader.Controls.Add(txtSabeqe);
            panelHeader.Controls.Add(lblSabeqe);
            panelHeader.Controls.Add(txtHoqoq);
            panelHeader.Controls.Add(lblHoqoq);
            panelHeader.Controls.Add(txtCodeMelii);
            panelHeader.Controls.Add(lblCodeMelli);
            panelHeader.Controls.Add(txtAge);
            panelHeader.Controls.Add(lblAge);
            panelHeader.Controls.Add(txtLname);
            panelHeader.Controls.Add(lblLname);
            panelHeader.Controls.Add(txtFname);
            panelHeader.Controls.Add(lblFname);
            panelHeader.Controls.Add(txtSearch);
            panelHeader.Controls.Add(lblEmployees);
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(992, 238);
            panelHeader.TabIndex = 0;
            panelHeader.Text = "panel1";
            // 
            // buttonShadow1
            // 
            buttonShadow1.Location = new Point(783, 136);
            buttonShadow1.Name = "buttonShadow1";
            buttonShadow1.Size = new Size(77, 37);
            buttonShadow1.TabIndex = 50;
            buttonShadow1.Text = "ذخیره";
            buttonShadow1.Type = AntdUI.TTypeMini.Success;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(875, 136);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(82, 37);
            btnRemove.TabIndex = 49;
            btnRemove.Text = "حذف";
            btnRemove.Type = AntdUI.TTypeMini.Error;
            // 
            // dropdownMadrak
            // 
            dropdownMadrak.DefaultBack = Color.PeachPuff;
            dropdownMadrak.Items.AddRange(new object[] { "فاقد مدرک", "سیکل", "دیپلم", "لیسانس", "ارشد", "دکتری" });
            dropdownMadrak.Location = new Point(654, 55);
            dropdownMadrak.Name = "dropdownMadrak";
            dropdownMadrak.Radius = 4;
            dropdownMadrak.ShowArrow = true;
            dropdownMadrak.Size = new Size(126, 33);
            dropdownMadrak.TabIndex = 48;
            dropdownMadrak.Text = "انتخاب کنید";
            dropdownMadrak.SelectedValueChanged += SelectedValueText;
            // 
            // lblMadrak
            // 
            lblMadrak.Location = new Point(560, 55);
            lblMadrak.Name = "lblMadrak";
            lblMadrak.RightToLeft = RightToLeft.Yes;
            lblMadrak.Size = new Size(81, 33);
            lblMadrak.TabIndex = 47;
            lblMadrak.Text = "مقطع";
            lblMadrak.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dropdownPayanKhedmat
            // 
            dropdownPayanKhedmat.DefaultBack = Color.PeachPuff;
            dropdownPayanKhedmat.Items.AddRange(new object[] { "مشمول", "معاف", "پایان خدمت" });
            dropdownPayanKhedmat.Location = new Point(654, 16);
            dropdownPayanKhedmat.Name = "dropdownPayanKhedmat";
            dropdownPayanKhedmat.Radius = 4;
            dropdownPayanKhedmat.ShowArrow = true;
            dropdownPayanKhedmat.Size = new Size(126, 33);
            dropdownPayanKhedmat.TabIndex = 46;
            dropdownPayanKhedmat.Text = "انتخاب کنید";
            dropdownPayanKhedmat.SelectedValueChanged += SelectedValueText;
            // 
            // lblPayanKhedmat
            // 
            lblPayanKhedmat.Location = new Point(560, 16);
            lblPayanKhedmat.Name = "lblPayanKhedmat";
            lblPayanKhedmat.RightToLeft = RightToLeft.Yes;
            lblPayanKhedmat.Size = new Size(81, 33);
            lblPayanKhedmat.TabIndex = 45;
            lblPayanKhedmat.Text = "پایان خدمت";
            lblPayanKhedmat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dropdownVaziatEzdevaj
            // 
            dropdownVaziatEzdevaj.DefaultBack = Color.PeachPuff;
            dropdownVaziatEzdevaj.Items.AddRange(new object[] { "مجرد", "متاهل" });
            dropdownVaziatEzdevaj.Location = new Point(428, 136);
            dropdownVaziatEzdevaj.Name = "dropdownVaziatEzdevaj";
            dropdownVaziatEzdevaj.Radius = 4;
            dropdownVaziatEzdevaj.ShowArrow = true;
            dropdownVaziatEzdevaj.Size = new Size(126, 33);
            dropdownVaziatEzdevaj.TabIndex = 44;
            dropdownVaziatEzdevaj.Text = "انتخاب کنید";
            dropdownVaziatEzdevaj.SelectedValueChanged += SelectedValueText;
            // 
            // lblVaziatEzdevaj
            // 
            lblVaziatEzdevaj.Location = new Point(288, 136);
            lblVaziatEzdevaj.Name = "lblVaziatEzdevaj";
            lblVaziatEzdevaj.RightToLeft = RightToLeft.Yes;
            lblVaziatEzdevaj.Size = new Size(134, 33);
            lblVaziatEzdevaj.TabIndex = 43;
            lblVaziatEzdevaj.Text = "وضعیت تاهل";
            lblVaziatEzdevaj.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtAddress
            // 
            txtAddress.Font = new Font("Segoe UI", 10F);
            txtAddress.Location = new Point(358, 97);
            txtAddress.Name = "txtAddress";
            txtAddress.RightToLeft = RightToLeft.Yes;
            txtAddress.Size = new Size(196, 30);
            txtAddress.TabIndex = 42;
            // 
            // lblAddress
            // 
            lblAddress.Location = new Point(288, 94);
            lblAddress.Name = "lblAddress";
            lblAddress.RightToLeft = RightToLeft.Yes;
            lblAddress.Size = new Size(64, 33);
            lblAddress.TabIndex = 41;
            lblAddress.Text = "آدرس";
            lblAddress.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtSabeqe
            // 
            txtSabeqe.Font = new Font("Segoe UI", 10F);
            txtSabeqe.Location = new Point(358, 58);
            txtSabeqe.Name = "txtSabeqe";
            txtSabeqe.RightToLeft = RightToLeft.Yes;
            txtSabeqe.Size = new Size(196, 30);
            txtSabeqe.TabIndex = 40;
            // 
            // lblSabeqe
            // 
            lblSabeqe.Location = new Point(288, 55);
            lblSabeqe.Name = "lblSabeqe";
            lblSabeqe.RightToLeft = RightToLeft.Yes;
            lblSabeqe.Size = new Size(64, 33);
            lblSabeqe.TabIndex = 39;
            lblSabeqe.Text = "سابقه";
            lblSabeqe.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtHoqoq
            // 
            txtHoqoq.Font = new Font("Segoe UI", 10F);
            txtHoqoq.Location = new Point(358, 19);
            txtHoqoq.Name = "txtHoqoq";
            txtHoqoq.RightToLeft = RightToLeft.Yes;
            txtHoqoq.Size = new Size(196, 30);
            txtHoqoq.TabIndex = 38;
            // 
            // lblHoqoq
            // 
            lblHoqoq.Location = new Point(288, 16);
            lblHoqoq.Name = "lblHoqoq";
            lblHoqoq.RightToLeft = RightToLeft.Yes;
            lblHoqoq.Size = new Size(64, 33);
            lblHoqoq.TabIndex = 37;
            lblHoqoq.Text = "حقوق";
            lblHoqoq.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtCodeMelii
            // 
            txtCodeMelii.Font = new Font("Segoe UI", 10F);
            txtCodeMelii.Location = new Point(86, 136);
            txtCodeMelii.Name = "txtCodeMelii";
            txtCodeMelii.RightToLeft = RightToLeft.Yes;
            txtCodeMelii.Size = new Size(196, 30);
            txtCodeMelii.TabIndex = 36;
            // 
            // lblCodeMelli
            // 
            lblCodeMelli.Location = new Point(16, 133);
            lblCodeMelli.Name = "lblCodeMelli";
            lblCodeMelli.RightToLeft = RightToLeft.Yes;
            lblCodeMelli.Size = new Size(64, 33);
            lblCodeMelli.TabIndex = 35;
            lblCodeMelli.Text = "کدملی";
            lblCodeMelli.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 10F);
            txtAge.Location = new Point(86, 97);
            txtAge.Name = "txtAge";
            txtAge.RightToLeft = RightToLeft.Yes;
            txtAge.Size = new Size(196, 30);
            txtAge.TabIndex = 34;
            // 
            // lblAge
            // 
            lblAge.Location = new Point(16, 94);
            lblAge.Name = "lblAge";
            lblAge.RightToLeft = RightToLeft.Yes;
            lblAge.Size = new Size(64, 33);
            lblAge.TabIndex = 33;
            lblAge.Text = "سن";
            lblAge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtLname
            // 
            txtLname.Font = new Font("Segoe UI", 10F);
            txtLname.Location = new Point(86, 58);
            txtLname.Name = "txtLname";
            txtLname.RightToLeft = RightToLeft.Yes;
            txtLname.Size = new Size(196, 30);
            txtLname.TabIndex = 32;
            // 
            // lblLname
            // 
            lblLname.Location = new Point(16, 55);
            lblLname.Name = "lblLname";
            lblLname.RightToLeft = RightToLeft.Yes;
            lblLname.Size = new Size(64, 33);
            lblLname.TabIndex = 31;
            lblLname.Text = "خانوداگی";
            lblLname.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtFname
            // 
            txtFname.Font = new Font("Segoe UI", 10F);
            txtFname.Location = new Point(86, 19);
            txtFname.Name = "txtFname";
            txtFname.RightToLeft = RightToLeft.Yes;
            txtFname.Size = new Size(196, 30);
            txtFname.TabIndex = 30;
            // 
            // lblFname
            // 
            lblFname.Location = new Point(16, 16);
            lblFname.Name = "lblFname";
            lblFname.RightToLeft = RightToLeft.Yes;
            lblFname.Size = new Size(64, 33);
            lblFname.TabIndex = 29;
            lblFname.Text = "نام";
            lblFname.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Dock = DockStyle.Bottom;
            txtSearch.Font = new Font("Segoe UI", 13F);
            txtSearch.Location = new Point(0, 202);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "جستجو";
            txtSearch.RightToLeft = RightToLeft.Yes;
            txtSearch.Size = new Size(992, 36);
            txtSearch.TabIndex = 21;
            // 
            // lblEmployees
            // 
            lblEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblEmployees.Location = new Point(783, 16);
            lblEmployees.Name = "lblEmployees";
            lblEmployees.RightToLeft = RightToLeft.Yes;
            lblEmployees.Size = new Size(190, 74);
            lblEmployees.TabIndex = 3;
            lblEmployees.TabStop = false;
            lblEmployees.Text = "کارمندان";
            lblEmployees.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMain
            // 
            panelMain.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelMain.Controls.Add(dataGridView1);
            panelMain.Location = new Point(0, 238);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(992, 412);
            panelMain.TabIndex = 1;
            panelMain.Text = "panel1";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(992, 412);
            dataGridView1.TabIndex = 0;
            // 
            // Employees
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(panelMain);
            Controls.Add(panelHeader);
            Name = "Employees";
            Size = new Size(992, 650);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel panelHeader;
        private AntdUI.Label lblEmployees;
        private TextBox txtSearch;
        private TextBox txtAddress;
        private AntdUI.Label lblAddress;
        private TextBox txtSabeqe;
        private AntdUI.Label lblSabeqe;
        private TextBox txtHoqoq;
        private AntdUI.Label lblHoqoq;
        private TextBox txtCodeMelii;
        private AntdUI.Label lblCodeMelli;
        private TextBox txtAge;
        private AntdUI.Label lblAge;
        private TextBox txtLname;
        private AntdUI.Label lblLname;
        private TextBox txtFname;
        private AntdUI.Label lblFname;
        private AntdUI.Dropdown dropdownPayanKhedmat;
        private AntdUI.Label lblPayanKhedmat;
        private AntdUI.Dropdown dropdownVaziatEzdevaj;
        private AntdUI.Label lblVaziatEzdevaj;
        private AntdUI.Dropdown dropdownMadrak;
        private AntdUI.Label lblMadrak;
        private AntdUI.ButtonShadow buttonShadow1;
        private AntdUI.ButtonShadow btnRemove;
        private AntdUI.Panel panelMain;
        private DataGridView dataGridView1;
    }
}
