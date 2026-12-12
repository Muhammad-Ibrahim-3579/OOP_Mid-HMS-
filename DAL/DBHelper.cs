using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
namespace OOP_Mid.DAL
{
    internal static class DBHelper
    {  
            private const string ConnStr =
                "Server=localhost;Database=hospital_ms;Uid=root;Pwd=Ibrahim@61;";

            public static MySqlConnection GetConnection()
            {
                var conn = new MySqlConnection(ConnStr);
                conn.Open();
                return conn;
            }

            // Run once at startup to create the three MySQL tables
            public static void EnsureTables()
            {
                using var conn = GetConnection();

                var createAppointments = @"
                CREATE TABLE IF NOT EXISTS appointments (
                    AppointmentId   VARCHAR(50)  PRIMARY KEY,
                    PatientUsername VARCHAR(100) NOT NULL,
                    DoctorUsername  VARCHAR(100) NOT NULL,
                    Date            VARCHAR(20)  NOT NULL,
                    TimeSlot        VARCHAR(30)  NOT NULL,
                    Status          VARCHAR(30)  NOT NULL DEFAULT 'Pending',
                    Mode            VARCHAR(20)  NOT NULL DEFAULT 'InPerson',
                    FeeAmount       DECIMAL(10,2) NOT NULL DEFAULT 0,
                    IsRated         TINYINT(1)   NOT NULL DEFAULT 0,
                    CreatedAt       VARCHAR(30)  NOT NULL
                );";

                var createSeizures = @"
                CREATE TABLE IF NOT EXISTS seizure_logs (
                    LogId           VARCHAR(50)  PRIMARY KEY,
                    PatientUsername VARCHAR(100) NOT NULL,
                    Date            VARCHAR(20)  NOT NULL,
                    Time            VARCHAR(10)  NOT NULL,
                    DurationMins    DOUBLE       NOT NULL DEFAULT 0,
                    `Trigger`         VARCHAR(200) NOT NULL,
                    Notes           TEXT,
                    RecordedAt      VARCHAR(20)  NOT NULL
                );";

                var createLabTests = @"
                CREATE TABLE IF NOT EXISTS lab_tests (
                    TestId          VARCHAR(50)  PRIMARY KEY,
                    PatientUsername VARCHAR(100) NOT NULL,
                    PatientName     VARCHAR(150) NOT NULL,
                    DoctorName      VARCHAR(150) NOT NULL,
                    TestName        VARCHAR(200) NOT NULL,
                    Status          VARCHAR(30)  NOT NULL DEFAULT 'Ordered',
                    Result          TEXT,
                    OrderedDate     VARCHAR(20)  NOT NULL,
                    CompletedDate   VARCHAR(20)
                );";

                new MySqlCommand(createAppointments, conn).ExecuteNonQuery();
                new MySqlCommand(createSeizures, conn).ExecuteNonQuery();
                new MySqlCommand(createLabTests, conn).ExecuteNonQuery();
            }
        }
    }

