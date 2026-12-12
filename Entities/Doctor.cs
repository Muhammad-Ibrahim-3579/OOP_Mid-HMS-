using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;

namespace OOP_Mid.Entities
{
    internal class Doctor
    {
      
            public string DoctorId { get; set; } = string.Empty;
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Specialization { get; set; } = string.Empty;
            public string LicenceNumber { get; set; } = string.Empty;
            public string Department { get; set; } = string.Empty;
            public decimal ConsultationFee { get; set; } = 0;
            public DoctorStatus Status { get; set; } = DoctorStatus.Pending;
            public double AverageRating { get; set; } = 0.0;
            public int TotalRatings { get; set; } = 0;
            public string CreatedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
            public UserRole Role { get; set; } = UserRole.Doctor;
            public ContactInfo Contact { get; set; } = new();
            public AvailabilitySchedule Schedule { get; set; } = new();

            public bool IsApproved => Status == DoctorStatus.Approved;

            public Doctor() { }

            public Doctor(string id, string username, string password, string fullName,
                          string specialization, string licenceNumber, string department,
                          decimal fee, ContactInfo contact)
            {
                DoctorId = id;
                Username = username;
                Password = password;
                FullName = fullName;
                Specialization = specialization;
                LicenceNumber = licenceNumber;
                Department = department;
                ConsultationFee = fee;
                Contact = contact;
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd");
            }

            public void DisplayProfile()
            {
                Console.WriteLine($"\n  Dr. {FullName}");
                Console.WriteLine($"  {new string('-', 44)}");
                Console.WriteLine($"  Specialization : {Specialization}");
                Console.WriteLine($"  Department     : {Department}");
                Console.WriteLine($"  Licence No.    : {LicenceNumber}");
                Console.WriteLine($"  Phone          : {Contact.PhoneNumber}");
                Console.WriteLine($"  Email          : {Contact.Email}");
                Console.WriteLine($"  Fee            : PKR {ConsultationFee}");
                Console.WriteLine($"  Rating         : {AverageRating:F1}/5.0  ({TotalRatings} reviews)");
                Console.WriteLine($"  Status         : {Status}");
            }
        }
    }

