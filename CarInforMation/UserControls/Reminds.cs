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
    public partial class Reminds : UserControl
    {
        private long? _editingId = null;

        public Reminds()
        {
            InitializeComponent();

            ParentChanged += (s, e) => { if (Parent != null) LoadReminders(); };

            txtSearch.TextChanged += (s, e) => LoadReminders(txtSearch.Text.Trim());
            buttonShadow1.Click += BtnSave_Click;
            btnRemove.Click += BtnRemove_Click;
            DgvReminds.CellClick += DgvReminds_CellClick;

            dateTimePicker1.Value = DateTime.Now;
        }

        private void SelectedValueText(object sender, AntdUI.ObjectNEventArgs e)
        {
            var selectedDropDown = (Dropdown)sender;
            selectedDropDown.Text = selectedDropDown.SelectedValue.ToString();
        }

        private void LoadReminders(string search = "")
        {
            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, Title, ReminderDate, Priority, Category, Description
                FROM Reminders
                WHERE Title LIKE $search OR Description LIKE $search
                ORDER BY ReminderDate ASC, Id DESC;";
            cmd.Parameters.AddWithValue("$search", $"%{search}%");

            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);

            DgvReminds.DataSource = table;

            if (DgvReminds.Columns["Id"] != null)
                DgvReminds.Columns["Id"].Visible = false;
            SetHeader("Title", "عنوان");
            SetHeader("ReminderDate", "تاریخ یادآوری");
            SetHeader("Priority", "اولویت");
            SetHeader("Category", "دسته‌بندی");
            SetHeader("Description", "توضیحات");
        }

        private void SetHeader(string columnName, string headerText)
        {
            if (DgvReminds.Columns[columnName] != null)
                DgvReminds.Columns[columnName].HeaderText = headerText;
        }

        private void DgvReminds_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = DgvReminds.Rows[e.RowIndex];
            _editingId = Convert.ToInt64(row.Cells["Id"].Value);

            txtOnvan.Text = row.Cells["Title"].Value?.ToString() ?? "";
            textBox1.Text = row.Cells["Description"].Value?.ToString() ?? "";
            dropdownCategory.Text = row.Cells["Category"].Value?.ToString() ?? "انتخاب کنید";
            dropdownOlaviat.Text = row.Cells["Priority"].Value?.ToString() ?? "انتخاب کنید";

            var dateText = row.Cells["ReminderDate"].Value?.ToString();
            if (DateTime.TryParse(dateText, out var parsedDate))
                dateTimePicker1.Value = parsedDate;

            buttonShadow1.Text = "بروزرسانی";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtOnvan.Text))
            {
                MessageBox.Show("لطفاً عنوان یادآوری را وارد کنید.");
                return;
            }
            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();

            if (_editingId.HasValue)
            {
                cmd.CommandText = @"
                    UPDATE Reminders SET
                        Title=$title, ReminderDate=$date, Priority=$priority, Category=$category, Description=$description
                    WHERE Id=$id;";
                cmd.Parameters.AddWithValue("$id", _editingId.Value);
            }
            else
            {
                cmd.CommandText = @"
                    INSERT INTO Reminders (Title, ReminderDate, Priority, Category, Description)
                    VALUES ($title, $date, $priority, $category, $description);";
            }

            cmd.Parameters.AddWithValue("$title", txtOnvan.Text.Trim());
            cmd.Parameters.AddWithValue("$date", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$priority", dropdownOlaviat.Text == "انتخاب کنید" ? "" : dropdownOlaviat.Text);
            cmd.Parameters.AddWithValue("$category", dropdownCategory.Text == "انتخاب کنید" ? "" : dropdownCategory.Text);
            cmd.Parameters.AddWithValue("$description", textBox1.Text.Trim());

            var wasEditing = _editingId.HasValue;

            cmd.ExecuteNonQuery();

            ReportLogger.Log(
                wasEditing ? "update" : "Insert",
                $"یادآور «{txtOnvan.Text.Trim()}» {(wasEditing ? "ویرایش شد" : "ثبت شد")}.");

            MessageBox.Show(_editingId.HasValue ? "یادآوری با موفقیت بروزرسانی شد." : "یادآوری جدید با موفقیت ثبت شد.");

            ClearForm();
            LoadReminders(txtSearch.Text.Trim());
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (!_editingId.HasValue)
            {
                MessageBox.Show("لطفاً یک یادآوری را از لیست انتخاب کنید.");
                return;
            }

            var confirm = MessageBox.Show(
                "آیا از حذف این یادآوری مطمئن هستید؟",
                "تایید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Reminders WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", _editingId.Value);

            var title = txtOnvan.Text.Trim();

            cmd.ExecuteNonQuery();

            ReportLogger.Log("delete", $"یادآور «{title}» حذف شد.");

            ClearForm();
            LoadReminders(txtSearch.Text.Trim());
        }

        private void ClearForm()
        {
            txtOnvan.Text = "";
            textBox1.Text = "";
            dropdownCategory.Text = "انتخاب کنید";
            dropdownOlaviat.Text = "انتخاب کنید";
            dateTimePicker1.Value = DateTime.Now;
            buttonShadow1.Text = "ذخیره";
            _editingId = null;
        }
    }
}
