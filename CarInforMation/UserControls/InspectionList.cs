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
    public partial class InspectionList : UserControl
    {
        private long? _selectedCarId = null;
        private long? _editingInspectionId = null;

        public InspectionList()
        {
            InitializeComponent();

            ParentChanged += (s, e) => { if (Parent != null) LoadCarsForSelection(); };

            DgvKarshenasi.CellClick += DgvKarshenasi_CellClick;
            buttonShadow1.Click += BtnSave_Click;
            btnEdit.Click += BtnReload_Click;
        }

        private void SelectedValueText(object sender, AntdUI.ObjectNEventArgs e)
        {
            var selectedDropDown = (Dropdown)sender;
            selectedDropDown.Text = selectedDropDown.SelectedValue.ToString();
        }

        // List cars

        private void LoadCarsForSelection()
        {
            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT
                    Cars.Id AS Id,
                    (Customers.FirstName || ' ' || Customers.LastName) AS OwnerName,
                    Cars.Brand AS Brand,
                    Cars.Model AS Model,
                    (Cars.PlatePart1 || ' ' || Cars.PlateLetter || ' ' || Cars.PlatePart2 || ' ایران ' || Cars.PlateProvince) AS Plate
                FROM Cars
                JOIN Customers ON Customers.Id = Cars.CustomerId
                ORDER BY Cars.Id DESC;";

            using var reader = cmd.ExecuteReader();
            var table = new DataTable();
            table.Load(reader);

            DgvKarshenasi.DataSource = table;

            if (DgvKarshenasi.Columns["Id"] != null)
                DgvKarshenasi.Columns["Id"].Visible = false;
            SetHeader("OwnerName", "مالک");
            SetHeader("Brand", "برند");
            SetHeader("Model", "مدل");
            SetHeader("Plate", "پلاک");
        }

        private void SetHeader(string columnName, string headerText)
        {
            if (DgvKarshenasi.Columns[columnName] != null)
                DgvKarshenasi.Columns[columnName].HeaderText = headerText;
        }

        private void DgvKarshenasi_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = DgvKarshenasi.Rows[e.RowIndex];
            _selectedCarId = Convert.ToInt64(row.Cells["Id"].Value);

            var brand = row.Cells["Brand"].Value?.ToString();
            var model = row.Cells["Model"].Value?.ToString();
            var plate = row.Cells["Plate"].Value?.ToString();
            lblEmployees.Text = $"کارشناسی: {brand} {model}\n{plate}";

            LoadInspectionForSelectedCar();
        }

        // Import or Save

        private void LoadInspectionForSelectedCar()
        {
            if (!_selectedCarId.HasValue) return;

            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT * FROM Inspections
                WHERE CarId = $carId
                ORDER BY Id DESC
                LIMIT 1;";
            cmd.Parameters.AddWithValue("$carId", _selectedCarId.Value);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                _editingInspectionId = Convert.ToInt64(reader["Id"]);

                Fill(dropdownGelGirRast, txtGelGirRast, reader["RightFender"].ToString());
                Fill(dropdownGelGirChap, txtGelGirChap, reader["LeftFender"].ToString());
                Fill(dropdownSandogh, txtSandogh, reader["Trunk"].ToString());
                Fill(dropdownkapot, txtKapot, reader["Hood"].ToString());
                Fill(dropdownSaghf, txtSaghf, reader["Roof"].ToString());
                Fill(dropdownShasi, txtShasi, reader["Chassis"].ToString());
                Fill(dropdownGelgirAghabRast, txtGelgirAghabRast, reader["RearRightFender"].ToString());
                Fill(dropdownGelgirAghabChap, txtGelgirAghabChap, reader["RearLeftFender"].ToString());
                Fill(dropdownAghabKomak, txtAghabKomak, reader["RearAssistantDoor"].ToString());
                Fill(dropdownAghabRannade, txtAghabRannade, reader["RearDriverDoor"].ToString());
                Fill(dropdownDarKomak, txtDarKomak, reader["FrontAssistantDoor"].ToString());
                Fill(dropdownDarRannande, txtDarRannande, reader["FrontDriverDoor"].ToString());
                Fill(dropdownMotor, txtMotor, reader["Engine"].ToString());
                Fill(dropdownBargi, txtBargi, reader["Electrical"].ToString());
                Fill(dropdownAlayandegi, txtAlayandegi, reader["Emission"].ToString());
                Fill(dropdownTarigh, txtTarigh, reader["Mileage"].ToString());
                txtNazarKarshenasi.Text = reader["ExpertOpinion"].ToString();
            }
            else
            {
                _editingInspectionId = null;
                ClearForm();
            }
        }

        private void BtnReload_Click(object? sender, EventArgs e)
        {
            if (!_selectedCarId.HasValue)
            {
                MessageBox.Show("لطفاً ابتدا یک خودرو را از لیست انتخاب کنید.");
                return;
            }

            LoadInspectionForSelectedCar();
            MessageBox.Show("آخرین اطلاعات ذخیره‌شده برای این خودرو بارگذاری شد.");
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (!_selectedCarId.HasValue)
            {
                MessageBox.Show("لطفاً ابتدا یک خودرو را از لیست سمت چپ انتخاب کنید.");
                return;
            }

            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();

            if (_editingInspectionId.HasValue)
            {
                cmd.CommandText = @"
                    UPDATE Inspections SET
                        InspectionDate=$date, RightFender=$rf, LeftFender=$lf, Trunk=$trunk, Hood=$hood, Roof=$roof,
                        Chassis=$chassis, RearRightFender=$rrf, RearLeftFender=$rlf, RearAssistantDoor=$rad,
                        RearDriverDoor=$rdd, FrontAssistantDoor=$fad, FrontDriverDoor=$fdd, Engine=$engine,
                        Electrical=$electrical, Emission=$emission, Mileage=$mileage, ExpertOpinion=$opinion
                    WHERE Id=$id;";
                cmd.Parameters.AddWithValue("$id", _editingInspectionId.Value);
            }
            else
            {
                cmd.CommandText = @"
                    INSERT INTO Inspections
                        (CarId, InspectionDate, RightFender, LeftFender, Trunk, Hood, Roof, Chassis,
                         RearRightFender, RearLeftFender, RearAssistantDoor, RearDriverDoor,
                         FrontAssistantDoor, FrontDriverDoor, Engine, Electrical, Emission, Mileage, ExpertOpinion)
                    VALUES
                        ($carId, $date, $rf, $lf, $trunk, $hood, $roof, $chassis,
                         $rrf, $rlf, $rad, $rdd, $fad, $fdd, $engine, $electrical, $emission, $mileage, $opinion);";
                cmd.Parameters.AddWithValue("$carId", _selectedCarId.Value);
            }

            cmd.Parameters.AddWithValue("$date", DateTime.Now.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("$rf", Combine(dropdownGelGirRast, txtGelGirRast));
            cmd.Parameters.AddWithValue("$lf", Combine(dropdownGelGirChap, txtGelGirChap));
            cmd.Parameters.AddWithValue("$trunk", Combine(dropdownSandogh, txtSandogh));
            cmd.Parameters.AddWithValue("$hood", Combine(dropdownkapot, txtKapot));
            cmd.Parameters.AddWithValue("$roof", Combine(dropdownSaghf, txtSaghf));
            cmd.Parameters.AddWithValue("$chassis", Combine(dropdownShasi, txtShasi));
            cmd.Parameters.AddWithValue("$rrf", Combine(dropdownGelgirAghabRast, txtGelgirAghabRast));
            cmd.Parameters.AddWithValue("$rlf", Combine(dropdownGelgirAghabChap, txtGelgirAghabChap));
            cmd.Parameters.AddWithValue("$rad", Combine(dropdownAghabKomak, txtAghabKomak));
            cmd.Parameters.AddWithValue("$rdd", Combine(dropdownAghabRannade, txtAghabRannade));
            cmd.Parameters.AddWithValue("$fad", Combine(dropdownDarKomak, txtDarKomak));
            cmd.Parameters.AddWithValue("$fdd", Combine(dropdownDarRannande, txtDarRannande));
            cmd.Parameters.AddWithValue("$engine", Combine(dropdownMotor, txtMotor));
            cmd.Parameters.AddWithValue("$electrical", Combine(dropdownBargi, txtBargi));
            cmd.Parameters.AddWithValue("$emission", Combine(dropdownAlayandegi, txtAlayandegi));
            cmd.Parameters.AddWithValue("$mileage", Combine(dropdownTarigh, txtTarigh));
            cmd.Parameters.AddWithValue("$opinion", txtNazarKarshenasi.Text.Trim());

            var wasEditing = _editingInspectionId.HasValue;

            cmd.ExecuteNonQuery();

            ReportLogger.Log(
                wasEditing ? "update" : "Insert",
                $"کارشناسی خودرو ({lblEmployees.Text.Replace("\n", " - ")}) {(wasEditing ? "ویرایش شد" : "ثبت شد")}.");

            MessageBox.Show(_editingInspectionId.HasValue
                ? "کارشناسی با موفقیت بروزرسانی شد."
                : "کارشناسی جدید با موفقیت ثبت شد.");

            LoadInspectionForSelectedCar();
        }

        // Help function

        private static string Combine(Dropdown dropdown, TextBox note)
        {
            var status = dropdown.Text == "انتخاب کنید" ? "" : dropdown.Text;
            var noteText = note.Text.Trim();
            if (string.IsNullOrWhiteSpace(noteText)) return status;
            return string.IsNullOrWhiteSpace(status) ? noteText : $"{status} - {noteText}";
        }


        private static void Fill(Dropdown dropdown, TextBox note, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                dropdown.Text = "انتخاب کنید";
                note.Text = "";
                return;
            }

            var parts = value.Split(" - ", 2, StringSplitOptions.None);
            dropdown.Text = string.IsNullOrWhiteSpace(parts[0]) ? "انتخاب کنید" : parts[0];
            note.Text = parts.Length > 1 ? parts[1] : "";
        }

        private void ClearForm()
        {
            dropdownGelGirRast.Text = "انتخاب کنید"; txtGelGirRast.Text = "";
            dropdownGelGirChap.Text = "انتخاب کنید"; txtGelGirChap.Text = "";
            dropdownSandogh.Text = "انتخاب کنید"; txtSandogh.Text = "";
            dropdownkapot.Text = "انتخاب کنید"; txtKapot.Text = "";
            dropdownSaghf.Text = "انتخاب کنید"; txtSaghf.Text = "";
            dropdownShasi.Text = "انتخاب کنید"; txtShasi.Text = "";
            dropdownGelgirAghabRast.Text = "انتخاب کنید"; txtGelgirAghabRast.Text = "";
            dropdownGelgirAghabChap.Text = "انتخاب کنید"; txtGelgirAghabChap.Text = "";
            dropdownAghabKomak.Text = "انتخاب کنید"; txtAghabKomak.Text = "";
            dropdownAghabRannade.Text = "انتخاب کنید"; txtAghabRannade.Text = "";
            dropdownDarKomak.Text = "انتخاب کنید"; txtDarKomak.Text = "";
            dropdownDarRannande.Text = "انتخاب کنید"; txtDarRannande.Text = "";
            dropdownMotor.Text = "انتخاب کنید"; txtMotor.Text = "";
            dropdownBargi.Text = "انتخاب کنید"; txtBargi.Text = "";
            dropdownAlayandegi.Text = "انتخاب کنید"; txtAlayandegi.Text = "";
            dropdownTarigh.Text = "انتخاب کنید"; txtTarigh.Text = "";
            txtNazarKarshenasi.Text = "";
        }

        // Design for tab car Picture  :)
        private void PbCarsColorChange(object sender, AntdUI.Button btn)
        {
            var selectedDropDown = (Dropdown)sender;
            switch (selectedDropDown.Text)
            {
                case "سالم":
                    btn.DefaultBorderColor = Color.LimeGreen;
                    break;
                case "ایراد جزئی":
                    btn.DefaultBorderColor = Color.Yellow;
                    break;
                case "ضرب دیده":
                    btn.DefaultBorderColor = Color.Orange;
                    break;
                case "رنگ شده":
                    btn.DefaultBorderColor = Color.OrangeRed;
                    break;
                case "تعویض شده":
                    btn.DefaultBorderColor = Color.IndianRed;
                    break;
                default:
                    btn.DefaultBorderColor = Color.MidnightBlue;
                    break;
            }
        }


        private void dropdownSaghf_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnSaghf);
        }

        private void dropdownkapot_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnKapot);
        }

        private void dropdownSandogh_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnSandogh);
        }

        private void dropdownGelGirChap_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnGelgirJeloChap);
        }

        private void dropdownGelGirRast_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnGelgirJeloRast);
        }

        private void dropdownDarRannande_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnDarJelo1);
        }

        private void dropdownDarKomak_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnDarJelo2);
        }

        private void dropdownAghabRannade_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnDarAghab1);
        }

        private void dropdownAghabKomak_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnDarAghab2);
        }

        private void dropdownGelgirAghabChap_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnGelgirAghabChap);
        }

        private void dropdownGelgirAghabRast_TextChanged(object sender, EventArgs e)
        {
            PbCarsColorChange(sender, btnGelgirAghabRast);
        }
    }
}
