using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.DAL
{
    internal class AdminDL
    {
       
            private const string FilePath = "Data/admins.txt";
            private List<Admin> _admins = new();

            public AdminDL()
            {
                Directory.CreateDirectory("Data");
                Load();
                SeedAdmin();
            }

            private void SeedAdmin()
            {
                if (!_admins.Any(a => a.Username == "admin@1"))
                {
                    _admins.Add(new Admin("ADMIN-0001", "admin@1", "@1",
                                "System Administrator", "admin@hospital.com", true));
                    Save();
                }
            }

            private void Save()
            {
                var lines = _admins.Select(a =>
                    $"{a.AdminId}|{a.Username}|{a.Password}|{a.FullName}|{a.Email}|{a.IsHardcoded}|{a.CreatedAt}");
                File.WriteAllLines(FilePath, lines);
            }

            private void Load()
            {
                if (!File.Exists(FilePath)) return;
                foreach (var line in File.ReadAllLines(FilePath).Where(l => !string.IsNullOrWhiteSpace(l)))
                {
                    var p = line.Split('|');
                    if (p.Length < 7) continue;
                    _admins.Add(new Admin
                    {
                        AdminId = p[0],
                        Username = p[1],
                        Password = p[2],
                        FullName = p[3],
                        Email = p[4],
                        IsHardcoded = bool.Parse(p[5]),
                        CreatedAt = p[6]
                    });
                }
            }

            public void Add(Admin a) { _admins.Add(a); Save(); }
            public List<Admin> GetAll() => _admins;
            public Admin? GetByUsername(string u)
                => _admins.FirstOrDefault(a => a.Username.Equals(u, StringComparison.OrdinalIgnoreCase));

            public void Update(Admin a)
            {
                int i = _admins.FindIndex(x => x.AdminId == a.AdminId);
                if (i >= 0) { _admins[i] = a; Save(); }
            }
        }
    }
