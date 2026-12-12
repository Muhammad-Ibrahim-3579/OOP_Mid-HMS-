using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;
using OOP_Mid.DAL;
namespace OOP_Mid.BL
{
    internal class AppointmentsBL
    {
        
            private AppointmentDL appointmentRepo;
            private DoctorDL doctorRepo;

            public AppointmentsBL(AppointmentDL appointments, DoctorDL doctors)
            {
                appointmentRepo = appointments;
                doctorRepo = doctors;
            }

            public List<Appointments> GetAll() => appointmentRepo.GetAll();
            public List<Appointments> GetByPatient(string username) => appointmentRepo.GetByPatient(username);
            public List<Appointments> GetByDoctor(string username) => appointmentRepo.GetByDoctor(username);
            public List<Appointments> GetPendingByDoctor(string username) => appointmentRepo.GetPendingByDoctor(username);
            public void CancelAllForDoctor(string username) => appointmentRepo.CancelAllForDoctor(username);

            public bool Book(string patientUsername, string doctorUsername,
                             string date, string timeSlot,
                             ConsultationMode mode, decimal fee,
                             out string message)
            {
                if (appointmentRepo.SlotAlreadyBooked(doctorUsername, date, timeSlot))
                {
                    message = "Slot already booked. Choose another.";
                    return false;
                }

                int nextNumber = appointmentRepo.GetAll().Count + 1;
                string newId = $"APT-{DateTime.Now:yyyyMMdd}-{nextNumber:D4}";
                var newAppt = new Appointments(newId, patientUsername, doctorUsername, date, timeSlot, mode, fee);
                appointmentRepo.Add(newAppt);

                var doctor = doctorRepo.GetByUsername(doctorUsername);
                if (doctor != null)
                {
                    int slotIndex = doctor.Schedule.Slots.IndexOf(timeSlot);
                    if (slotIndex >= 0)
                    {
                        doctor.Schedule.BookSlot(slotIndex);
                        doctorRepo.Update(doctor);
                    }
                }

                message = $"Appointment booked. ID: {newId}";
                return true;
            }

            public bool UpdateStatus(string appointmentId, AppointmentStatus newStatus, out string message)
            {
                var appt = appointmentRepo.GetById(appointmentId);
                if (appt == null)
                {
                    message = "Appointment not found.";
                    return false;
                }
                appt.Status = newStatus;
                appointmentRepo.Update(appt);
                message = $"Status updated to {newStatus}.";
                return true;
            }

            public bool Cancel(string appointmentId, out string message)
            {
                var appt = appointmentRepo.GetById(appointmentId);
                if (appt == null)
                {
                    message = "Appointment not found.";
                    return false;
                }

                var doctor = doctorRepo.GetByUsername(appt.DoctorUsername);
                if (doctor != null)
                {
                    doctor.Schedule.FreeSlot(appt.TimeSlot);
                    doctorRepo.Update(doctor);
                }

                appt.Status = AppointmentStatus.Cancelled;
                appointmentRepo.Update(appt);
                message = "Appointment cancelled.";
                return true;
            }

            public void MarkRated(string appointmentId)
            {
                var appt = appointmentRepo.GetById(appointmentId);
                if (appt == null) return;
                appt.IsRated = true;
                appointmentRepo.Update(appt);
            }
        }
    }

