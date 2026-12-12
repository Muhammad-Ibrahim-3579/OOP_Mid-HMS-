using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.Entities
{
    internal class Prescription
    { public string PrescriptionId { get; set; } = string.Empty;
            public string PatientUsername { get; set; } = string.Empty;
            public string DoctorUsername { get; set; } = string.Empty;
            public string AppointmentId { get; set; } = string.Empty;
            public string MedicineList { get; set; } = string.Empty;
            public string Instructions { get; set; } = string.Empty;
            public string IssuedDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");

            public Prescription() { }

            public Prescription(string id, string patientUsername, string doctorUsername,
                                string appointmentId, string medicineList, string instructions)
            {
                PrescriptionId = id;
                PatientUsername = patientUsername;
                DoctorUsername = doctorUsername;
                AppointmentId = appointmentId;
                MedicineList = medicineList;
                Instructions = instructions;
                IssuedDate = DateTime.Now.ToString("yyyy-MM-dd");
            }

            public void Display(int index = 0)
            {
                string prefix = index > 0 ? $"[{index}]" : "   ";
                Console.WriteLine($"  {prefix} Prescription ID : {PrescriptionId}");
                Console.WriteLine($"       Issued By       : Dr. {DoctorUsername}");
                Console.WriteLine($"       Date            : {IssuedDate}");
                Console.WriteLine($"       Medicines       : {MedicineList}");
                Console.WriteLine($"       Instructions    : {Instructions}");
                Console.WriteLine();
            }
        }
    }
