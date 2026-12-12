using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.DAL
{
    internal class PatientDL
    {
      
            private const string FilePath = "Data/patients.txt";
            private List<Patient> _patients = new();

            public PatientDL()
            {
                Directory.CreateDirectory("Data");
                Load();
                SeedPatients();
            }

            private void SeedPatients()
            {
                if (_patients.Any()) return;
                _patients.Add(new Patient("PAT-0001", "patient1", "patpass", "Ali Khan",
                    "2004-05-10", "Male",
                    new ContactInfo("+92-300-1112222", "ali@email.com", "Lahore"),
                    "History of tonic-clonic seizures.", "Epilepsy diagnosed 2022"));
                Save();
            }

            private void Save()
            {
                var lines = _patients.Select(p =>
                    string.Join("|", p.PatientId, p.Username, p.Password, p.FullName,
                        p.DateOfBirth, p.Gender, p.Contact.Serialize(),
                        p.MedicalHistory.Replace("|", "~"),
                        p.DiagnosisHistory.Replace("|", "~"),
                        p.Recommendation.Replace("|", "~"),
                        p.RegisteredDate));
                File.WriteAllLines(FilePath, lines);
            }

            private void Load()
            {
                if (!File.Exists(FilePath)) return;
                foreach (var line in File.ReadAllLines(FilePath).Where(l => !string.IsNullOrWhiteSpace(l)))
                {
                    var p = line.Split('|');
                    if (p.Length < 11) continue;
                    _patients.Add(new Patient
                    {
                        PatientId = p[0],
                        Username = p[1],
                        Password = p[2],
                        FullName = p[3],
                        DateOfBirth = p[4],
                        Gender = p[5],
                        Contact = ContactInfo.Deserialize(p[6]),
                        MedicalHistory = p[7].Replace("~", "|"),
                        DiagnosisHistory = p[8].Replace("~", "|"),
                        Recommendation = p[9].Replace("~", "|"),
                        RegisteredDate = p[10]
                    });
                }
            }

            public void Add(Patient p) { _patients.Add(p); Save(); }
            public List<Patient> GetAll() => _patients;

            public Patient? GetByUsername(string u)
                => _patients.FirstOrDefault(p => p.Username.Equals(u, StringComparison.OrdinalIgnoreCase));

            public bool UsernameExists(string u)
                => _patients.Any(p => p.Username.Equals(u, StringComparison.OrdinalIgnoreCase));

            public List<Patient> SearchByName(string kw)
                => _patients.Where(p => p.FullName.Contains(kw, StringComparison.OrdinalIgnoreCase)).ToList();

            public void Update(Patient p)
            {
                int i = _patients.FindIndex(x => x.PatientId == p.PatientId);
                if (i >= 0) { _patients[i] = p; Save(); }
            }

            public void Delete(string id)
            {
                _patients.RemoveAll(p => p.PatientId == id);
                Save();
            }
        }
    }

