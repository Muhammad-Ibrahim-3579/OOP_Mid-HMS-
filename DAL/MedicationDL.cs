using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.DAL
{
    internal class MedicationDL
    {
            private const string FilePath = "Data/medications.txt";
            private List<Medication> _meds = new();

            public MedicationDL()
            {
                Directory.CreateDirectory("Data");
                Load();
                SeedMeds();
            }

            private void SeedMeds()
            {
                if (_meds.Any()) return;
                _meds.Add(new Medication("MED-0001", "patient1", "Levetiracetam", "500mg",
                    "Twice daily after meals", "Take with water", "Ahmed Ali"));
                Save();
            }

            private void Save()
            {
                var lines = _meds.Select(m =>
                    string.Join("|", m.MedId, m.PatientUsername, m.MedicineName,
                        m.Dosage, m.Schedule, m.Notes, m.PrescribedBy, m.PrescribedDate));
                File.WriteAllLines(FilePath, lines);
            }

            private void Load()
            {
                if (!File.Exists(FilePath)) return;
                foreach (var line in File.ReadAllLines(FilePath).Where(l => !string.IsNullOrWhiteSpace(l)))
                {
                    var p = line.Split('|');
                    if (p.Length < 8) continue;
                    _meds.Add(new Medication
                    {
                        MedId = p[0],
                        PatientUsername = p[1],
                        MedicineName = p[2],
                        Dosage = p[3],
                        Schedule = p[4],
                        Notes = p[5],
                        PrescribedBy = p[6],
                        PrescribedDate = p[7]
                    });
                }
            }

            public void Add(Medication m) { _meds.Add(m); Save(); }
            public List<Medication> GetAll() => _meds;
            public List<Medication> GetByPatient(string u)
                => _meds.Where(m => m.PatientUsername == u).ToList();
        }
    }



