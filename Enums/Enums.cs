using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Mid.Enums
{
    internal class Enums
    {
        public enum UserRole {Admin,Patient,Doctor }
        public enum ConsultationMode {Online,InPerson}
        public enum DoctorStatus { Approved,Pending,Rejected,Suspended}
        public enum AppointmentStatus { Pending,Approved,Cancelled,Suspended,Rejected,Completed}
        public enum LabTestStatus {Ordered, Processing, Completed  }
    }
}
