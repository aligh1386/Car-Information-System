namespace CarInforMation.UserControls
{
    partial class DashboardPage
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
            btnReports = new AntdUI.ButtonShadow();
            btnMemori = new AntdUI.ButtonShadow();
            btnKarshenasi = new AntdUI.ButtonShadow();
            btnLastCars = new AntdUI.ButtonShadow();
            btnLastActivity = new AntdUI.ButtonShadow();
            btnCars = new AntdUI.ButtonShadow();
            lblDashboardWelcome = new AntdUI.Label();
            labelTime1 = new AntdUI.LabelTime();
            SuspendLayout();
            // 
            // btnReports
            // 
            btnReports.Anchor = AnchorStyles.Top;
            btnReports.BorderWidth = 3F;
            btnReports.DefaultBack = Color.WhiteSmoke;
            btnReports.DefaultBorderColor = Color.Aquamarine;
            btnReports.Ghost = true;
            btnReports.LoadingRespondClick = true;
            btnReports.Location = new Point(427, 453);
            btnReports.Name = "btnReports";
            btnReports.Radius = 10;
            btnReports.ShowArrow = true;
            btnReports.Size = new Size(172, 53);
            btnReports.TabIndex = 13;
            btnReports.Text = "گزارش ها";
            // 
            // btnMemori
            // 
            btnMemori.Anchor = AnchorStyles.Top;
            btnMemori.DefaultBack = Color.Aquamarine;
            btnMemori.DefaultBorderColor = Color.Aquamarine;
            btnMemori.LoadingRespondClick = true;
            btnMemori.Location = new Point(368, 144);
            btnMemori.Name = "btnMemori";
            btnMemori.Radius = 10;
            btnMemori.Size = new Size(311, 41);
            btnMemori.TabIndex = 15;
            btnMemori.Text = "یادآوری های امروز ";
            btnMemori.Click += btnMemori_Click;
            // 
            // btnKarshenasi
            // 
            btnKarshenasi.Anchor = AnchorStyles.Top;
            btnKarshenasi.BorderWidth = 3F;
            btnKarshenasi.DefaultBack = Color.WhiteSmoke;
            btnKarshenasi.DefaultBorderColor = Color.Aquamarine;
            btnKarshenasi.Ghost = true;
            btnKarshenasi.LoadingRespondClick = true;
            btnKarshenasi.Location = new Point(427, 394);
            btnKarshenasi.Name = "btnKarshenasi";
            btnKarshenasi.Radius = 10;
            btnKarshenasi.ShowArrow = true;
            btnKarshenasi.Size = new Size(172, 53);
            btnKarshenasi.TabIndex = 12;
            btnKarshenasi.Text = "کارشناسی";
            // 
            // btnLastCars
            // 
            btnLastCars.Anchor = AnchorStyles.Top;
            btnLastCars.DefaultBack = Color.Aquamarine;
            btnLastCars.DefaultBorderColor = Color.Aquamarine;
            btnLastCars.LoadingRespondClick = true;
            btnLastCars.Location = new Point(368, 204);
            btnLastCars.Name = "btnLastCars";
            btnLastCars.Radius = 10;
            btnLastCars.Size = new Size(311, 41);
            btnLastCars.TabIndex = 14;
            btnLastCars.Text = "آخرین خودروهای ثبت شده ";
            btnLastCars.Click += btnLastCars_Click;
            // 
            // btnLastActivity
            // 
            btnLastActivity.Anchor = AnchorStyles.Top;
            btnLastActivity.DefaultBack = Color.Aquamarine;
            btnLastActivity.DefaultBorderColor = Color.Aquamarine;
            btnLastActivity.LoadingRespondClick = true;
            btnLastActivity.Location = new Point(368, 266);
            btnLastActivity.Name = "btnLastActivity";
            btnLastActivity.Radius = 10;
            btnLastActivity.Size = new Size(311, 41);
            btnLastActivity.TabIndex = 16;
            btnLastActivity.Text = "فعالیت های اخیر سیستم ";
            btnLastActivity.Click += btnLastActivity_Click;
            // 
            // btnCars
            // 
            btnCars.Anchor = AnchorStyles.Top;
            btnCars.BorderWidth = 3F;
            btnCars.DefaultBack = Color.WhiteSmoke;
            btnCars.DefaultBorderColor = Color.Aquamarine;
            btnCars.Ghost = true;
            btnCars.LoadingRespondClick = true;
            btnCars.Location = new Point(427, 335);
            btnCars.Name = "btnCars";
            btnCars.Radius = 10;
            btnCars.ShowArrow = true;
            btnCars.Size = new Size(172, 53);
            btnCars.TabIndex = 10;
            btnCars.Text = "خودرو ها";
            // 
            // lblDashboardWelcome
            // 
            lblDashboardWelcome.Anchor = AnchorStyles.Top;
            lblDashboardWelcome.Font = new Font("Segoe UI", 18F);
            lblDashboardWelcome.Location = new Point(427, 47);
            lblDashboardWelcome.Name = "lblDashboardWelcome";
            lblDashboardWelcome.Size = new Size(176, 91);
            lblDashboardWelcome.TabIndex = 9;
            lblDashboardWelcome.TabStop = false;
            lblDashboardWelcome.Text = "داشبورد";
            lblDashboardWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelTime1
            // 
            labelTime1.Anchor = AnchorStyles.Top;
            labelTime1.Location = new Point(413, 512);
            labelTime1.Name = "labelTime1";
            labelTime1.Size = new Size(203, 65);
            labelTime1.TabIndex = 17;
            labelTime1.Text = "labelTime1";
            // 
            // DashboardPage
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            AutoScroll = true;
            BackColor = Color.WhiteSmoke;
            Controls.Add(labelTime1);
            Controls.Add(btnReports);
            Controls.Add(btnMemori);
            Controls.Add(btnKarshenasi);
            Controls.Add(btnLastCars);
            Controls.Add(btnLastActivity);
            Controls.Add(btnCars);
            Controls.Add(lblDashboardWelcome);
            DoubleBuffered = true;
            Name = "DashboardPage";
            Size = new Size(992, 650);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.ButtonShadow btnReports;
        private AntdUI.ButtonShadow btnMemori;
        private AntdUI.ButtonShadow btnKarshenasi;
        private AntdUI.ButtonShadow btnLastCars;
        private AntdUI.ButtonShadow btnLastActivity;
        private AntdUI.ButtonShadow btnCars;
        private AntdUI.Label lblDashboardWelcome;
        private AntdUI.LabelTime labelTime1;
    }
}
