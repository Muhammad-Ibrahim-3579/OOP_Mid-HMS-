using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;

namespace OOP_Mid.DAL
{
    internal class DoctorDL
    {
        private const string FilePath = "Data/doctors.txt";
        private List<Doctor> _doctors = new();

        public DoctorDL()
        {
            Directory.CreateDirectory("Data");
            Load();
            SeedDoctors();
        }

        private void SeedDoctors()
        {
            if (_doctors.Any()) return;
            _doctors.Add(new Doctor("DOC-0001", "dr_ahmed", "docpass", "Ahmed Ali",
                "Neurologist", "LIC-2021-001", "Neurology", 1500,
                new ContactInfo("+92-300-1234567", "ahmed@hospital.com", "Lahore"))
            { Status = DoctorStatus.Approved });
            _doctors.Add(new Doctor("DOC-0002", "dr_sana", "drsana", "Sana Malik",
                "Pediatric Neurologist", "LIC-2020-002", "Pediatrics", 1200,
                new ContactInfo("+92-301-9876543", "sana@hospital.com", "Lahore"))
            { Status = DoctorStatus.Approved });
            Save();
        }

        private void Save()
        {
            var lines = _doctors.Select(d =>
                string.Join("|", d.DoctorId, d.Username, d.Password, d.FullName,
                    d.Specialization, d.LicenceNumber, d.Department,
                    d.ConsultationFee, d.Status, d.AverageRating.ToString("F2"),
                    d.TotalRatings, d.Contact.Serialize(), d.Schedule.Serialize(), d.CreatedAt));
            File.WriteAllLines(FilePath, lines);
        }

        private void Load()
        {
            if (!File.Exists(FilePath)) return;
            foreach (var line in File.ReadAllLines(FilePath).Where(l => !string.IsNullOrWhiteSpace(l)))
            {
                var p = line.Split('|');
                if (p.Length < 14) continue;
                _doctors.Add(new Doctor
                {
                    DoctorId = p[0],
                    Username = p[1],
                    Password = p[2],
                    FullName = p[3],
                    Specialization = p[4],
                    LicenceNumber = p[5],
                    Department = p[6],
                    ConsultationFee = decimal.Parse(p[7]),
                    Status = Enum.Parse<DoctorStatus>(p[8]),
                    AverageRating = double.Parse(p[9]),
                    TotalRatings = int.Parse(p[10]),
                    Contact = ContactInfo.Deserialize(p[11]),
                    Schedule = AvailabilitySchedule.Deserialize(p[12]),
                    CreatedAt = p[13]
                });
            }
        }

        public void Add(Doctor d) { _doctors.Add(d); Save(); }
        public List<Doctor> GetAll() => _doctors;
        public List<Doctor> GetApproved() => _doctors.Where(d => d.Status == DoctorStatus.Approved).ToList();
        public List<Doctor> GetPending() => _doctors.Where(d => d.Status == DoctorStatus.Pending).ToList();

        public Doctor? GetByUsername(string u)
            => _doctors.FirstOrDefault(d => d.Username.Equals(u, StringComparison.OrdinalIgnoreCase));

        public bool UsernameExists(string u)
            => _doctors.Any(d => d.Username.Equals(u, StringComparison.OrdinalIgnoreCase));

        public List<Doctor> SearchByName(string kw)
            => _doctors.Where(d => d.IsApproved &&
               d.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        public List<Doctor> SearchBySpec(string kw)
            => _doctors.Where(d => d.IsApproved &&
               d.Specialization.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

        public void Update(Doctor d)
        {
            int i = _doctors.FindIndex(x => x.DoctorId == d.DoctorId);
            if (i >= 0) { _doctors[i] = d; Save(); }
        }

        public void Delete(string id)
        {
            _doctors.RemoveAll(d => d.DoctorId == id);
            Save();
        }
    }
}