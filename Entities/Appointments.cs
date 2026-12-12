using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;

namespace OOP_Mid.Entities
{
    internal class Appointments
    {
      
            public string AppointmentId { get; set; } = string.Empty;
            public string PatientUsername { get; set; } = string.Empty;
            public string DoctorUsername { get; set; } = string.Empty;
            public string Date { get; set; } = string.Empty;
            public string TimeSlot { get; set; } = string.Empty;
            public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
            public ConsultationMode Mode { get; set; } = ConsultationMode.InPerson;
            public decimal FeeAmount { get; set; } = 0;
            public bool IsRated { get; set; } = false;
            public string CreatedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            public Appointments() { }

            public Appointments(string id, string patientUsername, string doctorUsername,
                               string date, string timeSlot, ConsultationMode mode, decimal fee)
            {
                AppointmentId = id;
                PatientUsername = patientUsername;
                DoctorUsername = doctorUsername;
                Date = date;
                TimeSlot = timeSlot;
                Mode = mode;
                FeeAmount = fee;
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }

            public void Display(int index = 0)
            {
                string prefix = index > 0 ? $"[{index}]" : "   ";
                Console.WriteLine($"  {prefix} Doctor   : {DoctorUsername}");
                Console.WriteLine($"       Date     : {Date}   Time  : {TimeSlot}");
                Console.WriteLine($"       Mode     : {Mode}   Fee   : PKR {FeeAmount}");
                Console.WriteLine($"       Status   : {Status}");
                Console.WriteLine();
            }
        }
    }

