using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;
using OOP_Mid.DAL;

namespace OOP_Mid.BL

{
    internal class AuthBL
    {
            private AdminDL adminRepo;
            private DoctorDL doctorRepo;
            private PatientDL patientRepo;

            public AuthBL(AdminDL admins, DoctorDL doctors, PatientDL patients)
            {
                adminRepo = admins;
                doctorRepo = doctors;
                patientRepo = patients;
            }

            public UserRole? LoginRole { get; private set; }
            public object? LoggedInUser { get; private set; }

            public bool Login(string username, string password)
            {
                LoginRole = null;
                LoggedInUser = null;

                var admin = adminRepo.GetByUsername(username);
                if (admin != null && admin.Password == password)
                {
                    LoginRole = UserRole.Admin;
                    LoggedInUser = admin;
                    return true;
                }

                var doctor = doctorRepo.GetByUsername(username);
                if (doctor != null && doctor.Password == password)
                {
                    LoginRole = UserRole.Doctor;
                    LoggedInUser = doctor;
                    return true;
                }

                var patient = patientRepo.GetByUsername(username);
                if (patient != null && patient.Password == password)
                {
                    LoginRole = UserRole.Patient;
                    LoggedInUser = patient;
                    return true;
                }

                return false;
            }

            public bool RegisterPatient(string username, string password, string fullName,
                                        string dob, string gender, string phone,
                                        string email, string address, string medHistory,
                                        out string message)
            {
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    message = "Username and password are required.";
                    return false;
                }

                if (patientRepo.UsernameExists(username) || doctorRepo.UsernameExists(username))
                {
                    message = "Username already taken.";
                    return false;
                }

                int nextNumber = patientRepo.GetAll().Count + 1;
                string newId = $"PAT-{DateTime.Now:yyyyMMdd}-{nextNumber:D4}";

                var newPatient = new Patient(newId, username, password, fullName,
                                     dob, gender, new ContactInfo(phone, email, address), medHistory);
                patientRepo.Add(newPatient);

                message = "Registration successful. You can now log in.";
                return true;
            }

            public bool RegisterDoctor(string username, string password, string fullName,
                                       string specialization, string licenceNumber,
                                       string department, decimal fee,
                                       string phone, string email, string address,
                                       out string message)
            {
                if (string.IsNullOrWhiteSpace(licenceNumber))
                {
                    message = "Licence number is required.";
                    return false;
                }

                if (doctorRepo.UsernameExists(username) || patientRepo.UsernameExists(username))
                {
                    message = "Username already taken.";
                    return false;
                }

                int nextNumber = doctorRepo.GetAll().Count + 1;
                string newId = $"DOC-{DateTime.Now:yyyyMMdd}-{nextNumber:D4}";

                var newDoctor = new Doctor(newId, username, password, fullName,
                                   specialization, licenceNumber, department, fee,
                                   new ContactInfo(phone, email, address));
                doctorRepo.Add(newDoctor);

                message = "Registration successful. Awaiting admin approval.";
                return true;
            }

            public bool ChangePassword(string username, UserRole role, string oldPassword, string newPassword, out string message)
            {
                if (role == UserRole.Patient)
                {
                    var patient = patientRepo.GetByUsername(username);
                    if (patient == null || patient.Password != oldPassword)
                    {
                        message = "Current password incorrect.";
                        return false;
                    }
                    patient.Password = newPassword;
                    patientRepo.Update(patient);
                }
                else if (role == UserRole.Doctor)
                {
                    var doctor = doctorRepo.GetByUsername(username);
                    if (doctor == null || doctor.Password != oldPassword)
                    {
                        message = "Current password incorrect.";
                        return false;
                    }
                    doctor.Password = newPassword;
                    doctorRepo.Update(doctor);
                }

                message = "Password updated.";
                return true;
            }
        }
    }

