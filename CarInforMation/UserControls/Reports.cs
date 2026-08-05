using CarInforMation.DataBase;
using System;
using System.Data;
using System.Windows.Forms;

namespace CarInforMation.UserControls
{
    public partial class Reports : UserControl
    {
        private long? _selectedReportId = null;

        public Reports()
        {
            InitializeComponent();

            ParentChanged += (s, e) => { if (Parent != null) LoadReports(); };

            txtSearch.TextChanged += (s, e) => LoadReports();
            btnFilter.Click += (s, e) => LoadReports();
            btnRemove.Click += BtnRemove_Click;
            DgvReports.CellClick += DgvReports_CellClick;

            dateTimePicker1.Value = DateTime.Now.AddMonths(-1);
            dateTimePicker2.Value = DateTime.Now;
        }

        private void LoadReports()
        {
            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();

            var search = txtSearch.Text.Trim();
            var opType = string.IsNullOrWhiteSpace(selectAmaliat.Text) ? "all" : selectAmaliat.Text;
            var fromDate = dateTimePicker1.Value.Date.ToString("yyyy-MM-dd 00:00:00");
            var toDate = dateTimePicker2.Value.Date.ToString("yyyy-MM-dd 23:59:59");

            cmd.CommandText = @"
                SELECT Id, OperationDate, OperationType, Description
                FROM Reports
                WHERE Description LIKE $search
                      AND OperationDate BETWEEN $fromDate AND $toDate
                      AND ($opType = 'all' OR OperationType = $opType)
                ORDER BY Id DESC;";

            cmd.Parameters.AddWithValue("$search", $"%{search}%");
            cmd.Parameters.AddWithValue("$fromDate", fromDate);
            cmd.Parameters.AddWithValue("$toDate", toDate);
            cmd.Parameters.AddWithValue("$opType", opType);

            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);

            DgvReports.DataSource = table;

            if (DgvReports.Columns["Id"] != null)
                DgvReports.Columns["Id"].Visible = false;
            SetHeader("OperationDate", "تاریخ و ساعت");
            SetHeader("OperationType", "نوع عملیات");
            SetHeader("Description", "توضیحات");

            _selectedReportId = null;
        }

        private void SetHeader(string columnName, string headerText)
        {
            if (DgvReports.Columns[columnName] != null)
                DgvReports.Columns[columnName].HeaderText = headerText;
        }

        private void DgvReports_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = DgvReports.Rows[e.RowIndex];
            _selectedReportId = Convert.ToInt64(row.Cells["Id"].Value);
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            if (!_selectedReportId.HasValue)
            {
                MessageBox.Show("لطفاً یک ردیف را از لیست انتخاب کنید.");
                return;
            }

            var confirm = MessageBox.Show(
                "آیا از حذف این گزارش مطمئن هستید؟",
                "تایید حذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "DELETE FROM Reports WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$id", _selectedReportId.Value);
            cmd.ExecuteNonQuery();

            _selectedReportId = null;
            LoadReports();
        }
    }
}