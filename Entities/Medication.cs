using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.Entities
{
    internal class Medication
    {
            public string MedId { get; set; } = string.Empty;
            public string PatientUsername { get; set; } = string.Empty;
            public string MedicineName { get; set; } = string.Empty;
            public string Dosage { get; set; } = string.Empty;
            public string Schedule { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
            public string PrescribedBy { get; set; } = string.Empty;
            public string PrescribedDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

            public Medication() { }

            public Medication(string medId, string patientUsername, string medicineName,
                              string dosage, string schedule, string notes, string prescribedBy)
            {
                MedId = medId;
                PatientUsername = patientUsername;
                MedicineName = medicineName;
                Dosage = dosage;
                Schedule = schedule;
                Notes = notes;
                PrescribedBy = prescribedBy;
                PrescribedDate = DateTime.Now.ToString("yyyy-MM-dd");
            }

            public void Display(int index = 0)
            {
                string prefix = index > 0 ? $"[{index}]" : "   ";
                Console.WriteLine($"  {prefix} Medicine : {MedicineName}");
                Console.WriteLine($"       Dosage   : {Dosage}");
                Console.WriteLine($"       Schedule : {Schedule}");
                Console.WriteLine($"       Notes    : {Notes}");
                Console.WriteLine($"       By Dr.   : {PrescribedBy}");
                Console.WriteLine();
            }
        }
    }

