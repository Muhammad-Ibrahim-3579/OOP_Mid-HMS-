using OOP_Mid.Entities;
using static OOP_Mid.Enums.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using OOP_Mid.DAL;


namespace OOP_Mid.BL
{
    internal class AdminDiagnosticBL
    {
       
            private  DoctorDL _doctorRepo;
            private readonly PatientDL _patientRepo;
            private readonly AppointmentDL _apptRepo;
            private readonly SeizureLogDL _seizRepo;
            private readonly LabTestDL _labRepo;
            private readonly PharmacyDL _pharmRepo;

            public AdminDiagnosticBL(DoctorDL d, PatientDL p, AppointmentDL a,
                                      SeizureLogDL s, LabTestDL l, PharmacyDL ph)
            { _doctorRepo = d; _patientRepo = p; _apptRepo = a; _seizRepo = s; _labRepo = l; _pharmRepo = ph; }

            public string GenerateReport()
            {
                var doctors = _doctorRepo.GetAll();
                var appts = _apptRepo.GetAll();
                var pharmacy = _pharmRepo.GetAll();

                var sb = new System.Text.StringBuilder();
                sb.AppendLine("==========================================================");
                sb.AppendLine("  SYSTEM DIAGNOSTIC REPORT");
                sb.AppendLine($"  {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine("==========================================================");
                sb.AppendLine();
                sb.AppendLine("-- USERS ------------------------------------------------------");
                sb.AppendLine($"  Total Doctors    : {doctors.Count}");
                sb.AppendLine($"  Approved         : {doctors.Count(d => d.Status == DoctorStatus.Approved)}");
                sb.AppendLine($"  Pending          : {doctors.Count(d => d.Status == DoctorStatus.Pending)}");
                sb.AppendLine($"  Total Patients   : {_patientRepo.GetAll().Count}");
                sb.AppendLine();
                sb.AppendLine("-- APPOINTMENTS -----------------------------------------------");
                sb.AppendLine($"  Total            : {appts.Count}");
                sb.AppendLine($"  Pending          : {appts.Count(a => a.Status == AppointmentStatus.Pending)}");
                sb.AppendLine($"  Completed        : {appts.Count(a => a.Status == AppointmentStatus.Completed)}");
                sb.AppendLine($"  Cancelled        : {appts.Count(a => a.Status == AppointmentStatus.Cancelled)}");
                sb.AppendLine();
                sb.AppendLine("-- CLINICAL DATA ----------------------------------------------");
              sb.AppendLine($"  Seizure Logs     : {_seizRepo.GetAll().Count}");
                sb.AppendLine($"  Lab Tests        : {_labRepo.GetAll().Count}");
                sb.AppendLine($"  Lab Pending      : {_labRepo.GetPending().Count}");
                sb.AppendLine();
                sb.AppendLine("-- PHARMACY ---------------------------------------------------");
                sb.AppendLine($"  Medicines        : {pharmacy.Count}");
                sb.AppendLine($"  Low Stock        : {pharmacy.Count(i => i.IsLowStock)}");
                return sb.ToString();
            }
        }
    }

