using OOP_Mid.BL;
using OOP_Mid.DAL;
using OOP_Mid.Entities;
using static OOP_Mid.Enums.Enums;

namespace OOP_Mid.UI
{
    internal class PatientUI
    {
        private Patient patient;
        private AppointmentsBL apptService;
        private SeizureLogDL seizureRepo;
        private MedicationBL medService;
        private DoctorBL doctorService;
        private LabBL labService;
        private PharmacyBL pharmService;
        private AuthBL authService;
        private PatientDL patientRepo;

        public PatientUI(Patient loggedInPatient, AppointmentsBL appointments,
                           SeizureLogDL seizures, MedicationBL medications,
                           DoctorBL doctors, LabBL lab,
                           PharmacyBL pharmacy,
                           AuthBL auth, PatientDL patients)
        {
            patient = loggedInPatient;
            apptService = appointments;
            seizureRepo = seizures;
            medService = medications;
            doctorService = doctors;
            labService = lab;
           
            pharmService = pharmacy;
            authService = auth;
            patientRepo = patients;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Display.Header($"PATIENT PORTAL -- {patient.FullName}");
                Console.WriteLine();
                Display.MenuOption(1, "Book Appointment");
                Display.MenuOption(2, "My Appointments");
                Display.MenuOption(3, "Log a Seizure");
                Display.MenuOption(4, "My Seizure Logs");
                Display.MenuOption(5, "My Medications");
                Display.MenuOption(6, "My Prescriptions");
                Display.MenuOption(7, "Search Doctors");
                Display.MenuOption(8, "My Lab Results");
                Display.MenuOption(9, "Pharmacy");
                Display.MenuOption(10, "My Profile");
                Display.MenuOption(11, "Logout");
                Display.Divider();

                int choice = Display.GetMenuChoice(1, 12);

                if (choice == 1) BookAppointment();
                else if (choice == 2) ViewAppointments();
                else if (choice == 3) LogSeizure();
                else if (choice == 4) ViewSeizureLogs();
                else if (choice == 5) ViewMedications();
                else if (choice == 6) ViewPrescriptions();
                
                else if (choice == 7) SearchDoctors();
                else if (choice == 8) ViewLabResults();
                else if (choice == 9) ViewPharmacy();
                else if (choice == 10) ProfileMenu();
                else if (choice == 11) { Display.Success("Logging out..."); Thread.Sleep(400); return; }
            }
        }

        private void BookAppointment()
        {
            Console.Clear();
            Display.Header("BOOK APPOINTMENT");

            var availableDoctors = doctorService.GetApproved();
            if (!availableDoctors.Any()) { Display.Warning("No doctors available."); Display.Pause(); return; }

            for (int i = 0; i < availableDoctors.Count; i++)
            {
                var d = availableDoctors[i];
                Console.WriteLine();
                Display.WriteColor($"  [{i + 1}] Dr. {d.FullName}  ({d.Specialization})", ConsoleColor.White);
                Display.WriteColor($"       Dept   : {d.Department}", ConsoleColor.DarkGray);
                Display.WriteColor($"       Rating : {d.AverageRating:F1}   Fee: PKR {d.ConsultationFee}", ConsoleColor.Yellow);
                var freeSlots = d.Schedule.GetFreeSlots();
                if (freeSlots.Any())
                    Display.WriteColor("       Slots  : " + string.Join(", ", freeSlots), ConsoleColor.DarkGray);
                else
                    Display.WriteColor("       Slots  : None available", ConsoleColor.DarkGray);
            }

            Console.WriteLine();
            int doctorIndex = Display.GetMenuChoice(1, availableDoctors.Count) - 1;
            var chosenDoctor = availableDoctors[doctorIndex];

            Display.WriteColor($"\n  Consultation Fee : PKR {chosenDoctor.ConsultationFee}", ConsoleColor.Yellow);
            Display.WriteColor("  Accept this fee? (Y/N): ", ConsoleColor.Cyan, false);
            string feeConfirm = (Console.ReadLine() ?? "").Trim().ToUpper();
            if (feeConfirm != "Y") { Display.Warning("Booking cancelled."); Display.Pause(); return; }

            var availableSlots = chosenDoctor.Schedule.GetFreeSlots();
            if (!availableSlots.Any()) { Display.Warning("No free slots."); Display.Pause(); return; }

            Display.SubHeader("Select Slot");
            for (int s = 0; s < availableSlots.Count; s++)
                Display.WriteColor($"  [{s + 1}] {availableSlots[s]}", ConsoleColor.White);

            int slotIndex = Display.GetMenuChoice(1, availableSlots.Count) - 1;
            string timeSlot = availableSlots[slotIndex];

            Display.SubHeader("Consultation Mode");
            Display.MenuOption(1, "In-Person");
            Display.MenuOption(2, "Online");
            int modeChoice = Display.GetMenuChoice(1, 2);
            ConsultationMode mode = modeChoice == 1 ? ConsultationMode.InPerson : ConsultationMode.Online;

            string date = Display.GetInput("Appointment date (YYYY-MM-DD)");

            bool booked = apptService.Book(patient.Username, chosenDoctor.Username,
                                           date, timeSlot, mode, chosenDoctor.ConsultationFee,
                                           out string message);
            if (booked) Display.Success(message); else Display.Error(message);
            Display.Pause();
        }

        private void ViewAppointments()
        {
            Console.Clear();
            Display.Header("MY APPOINTMENTS");

            var myAppts = apptService.GetByPatient(patient.Username);
            if (!myAppts.Any()) { Display.Warning("No appointments."); Display.Pause(); return; }

            int num = 1;
            foreach (var appt in myAppts)
            {
                appt.Display(num++);
            }
            Display.Pause();
        }

       

        private void LogSeizure()
        {
            Console.Clear();
            Display.Header("LOG A SEIZURE");

            string date = Display.GetInput("Date (YYYY-MM-DD)");
            string time = Display.GetInput("Time (HH:MM)");

            double duration = 0;
            while (true)
            {
                if (double.TryParse(Display.GetInput("Duration in minutes"), out duration) && duration >= 0) break;
                Display.Error("Enter a valid duration.");
            }

            string trigger = Display.GetInput("Trigger (e.g. Sleep deprivation / Stress / Unknown)");
            string notes = Display.GetInput("Notes");

            int nextNumber = seizureRepo.GetAll().Count + 1;
            string newId = $"SZR-{DateTime.Now:yyyyMMdd}-{nextNumber:D4}";

            seizureRepo.Add(new SeizureLog(newId, patient.Username, date, time, duration, trigger, notes));
            Display.Success("Seizure log saved.");
            Display.Pause();
        }

        private void ViewSeizureLogs()
        {
            Console.Clear();
            Display.Header("MY SEIZURE LOGS");
            Display.MenuOption(1, "All logs");
            Display.MenuOption(2, "Last 30 days");
            Display.MenuOption(3, "Back");

            int choice = Display.GetMenuChoice(1, 3);
            if (choice == 3) return;

            Console.Clear();
            var logs = choice == 1
                ? seizureRepo.GetByPatient(patient.Username)
                : seizureRepo.GetByPatientLast30Days(patient.Username);

            Display.Header(choice == 1 ? "ALL SEIZURE LOGS" : "LAST 30 DAYS");

            if (!logs.Any()) { Display.Success("No seizure logs found."); Display.Pause(); return; }
            int num = 1;
            foreach (var log in logs) log.Display(num++);
            Display.Pause();
        }

        private void ViewMedications()
        {
            Console.Clear();
            Display.Header("MY MEDICATIONS");
            var myMeds = medService.GetMedsByPatient(patient.Username);
            if (!myMeds.Any()) { Display.Warning("No medications prescribed."); Display.Pause(); return; }
            int num = 1;
            foreach (var med in myMeds) med.Display(num++);
            Display.Pause();
        }

        private void ViewPrescriptions()
        {
            Console.Clear();
            Display.Header("MY PRESCRIPTIONS");
            var myPrescs = medService.GetPrescByPatient(patient.Username);
            if (!myPrescs.Any()) { Display.Warning("No prescriptions issued."); Display.Pause(); return; }
            int num = 1;
            foreach (var presc in myPrescs) presc.Display(num++);
            Display.Pause();
        }

        private void SearchDoctors()
        {
            while (true)
            {
                Console.Clear();
                Display.Header("SEARCH DOCTORS");
                Display.MenuOption(1, "Search by name");
                Display.MenuOption(2, "Search by specialization");
               
                Display.MenuOption(3, "Back");
                Display.Divider();

                int choice = Display.GetMenuChoice(1, 3);

                if (choice == 1)
                {
                    Console.Clear();
                    Display.Header("SEARCH BY NAME");
                    string keyword = Display.GetInput("Name");
                    var results = doctorService.SearchByName(keyword);
                    if (!results.Any()) Display.Warning("No results.");
                    else foreach (var d in results) d.DisplayProfile();
                    Display.Pause();
                }
                else if (choice == 2)
                {
                    Console.Clear();
                    Display.Header("SEARCH BY SPECIALIZATION");
                    string keyword = Display.GetInput("Specialization");
                    var results = doctorService.SearchBySpec(keyword);
                    if (!results.Any()) Display.Warning("No results.");
                    else foreach (var d in results) d.DisplayProfile();
                    Display.Pause();
                }
              
                else if (choice == 3) return;
            }
        }

        private void ViewLabResults()
        {
            Console.Clear();
            Display.Header("MY LAB RESULTS");
            var myTests = labService.GetByPatient(patient.Username);
            if (!myTests.Any()) { Display.Warning("No lab tests on record."); Display.Pause(); return; }
            int num = 1;
            foreach (var test in myTests) test.Display(num++);
            Display.Pause();
        }

        private void ViewPharmacy()
        {
            Console.Clear();
            Display.Header("PHARMACY");
            Display.MenuOption(1, "Browse all medicines");
            Display.MenuOption(2, "Search medicine");
            Display.MenuOption(3, "Back");

            int choice = Display.GetMenuChoice(1, 3);

            if (choice == 1)
            {
                var allMeds = pharmService.GetAll();
                if (!allMeds.Any()) Display.Warning("No medicines listed.");
                else { int num = 1; foreach (var med in allMeds) med.Display(num++); }
                Display.Pause();
            }
            else if (choice == 2)
            {
                string keyword = Display.GetInput("Search keyword");
                var results = pharmService.Search(keyword);
                if (!results.Any()) Display.Warning("No results.");
                else { int num = 1; foreach (var med in results) med.Display(num++); }
                Display.Pause();
            }
        }

        private void ProfileMenu()
        {
            while (true)
            {
                Console.Clear();
                Display.Header("MY PROFILE");
                patient.DisplayProfile();
                Console.WriteLine();
                Display.MenuOption(1, "Edit profile");
                Display.MenuOption(2, "Change password");
                Display.MenuOption(3, "Back");
                Display.Divider();

                int choice = Display.GetMenuChoice(1, 3);

                if (choice == 1) EditProfile();
                else if (choice == 2) ChangePassword();
                else if (choice == 3) return;
            }
        }

        private void EditProfile()
        {
            Console.Clear();
            Display.Header("EDIT PROFILE");
            Display.Info("Press Enter to keep current value.");
            Console.WriteLine();

            string input = "";

            input = Display.GetInput($"Full name [{patient.FullName}]");
            if (!string.IsNullOrWhiteSpace(input)) patient.FullName = input;

            input = Display.GetInput($"Date of birth [{patient.DateOfBirth}]");
            if (!string.IsNullOrWhiteSpace(input)) patient.DateOfBirth = input;

            input = Display.GetInput($"Gender [{patient.Gender}]");
            if (!string.IsNullOrWhiteSpace(input)) patient.Gender = input;

            input = Display.GetInput($"Phone [{patient.Contact.PhoneNumber}]");
            if (!string.IsNullOrWhiteSpace(input)) patient.Contact.PhoneNumber = input;

            input = Display.GetInput($"Email [{patient.Contact.Email}]");
            if (!string.IsNullOrWhiteSpace(input)) patient.Contact.Email = input;

            input = Display.GetInput($"Address [{patient.Contact.Address}]");
            if (!string.IsNullOrWhiteSpace(input)) patient.Contact.Address = input;

            input = Display.GetInput($"Medical history [{patient.MedicalHistory}]");
            if (!string.IsNullOrWhiteSpace(input)) patient.MedicalHistory = input;

            patientRepo.Update(patient);
            Display.Success("Profile updated.");
            Display.Pause();
        }

        private void ChangePassword()
        {
            Console.Clear();
            Display.Header("CHANGE PASSWORD");

            string oldPassword = Display.GetSensitiveInput("Current password");
            string newPassword = Display.GetSensitiveInput("New password");
            string confirmPassword = Display.GetSensitiveInput("Confirm new password");

            if (newPassword != confirmPassword)
            {
                Display.Error("Passwords do not match.");
                Display.Pause();
                return;
            }

            bool changed = authService.ChangePassword(patient.Username, UserRole.Patient, oldPassword, newPassword, out string message);
            if (changed) Display.Success(message); else Display.Error(message);
            Display.Pause();
        }
    }
}
