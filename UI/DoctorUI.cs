using OOP_Mid.UI;
using OOP_Mid.BL;
using OOP_Mid.DAL;
using OOP_Mid.Entities;
using OOP_Mid.Enums;
using static OOP_Mid.Enums.Enums;
namespace OOP_Mid.UI
{
    internal class DoctorUI
    {
        private Doctor doctor;
        private AppointmentsBL apptService;
        private MedicationBL medService;
        private SeizureLogDL seizureRepo;
        private LabBL labService;
        private DoctorBL doctorService;
        private PatientDL patientRepo;
        private PharmacyBL pharmService;

        public DoctorUI(Doctor loggedInDoctor, AppointmentsBL appointments, MedicationBL medications,
                          SeizureLogDL seizures, LabBL lab, DoctorBL doctors,
                          PatientDL patients, PharmacyBL pharmacy)
        {
            doctor = loggedInDoctor;
            apptService = appointments;
            medService = medications;
            seizureRepo = seizures;
            labService = lab;
            doctorService = doctors;
            patientRepo = patients;
            pharmService = pharmacy;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Display.Header($"DOCTOR PANEL -- Dr. {doctor.FullName}");
                Display.WriteColor($"  {doctor.Specialization}  |  {doctor.Department}  |  Rating: {doctor.AverageRating:F1}", ConsoleColor.DarkGray);
                Console.WriteLine();
                Display.MenuOption(1, "My Appointments");
                Display.MenuOption(2, "Manage Appointments");
                Display.MenuOption(3, "Set Availability Slots");
                Display.MenuOption(4, "Add Medication for Patient");
                Display.MenuOption(5, "Issue Prescription");
                Display.MenuOption(6, "View Patient Seizure Logs");
                Display.MenuOption(7, "Order Lab Test");
                Display.MenuOption(8, "Process Lab Test");
                Display.MenuOption(9, "Browse Pharmacy");
                Display.MenuOption(10, "My Profile");
                Display.MenuOption(11, "Generate My Report");
                Display.MenuOption(12, "Logout");
                Display.Divider();

                int choice = Display.GetMenuChoice(1, 12);

                if (choice == 1) ViewAppointments();
                else if (choice == 2) ManageAppointments();
                else if (choice == 3) SetSlots();
                else if (choice == 4) AddMedication();
                else if (choice == 5) IssuePrescription();
                else if (choice == 6) ViewSeizureLogs();
                else if (choice == 7) OrderLabTest();
                else if (choice == 8) ProcessLabTest();
                else if (choice == 9) BrowsePharmacy();
                else if (choice == 10) MyProfile();
                else if (choice == 11) GenerateReport();
                else if (choice == 12) { Display.Success("Logging out..."); Thread.Sleep(400); return; }
            }
        }

        private void ViewAppointments()
        {
            Console.Clear();
            Display.Header("MY APPOINTMENTS");
            var myAppts = apptService.GetByDoctor(doctor.Username);
            if (!myAppts.Any()) { Display.Warning("No appointments."); Display.Pause(); return; }
            int num = 1;
            foreach (var appt in myAppts)
            {
                var patient = patientRepo.GetByUsername(appt.PatientUsername);
                Display.WriteColor($"  [{num++}] Patient: {patient?.FullName ?? appt.PatientUsername}", ConsoleColor.White);
                Display.WriteColor($"       Date: {appt.Date}  Time: {appt.TimeSlot}  Mode: {appt.Mode}  Status: {appt.Status}", ConsoleColor.DarkGray);
                Console.WriteLine();
            }
            Display.Pause();
        }

        private void ManageAppointments()
        {
            Console.Clear();
            Display.Header("MANAGE APPOINTMENTS");
            var pendingAppts = apptService.GetPendingByDoctor(doctor.Username);
            if (!pendingAppts.Any()) { Display.Info("No pending appointments."); Display.Pause(); return; }

            foreach (var appt in pendingAppts)
            {
                Console.WriteLine();
                Display.WriteColor($"  Patient : {appt.PatientUsername}", ConsoleColor.White);
                Display.WriteColor($"  Date    : {appt.Date}   Time: {appt.TimeSlot}   Mode: {appt.Mode}   Fee: PKR {appt.FeeAmount}", ConsoleColor.DarkGray);
                Display.WriteColor("  [A]pprove  [S]uspend  [C]ancel  [K]skip: ", ConsoleColor.Yellow, false);

                string input = (Console.ReadLine() ?? "k").Trim().ToUpper();

                bool actionOk = false;
                string actionMsg = "";

                if (input == "A")
                    actionOk = apptService.UpdateStatus(appt.AppointmentId, AppointmentStatus.Approved, out actionMsg);
                else if (input == "S")
                    actionOk = apptService.UpdateStatus(appt.AppointmentId, AppointmentStatus.Suspended, out actionMsg);
                else if (input == "C")
                    actionOk = apptService.Cancel(appt.AppointmentId, out actionMsg);
                else
                    actionMsg = "Skipped.";

                if (actionOk) Display.Success(actionMsg);
                else Display.Info(actionMsg);
            }
            Display.Pause();
        }

        private void SetSlots()
        {
            Console.Clear();
            Display.Header("SET AVAILABILITY SLOTS");
            Display.Info("Type each slot (e.g. 09:00-09:30). Type 'done' to finish.");

            var newSlots = new List<string>();
            while (true)
            {
                string slotInput = Display.GetInput($"Slot {newSlots.Count + 1}");
                if (slotInput.ToLower() == "done" || string.IsNullOrWhiteSpace(slotInput)) break;
                newSlots.Add(slotInput);
                Display.Success($"Added: {slotInput}");
            }

            if (!newSlots.Any()) { Display.Warning("No slots entered."); Display.Pause(); return; }

            bool saved = doctorService.SetSlots(doctor.Username, newSlots, out string message);

            var refreshed = doctorService.GetByUsername(doctor.Username);
            if (refreshed != null) doctor = refreshed;

            if (saved) Display.Success(message); else Display.Error(message);
            Display.Pause();
        }

        private void AddMedication()
        {
            Console.Clear();
            Display.Header("ADD MEDICATION");

            string patientUsername = Display.GetInput("Patient username");
            var patient = patientRepo.GetByUsername(patientUsername);
            if (patient == null) { Display.Error("Patient not found."); Display.Pause(); return; }

            Display.Info($"Patient: {patient.FullName}");

            string medicineName = Display.GetInput("Medicine name");
            string dosage = Display.GetInput("Dosage");
            string schedule = Display.GetInput("Schedule");
            string notes = Display.GetInput("Notes");

            bool added = medService.AddMedication(patientUsername, medicineName, dosage, schedule, notes, doctor.FullName, out string message);
            if (added) Display.Success(message); else Display.Error(message);
            Display.Pause();
        }

        private void IssuePrescription()
        {
            Console.Clear();
            Display.Header("ISSUE PRESCRIPTION");

            string patientUsername = Display.GetInput("Patient username");
            var patient = patientRepo.GetByUsername(patientUsername);
            if (patient == null) { Display.Error("Patient not found."); Display.Pause(); return; }

            string medicines = Display.GetInput("Medicines (comma-separated)");
            string instructions = Display.GetInput("Instructions");

            bool issued = medService.AddPrescription(patientUsername, doctor.Username, "", medicines, instructions, out string message);
            if (issued) Display.Success(message); else Display.Error(message);
            Display.Pause();
        }

        private void ViewSeizureLogs()
        {
            Console.Clear();
            Display.Header("PATIENT SEIZURE LOGS");

            string patientUsername = Display.GetInput("Patient username");
            var patient = patientRepo.GetByUsername(patientUsername);
            if (patient == null) { Display.Error("Patient not found."); Display.Pause(); return; }

            var logs = seizureRepo.GetByPatient(patientUsername);
            if (!logs.Any()) { Display.Warning("No seizure logs."); Display.Pause(); return; }

            Display.Info($"Logs for {patient.FullName} -- {logs.Count} total");
            int num = 1;
            foreach (var log in logs) log.Display(num++);
            Display.Pause();
        }

        private void OrderLabTest()
        {
            Console.Clear();
            Display.Header("ORDER LAB TEST");

            string patientUsername = Display.GetInput("Patient username");
            var patient = patientRepo.GetByUsername(patientUsername);
            if (patient == null) { Display.Error("Patient not found."); Display.Pause(); return; }

            string[] commonTests = {
                "EEG (Electroencephalogram)", "MRI Brain", "CT Scan Head",
                "Blood Glucose Level", "Serum Electrolytes", "AED Drug Level", "CBC"
            };

            Display.SubHeader("Common Tests");
            for (int i = 0; i < commonTests.Length; i++)
                Display.WriteColor($"  [{i + 1}] {commonTests[i]}", ConsoleColor.DarkGray);
            Display.WriteColor($"  [{commonTests.Length + 1}] Custom test", ConsoleColor.DarkGray);

            int testChoice = Display.GetMenuChoice(1, commonTests.Length + 1);
            string testName = testChoice <= commonTests.Length
                ? commonTests[testChoice - 1]
                : Display.GetInput("Test name");

            bool ordered = labService.Order(patientUsername, patient.FullName, doctor.FullName, testName, out string message);
            if (ordered) Display.Success(message); else Display.Error(message);
            Display.Pause();
        }

        private void ProcessLabTest()
        {
            Console.Clear();
            Display.Header("PROCESS LAB TEST");

            var pendingTests = labService.GetPending();
            if (!pendingTests.Any()) { Display.Info("No pending tests."); Display.Pause(); return; }

            int num = 1;
            foreach (var t in pendingTests) t.Display(num++);

            string testId = Display.GetInput("Test ID");
            string result = Display.GetInput("Result");

            bool processed = labService.Process(testId, result, out string message);
            if (processed) Display.Success(message); else Display.Error(message);
            Display.Pause();
        }

        private void BrowsePharmacy()
        {
            Console.Clear();
            Display.Header("PHARMACY CATALOGUE");
            Display.MenuOption(1, "View all");
            Display.MenuOption(2, "Search");
            Display.MenuOption(3, "Back");

            int choice = Display.GetMenuChoice(1, 3);

            if (choice == 1)
            {
                var allMeds = pharmService.GetAll();
                if (!allMeds.Any()) Display.Warning("Empty.");
                else { int num = 1; foreach (var med in allMeds) med.Display(num++); }
                Display.Pause();
            }
            else if (choice == 2)
            {
                string keyword = Display.GetInput("Keyword");
                var results = pharmService.Search(keyword);
                if (!results.Any()) Display.Warning("No results.");
                else { int num = 1; foreach (var med in results) med.Display(num++); }
                Display.Pause();
            }
        }

        private void MyProfile()
        {
            Console.Clear();
            Display.Header("MY PROFILE");
            doctor.DisplayProfile();
            Console.WriteLine();
            Display.MenuOption(1, "Update consultation fee");
           
            Display.MenuOption(2, "Back");

            int choice = Display.GetMenuChoice(1, 2);

            if (choice == 1)
            {
                decimal newFee = 0;
                while (true)
                {
                    if (decimal.TryParse(Display.GetInput("New fee (PKR)"), out newFee) && newFee >= 0) break;
                    Display.Error("Invalid.");
                }
                doctor.ConsultationFee = newFee;
                doctorService.UpdateProfile(doctor);
                Display.Success("Fee updated.");
                Display.Pause();
            }
          
        }

        private void GenerateReport()
        {
            Console.Clear();
            Display.Header("MY REPORT");

            var myAppts = apptService.GetByDoctor(doctor.Username);
            var report = new System.Text.StringBuilder();

            report.AppendLine("==========================================================");
            report.AppendLine($"  Dr. {doctor.FullName}");
            report.AppendLine($"  {doctor.Specialization}");
            report.AppendLine($"  Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            report.AppendLine("==========================================================");
            report.AppendLine($"  Total: {myAppts.Count}   Completed: {myAppts.Count(a => a.Status == AppointmentStatus.Completed)}   Pending: {myAppts.Count(a => a.Status == AppointmentStatus.Pending)}");
            report.AppendLine();
            report.AppendLine("-- APPOINTMENTS -----------------------------------------------");

            foreach (var appt in myAppts)
                report.AppendLine($"  {appt.Date}  {appt.TimeSlot,-12}  Patient: {appt.PatientUsername,-20}  {appt.Status}");

            string reportText = report.ToString();
            Console.WriteLine(reportText);

            string fileName = $"DoctorReport_{doctor.Username}_{DateTime.Now:yyyyMMdd_HHmm}.txt";
            File.WriteAllText(fileName, reportText);
            Display.Success($"Saved: {fileName}");
            Display.Pause();
        }
    }
}
