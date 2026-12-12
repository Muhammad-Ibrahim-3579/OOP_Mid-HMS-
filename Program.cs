using OOP_Mid.BL;
using OOP_Mid.DAL;
using OOP_Mid.Entities;
using static OOP_Mid.Enums.Enums;
using OOP_Mid.UI;

namespace OOP_Mid
{
    class Program
    {
        static void Main(string[] args)
        {
            Display.AnimatedStartup();

            DBHelper.EnsureTables();

            AdminDL adminRepo = new AdminDL();
            DoctorDL doctorRepo = new DoctorDL();
            PatientDL patientRepo = new PatientDL();
            AppointmentDL apptRepo = new AppointmentDL();
            SeizureLogDL seizureRepo = new SeizureLogDL();
            MedicationDL medRepo = new MedicationDL();
            PrescriptionDL prescRepo = new PrescriptionDL();
            LabTestDL labRepo = new LabTestDL();
            PharmacyDL pharmRepo = new PharmacyDL();
            
            AuthBL authService = new AuthBL(adminRepo, doctorRepo, patientRepo);
            DoctorBL doctorService = new DoctorBL(doctorRepo);
            AppointmentsBL apptService = new AppointmentsBL(apptRepo, doctorRepo);
            MedicationBL medService = new MedicationBL(medRepo, prescRepo);
            LabBL labService = new LabBL(labRepo);
            PharmacyBL pharmService = new PharmacyBL(pharmRepo);
           
            AdminDiagnosticBL diagService = new AdminDiagnosticBL(doctorRepo, patientRepo, apptRepo,
                                                                        seizureRepo, labRepo, pharmRepo);

            AuthorizationUI authMenu = new AuthorizationUI(authService);

            while (true)
            {
                bool Exit = authMenu.Show();

                if (Exit)
                {
                    Display.AnimatedShutdown();
                    break;
                }

                UserRole? role = authMenu.GetRole();
                object? user = authMenu.GetUser();

                if (role == null || user == null) continue;

                if (role == UserRole.Admin)
                {
                    new AdminUI(doctorService, patientRepo, apptService,
                                  pharmService, diagService, seizureRepo, labService).Show();
                }
                else if (role == UserRole.Doctor)
                {
                    Doctor doctor = (Doctor)user;
                    new DoctorUI(doctor, apptService, medService, seizureRepo,
                                   labService, doctorService, patientRepo, pharmService).Show();
                }
                else if (role == UserRole.Patient)
                {
                    Patient patient = (Patient)user;
                    new PatientUI(patient, apptService, seizureRepo, medService,
                                    doctorService, labService, 
                                    pharmService, authService, patientRepo).Show();
                }
            }
        }
    }
}
