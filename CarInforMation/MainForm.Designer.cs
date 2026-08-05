namespace CarInforMation
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AntdUI.MenuItem menuItem1 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem2 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem3 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem4 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem5 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem6 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem7 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem8 = new AntdUI.MenuItem();
            panelTop = new AntdUI.Panel();
            pageHeader1 = new AntdUI.PageHeader();
            panelMenu = new AntdUI.Panel();
            MenuForm = new AntdUI.Menu();
            panelMain = new AntdUI.Panel();
            panelTop.SuspendLayout();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(pageHeader1);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1200, 50);
            panelTop.TabIndex = 0;
            panelTop.Text = "panel1";
            // 
            // pageHeader1
            // 
            pageHeader1.Dock = DockStyle.Fill;
            pageHeader1.Location = new Point(0, 0);
            pageHeader1.Name = "pageHeader1";
            pageHeader1.ShowButton = true;
            pageHeader1.Size = new Size(1200, 50);
            pageHeader1.TabIndex = 0;
            pageHeader1.Text = "برنامه کارشناسی خودرو";
            // 
            // panelMenu
            // 
            panelMenu.Controls.Add(MenuForm);
            panelMenu.Dock = DockStyle.Right;
            panelMenu.Location = new Point(992, 50);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(208, 650);
            panelMenu.TabIndex = 1;
            panelMenu.Text = "panel2";
            // 
            // MenuForm
            // 
            MenuForm.Dock = DockStyle.Right;
            menuItem1.Icon = Properties.Resources.dashboard;
            menuItem1.ID = "1";
            menuItem1.Name = "داشبورد";
            menuItem1.Text = "داشبورد";
            menuItem2.Icon = Properties.Resources.cars;
            menuItem2.ID = "2";
            menuItem2.Name = "خودرو ها";
            menuItem2.Text = "خودرو ها";
            menuItem3.Icon = Properties.Resources.folder;
            menuItem3.ID = "4";
            menuItem3.Name = "پرونده جدید";
            menuItem3.Text = "پرونده جدید";
            menuItem4.Icon = Properties.Resources.karshenas;
            menuItem4.ID = "3";
            menuItem4.Name = "کارشناسی";
            menuItem4.Text = "کارشناسی";
            menuItem5.Icon = Properties.Resources.memberslist;
            menuItem5.ID = "7";
            menuItem5.Name = "کاربران";
            menuItem5.Text = "کاربران";
            menuItem6.Icon = Properties.Resources.memori;
            menuItem6.ID = "6";
            menuItem6.Name = "یادآورها";
            menuItem6.Text = "یادآورها";
            menuItem7.Icon = Properties.Resources.report;
            menuItem7.ID = "5";
            menuItem7.Name = "گزارش ها";
            menuItem7.Text = "گزارش ها";
            menuItem8.Icon = Properties.Resources.settingsss;
            menuItem8.ID = "8";
            menuItem8.Name = "تنظیمات";
            menuItem8.Text = "تنظیمات";
            MenuForm.Items.Add(menuItem1);
            MenuForm.Items.Add(menuItem2);
            MenuForm.Items.Add(menuItem3);
            MenuForm.Items.Add(menuItem4);
            MenuForm.Items.Add(menuItem5);
            MenuForm.Items.Add(menuItem6);
            MenuForm.Items.Add(menuItem7);
            MenuForm.Items.Add(menuItem8);
            MenuForm.Location = new Point(0, 0);
            MenuForm.Name = "MenuForm";
            MenuForm.Size = new Size(208, 650);
            MenuForm.TabIndex = 0;
            MenuForm.Text = "menu1";
            MenuForm.ItemClick += MenuForm_ItemClick;
            // 
            // panelMain
            // 
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 50);
            panelMain.Name = "panelMain";
            panelMain.Shadow = 10;
            panelMain.ShadowColor = Color.Ivory;
            panelMain.Size = new Size(992, 650);
            panelMain.TabIndex = 2;
            panelMain.Text = "panel1";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1200, 700);
            Controls.Add(panelMain);
            Controls.Add(panelMenu);
            Controls.Add(panelTop);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            MaximizeBox = false;
            MinimumSize = new Size(1200, 700);
            Name = "MainForm";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainForm";
            WindowState = FormWindowState.Maximized;
            MouseDown += DragMouse;
            panelTop.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.Panel panelTop;
        private AntdUI.PageHeader pageHeader1;
        private AntdUI.Panel panelMenu;
        private AntdUI.Menu MenuForm;
        private AntdUI.Panel panelMain;
    }
}
