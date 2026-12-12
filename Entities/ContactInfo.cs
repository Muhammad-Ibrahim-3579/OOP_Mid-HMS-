using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.Entities
{
    internal class ContactInfo
    {
        public string PhoneNumber { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Address { get; set; } = string.Empty;

            public ContactInfo() { }

            public ContactInfo(string phone, string email, string address)
            {
                PhoneNumber = phone;
                Email = email;
                Address = address;
            }

            // pipe-delimited so it fits in a single DB column
            public string Serialize() => $"{PhoneNumber}|{Email}|{Address}";

            public static ContactInfo Deserialize(string s)
            {
                var p = s.Split('|');
                return new ContactInfo(
                    p.Length > 0 ? p[0] : "",
                    p.Length > 1 ? p[1] : "",
                    p.Length > 2 ? p[2] : ""
                );
            }
        }
    }


