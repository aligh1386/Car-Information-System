using CarInforMation.DataBase;
using CarInforMation.Design;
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
    public partial class AddCarPage : UserControl
    {
        private long? _editingCarId = null;
        private long? _editingCustomerId = null;

        public AddCarPage()
        {
            InitializeComponent();
            UIHelper.SetRadius(txtFname, 4);
            UIHelper.SetRadius(txtLname, 4);
            UIHelper.SetRadius(txtAddress, 4);
            UIHelper.SetRadius(txtBrand, 4);
            UIHelper.SetRadius(txtModel, 4);

            btnSave.Click += BtnSave_Click;
        }

        // Load car for edit xD
        public void LoadCarForEdit(long carId)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Cars.Brand, Cars.Model, Cars.YearMade, Cars.ChassisNumber, Cars.EngineNumber,
                       Cars.ColorCode, Cars.Mileage, Cars.PlateProvince, Cars.PlatePart1, Cars.PlateLetter, Cars.PlatePart2,
                       Customers.Id AS CustomerId, Customers.FirstName, Customers.LastName,
                       Customers.Address, Customers.NationalCode, Customers.PhoneNumber
                FROM Cars
                JOIN Customers ON Customers.Id = Cars.CustomerId
                WHERE Cars.Id = $id;";
            cmd.Parameters.AddWithValue("$id", carId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                MessageBox.Show("خودرو پیدا نشد.");
                return;
            }

            _editingCarId = carId;
            _editingCustomerId = Convert.ToInt64(reader["CustomerId"]);

            txtFname.Text = reader["FirstName"].ToString();
            txtLname.Text = reader["LastName"].ToString();
            txtAddress.Text = reader["Address"].ToString();
            inputCodeMelli.Text = reader["NationalCode"].ToString();
            inputPhoneNumber.Text = reader["PhoneNumber"].ToString();

            txtBrand.Text = reader["Brand"].ToString();
            txtModel.Text = reader["Model"].ToString();
            inputSalSakht.Text = reader["YearMade"].ToString();
            inputShomareShasi.Text = reader["ChassisNumber"].ToString();
            inputShomareMotor.Text = reader["EngineNumber"].ToString();
            inputCodeColor.Text = reader["ColorCode"].ToString();
            inputNumberKarKard.Text = reader["Mileage"].ToString();
            inputPelak3.Text = reader["PlateProvince"].ToString();
            inputPelak1.Text = reader["PlatePart1"].ToString();
            selectPelak.Text = reader["PlateLetter"].ToString();
            inputPelak2.Text = reader["PlatePart2"].ToString();

            lblAddCar.Text = "ویرایش پرونده";
            btnSave.Text = "بروزرسانی اطلاعات";
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFname.Text) || string.IsNullOrWhiteSpace(txtLname.Text))
            {
                MessageBox.Show("لطفاً نام و نام‌خانوادگی مشتری را وارد کنید.");
                return;
            }

            using var connection = DatabaseHelper.GetConnection();
            using var transaction = connection.BeginTransaction();

            try
            {
                long customerId;

                if (_editingCustomerId.HasValue)
                {
                    using var cmd = connection.CreateCommand();
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        UPDATE Customers SET FirstName=$firstName, LastName=$lastName, Address=$address,
                               NationalCode=$nationalCode, PhoneNumber=$phoneNumber
                        WHERE Id=$id;";
                    cmd.Parameters.AddWithValue("$firstName", txtFname.Text.Trim());
                    cmd.Parameters.AddWithValue("$lastName", txtLname.Text.Trim());
                    cmd.Parameters.AddWithValue("$address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("$nationalCode", inputCodeMelli.Text.Trim());
                    cmd.Parameters.AddWithValue("$phoneNumber", inputPhoneNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("$id", _editingCustomerId.Value);
                    cmd.ExecuteNonQuery();

                    customerId = _editingCustomerId.Value;
                }
                else
                {
                    using var cmd = connection.CreateCommand();
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Customers (FirstName, LastName, Address, NationalCode, PhoneNumber)
                        VALUES ($firstName, $lastName, $address, $nationalCode, $phoneNumber);
                        SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("$firstName", txtFname.Text.Trim());
                    cmd.Parameters.AddWithValue("$lastName", txtLname.Text.Trim());
                    cmd.Parameters.AddWithValue("$address", txtAddress.Text.Trim());
                    cmd.Parameters.AddWithValue("$nationalCode", inputCodeMelli.Text.Trim());
                    cmd.Parameters.AddWithValue("$phoneNumber", inputPhoneNumber.Text.Trim());
                    customerId = (long)cmd.ExecuteScalar()!;
                }

                if (_editingCarId.HasValue)
                {
                    using var cmd = connection.CreateCommand();
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        UPDATE Cars SET Brand=$brand, Model=$model, YearMade=$yearMade, ChassisNumber=$chassisNumber,
                               EngineNumber=$engineNumber, ColorCode=$colorCode, Mileage=$mileage,
                               PlateProvince=$plateProvince, PlatePart1=$platePart1, PlateLetter=$plateLetter, PlatePart2=$platePart2
                        WHERE Id=$id;";
                    cmd.Parameters.AddWithValue("$brand", txtBrand.Text.Trim());
                    cmd.Parameters.AddWithValue("$model", txtModel.Text.Trim());
                    cmd.Parameters.AddWithValue("$yearMade", ParseIntOrZero(inputSalSakht.Text));
                    cmd.Parameters.AddWithValue("$chassisNumber", inputShomareShasi.Text.Trim());
                    cmd.Parameters.AddWithValue("$engineNumber", inputShomareMotor.Text.Trim());
                    cmd.Parameters.AddWithValue("$colorCode", inputCodeColor.Text.Trim());
                    cmd.Parameters.AddWithValue("$mileage", ParseIntOrZero(inputNumberKarKard.Text));
                    cmd.Parameters.AddWithValue("$plateProvince", inputPelak3.Text.Trim());
                    cmd.Parameters.AddWithValue("$platePart1", inputPelak1.Text.Trim());
                    cmd.Parameters.AddWithValue("$plateLetter", selectPelak.Text?.Trim() ?? "");
                    cmd.Parameters.AddWithValue("$platePart2", inputPelak2.Text.Trim());
                    cmd.Parameters.AddWithValue("$id", _editingCarId.Value);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    using var cmd = connection.CreateCommand();
                    cmd.Transaction = transaction;
                    cmd.CommandText = @"
                        INSERT INTO Cars
                            (CustomerId, Brand, Model, YearMade, ChassisNumber, EngineNumber, ColorCode, Mileage,
                             PlateProvince, PlatePart1, PlateLetter, PlatePart2)
                        VALUES
                            ($customerId, $brand, $model, $yearMade, $chassisNumber, $engineNumber, $colorCode, $mileage,
                             $plateProvince, $platePart1, $plateLetter, $platePart2);";
                    cmd.Parameters.AddWithValue("$customerId", customerId);
                    cmd.Parameters.AddWithValue("$brand", txtBrand.Text.Trim());
                    cmd.Parameters.AddWithValue("$model", txtModel.Text.Trim());
                    cmd.Parameters.AddWithValue("$yearMade", ParseIntOrZero(inputSalSakht.Text));
                    cmd.Parameters.AddWithValue("$chassisNumber", inputShomareShasi.Text.Trim());
                    cmd.Parameters.AddWithValue("$engineNumber", inputShomareMotor.Text.Trim());
                    cmd.Parameters.AddWithValue("$colorCode", inputCodeColor.Text.Trim());
                    cmd.Parameters.AddWithValue("$mileage", ParseIntOrZero(inputNumberKarKard.Text));
                    cmd.Parameters.AddWithValue("$plateProvince", inputPelak3.Text.Trim());
                    cmd.Parameters.AddWithValue("$platePart1", inputPelak1.Text.Trim());
                    cmd.Parameters.AddWithValue("$plateLetter", selectPelak.Text?.Trim() ?? "");
                    cmd.Parameters.AddWithValue("$platePart2", inputPelak2.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                var wasEditing = _editingCarId.HasValue;
                transaction.Commit();

                ReportLogger.Log(
                    wasEditing ? "update" : "Insert",
                    $"پرونده خودروی {txtBrand.Text.Trim()} {txtModel.Text.Trim()} برای {txtFname.Text.Trim()} {txtLname.Text.Trim()} {(wasEditing ? "ویرایش شد" : "ثبت شد")}.");

                MessageBox.Show(wasEditing ? "اطلاعات با موفقیت بروزرسانی شد." : "اطلاعات با موفقیت ذخیره شد.");
                ClearForm();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                MessageBox.Show("خطا در ذخیره اطلاعات: " + ex.Message);
            }
        }

        private static int ParseIntOrZero(string text)
        {
            return int.TryParse(text, out var value) ? value : 0;
        }

        private void ClearForm()
        {
            txtFname.Text = "";
            txtLname.Text = "";
            txtAddress.Text = "";
            inputCodeMelli.Text = "0";
            inputPhoneNumber.Text = "0";
            txtBrand.Text = "";
            txtModel.Text = "";
            inputSalSakht.Text = "0";
            inputShomareShasi.Text = "";
            inputShomareMotor.Text = "";
            inputCodeColor.Text = "";
            inputNumberKarKard.Text = "0";
            inputPelak1.Text = "";
            inputPelak2.Text = "";
            inputPelak3.Text = "";
            selectPelak.Text = "";

            _editingCarId = null;
            _editingCustomerId = null;
            lblAddCar.Text = "ثبت پرونده جدید";
            btnSave.Text = "ذخیره اطلاعات";
        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {

        }
    }
}
