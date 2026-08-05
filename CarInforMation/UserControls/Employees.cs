using AntdUI;
using CarInforMation.DataBase;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarInforMation.UserControls
{
    public partial class Employees : UserControl
    {
        private long? _editingId = null;

        public Employees()
        {
            InitializeComponent();

            ParentChanged += (s, e) => { if (Parent != null) LoadEmployees(); };

            txtSearch.TextChanged += (s, e) => LoadEmployees(txtSearch.Text.Trim());
            buttonShadow1.Click += BtnSave_Click;
            btnRemove.Click += BtnRemove_Click;
            dataGridView1.CellClick += DataGridView1_CellClick;
        }

        private void SelectedValueText(object sender, AntdUI.ObjectNEventArgs e)
        {
            var selectedDropDown = (Dropdown)sender;
            selectedDropDown.Text = selectedDropDown.SelectedValue.ToString();
        }

        private void LoadEmployees(string search = "")
        {
            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT
                    Id, FirstName, LastName, Age, NationalCode, Salary, Experience,
                    MilitaryServiceStatus, MaritalStatus, Education
                FROM Employees
                WHERE FirstName LIKE $search OR LastName LIKE $search
                ORDER BY Id DESC;";
            cmd.Parameters.AddWithValue("$search", $"%{search}%");

            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);

            dataGridView1.DataSource = table;

            if (dataGridView1.Columns["Id"] != null)
                dataGridView1.Columns["Id"].Visible = false;
            SetHeader("FirstName", "نام");
            SetHeader("LastName", "نام‌خانوادگی");
            SetHeader("Age", "سن");
            SetHeader("NationalCode", "کدملی");
            SetHeader("Salary", "حقوق");
            SetHeader("Experience", "سابقه");
            SetHeader("MilitaryServiceStatus", "پایان خدمت");
            SetHeader("MaritalStatus", "وضعیت تاهل");
            SetHeader("Education", "مقطع");
        }

        private void SetHeader(string columnName, string headerText)
        {
            if (dataGridView1.Columns[columnName] != null)
                dataGridView1.Columns[columnName].HeaderText = headerText;
        }

        private void DataGridView1_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];
            _editingId = Convert.ToInt64(row.Cells["Id"].Value);

            txtFname.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
            txtLname.Text = row.Cells["LastName"].Value?.ToString() ?? "";
            txtAge.Text = row.Cells["Age"].Value?.ToString() ?? "";
            txtCodeMelii.Text = row.Cells["NationalCode"].Value?.ToString() ?? "";
            txtHoqoq.Text = row.Cells["Salary"].Value?.ToString() ?? "";
            txtSabeqe.Text = row.Cells["Experience"].Value?.ToString() ?? "";
            txtAddress.Text = "";

            dropdownPayanKhedmat.Text = row.Cells["MilitaryServiceStatus"].Value?.ToString() ?? "انتخاب کنید";
            dropdownVaziatEzdevaj.Text = row.Cells["MaritalStatus"].Value?.ToString() ?? "انتخاب کنید";
            dropdownMadrak.Text = row.Cells["Education"].Value?.ToString() ?? "انتخاب کنید";

            buttonShadow1.Text = "بروزرسانی";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFname.Text) || string.IsNullOrWhiteSpace(txtLname.Text))
            {
                MessageBox.Show("لطفاً نام و نام‌خانوادگی را وارد کنید.");
                return;
            }

            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();

            if (_editingId.HasValue)
            {
                cmd.CommandText = @"
                    UPDATE Employees SET
                        FirstName=$firstName, LastName=$lastName, Address=$address, NationalCode=$nationalCode,
                        Age=$age, Experience=$experience, Salary=$salary,
                        MilitaryServiceStatus=$military, MaritalStatus=$marital, Education=$education
                    WHERE Id=$id;";
                cmd.Parameters.AddWithValue("$id", _editingId.Value);
            }
            else
            {
                cmd.CommandText = @"
                    INSERT INTO Employees
                        (FirstName, LastName, Address, NationalCode, Age, Experience, Salary,
                         MilitaryServiceStatus, MaritalStatus, Education)
                    VALUES
                        ($firstName, $lastName, $address, $nationalCode, $age, $experience, $salary,
                         $military, $marital, $education);";
            }

            cmd.Parameters.AddWithValue("$firstName", txtFname.Text.Trim());
            cmd.Parameters.AddWithValue("$lastName", txtLname.Text.Trim());
            cmd.Parameters.AddWithValue("$address", txtAddress.Text.Trim());
            cmd.Parameters.AddWithValue("$nationalCode", txtCodeMelii.Text.Trim());
            cmd.Parameters.AddWithValue("$age", ParseIntOrZero(txtAge.Text));
            cmd.Parameters.AddWithValue("$experience", ParseIntOrZero(txtSabeqe.Text));
            cmd.Parameters.AddWithValue("$salary", ParseDoubleOrZero(txtHoqoq.Text));
            cmd.Parameters.AddWithValue("$military", dropdownPayanKhedmat.Text == "انتخاب کنید" ? "" : dropdownPayanKhedmat.Text);
            cmd.Parameters.AddWithValue("$marital", dropdownVaziatEzdevaj.Text == "انتخاب کنید" ? "" : dropdownVaziatEzdevaj.Text);
            cmd.Parameters.AddWithValue("$education", dropdownMadrak.Text == "انتخاب کنید" ? "" : dropdownMadrak.Text);

            var wasEditing = _editingId.HasValue;

            cmd.ExecuteNonQuery();


            ReportLogger.Log(
                wasEditing ? "update" : "Insert",
                $"کارمند {txtFname.Text.Trim()} {txtLname.Text.Trim()} {(wasEditing ? "ویرایش شد" : "ثبت شد")}.");

            MessageBox.Show(wasEditing? "اطلاعات با موفقیت بروزرسانی شد." : "کارمند جدید با موفقیت ثبت شد.");

            ClearForm();
            LoadEmployees(txtSearch.Text.Trim());
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (!_editingId.HasValue)
            {
                MessageBox.Show("لطفاً یک کارمند را از لیست انتخاب کنید.");
                return;
            }

            var confirm = MessageBox.Show(
                "آیا از حذف این کارمند مطمئن هستید؟",
                "تایید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            var fullName = $"{txtFname.Text.Trim()} {txtLname.Text.Trim()}";

            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Employees WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", _editingId.Value);
            cmd.ExecuteNonQuery();

            ReportLogger.Log("delete", $"کارمند {fullName} حذف شد.");

            ClearForm();
            LoadEmployees(txtSearch.Text.Trim());
        }

        private static int ParseIntOrZero(string text) => int.TryParse(text, out var v) ? v : 0;
        private static double ParseDoubleOrZero(string text) => double.TryParse(text, out var v) ? v : 0;

        private void ClearForm()
        {
            txtFname.Text = "";
            txtLname.Text = "";
            txtAge.Text = "";
            txtCodeMelii.Text = "";
            txtHoqoq.Text = "";
            txtSabeqe.Text = "";
            txtAddress.Text = "";
            dropdownPayanKhedmat.Text = "انتخاب کنید";
            dropdownVaziatEzdevaj.Text = "انتخاب کنید";
            dropdownMadrak.Text = "انتخاب کنید";
            buttonShadow1.Text = "ذخیره";
            _editingId = null;
        }
    }
}
