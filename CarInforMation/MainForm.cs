using CarInforMation.Design;
using CarInforMation.Helper;
using CarInforMation.UserControls;
using System.Drawing.Drawing2D;

namespace CarInforMation
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            NavigationHelper.Open<DashboardPage>(panelMain);
            panelMain.Font = FontManager.GetFont(FontType.Medium, 10);
            
        }


        private void DragMouse(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                WindowDragHelper.ReleaseCapture();
                WindowDragHelper.SendMessage(this.Handle, 0xA1, 0x2, 0);
            }
        }

        private void MenuForm_ItemClick(object sender, AntdUI.MenuItemEventArgs e)
        {
            switch (MenuForm.SelectItem.ToString())
            {
                case "داشبورد":
                    NavigationHelper.Open<DashboardPage>(panelMain);
                    break;
                case "خودرو ها":
                    NavigationHelper.Open<CarsVeiw>(panelMain);
                    break;
                case "کارشناسی":
                    NavigationHelper.Open<InspectionList>(panelMain);
                    break;
                case "پرونده جدید":
                    NavigationHelper.Open<AddCarPage>(panelMain);
                    break;
                case "گزارش ها":
                    NavigationHelper.Open<Reports>(panelMain);
                    break;
                case "یادآورها":
                    NavigationHelper.Open<Reminds>(panelMain);
                    break;
                case "کاربران":
                    NavigationHelper.Open<Employees>(panelMain);
                    break;
                case "تنظیمات":
                    NavigationHelper.Open<Settings>(panelMain);
                    break;

            }
        }
    }
}

//btnExample.Font = FontManager.GetFont(FontType.Bold, 12);
