using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using OOP_Mid.Enums;

namespace OOP_Mid.DAL
{
    internal class AppointmentDL
    {
            public void Add(Appointments a)
            {
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand(@"
                INSERT INTO appointments
                (AppointmentId, PatientUsername, DoctorUsername, Date, TimeSlot,
                 Status, Mode, FeeAmount, IsRated, CreatedAt)
                VALUES (@id, @pu, @du, @date, @slot,
                        @status, @mode, @fee, @rated, @created)", conn);

                cmd.Parameters.AddWithValue("@id", a.AppointmentId);
                cmd.Parameters.AddWithValue("@pu", a.PatientUsername);
                cmd.Parameters.AddWithValue("@du", a.DoctorUsername);
                cmd.Parameters.AddWithValue("@date", a.Date);
                cmd.Parameters.AddWithValue("@slot", a.TimeSlot);
                cmd.Parameters.AddWithValue("@status", a.Status.ToString());
                cmd.Parameters.AddWithValue("@mode", a.Mode.ToString());
                cmd.Parameters.AddWithValue("@fee", a.FeeAmount);
                cmd.Parameters.AddWithValue("@rated", a.IsRated ? 1 : 0);
                cmd.Parameters.AddWithValue("@created", a.CreatedAt);
                cmd.ExecuteNonQuery();
            }

            public void Update(Appointments a)
            {
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand(@"
                UPDATE appointments SET
                    Status   = @status,
                    IsRated  = @rated,
                    TimeSlot = @slot
                WHERE AppointmentId = @id", conn);

                cmd.Parameters.AddWithValue("@status", a.Status.ToString());
                cmd.Parameters.AddWithValue("@rated", a.IsRated ? 1 : 0);
                cmd.Parameters.AddWithValue("@slot", a.TimeSlot);
                cmd.Parameters.AddWithValue("@id", a.AppointmentId);
                cmd.ExecuteNonQuery();
            }

            public Appointments? GetById(string id)
                => GetAll().FirstOrDefault(a => a.AppointmentId == id);

            public List<Appointments> GetAll()
            {
                var list = new List<Appointments>();
                using var conn = DBHelper.GetConnection();
                using var reader = new MySqlCommand("SELECT * FROM appointments", conn).ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            public List<Appointments> GetByPatient(string username)
            {
                var list = new List<Appointments>();
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand("SELECT * FROM appointments WHERE PatientUsername = @u", conn);
                cmd.Parameters.AddWithValue("@u", username);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            public List<Appointments> GetByDoctor(string username)
            {
                var list = new List<Appointments>();
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand("SELECT * FROM appointments WHERE DoctorUsername = @u", conn);
                cmd.Parameters.AddWithValue("@u", username);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            public List<Appointments> GetPendingByDoctor(string username)
            {
                var list = new List<Appointments>();
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand(
                    "SELECT * FROM appointments WHERE DoctorUsername = @u AND Status = 'Pending'", conn);
                cmd.Parameters.AddWithValue("@u", username);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            public bool SlotAlreadyBooked(string doctorUsername, string date, string timeSlot)
            {
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand(@"
                SELECT COUNT(*) FROM appointments
                WHERE DoctorUsername = @du AND Date = @date AND TimeSlot = @slot
                AND Status != 'Cancelled'", conn);
                cmd.Parameters.AddWithValue("@du", doctorUsername);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@slot", timeSlot);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }

            public void CancelAllForDoctor(string doctorUsername)
            {
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand(@"
                UPDATE appointments SET Status = 'Cancelled'
                WHERE DoctorUsername = @du AND Status IN ('Pending', 'Approved')", conn);
                cmd.Parameters.AddWithValue("@du", doctorUsername);
                cmd.ExecuteNonQuery();
            }

            private static Appointments Map(MySqlDataReader r) => new Appointments
            {
                AppointmentId = r.GetString("AppointmentId"),
                PatientUsername = r.GetString("PatientUsername"),
                DoctorUsername = r.GetString("DoctorUsername"),
                Date = r.GetString("Date"),
                TimeSlot = r.GetString("TimeSlot"),
                FeeAmount = r.GetDecimal("FeeAmount"),
                IsRated = r.GetInt32("IsRated") == 1,
                CreatedAt = r.GetString("CreatedAt")
            };
        }
    }
