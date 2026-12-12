using OOP_Mid.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;
using OOP_Mid.DAL;

namespace OOP_Mid.BL
{
    internal class DoctorBL
    {
        private DoctorDL doctorRepo;
           

            public DoctorBL(DoctorDL doctors)
            {
                doctorRepo = doctors;
             
            }

            public List<Doctor> GetAll() => doctorRepo.GetAll();
            public List<Doctor> GetApproved() => doctorRepo.GetApproved();
            public List<Doctor> GetPending() => doctorRepo.GetPending();
            public Doctor? GetByUsername(string username) => doctorRepo.GetByUsername(username);
            public List<Doctor> SearchByName(string keyword) => doctorRepo.SearchByName(keyword);
            public List<Doctor> SearchBySpec(string keyword) => doctorRepo.SearchBySpec(keyword);
            public void UpdateProfile(Doctor doctor) => doctorRepo.Update(doctor);

          
          
            public bool Approve(string username, out string message)
            {
                var doctor = doctorRepo.GetByUsername(username);
                if (doctor == null)
                {
                    message = "Doctor not found.";
                    return false;
                }
                doctor.Status = DoctorStatus.Approved;
                doctorRepo.Update(doctor);
                message = $"Dr. {doctor.FullName} approved.";
                return true;
            }

            public bool Suspend(string username, out string message)
            {
                var doctor = doctorRepo.GetByUsername(username);
                if (doctor == null)
                {
                    message = "Doctor not found.";
                    return false;
                }
                doctor.Status = DoctorStatus.Suspended;
                doctorRepo.Update(doctor);
                message = $"Dr. {doctor.FullName} suspended.";
                return true;
            }

            public bool Delete(string username, out string message)
            {
                var doctor = doctorRepo.GetByUsername(username);
                if (doctor == null)
                {
                    message = "Doctor not found.";
                    return false;
                }
                doctorRepo.Delete(doctor.DoctorId);
                message = $"Dr. {doctor.FullName} removed.";
                return true;
            }

            public bool SetSlots(string username, List<string> slots, out string message)
            {
                var doctor = doctorRepo.GetByUsername(username);
                if (doctor == null)
                {
                    message = "Doctor not found.";
                    return false;
                }
                doctor.Schedule.ClearSlots();
                foreach (string slot in slots)
                    doctor.Schedule.AddSlot(slot);
                doctorRepo.Update(doctor);
                message = $"{slots.Count} slot(s) saved.";
                return true;
            }

         
        }
    }


