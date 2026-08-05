using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarInforMation.DataBase
{
   
    public static class DatabaseHelper
    {
        private static readonly string DbPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CarInformation.db");

        private static readonly string ConnectionString = $"Data Source={DbPath}";

        public static SqliteConnection GetConnection()
        {
            var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        public static void InitializeDatabase()
        {
            SQLitePCL.Batteries_V2.Init();
            using var connection = GetConnection();

            using (var pragmaCmd = connection.CreateCommand())
            {
                pragmaCmd.CommandText = "PRAGMA foreign_keys = ON;";
                pragmaCmd.ExecuteNonQuery();
            }

            using var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Customers (
                    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName      TEXT NOT NULL,
                    LastName       TEXT NOT NULL,
                    Address        TEXT,
                    NationalCode   TEXT,
                    PhoneNumber    TEXT
                );

                CREATE TABLE IF NOT EXISTS Cars (
                    Id               INTEGER PRIMARY KEY AUTOINCREMENT,
                    CustomerId       INTEGER NOT NULL,
                    Brand            TEXT,
                    Model            TEXT,
                    YearMade         INTEGER,
                    ChassisNumber    TEXT,
                    EngineNumber     TEXT,
                    ColorCode        TEXT,
                    Mileage          INTEGER,
                    PlateProvince    TEXT,
                    PlatePart1       TEXT,
                    PlateLetter      TEXT,
                    PlatePart2       TEXT,
                    FOREIGN KEY (CustomerId) REFERENCES Customers (Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS Employees (
                    Id                      INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName               TEXT NOT NULL,
                    LastName                TEXT NOT NULL,
                    Address                 TEXT,
                    NationalCode            TEXT,
                    Age                     INTEGER,
                    Experience              INTEGER,
                    Salary                  REAL,
                    MilitaryServiceStatus   TEXT,
                    MaritalStatus           TEXT,
                    Education               TEXT
                );

                CREATE TABLE IF NOT EXISTS Inspections (
                    Id                  INTEGER PRIMARY KEY AUTOINCREMENT,
                    CarId               INTEGER NOT NULL,
                    InspectionDate      TEXT,
                    RightFender         TEXT,
                    LeftFender          TEXT,
                    Trunk               TEXT,
                    Hood                TEXT,
                    Roof                TEXT,
                    Chassis             TEXT,
                    RearRightFender     TEXT,
                    RearLeftFender      TEXT,
                    RearAssistantDoor   TEXT,
                    RearDriverDoor      TEXT,
                    FrontAssistantDoor  TEXT,
                    FrontDriverDoor     TEXT,
                    Engine              TEXT,
                    Electrical          TEXT,
                    Emission            TEXT,
                    Mileage             TEXT,
                    ExpertOpinion       TEXT,
                    FOREIGN KEY (CarId) REFERENCES Cars (Id) ON DELETE CASCADE
                );

                CREATE TABLE IF NOT EXISTS Reminders (
                    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title          TEXT NOT NULL,
                    ReminderDate   TEXT,
                    Priority       TEXT,
                    Category       TEXT,
                    Description    TEXT
                );

                CREATE TABLE IF NOT EXISTS Reports (
                    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                    OperationDate  TEXT,
                    OperationType  TEXT,
                    Description    TEXT
                );
                CREATE TABLE IF NOT EXISTS AppSettings (
                    Id            INTEGER PRIMARY KEY CHECK (Id = 1),
                    PasswordHash  TEXT NOT NULL,
                    PasswordSalt  TEXT NOT NULL
                );
            ";
            command.ExecuteNonQuery();
            using (var checkCmd = connection.CreateCommand())
            {
                checkCmd.CommandText = "SELECT COUNT(*) FROM AppSettings WHERE Id = 1;";
                var count = Convert.ToInt32(checkCmd.ExecuteScalar());
                if (count == 0)
                {
                    AppSettingsRepository.SetPassword("1234");
                }
            }
        }
    }
}
