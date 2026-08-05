using CarInforMation.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarInforMation.DataBase
{
    public static class AppSettingsRepository
    {
        public static bool VerifyPassword(string password)
        {
            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT PasswordHash, PasswordSalt FROM AppSettings WHERE Id = 1;";

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return false;

            var hash = reader["PasswordHash"].ToString() ?? "";
            var salt = reader["PasswordSalt"].ToString() ?? "";

            return PasswordHelper.VerifyPassword(password, hash, salt);
        }

        public static void SetPassword(string newPassword)
        {
            var (hash, salt) = PasswordHelper.HashPassword(newPassword);

            using var connection = DatabaseHelper.GetConnection();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO AppSettings (Id, PasswordHash, PasswordSalt)
                VALUES (1, $hash, $salt)
                ON CONFLICT(Id) DO UPDATE SET PasswordHash = $hash, PasswordSalt = $salt;";
            cmd.Parameters.AddWithValue("$hash", hash);
            cmd.Parameters.AddWithValue("$salt", salt);
            cmd.ExecuteNonQuery();
        }
    }
}
