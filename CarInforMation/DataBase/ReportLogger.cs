using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarInforMation.DataBase
{
    public static class ReportLogger
    {
        public static void Log(string operationType, string description)
        {
            try
            {
                using var connection = DatabaseHelper.GetConnection();
                using var cmd = connection.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Reports (OperationDate, OperationType, Description)
                    VALUES ($date, $type, $desc);";
                cmd.Parameters.AddWithValue("$date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("$type", operationType);
                cmd.Parameters.AddWithValue("$desc", description);
                cmd.ExecuteNonQuery();
            }
            catch
            { }
        }
    }
}
