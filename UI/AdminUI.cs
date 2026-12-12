using OOP_Mid.BL;
using OOP_Mid.DAL;
using OOP_Mid.Enums;
using OOP_Mid.Entities;
using OOP_Mid.UI;
namespace OOP_Mid.UI
{
    internal class AdminUI
    {
        private DoctorBL doctorService;
        private PatientDL patientRepo;
        private AppointmentsBL apptService;
        private PharmacyBL pharmService;
        private AdminDiagnosticBL diagService;
        private SeizureLogDL seizureRepo;
        private LabBL labService;

        public AdminUI(DoctorBL doctors, PatientDL patients, AppointmentsBL appointments,
                         PharmacyBL pharmacy, AdminDiagnosticBL diagnostics,
                         SeizureLogDL seizures, LabBL lab)
        {
            doctorService = doctors;
            patientRepo = patients;
            apptService = appointments;
            pharmService = pharmacy;
            diagService = diagnostics;
            seizureRepo = seizures;
            labService = lab;
        }

        public void Show()
        {
            while (true)
            {
                Console.Clear();
                Display.Header("ADMIN PANEL");
                Display.MenuOption(1, "Doctor Management");
                Display.MenuOption(2, "Patient Management");
                Display.MenuOption(3, "All Appointments");
                Display.MenuOption(4, "All Seizure Logs");
                Display.MenuOption(5, "Lab Test Overview");
                Display.MenuOption(6, "Pharmacy Management");
                Display.MenuOption(7, "System Diagnostics");
                Display.MenuOption(8, "Logout");
                Display.Divider();

                int choice = Display.GetMenuChoice(1, 8);

                if (choice == 1) DoctorManagement();
                else if (choice == 2) PatientManagement();
                else if (choice == 3) AllAppointments();
                else if (choice == 4) AllSeizureLogs();
                else if (choice == 5) LabOverview();
                else if (choice == 6) PharmacyManagement();
                else if (choice == 7) SystemDiagnostics();
                else if (choice == 8) { Display.Success("Logging out..."); Thread.Sleep(400); return; }
            }
        }

        private void DoctorManagement()
        {
            while (true)
            {
                Console.Clear();
                Display.Header("DOCTOR MANAGEMENT");
                Display.MenuOption(1, "View all doctors");
                Display.MenuOption(2, "Pending approvals");
                Display.MenuOption(3, "Approve a doctor");
                Display.MenuOption(4, "Suspend a doctor");
                Display.MenuOption(5, "Delete a doctor");
                Display.MenuOption(6, "Doctor ratings");
                Display.MenuOption(7, "Back");
                Display.Divider();

                int choice = Display.GetMenuChoice(1, 7);

                if (choice == 1)
                {
                    Console.Clear();
                    Display.Header("ALL DOCTORS");
                    var allDoctors = doctorService.GetAll();
                    if (!allDoctors.Any())
                    {
                        Display.Warning("No doctors.");
                    }
                    else
                    {
                        int num = 1;
                        foreach (var d in allDoctors)
                            Display.WriteColor($"  [{num++}] {d.FullName}  ({d.Specialization})  Status: {d.Status}  Rating: {d.AverageRating:F1}", ConsoleColor.White);
                    }
                    Display.Pause();
                }
                else if (choice == 2)
                {
                    Console.Clear();
                    Display.Header("PENDING APPROVALS");
                    var pendingDoctors = doctorService.GetPending();
                    if (!pendingDoctors.Any()) Display.Info("No pending doctors.");
                    else foreach (var d in pendingDoctors) d.DisplayProfile();
                    Display.Pause();
                }
                else if (choice == 3)
                {
                    Console.Clear();
                    Display.Header("APPROVE DOCTOR");
                    var pendingDoctors = doctorService.GetPending();
                    if (!pendingDoctors.Any())
                    { Display.Info("No pending doctors.");
                        Display.Pause();
                        continue; 
                    }
                    for (int i = 0; i < pendingDoctors.Count; i++)
                        Display.WriteColor($"  [{i + 1}] {pendingDoctors[i].FullName}  ({pendingDoctors[i].Username})", ConsoleColor.White);
                    int picked = Display.GetMenuChoice(1, pendingDoctors.Count) - 1;
                    bool approved = doctorService.Approve(pendingDoctors[picked].Username, out string approveMsg);
                    if (approved) Display.Success(approveMsg); else Display.Error(approveMsg);
                    Display.Pause();
                }
                else if (choice == 4)
                {
                    Console.Clear();
                    Display.Header("SUSPEND DOCTOR");
                    var approvedDoctors = doctorService.GetApproved();
                    if (!approvedDoctors.Any()) { Display.Info("No approved doctors."); Display.Pause(); continue; }
                    for (int i = 0; i < approvedDoctors.Count; i++)
                        Display.WriteColor($"  [{i + 1}] {approvedDoctors[i].FullName}", ConsoleColor.White);
                    int picked = Display.GetMenuChoice(1, approvedDoctors.Count) - 1;
                    bool suspended = doctorService.Suspend(approvedDoctors[picked].Username, out string suspendMsg);
                    if (suspended) Display.Success(suspendMsg); else Display.Error(suspendMsg);
                    Display.Pause();
                }
                else if (choice == 5)
                {
                    Console.Clear();
                    Display.Header("DELETE DOCTOR");
                    var allDoctors = doctorService.GetAll();
                    if (!allDoctors.Any()) { Display.Info("No doctors."); Display.Pause(); continue; }
                    for (int i = 0; i < allDoctors.Count; i++)
                        Display.WriteColor($"  [{i + 1}] {allDoctors[i].FullName}  ({allDoctors[i].Status})", ConsoleColor.White);
                    int picked = Display.GetMenuChoice(1, allDoctors.Count) - 1;
                    Display.Warning($"Confirm delete Dr. {allDoctors[picked].FullName}? (Y/N)");
                    string confirm = Display.GetInput("");
                    if (confirm.ToUpper() == "Y")
                    {
                        apptService.CancelAllForDoctor(allDoctors[picked].Username);
                        bool deleted = doctorService.Delete(allDoctors[picked].Username, out string deleteMsg);
                        if (deleted) Display.Success(deleteMsg); else Display.Error(deleteMsg);
                    }
                    Display.Pause();
                }
              
                else if (choice == 7) return;
            }
        }

        private void PatientManagement()
        {
            while (true)
            {
                Console.Clear();
                Display.Header("PATIENT MANAGEMENT");
                Display.MenuOption(1, "View all patients");
                Display.MenuOption(2, "Search by name");
                Display.MenuOption(3, "Back");
                Display.Divider();

                int choice = Display.GetMenuChoice(1, 3);

                if (choice == 1)
                {
                    Console.Clear();
                    Display.Header("ALL PATIENTS");
                    var allPatients = patientRepo.GetAll();
                    if (!allPatients.Any()) Display.Warning("No patients.");
                    else
                    {
                        int num = 1;
                        foreach (var p in allPatients)
                            Display.WriteColor($"  [{num++}] {p.FullName}  ({p.Username})  {p.Contact.PhoneNumber}", ConsoleColor.White);
                    }
                    Display.Pause();
                }
                else if (choice == 2)
                {
                    Console.Clear();
                    Display.Header("SEARCH PATIENT");
                    string keyword = Display.GetInput("Name keyword");
                    var results = patientRepo.SearchByName(keyword);
                    if (!results.Any()) Display.Warning("No results.");
                    else foreach (var p in results) p.DisplayProfile();
                    Display.Pause();
                }
                else if (choice == 3) return;
            }
        }

        private void AllAppointments()
        {
            Console.Clear();
            Display.Header("ALL APPOINTMENTS");
            var allAppts = apptService.GetAll();
            if (!allAppts.Any()) { Display.Warning("No appointments."); Display.Pause(); return; }
            int num = 1;
            foreach (var a in allAppts) a.Display(num++);
            Display.Pause();
        }

        private void AllSeizureLogs()
        {
            Console.Clear();
            Display.Header("ALL SEIZURE LOGS");
            var allLogs = seizureRepo.GetAll();
            if (!allLogs.Any()) { Display.Warning("No seizure logs."); Display.Pause(); return; }
            int num = 1;
            foreach (var log in allLogs)
            {
                Display.WriteColor($"  Patient: {log.PatientUsername}", ConsoleColor.White);
                log.Display(num++);
            }
            Display.Pause();
        }

        private void LabOverview()
        {
            Console.Clear();
            Display.Header("LAB TEST OVERVIEW");
            var allTests = labService.GetAll();
            if (!allTests.Any()) { Display.Warning("No lab tests."); Display.Pause(); return; }
            int num = 1;
            foreach (var t in allTests) t.Display(num++);
            Display.Pause();
        }

        private void PharmacyManagement()
        {
            while (true)
            {
                Console.Clear();
                Display.Header("PHARMACY MANAGEMENT");
                Display.MenuOption(1, "View inventory");
                Display.MenuOption(2, "Add medicine");
                Display.MenuOption(3, "Update stock");
                Display.MenuOption(4, "Remove medicine");
                Display.MenuOption(5, "Low stock alerts");
                Display.MenuOption(6, "Back");
                Display.Divider();

                int choice = Display.GetMenuChoice(1, 6);

                if (choice == 1)
                {
                    Console.Clear();
                    Display.Header("INVENTORY");
                    var inventory = pharmService.GetAll();
                    if (!inventory.Any()) Display.Warning("Empty.");
                    else { int num = 1; foreach (var item in inventory) item.Display(num++); }
                    Display.Pause();
                }
                else if (choice == 2)
                {
                    Console.Clear();
                    Display.Header("ADD MEDICINE");
                    string name = Display.GetInput("Name");
                    string cat = Display.GetInput("Category");
                    string desc = Display.GetInput("Description");
                    int stock = 0;
                    while (true) { if (int.TryParse(Display.GetInput("Stock"), out stock) && stock >= 0) break; Display.Error("Invalid."); }
                    decimal price = 0;
                    while (true) { if (decimal.TryParse(Display.GetInput("Price (PKR)"), out price) && price >= 0) break; Display.Error("Invalid."); }
                    int lowLimit = 10;
                    while (true) { if (int.TryParse(Display.GetInput("Low stock limit"), out lowLimit) && lowLimit >= 0) break; Display.Error("Invalid."); }
                    bool added = pharmService.Add(name, cat, desc, stock, price, lowLimit, out string addMsg);
                    if (added) Display.Success(addMsg); else Display.Error(addMsg);
                    Display.Pause();
                }
                else if (choice == 3)
                {
                    Console.Clear();
                    Display.Header("UPDATE STOCK");
                    var allItems = pharmService.GetAll();
                    if (!allItems.Any()) { Display.Warning("No medicines."); Display.Pause(); continue; }
                    for (int i = 0; i < allItems.Count; i++)
                        Display.WriteColor($"  [{i + 1}] [{allItems[i].MedicineId}] {allItems[i].Name}  Stock: {allItems[i].StockQuantity}", ConsoleColor.White);
                    int picked = Display.GetMenuChoice(1, allItems.Count) - 1;
                    int newQty = 0;
                    while (true) { if (int.TryParse(Display.GetInput("New quantity"), out newQty) && newQty >= 0) break; Display.Error("Invalid."); }
                    bool updated = pharmService.UpdateStock(allItems[picked].MedicineId, newQty, out string updateMsg);
                    if (updated) Display.Success(updateMsg); else Display.Error(updateMsg);
                    Display.Pause();
                }
                else if (choice == 4)
                {
                    Console.Clear();
                    Display.Header("REMOVE MEDICINE");
                    var allItems = pharmService.GetAll();

                    if (!allItems.Any()) 
                    { Display.Warning("No medicines.");
                        Display.Pause();
                        continue; }
                    for (int i = 0; i < allItems.Count; i++)
                        Display.WriteColor($"  [{i + 1}] {allItems[i].Name}", ConsoleColor.White);
                    int picked = Display.GetMenuChoice(1, allItems.Count) - 1;
                    Display.Warning($"Confirm remove '{allItems[picked].Name}'? (Y/N)");
                    string confirm = Display.GetInput("");
                    if (confirm.ToUpper() == "Y")
                    {
                        bool removed = pharmService.Remove(allItems[picked].MedicineId, out string removeMsg);
                        if (removed) Display.Success(removeMsg); else Display.Error(removeMsg);
                    }
                    Display.Pause();
                }
                else if (choice == 5)
                {
                    Console.Clear();
                    Display.Header("LOW STOCK ALERTS");
                    var lowStock = pharmService.GetLowStock();
                    if (!lowStock.Any()) Display.Success("All medicines well stocked.");
                    else
                    {
                        Display.Warning($"{lowStock.Count} item(s) low:");
                        int num = 1;
                        foreach (var item in lowStock) item.Display(num++);
                    }
                    Display.Pause();
                }
                else if (choice == 6) return;
            }
        }

        private void SystemDiagnostics()
        {
            Console.Clear();
            Display.Header("SYSTEM DIAGNOSTICS");
            string report = diagService.GenerateReport();
            Console.WriteLine(report);
            string fileName = $"Diagnostic_{DateTime.Now:yyyyMMdd_HHmm}.txt";
            File.WriteAllText(fileName, report);
            Display.Success($"Report saved: {fileName}");
            Display.Pause();
        }
    }
}
