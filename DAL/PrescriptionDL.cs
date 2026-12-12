using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.DAL
{
    internal class PrescriptionDL
    {
        private const string FilePath = "Data/prescriptions.txt";
            private List<Prescription> _prescriptions = new();

            public PrescriptionDL()
            {
                Directory.CreateDirectory("Data");
                Load();
            }

            private void Save()
            {
                var lines = _prescriptions.Select(p =>
                    string.Join("|", p.PrescriptionId, p.PatientUsername, p.DoctorUsername,
                        p.AppointmentId, p.MedicineList, p.Instructions, p.IssuedDate));
                File.WriteAllLines(FilePath, lines);
            }

            private void Load()
            {
                if (!File.Exists(FilePath)) return;
                foreach (var line in File.ReadAllLines(FilePath).Where(l => !string.IsNullOrWhiteSpace(l)))
                {
                    var p = line.Split('|');
                    if (p.Length < 7) continue;
                    _prescriptions.Add(new Prescription
                    {
                        PrescriptionId = p[0],
                        PatientUsername = p[1],
                        DoctorUsername = p[2],
                        AppointmentId = p[3],
                        MedicineList = p[4],
                        Instructions = p[5],
                        IssuedDate = p[6]
                    });
                }
            }

            public void Add(Prescription p) { _prescriptions.Add(p); Save(); }
            public List<Prescription> GetAll() => _prescriptions;
            public List<Prescription> GetByPatient(string u)
                => _prescriptions.Where(p => p.PatientUsername == u).ToList();
        }
    }

