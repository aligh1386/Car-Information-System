using CarInforMation.DataBase;
using CarInforMation.Design;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Linq;

namespace CarInforMation.Forms
{
    public class CarPrintForm : Form
    {
        
        private readonly long _carId;
        private readonly PrintDocument _printDocument = new PrintDocument();
        private readonly PrintPreviewControl _preview = new PrintPreviewControl();

        private string _ownerName = "", _address = "", _nationalCode = "", _phone = "";
        private string _brand = "", _model = "", _yearMade = "", _chassis = "", _engine = "",
                       _color = "", _mileage = "", _plate = "";
        private string _expertOpinion = "";
        private string _inspectionDate = "";
        private readonly List<(string Label, string Value)> _partsStatus = new();
        public CarPrintForm(long carId)
        {
            _carId = carId;
            
            Text = "پرینت مشخصات خودرو";
            Width = 900;
            Height = 700;
            StartPosition = FormStartPosition.CenterParent;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            _printDocument.DefaultPageSettings.Margins = new Margins(60, 60, 50, 50);

            LoadData();
            BuildUi();

            _printDocument.PrintPage += PrintDocument_PrintPage;
            _preview.Document = _printDocument;
        }

        private void BuildUi()
        {
            var panelButtons = new Panel { Dock = DockStyle.Bottom, Height = 60 };

            var btnPrint = new Button { Text = "پرینت", Width = 140, Height = 40, Location = new Point(20, 10) };
            btnPrint.Click += BtnPrint_Click;

            var btnSavePdf = new Button { Text = "ذخیره PDF", Width = 140, Height = 40, Location = new Point(180, 10) };
            btnSavePdf.Click += BtnSavePdf_Click;

            panelButtons.Controls.Add(btnPrint);
            panelButtons.Controls.Add(btnSavePdf);

            _preview.Dock = DockStyle.Fill;
            _preview.Zoom = 1.0;

            Controls.Add(_preview);
            Controls.Add(panelButtons);
        }

        private void LoadData()
        {
            using var connection = DatabaseHelper.GetConnection();

            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT
                        Customers.FirstName, Customers.LastName, Customers.Address,
                        Customers.NationalCode, Customers.PhoneNumber,
                        Cars.Brand, Cars.Model, Cars.YearMade, Cars.ChassisNumber, Cars.EngineNumber,
                        Cars.ColorCode, Cars.Mileage,
                        (Cars.PlatePart1 || ' ' || Cars.PlateLetter || ' ' || Cars.PlatePart2 || ' ایران ' || Cars.PlateProvince) AS Plate
                    FROM Cars
                    JOIN Customers ON Customers.Id = Cars.CustomerId
                    WHERE Cars.Id = $id;";
                cmd.Parameters.AddWithValue("$id", _carId);

                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    _ownerName = $"{reader["FirstName"]} {reader["LastName"]}";
                    _address = reader["Address"].ToString() ?? "";
                    _nationalCode = reader["NationalCode"].ToString() ?? "";
                    _phone = reader["PhoneNumber"].ToString() ?? "";
                    _brand = reader["Brand"].ToString() ?? "";
                    _model = reader["Model"].ToString() ?? "";
                    _yearMade = reader["YearMade"].ToString() ?? "";
                    _chassis = reader["ChassisNumber"].ToString() ?? "";
                    _engine = reader["EngineNumber"].ToString() ?? "";
                    _color = reader["ColorCode"].ToString() ?? "";
                    _mileage = reader["Mileage"].ToString() ?? "";
                    _plate = reader["Plate"].ToString() ?? "";
                }
            }

            using (var cmd2 = connection.CreateCommand())
            {
                cmd2.CommandText = @"
        SELECT * FROM Inspections
        WHERE CarId = $id ORDER BY Id DESC LIMIT 1;";
                cmd2.Parameters.AddWithValue("$id", _carId);

                using var reader2 = cmd2.ExecuteReader();
                if (reader2.Read())
                {
                    _expertOpinion = reader2["ExpertOpinion"].ToString() ?? "";
                    _inspectionDate = reader2["InspectionDate"].ToString() ?? "";

                    void AddPart(string label, string column)
                    {
                        var value = reader2[column]?.ToString();
                        if (!string.IsNullOrWhiteSpace(value))
                            _partsStatus.Add((label, value));
                    }

                    AddPart("گلگیر جلو راست", "RightFender");
                    AddPart("گلگیر جلو چپ", "LeftFender");
                    AddPart("صندوق عقب", "Trunk");
                    AddPart("کاپوت", "Hood");
                    AddPart("سقف", "Roof");
                    AddPart("شاسی", "Chassis");
                    AddPart("گلگیر عقب راست", "RearRightFender");
                    AddPart("گلگیر عقب چپ", "RearLeftFender");
                    AddPart("درب عقب راست", "RearAssistantDoor");
                    AddPart("درب عقب چپ", "RearDriverDoor");
                    AddPart("درب جلو راست", "FrontAssistantDoor");
                    AddPart("درب جلو چپ", "FrontDriverDoor");
                    AddPart("موتور", "Engine");
                    AddPart("برق خودرو", "Electrical");
                    AddPart("آلایندگی", "Emission");
                    AddPart("بررسی کارکرد", "Mileage");
                }
                else
                {
                    _expertOpinion = "برای این خودرو هنوز کارشناسی ثبت نشده است.";
                }
            }
        }

        private void PrintDocument_PrintPage(object? sender, PrintPageEventArgs e)
        {
            var g = e.Graphics!;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var titleFont = FontManager.GetFont(FontType.Bold, 17);
            var subFont = FontManager.GetFont(FontType.Regular, 9);
            var tabFont = FontManager.GetFont(FontType.Bold, 11);
            var labelFont = FontManager.GetFont(FontType.Medium, 10);
            var valueFont = FontManager.GetFont(FontType.Regular, 10);
            var bodyFont = FontManager.GetFont(FontType.Regular, 10.5f);

            var darkColor = Color.FromArgb(28, 32, 45);
            var goldColor = Color.FromArgb(197, 155, 74);
            var goldLight = Color.FromArgb(247, 238, 220);
            var borderColor = Color.FromArgb(205, 208, 214);
            var boxBg = Color.White;

            float left = e.MarginBounds.Left;
            float right = e.MarginBounds.Right;
            float width = right - left;
            float y = e.MarginBounds.Top;

            var rtl = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            var ltr = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
            var mid = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            
            // Header
            float headerH = 62;
            using (var b = new SolidBrush(darkColor)) g.FillRectangle(b, left, y, width, headerH);
            using (var b = new SolidBrush(goldColor)) g.FillRectangle(b, left, y + headerH, width, 4);

            g.DrawString("برگه کارشناسی فنی خودرو", titleFont, Brushes.White,
                new RectangleF(left + 15, y, width - 30, headerH), rtl);
            g.DrawString($"شماره پرونده: {_carId}\nتاریخ چاپ: {DateTime.Now:yyyy/MM/dd}", subFont, Brushes.White,
                new RectangleF(left + 15, y, width - 30, headerH), ltr);

            y += headerH + 4 + 22;

            //Help Function
            void FieldRow((string Label, string Value)[] pairs, ref float yy, float rowH = 30)
            {
                float rowY = yy;

                float gap = 8;
                float labelW = 78;
                float valueW = (width - 2 * labelW - 3 * gap) / 2;

                float xRightLabel = right - labelW;
                float xRightValue = xRightLabel - gap - valueW;
                float xLeftValue = xRightValue - gap - valueW;
                float xLeftLabel = xLeftValue - gap - labelW;

                void DrawLabel(float x, string text)
                {
                    g.DrawString(text, labelFont, new SolidBrush(darkColor),
                        new RectangleF(x, rowY, labelW, rowH), rtl);
                }

                void DrawValueBox(float x, string text)
                {
                    var rect = new RectangleF(x, rowY, valueW, rowH);
                    using var bg = new SolidBrush(boxBg);
                    using var pen = new Pen(borderColor);
                    g.FillRectangle(bg, rect);
                    g.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                    g.DrawString(text ?? "", valueFont, Brushes.Black,
                        new RectangleF(rect.X + 6, rect.Y, rect.Width - 12, rect.Height), rtl);
                }

                DrawLabel(xRightLabel, pairs[0].Label + " ");
                DrawValueBox(xRightValue, pairs[0].Value);

                if (pairs.Length > 1)
                {
                    DrawValueBox(xLeftValue, pairs[1].Value);
                    DrawLabel(xLeftLabel, pairs[1].Label + " ");
                }

                yy = rowY + rowH + 6;
            }

            void DrawGridBorder(float top, float bottom)
            {
                using var pen = new Pen(borderColor);
                g.DrawRectangle(pen, left, top, width, bottom - top);
            }
            // TabBox 
            float TabBox(string tabText, string contentText, Color tabColor, float yy, float minHeight = 70)
            {
                var contentWidth = width - 34 - 6;
                var size = g.MeasureString(string.IsNullOrWhiteSpace(contentText) ? " " : contentText,
                    bodyFont, (int)contentWidth);
                var boxH = Math.Max(minHeight, size.Height + 20);

                var tabRect = new RectangleF(right - 34, yy, 34, boxH);
                using (var tb = new SolidBrush(tabColor)) g.FillRectangle(tb, tabRect);

                var contentRect = new RectangleF(left, yy, contentWidth, boxH);
                using (var cb = new SolidBrush(boxBg)) g.FillRectangle(cb, contentRect);
                using (var pen = new Pen(borderColor))
                {
                    g.DrawRectangle(pen, tabRect.X, tabRect.Y, tabRect.Width, tabRect.Height);
                    g.DrawRectangle(pen, contentRect.X, contentRect.Y, contentRect.Width, contentRect.Height);
                }

                
                var state = g.Save();
                g.TranslateTransform(tabRect.X + tabRect.Width / 2f, tabRect.Y + tabRect.Height / 2f);
                g.RotateTransform(-90);
                g.DrawString(tabText, tabFont, Brushes.White,
                    new RectangleF(-tabRect.Height / 2f, -tabRect.Width / 2f, tabRect.Height, tabRect.Width), mid);
                g.Restore(state);

                g.DrawString(string.IsNullOrWhiteSpace(contentText) ? "—" : contentText, bodyFont, Brushes.Black,
                    new RectangleF(contentRect.X + 10, contentRect.Y + 10, contentRect.Width - 20, contentRect.Height - 20), rtl);

                return yy + boxH + 16;
            }

            // Customer Basic Information
            float gridTop = y;
            FieldRow(new[] { ("نام مالک", _ownerName), ("کد ملی", _nationalCode) }, ref y);
            FieldRow(new[] { ("شماره تماس", _phone), ("آدرس", _address) }, ref y);
            DrawGridBorder(gridTop, y);
            y += 18;

            // Cars Customer Information
            gridTop = y;
            FieldRow(new[] { ("نام خودرو", $"{_brand} {_model}"), ("مدل / سال", _yearMade) }, ref y);
            FieldRow(new[] { ("شماره پلاک", _plate), ("رنگ خودرو", _color) }, ref y);
            FieldRow(new[] { ("شماره شاسی", _chassis), ("شماره موتور", _engine) }, ref y);
            FieldRow(new[] { ("کارکرد", _mileage), ("تاریخ کارشناسی", _inspectionDate) }, ref y);
            DrawGridBorder(gridTop, y);
            y += 18;

            // badane Car
            var partsText = _partsStatus.Count == 0
                ? "موردی ثبت نشده است."
                : string.Join("     |     ", _partsStatus.Select(p => $"{p.Label}: {p.Value}"));

            y = TabBox("شرح وضعیت بدنه", partsText, goldColor, y);

            // Nazar Karshenas
            y = TabBox("نظر فنی کارشناس", _expertOpinion, darkColor, y);

            // Thats for fun signiture
            float signY = Math.Max(y + 20, e.MarginBounds.Bottom - 40);
            float signW = width / 2 - 20;

            using (var pen = new Pen(darkColor))
            {
                g.DrawLine(pen, right - signW, signY, right, signY);
                g.DrawLine(pen, left, signY, left + signW, signY);
            }
            g.DrawString("امضای کارشناس", labelFont, Brushes.Black,
                new RectangleF(right - signW, signY + 4, signW, 20), rtl);
            g.DrawString("امضای مالک", labelFont, Brushes.Black,
                new RectangleF(left, signY + 4, signW, 20), ltr);
        }

        private void BtnPrint_Click(object? sender, EventArgs e)
        {
            using var dlg = new PrintDialog { Document = _printDocument };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                _printDocument.Print();
        }

        private void BtnSavePdf_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "PDF Files|*.pdf",
                FileName = $"karshenasi_{_carId}.pdf"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _printDocument.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                _printDocument.PrinterSettings.PrintToFile = true;
                _printDocument.PrinterSettings.PrintFileName = sfd.FileName;

                if (!_printDocument.PrinterSettings.IsValid)
                {
                    MessageBox.Show("پرینتر 'Microsoft Print to PDF' روی این سیستم پیدا نشد.");
                    return;
                }

                _printDocument.Print();
                MessageBox.Show("فایل PDF با موفقیت ذخیره شد.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در ذخیره PDF: " + ex.Message);
            }
            finally
            {
                _printDocument.PrinterSettings.PrintToFile = false;
            }
        }
    }
}