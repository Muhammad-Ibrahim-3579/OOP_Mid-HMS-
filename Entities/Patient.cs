using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;

namespace OOP_Mid.Entities
{
    internal class Patient
    {
            public string PatientId { get; set; } = string.Empty;
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string DateOfBirth { get; set; } = string.Empty;
            public string Gender { get; set; } = string.Empty;
            public string MedicalHistory { get; set; } = string.Empty;
            public string DiagnosisHistory { get; set; } = string.Empty;
            public string Recommendation { get; set; } = string.Empty;
            public string RegisteredDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
            public UserRole Role { get; set; } = UserRole.Patient;
            public ContactInfo Contact { get; set; } = new();

            public Patient() { }

            public Patient(string id, string username, string password, string fullName,
                           string dob, string gender, ContactInfo contact,
                           string medHistory, string diagHistory = "")
            {
                PatientId = id;
                Username = username;
                Password = password;
                FullName = fullName;
                DateOfBirth = dob;
                Gender = gender;
                Contact = contact;
                MedicalHistory = medHistory;
                DiagnosisHistory = diagHistory;
                RegisteredDate = DateTime.Now.ToString("yyyy-MM-dd");
            }

            public void DisplayProfile()
            {
                Console.WriteLine($"\n  Patient : {FullName}");
                Console.WriteLine($"  {new string('-', 44)}");
                Console.WriteLine($"  Username   : {Username}");
                Console.WriteLine($"  DOB        : {DateOfBirth}");
                Console.WriteLine($"  Gender     : {Gender}");
                Console.WriteLine($"  Phone      : {Contact.PhoneNumber}");
                Console.WriteLine($"  Address    : {Contact.Address}");
                Console.WriteLine($"  Med Hist   : {MedicalHistory}");
            }
        }
    }
