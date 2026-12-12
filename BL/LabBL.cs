using System;
using System.Collections.Generic;
using System.Text;
using static OOP_Mid.Enums.Enums;
using OOP_Mid.DAL;
using OOP_Mid.Entities;

namespace OOP_Mid.BL
{
    internal class LabBL
    {
       
            private LabTestDL labRepo;

            public LabBL(LabTestDL repo) { labRepo = repo; }

            public List<LabTest> GetAll() => labRepo.GetAll();
            public List<LabTest> GetByPatient(string username) => labRepo.GetByPatient(username);
            public List<LabTest> GetPending() => labRepo.GetPending();

            public bool Order(string patientUsername, string patientName,
                              string doctorName, string testName,
                              out string message)
            {
                int nextNumber = labRepo.GetAll().Count + 1;
                string newId = $"LAB-{DateTime.Now:yyyyMMdd}-{nextNumber:D4}";

                labRepo.Add(new LabTest(newId, patientUsername, patientName, doctorName, testName));

                message = $"Test '{testName}' ordered. ID: {newId}";
                return true;
            }

            public bool Process(string testId, string result, out string message)
            {
                var test = labRepo.GetById(testId);
                if (test == null)
                {
                    message = "Test not found.";
                    return false;
                }
                if (test.Status == LabTestStatus.Completed)
                {
                    message = "Already completed.";
                    return false;
                }

                test.Status = LabTestStatus.Completed;
                test.Result = result;
                test.CompletedDate = DateTime.Now.ToString("yyyy-MM-dd");
                labRepo.Update(test);

                message = "Result recorded.";
                return true;
            }
        }
    }
