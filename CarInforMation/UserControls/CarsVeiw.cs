using CarInforMation.DataBase;
using CarInforMation.Design;
using CarInforMation.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CarInforMation.Forms;

namespace CarInforMation.UserControls
{
    public partial class CarsVeiw : UserControl
    {
        public CarsVeiw()
        {
            InitializeComponent();
            lblCars.Font = FontManager.GetFont(FontType.Bold, 14);
            UIHelper.SetRadius(txtSearch, 4);
           
            ParentChanged += (s, e) => { if (Parent != null) LoadCars(); };

            txtSearch.TextChanged += (s, e) => LoadCars(txtSearch.Text.Trim());
            btnRemove.Click += BtnRemove_Click;
        }

        private void LoadCars(string search = "")
        {
            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();

            cmd.CommandText = @"
                SELECT
                    Cars.Id AS Id,
                    (Customers.FirstName || ' ' || Customers.LastName) AS OwnerName,
                    Cars.Brand AS Brand,
                    Cars.Model AS Model,
                    Cars.YearMade AS YearMade,
                    (Cars.PlatePart1 || ' ' || Cars.PlateLetter || ' ' || Cars.PlatePart2 || ' ایران ' || Cars.PlateProvince) AS Plate,
                    Cars.Mileage AS Mileage
                FROM Cars
                JOIN Customers ON Customers.Id = Cars.CustomerId
                WHERE Cars.Brand LIKE $search OR Cars.Model LIKE $search
                      OR Customers.FirstName LIKE $search OR Customers.LastName LIKE $search
                ORDER BY Cars.Id DESC;";

            cmd.Parameters.AddWithValue("$search", $"%{search}%");

            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);

            DgvCars.DataSource = table;

            if (DgvCars.Columns["Id"] != null)
                DgvCars.Columns["Id"].Visible = false;
            if (DgvCars.Columns["OwnerName"] != null)
                DgvCars.Columns["OwnerName"].HeaderText = "مالک";
            if (DgvCars.Columns["Brand"] != null)
                DgvCars.Columns["Brand"].HeaderText = "برند";
            if (DgvCars.Columns["Model"] != null)
                DgvCars.Columns["Model"].HeaderText = "مدل";
            if (DgvCars.Columns["YearMade"] != null)
                DgvCars.Columns["YearMade"].HeaderText = "سال ساخت";
            if (DgvCars.Columns["Plate"] != null)
                DgvCars.Columns["Plate"].HeaderText = "پلاک";
            if (DgvCars.Columns["Mileage"] != null)
                DgvCars.Columns["Mileage"].HeaderText = "کارکرد";
        }

        private void BtnPrint_Click(object? sender, EventArgs e)
        {
            if (DgvCars.CurrentRow == null)
            {
                MessageBox.Show("لطفاً یک خودرو را برای پرینت انتخاب کنید.");
                return;
            }

            var carId = Convert.ToInt64(DgvCars.CurrentRow.Cells["Id"].Value);
            using var printForm = new CarPrintForm(carId);
            printForm.ShowDialog(this);
        }
        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (DgvCars.CurrentRow == null)
            {
                MessageBox.Show("لطفاً یک ردیف را برای حذف انتخاب کنید.");
                return;
            }

            var carId = Convert.ToInt64(DgvCars.CurrentRow.Cells["Id"].Value);
            var brand = DgvCars.CurrentRow.Cells["Brand"].Value?.ToString() ?? "";
            var model = DgvCars.CurrentRow.Cells["Model"].Value?.ToString() ?? "";
            var owner = DgvCars.CurrentRow.Cells["OwnerName"].Value?.ToString() ?? "";

            var confirm = MessageBox.Show(
                "آیا از حذف این خودرو مطمئن هستید؟",
                "تایید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Cars WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", carId);
            cmd.ExecuteNonQuery();
            ReportLogger.Log("delete", $"پرونده خودروی {brand} {model} متعلق به {owner} حذف شد.");

            LoadCars(txtSearch.Text.Trim());
        }

        private void btnAddCars_Click(object sender, EventArgs e)
        {
            if (Parent != null)
                NavigationHelper.Open<AddCarPage>(Parent);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (DgvCars.CurrentRow == null)
            {
                MessageBox.Show("لطفاً یک ردیف را برای ویرایش انتخاب کنید.");
                return;
            }

            var carId = Convert.ToInt64(DgvCars.CurrentRow.Cells["Id"].Value);

            if (Parent != null)
            {
                var page = NavigationHelper.Open<AddCarPage>(Parent);
                page.LoadCarForEdit(carId);
            }
        }
    }

}
