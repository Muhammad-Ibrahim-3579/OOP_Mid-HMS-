using MySql.Data.MySqlClient;
using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.DAL
{
    internal class SeizureLogDL
    {
       
      
            public SeizureLogDL() { SeedLogs(); }

            private void SeedLogs()
            {
                if (GetAll().Any()) return;
                Add(new SeizureLog("SZR-0001", "patient1", "2025-11-20", "22:15", 2.0, "Sleep deprivation", "Tonic-clonic; recovered in 2 min"));
                Add(new SeizureLog("SZR-0002", "patient1", "2025-11-25", "08:30", 1.5, "Stress", "Mild episode; no injury"));
                Add(new SeizureLog("SZR-0003", "patient1", "2025-12-01", "14:00", 3.0, "Missed medication", "Longer episode; required rest"));
            }

            public void Add(SeizureLog s)
            {
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand(@"
                INSERT INTO seizure_logs
                (LogId, PatientUsername, Date, Time, DurationMins, `Trigger`, Notes, RecordedAt)
                VALUES (@id, @pu, @date, @time, @dur, @trig, @notes, @rec)", conn);

                cmd.Parameters.AddWithValue("@id", s.LogId);
                cmd.Parameters.AddWithValue("@pu", s.PatientUsername);
                cmd.Parameters.AddWithValue("@date", s.Date);
                cmd.Parameters.AddWithValue("@time", s.Time);
                cmd.Parameters.AddWithValue("@dur", s.DurationMins);
                cmd.Parameters.AddWithValue("@trig", s.Trigger);
                cmd.Parameters.AddWithValue("@notes", s.Notes);
                cmd.Parameters.AddWithValue("@rec", s.RecordedAt);
                cmd.ExecuteNonQuery();
            }

            public   List<SeizureLog> GetAll()
            {
                var list = new List<SeizureLog>();
                using var conn = DBHelper.GetConnection();
                using var reader = new MySqlCommand("SELECT * FROM seizure_logs ORDER BY Date", conn).ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            public List<SeizureLog> GetByPatient(string username)
            {
                var list = new List<SeizureLog>();
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand(
                    "SELECT * FROM seizure_logs WHERE PatientUsername = @u ORDER BY Date", conn);
                cmd.Parameters.AddWithValue("@u", username);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            public List<SeizureLog> GetByPatientLast30Days(string username)
            {
                var cutoff = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
                var list = new List<SeizureLog>();
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand(@"
                SELECT * FROM seizure_logs
                WHERE PatientUsername = @u AND Date >= @cutoff
                ORDER BY Date", conn);
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@cutoff", cutoff);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            private static SeizureLog Map(MySqlDataReader r) => new SeizureLog
            {
                LogId = r.GetString("LogId"),
                PatientUsername = r.GetString("PatientUsername"),
                Date = r.GetString("Date"),
                Time = r.GetString("Time"),
                DurationMins = r.GetDouble("DurationMins"),
                Trigger = r.GetString("Trigger"),
                Notes = r.IsDBNull(r.GetOrdinal("Notes")) ? "" : r.GetString("Notes"),
                RecordedAt = r.GetString("RecordedAt")
            };
        }
    }