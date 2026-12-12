using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;

namespace OOP_Mid.Entities
{
    internal class LabTest
    {  public string TestId { get; set; } = string.Empty;
            public string PatientUsername { get; set; } = string.Empty;
            public string PatientName { get; set; } = string.Empty;
            public string DoctorName { get; set; } = string.Empty;
            public string TestName { get; set; } = string.Empty;
            public LabTestStatus Status { get; set; } = LabTestStatus.Ordered;
            public string Result { get; set; } = "N/A";
            public string OrderedDate { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
            public string CompletedDate { get; set; } = string.Empty;

            public LabTest() { }

            public LabTest(string testId, string patientUsername, string patientName,
                           string doctorName, string testName)
            {
                TestId = testId;
                PatientUsername = patientUsername;
                PatientName = patientName;
                DoctorName = doctorName;
                TestName = testName;
                OrderedDate = DateTime.Now.ToString("yyyy-MM-dd");
            }

            public void Display(int index = 0)
            {
                string prefix = index > 0 ? $"[{index}]" : "   ";
                Console.WriteLine($"  {prefix} Test ID   : {TestId}");
                Console.WriteLine($"       Patient   : {PatientName}");
                Console.WriteLine($"       Test      : {TestName}");
                Console.WriteLine($"       Doctor    : Dr. {DoctorName}");
                Console.WriteLine($"       Status    : {Status}");
                if (Status == LabTestStatus.Completed)
                    Console.WriteLine($"       Result    : {Result}");
                Console.WriteLine();
            }
        
}
}
