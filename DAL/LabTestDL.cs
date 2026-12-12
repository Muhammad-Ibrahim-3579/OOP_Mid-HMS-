using MySql.Data.MySqlClient;
using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;

namespace OOP_Mid.DAL
{
    internal class LabTestDL
    {
            public void Add(LabTest t)
        {
            using var conn = DBHelper.GetConnection();
            var cmd = new MySqlCommand(@"
                INSERT INTO lab_tests
                (TestId, PatientUsername, PatientName, DoctorName, TestName,
                 Status, Result, OrderedDate, CompletedDate)
                VALUES (@id, @pu, @pn, @dn, @tn, @status, @result, @ordered, @completed)", conn);

            cmd.Parameters.AddWithValue("@id", t.TestId);
            cmd.Parameters.AddWithValue("@pu", t.PatientUsername);
            cmd.Parameters.AddWithValue("@pn", t.PatientName);
            cmd.Parameters.AddWithValue("@dn", t.DoctorName);
            cmd.Parameters.AddWithValue("@tn", t.TestName);
            cmd.Parameters.AddWithValue("@status", t.Status.ToString());
            cmd.Parameters.AddWithValue("@result", t.Result);
            cmd.Parameters.AddWithValue("@ordered", t.OrderedDate);
            cmd.Parameters.AddWithValue("@completed", t.CompletedDate);
            cmd.ExecuteNonQuery();
        }

            public void Update(LabTest t)
            {
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand(@"
                UPDATE lab_tests SET
                    Status = @status, Result = @result, CompletedDate = @completed
                WHERE TestId = @id", conn);
                cmd.Parameters.AddWithValue("@status", t.Status.ToString());
                cmd.Parameters.AddWithValue("@result", t.Result);
                cmd.Parameters.AddWithValue("@completed", t.CompletedDate);
                cmd.Parameters.AddWithValue("@id", t.TestId);
                cmd.ExecuteNonQuery();
            }

            public LabTest? GetById(string id) => GetAll().FirstOrDefault(t => t.TestId == id);

            public List<LabTest> GetAll()
            {
                var list = new List<LabTest>();
                using var conn = DBHelper.GetConnection();
                using var reader = new MySqlCommand("SELECT * FROM lab_tests", conn).ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            public List<LabTest> GetByPatient(string username)
            {
                var list = new List<LabTest>();
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand("SELECT * FROM lab_tests WHERE PatientUsername = @u", conn);
                cmd.Parameters.AddWithValue("@u", username);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            public List<LabTest> GetByDoctor(string doctorName)
            {
                var list = new List<LabTest>();
                using var conn = DBHelper.GetConnection();
                var cmd = new MySqlCommand("SELECT * FROM lab_tests WHERE DoctorName = @d", conn);
                cmd.Parameters.AddWithValue("@d", doctorName);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) list.Add(Map(reader));
                return list;
            }

            public List<LabTest> GetPending() => GetAll().Where(t => t.Status != LabTestStatus.Completed).ToList();
            public List<LabTest> GetCompleted() => GetAll().Where(t => t.Status == LabTestStatus.Completed).ToList();

            private static LabTest Map(MySqlDataReader r) => new LabTest
            {
                TestId = r.GetString("TestId"),
                PatientUsername = r.GetString("PatientUsername"),
                PatientName = r.GetString("PatientName"),
                DoctorName = r.GetString("DoctorName"),
                TestName = r.GetString("TestName"),
                Status = Enum.Parse<LabTestStatus>(r.GetString("Status")),
                Result = r.IsDBNull(r.GetOrdinal("Result")) ? "N/A" : r.GetString("Result"),
                OrderedDate = r.GetString("OrderedDate"),
                CompletedDate = r.IsDBNull(r.GetOrdinal("CompletedDate")) ? "" : r.GetString("CompletedDate")
            };
        }
    }