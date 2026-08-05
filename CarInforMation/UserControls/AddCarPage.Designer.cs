namespace CarInforMation.UserControls
{
    partial class AddCarPage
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
            lblAddCar = new AntdUI.Label();
            gbBasicRegister = new GroupBox();
            txtAddress = new TextBox();
            txtLname = new TextBox();
            txtFname = new TextBox();
            lblAddress = new AntdUI.Label();
            lblCodeMelli = new AntdUI.Label();
            lblPhoneNumber = new AntdUI.Label();
            lblLname = new AntdUI.Label();
            lblFname = new AntdUI.Label();
            inputCodeMelli = new AntdUI.InputNumber();
            inputPhoneNumber = new AntdUI.InputNumber();
            gbCarInformation = new GroupBox();
            txtModel = new TextBox();
            txtBrand = new TextBox();
            inputNumberKarKard = new AntdUI.InputNumber();
            inputPelak3 = new AntdUI.Input();
            inputPelak2 = new AntdUI.Input();
            selectPelak = new AntdUI.Select();
            inputCodeColor = new AntdUI.Input();
            inputShomareMotor = new AntdUI.Input();
            labelKarKard = new AntdUI.Label();
            labelShomareMotor = new AntdUI.Label();
            lblCodeColor = new AntdUI.Label();
            lblSalSakht = new AntdUI.Label();
            lblModel = new AntdUI.Label();
            lblberand = new AntdUI.Label();
            lblShomareShasi = new AntdUI.Label();
            lblPelak = new AntdUI.Label();
            inputSalSakht = new AntdUI.InputNumber();
            inputShomareShasi = new AntdUI.Input();
            inputPelak1 = new AntdUI.Input();
            btnSave = new AntdUI.Button();
            gbBasicRegister.SuspendLayout();
            gbCarInformation.SuspendLayout();
            SuspendLayout();
            // 
            // lblAddCar
            // 
            lblAddCar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAddCar.BackColor = SystemColors.Highlight;
            lblAddCar.Font = new Font("Segoe UI", 18F);
            lblAddCar.Location = new Point(20, 12);
            lblAddCar.Name = "lblAddCar";
            lblAddCar.Shadow = 10;
            lblAddCar.Size = new Size(950, 91);
            lblAddCar.TabIndex = 10;
            lblAddCar.TabStop = false;
            lblAddCar.Text = "ثبت پرونده جدید";
            lblAddCar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // gbBasicRegister
            // 
            gbBasicRegister.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbBasicRegister.Controls.Add(txtAddress);
            gbBasicRegister.Controls.Add(txtLname);
            gbBasicRegister.Controls.Add(txtFname);
            gbBasicRegister.Controls.Add(lblAddress);
            gbBasicRegister.Controls.Add(lblCodeMelli);
            gbBasicRegister.Controls.Add(lblPhoneNumber);
            gbBasicRegister.Controls.Add(lblLname);
            gbBasicRegister.Controls.Add(lblFname);
            gbBasicRegister.Controls.Add(inputCodeMelli);
            gbBasicRegister.Controls.Add(inputPhoneNumber);
            gbBasicRegister.Location = new Point(20, 116);
            gbBasicRegister.Name = "gbBasicRegister";
            gbBasicRegister.Size = new Size(948, 202);
            gbBasicRegister.TabIndex = 11;
            gbBasicRegister.TabStop = false;
            gbBasicRegister.Text = "اطلاعات کاربر";
            // 
            // txtAddress
            // 
            txtAddress.BorderStyle = BorderStyle.None;
            txtAddress.Font = new Font("Segoe UI", 10F);
            txtAddress.Location = new Point(90, 163);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "بابل نواب";
            txtAddress.RightToLeft = RightToLeft.Yes;
            txtAddress.Size = new Size(480, 23);
            txtAddress.TabIndex = 12;
            // 
            // txtLname
            // 
            txtLname.BorderStyle = BorderStyle.None;
            txtLname.Font = new Font("Segoe UI", 10F);
            txtLname.Location = new Point(377, 35);
            txtLname.Name = "txtLname";
            txtLname.PlaceholderText = "غلامپور";
            txtLname.RightToLeft = RightToLeft.Yes;
            txtLname.Size = new Size(143, 23);
            txtLname.TabIndex = 11;
            // 
            // txtFname
            // 
            txtFname.BorderStyle = BorderStyle.None;
            txtFname.Font = new Font("Segoe UI", 10F);
            txtFname.Location = new Point(68, 35);
            txtFname.Name = "txtFname";
            txtFname.PlaceholderText = "علی";
            txtFname.RightToLeft = RightToLeft.Yes;
            txtFname.Size = new Size(143, 23);
            txtFname.TabIndex = 10;
            // 
            // lblAddress
            // 
            lblAddress.Location = new Point(6, 156);
            lblAddress.Name = "lblAddress";
            lblAddress.RightToLeft = RightToLeft.Yes;
            lblAddress.Size = new Size(78, 30);
            lblAddress.TabIndex = 9;
            lblAddress.Text = "آدرس :";
            lblAddress.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCodeMelli
            // 
            lblCodeMelli.Location = new Point(6, 112);
            lblCodeMelli.Name = "lblCodeMelli";
            lblCodeMelli.RightToLeft = RightToLeft.Yes;
            lblCodeMelli.Size = new Size(78, 36);
            lblCodeMelli.TabIndex = 8;
            lblCodeMelli.Text = "کد ملی :";
            lblCodeMelli.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.Location = new Point(6, 63);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.RightToLeft = RightToLeft.Yes;
            lblPhoneNumber.Size = new Size(95, 43);
            lblPhoneNumber.TabIndex = 7;
            lblPhoneNumber.Text = "شماره تماس :";
            lblPhoneNumber.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLname
            // 
            lblLname.Location = new Point(248, 22);
            lblLname.Name = "lblLname";
            lblLname.RightToLeft = RightToLeft.Yes;
            lblLname.Size = new Size(114, 43);
            lblLname.TabIndex = 6;
            lblLname.Text = "نام خانوداگی :";
            lblLname.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFname
            // 
            lblFname.Location = new Point(16, 22);
            lblFname.Name = "lblFname";
            lblFname.RightToLeft = RightToLeft.Yes;
            lblFname.Size = new Size(46, 43);
            lblFname.TabIndex = 5;
            lblFname.Text = "نام :";
            lblFname.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // inputCodeMelli
            // 
            inputCodeMelli.Location = new Point(89, 112);
            inputCodeMelli.MaxLength = 10;
            inputCodeMelli.Name = "inputCodeMelli";
            inputCodeMelli.PlaceholderText = "بابل نواب خ شمالی";
            inputCodeMelli.Size = new Size(150, 43);
            inputCodeMelli.TabIndex = 3;
            inputCodeMelli.Text = "0";
            // 
            // inputPhoneNumber
            // 
            inputPhoneNumber.Location = new Point(107, 63);
            inputPhoneNumber.MaxLength = 11;
            inputPhoneNumber.Name = "inputPhoneNumber";
            inputPhoneNumber.PlaceholderText = "0911xxxxx95";
            inputPhoneNumber.Size = new Size(171, 43);
            inputPhoneNumber.TabIndex = 2;
            inputPhoneNumber.Text = "0";
            // 
            // gbCarInformation
            // 
            gbCarInformation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            gbCarInformation.Controls.Add(txtModel);
            gbCarInformation.Controls.Add(txtBrand);
            gbCarInformation.Controls.Add(inputNumberKarKard);
            gbCarInformation.Controls.Add(inputPelak3);
            gbCarInformation.Controls.Add(inputPelak2);
            gbCarInformation.Controls.Add(selectPelak);
            gbCarInformation.Controls.Add(inputCodeColor);
            gbCarInformation.Controls.Add(inputShomareMotor);
            gbCarInformation.Controls.Add(labelKarKard);
            gbCarInformation.Controls.Add(labelShomareMotor);
            gbCarInformation.Controls.Add(lblCodeColor);
            gbCarInformation.Controls.Add(lblSalSakht);
            gbCarInformation.Controls.Add(lblModel);
            gbCarInformation.Controls.Add(lblberand);
            gbCarInformation.Controls.Add(lblShomareShasi);
            gbCarInformation.Controls.Add(lblPelak);
            gbCarInformation.Controls.Add(inputSalSakht);
            gbCarInformation.Controls.Add(inputShomareShasi);
            gbCarInformation.Controls.Add(inputPelak1);
            gbCarInformation.Location = new Point(20, 324);
            gbCarInformation.Name = "gbCarInformation";
            gbCarInformation.Size = new Size(948, 192);
            gbCarInformation.TabIndex = 12;
            gbCarInformation.TabStop = false;
            gbCarInformation.Text = "مشخصات ماشین";
            // 
            // txtModel
            // 
            txtModel.BorderStyle = BorderStyle.None;
            txtModel.Font = new Font("Segoe UI", 10F);
            txtModel.Location = new Point(74, 84);
            txtModel.Name = "txtModel";
            txtModel.PlaceholderText = "صبا";
            txtModel.RightToLeft = RightToLeft.Yes;
            txtModel.Size = new Size(110, 23);
            txtModel.TabIndex = 25;
            // 
            // txtBrand
            // 
            txtBrand.BorderStyle = BorderStyle.None;
            txtBrand.Font = new Font("Segoe UI", 10F);
            txtBrand.Location = new Point(658, 36);
            txtBrand.Name = "txtBrand";
            txtBrand.PlaceholderText = "پراید";
            txtBrand.RightToLeft = RightToLeft.Yes;
            txtBrand.Size = new Size(143, 23);
            txtBrand.TabIndex = 24;
            // 
            // inputNumberKarKard
            // 
            inputNumberKarKard.Location = new Point(347, 124);
            inputNumberKarKard.MaxLength = 10;
            inputNumberKarKard.Name = "inputNumberKarKard";
            inputNumberKarKard.Size = new Size(173, 43);
            inputNumberKarKard.TabIndex = 23;
            inputNumberKarKard.Text = "0";
            // 
            // inputPelak3
            // 
            inputPelak3.JoinMode = AntdUI.TJoinMode.Right;
            inputPelak3.Location = new Point(236, 26);
            inputPelak3.MaxLength = 2;
            inputPelak3.Name = "inputPelak3";
            inputPelak3.PlaceholderText = "82";
            inputPelak3.Radius = 4;
            inputPelak3.RightToLeft = RightToLeft.Yes;
            inputPelak3.Size = new Size(42, 43);
            inputPelak3.TabIndex = 22;
            // 
            // inputPelak2
            // 
            inputPelak2.JoinMode = AntdUI.TJoinMode.LR;
            inputPelak2.Location = new Point(198, 26);
            inputPelak2.MaxLength = 3;
            inputPelak2.Name = "inputPelak2";
            inputPelak2.PlaceholderText = "132";
            inputPelak2.Radius = 4;
            inputPelak2.RightToLeft = RightToLeft.Yes;
            inputPelak2.Size = new Size(41, 43);
            inputPelak2.TabIndex = 21;
            // 
            // selectPelak
            // 
            selectPelak.Items.AddRange(new object[] { "الف", "ب", "پ", "ت", "ث", "ج", "د", "ز", "س", "ش", "ص", "ط", "ع", "ف", "ق", "ک", "گ", "ل", "م", "ن", "و", "ه", "ی", "معلولین", "تشریفات", "D", "S" });
            selectPelak.JoinMode = AntdUI.TJoinMode.LR;
            selectPelak.Location = new Point(107, 26);
            selectPelak.Name = "selectPelak";
            selectPelak.PlaceholderText = "ج";
            selectPelak.RightToLeft = RightToLeft.Yes;
            selectPelak.Size = new Size(95, 43);
            selectPelak.TabIndex = 20;
            // 
            // inputCodeColor
            // 
            inputCodeColor.Location = new Point(554, 75);
            inputCodeColor.Name = "inputCodeColor";
            inputCodeColor.PlaceholderText = "#000000";
            inputCodeColor.Radius = 4;
            inputCodeColor.Size = new Size(171, 43);
            inputCodeColor.TabIndex = 15;
            // 
            // inputShomareMotor
            // 
            inputShomareMotor.Location = new Point(93, 124);
            inputShomareMotor.Name = "inputShomareMotor";
            inputShomareMotor.PlaceholderText = "TU5JP4-987654";
            inputShomareMotor.Radius = 4;
            inputShomareMotor.Size = new Size(171, 43);
            inputShomareMotor.TabIndex = 13;
            // 
            // labelKarKard
            // 
            labelKarKard.Location = new Point(270, 120);
            labelKarKard.Name = "labelKarKard";
            labelKarKard.RightToLeft = RightToLeft.Yes;
            labelKarKard.Size = new Size(71, 43);
            labelKarKard.Suffix = "";
            labelKarKard.TabIndex = 12;
            labelKarKard.Text = "کارکرد :";
            labelKarKard.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelShomareMotor
            // 
            labelShomareMotor.Location = new Point(6, 120);
            labelShomareMotor.Name = "labelShomareMotor";
            labelShomareMotor.RightToLeft = RightToLeft.Yes;
            labelShomareMotor.Size = new Size(95, 43);
            labelShomareMotor.TabIndex = 11;
            labelShomareMotor.Text = "شماره موتور :";
            labelShomareMotor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCodeColor
            // 
            lblCodeColor.Location = new Point(475, 71);
            lblCodeColor.Name = "lblCodeColor";
            lblCodeColor.RightToLeft = RightToLeft.Yes;
            lblCodeColor.Size = new Size(73, 43);
            lblCodeColor.TabIndex = 10;
            lblCodeColor.Text = "کد رنگ :";
            lblCodeColor.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSalSakht
            // 
            lblSalSakht.Location = new Point(198, 71);
            lblSalSakht.Name = "lblSalSakht";
            lblSalSakht.RightToLeft = RightToLeft.Yes;
            lblSalSakht.Size = new Size(78, 43);
            lblSalSakht.TabIndex = 9;
            lblSalSakht.Text = "سال ساخت :";
            lblSalSakht.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblModel
            // 
            lblModel.Location = new Point(6, 71);
            lblModel.Name = "lblModel";
            lblModel.RightToLeft = RightToLeft.Yes;
            lblModel.Size = new Size(62, 43);
            lblModel.TabIndex = 8;
            lblModel.Text = "مدل :";
            lblModel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblberand
            // 
            lblberand.Location = new Point(597, 22);
            lblberand.Name = "lblberand";
            lblberand.RightToLeft = RightToLeft.Yes;
            lblberand.Size = new Size(55, 43);
            lblberand.TabIndex = 7;
            lblberand.Text = "برند :";
            lblberand.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblShomareShasi
            // 
            lblShomareShasi.Location = new Point(296, 22);
            lblShomareShasi.Name = "lblShomareShasi";
            lblShomareShasi.RightToLeft = RightToLeft.Yes;
            lblShomareShasi.Size = new Size(114, 43);
            lblShomareShasi.TabIndex = 6;
            lblShomareShasi.Text = "شماره شاسی :";
            lblShomareShasi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPelak
            // 
            lblPelak.Location = new Point(16, 22);
            lblPelak.Name = "lblPelak";
            lblPelak.RightToLeft = RightToLeft.Yes;
            lblPelak.Size = new Size(46, 43);
            lblPelak.TabIndex = 5;
            lblPelak.Text = "پلاک :";
            lblPelak.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // inputSalSakht
            // 
            inputSalSakht.Location = new Point(296, 75);
            inputSalSakht.MaxLength = 4;
            inputSalSakht.Name = "inputSalSakht";
            inputSalSakht.Size = new Size(173, 43);
            inputSalSakht.TabIndex = 3;
            inputSalSakht.Text = "0";
            // 
            // inputShomareShasi
            // 
            inputShomareShasi.Location = new Point(416, 26);
            inputShomareShasi.Name = "inputShomareShasi";
            inputShomareShasi.PlaceholderText = "LHGCV5643K8023451";
            inputShomareShasi.Radius = 4;
            inputShomareShasi.Size = new Size(175, 43);
            inputShomareShasi.TabIndex = 1;
            // 
            // inputPelak1
            // 
            inputPelak1.JoinMode = AntdUI.TJoinMode.Left;
            inputPelak1.Location = new Point(62, 26);
            inputPelak1.MaxLength = 2;
            inputPelak1.Name = "inputPelak1";
            inputPelak1.PlaceholderText = "12";
            inputPelak1.Radius = 4;
            inputPelak1.RightToLeft = RightToLeft.Yes;
            inputPelak1.Size = new Size(48, 43);
            inputPelak1.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Location = new Point(800, 540);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 45);
            btnSave.TabIndex = 13;
            btnSave.Text = "ذخیره اطلاعات";
            btnSave.Type = AntdUI.TTypeMini.Success;
            btnSave.Click += btnSave_Click_1;
            // 
            // AddCarPage
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(btnSave);
            Controls.Add(gbCarInformation);
            Controls.Add(gbBasicRegister);
            Controls.Add(lblAddCar);
            Name = "AddCarPage";
            Size = new Size(992, 650);
            gbBasicRegister.ResumeLayout(false);
            gbBasicRegister.PerformLayout();
            gbCarInformation.ResumeLayout(false);
            gbCarInformation.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Label lblAddCar;
        private GroupBox gbBasicRegister;
        private AntdUI.InputNumber inputCodeMelli;
        private AntdUI.InputNumber inputPhoneNumber;
        private AntdUI.Label lblAddress;
        private AntdUI.Label lblCodeMelli;
        private AntdUI.Label lblPhoneNumber;
        private AntdUI.Label lblLname;
        private AntdUI.Label lblFname;
        private GroupBox gbCarInformation;
        private AntdUI.Label lblCodeColor;
        private AntdUI.Label lblSalSakht;
        private AntdUI.Label lblModel;
        private AntdUI.Label lblberand;
        private AntdUI.Label lblShomareShasi;
        private AntdUI.Label lblPelak;
        private AntdUI.InputNumber inputSalSakht;
        private AntdUI.Input inputShomareShasi;
        private AntdUI.Input inputPelak1;
        private AntdUI.Input inputCodeColor;
        private AntdUI.Input inputShomareMotor;
        private AntdUI.Label labelKarKard;
        private AntdUI.Label labelShomareMotor;
        private AntdUI.Input inputPelak4;
        private AntdUI.Input inputPelak3;
        private AntdUI.Input inputPelak2;
        private AntdUI.Input input2;
        
        private AntdUI.Select selectPelak;
        private TextBox txtFname;
        private AntdUI.InputNumber inputNumberKarKard;
        private TextBox txtAddress;
        private TextBox txtLname;
        private TextBox txtModel;
        private TextBox txtBrand;
        private AntdUI.Button btnSave;
    }
}
