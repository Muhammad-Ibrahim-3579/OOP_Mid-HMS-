using System;
using System.Collections.Generic;
using System.Text;
using OOP_Mid.Entities;
using OOP_Mid.DAL;

namespace OOP_Mid.BL
{
    internal class MedicationBL
    {
        
            private MedicationDL medRepo;
            private PrescriptionDL prescRepo;

            public MedicationBL(MedicationDL medications, PrescriptionDL prescriptions)
            {
                medRepo = medications;
                prescRepo = prescriptions;
            }

            public List<Medication> GetMedsByPatient(string username) => medRepo.GetByPatient(username);
            public List<Prescription> GetPrescByPatient(string username) => prescRepo.GetByPatient(username);

            public bool AddMedication(string patientUsername, string medicineName,
                                      string dosage, string schedule,
                                      string notes, string prescribedBy,
                                      out string message)
            {
                int nextNumber = medRepo.GetAll().Count + 1;
                string newId = $"MED-{DateTime.Now:yyyyMMdd}-{nextNumber:D4}";

                medRepo.Add(new Medication(newId, patientUsername, medicineName, dosage, schedule, notes, prescribedBy));

                message = $"Medication '{medicineName}' added.";
                return true;
            }

            public bool AddPrescription(string patientUsername, string doctorUsername,
                                        string appointmentId, string medicines,
                                        string instructions, out string message)
            {
                int nextNumber = prescRepo.GetAll().Count + 1;
                string newId = $"PRS-{DateTime.Now:yyyyMMdd}-{nextNumber:D4}";

                prescRepo.Add(new Prescription(newId, patientUsername, doctorUsername, appointmentId, medicines, instructions));

                message = "Prescription issued.";
                return true;
            }
        }
    }


