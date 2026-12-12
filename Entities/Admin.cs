using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;

namespace OOP_Mid.Entities
{
    internal class Admin
    {
            public string AdminId { get; set; } = string.Empty;
            public string Username { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
            public string FullName { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public bool IsHardcoded { get; set; } = false;
            public string CreatedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
            public UserRole Role { get; set; } = UserRole.Admin;

            public Admin() { }

            public Admin(string id, string username, string password,
                         string fullName, string email, bool isHardcoded = false)
            {
                AdminId = id;
                Username = username;
                Password = password;
                FullName = fullName;
                Email = email;
                IsHardcoded = isHardcoded;
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd");
            }

            public void DisplayProfile()
            {
                Console.WriteLine($"\n  Username  : {Username}");
                Console.WriteLine($"  Full Name : {FullName}");
                Console.WriteLine($"  Email     : {Email}");
                Console.WriteLine($"  Role      : {Role}");
            }
        }
    }


