using OOP_Mid.BL;
using OOP_Mid.Entities;
using OOP_Mid.Enums;
using OOP_Mid.Entities;
using static OOP_Mid.Enums.Enums;
using OOP_Mid.DAL;

namespace OOP_Mid.UI
{
    internal class AuthorizationUI
    {
        private AuthBL authService;

        public AuthorizationUI(AuthBL auth) { authService = auth; }

        // returns true = user wants to exit the app
        public bool Show()
        {
            while (true)
            {
                Console.Clear();
                Display.Header("EPILEPSY MANAGEMENT SYSTEM");
                Display.MenuOption(1, "Login");
                Display.MenuOption(2, "Sign Up");
                Display.MenuOption(3, "Exit");
                Display.Divider();

                int choice = Display.GetMenuChoice(1, 3);

                if (choice == 1)
                {
                    bool loginOk = DoLogin();
                    if (loginOk) return false;
                }
                else if (choice == 2)
                {
                    DoSignup();
                }
                else if (choice == 3)
                {
                    return true;
                }
            }
        }

        public UserRole? GetRole() => authService.LoginRole;
        public object? GetUser() => authService.LoggedInUser;

        private bool DoLogin()
        {
            Console.Clear();
            Display.Header("LOGIN");

            string username = Display.GetInput("Username");
            string password = Display.GetSensitiveInput("Password");

            bool success = authService.Login(username, password);

            if (!success)
            {
                Display.Error("Invalid credentials.");
                Display.Pause();
                return false;
            }

            if (authService.LoginRole == UserRole.Doctor && authService.LoggedInUser is Doctor doctor)
            {
                if (!doctor.IsApproved)
                {
                    Display.Warning($"Account pending approval. Status: {doctor.Status}");
                    Display.Pause();
                    return false;
                }
            }

            Display.Success($"Welcome, {username}!");
            Thread.Sleep(500);
            return true;
        }

        private void DoSignup()
        {
            Console.Clear();
            Display.Header("SIGN UP");
            Display.MenuOption(1, "Patient");
            Display.MenuOption(2, "Doctor");
            Display.MenuOption(3, "Back");

            int choice = Display.GetMenuChoice(1, 3);
            if (choice == 3) return;

            string username = Display.GetInput("Choose username");
            string password = Display.GetSensitiveInput("Choose password");

            if (choice == 1) SignupPatient(username, password);
            else SignupDoctor(username, password);
        }

        private void SignupPatient(string username, string password)
        {
            Display.SubHeader("Patient Information");

            string fullName = Display.GetInput("Full name");
            string dob = Display.GetInput("Date of birth (YYYY-MM-DD)");
            string gender = Display.GetInput("Gender");
            string phone = Display.GetInput("Phone number");
            string email = Display.GetInput("Email");
            string address = Display.GetInput("Address");
            string medHist = Display.GetInput("Medical history (brief)");

            bool registered = authService.RegisterPatient(username, password, fullName,
                                  dob, gender, phone, email, address, medHist, out string message);

            if (registered) Display.Success(message);
            else Display.Error(message);

            Display.Pause();
        }

        private void SignupDoctor(string username, string password)
        {
            Display.SubHeader("Doctor Information");

            string fullName = Display.GetInput("Full name");
            string spec = Display.GetInput("Specialization");
            string licence = Display.GetInput("Licence number");
            string dept = Display.GetInput("Department");
            string phone = Display.GetInput("Phone number");
            string email = Display.GetInput("Email");
            string address = Display.GetInput("Address");

            decimal fee = 0;
            while (true)
            {
                string feeInput = Display.GetInput("Consultation fee (PKR)");
                if (decimal.TryParse(feeInput, out fee) && fee >= 0) break;
                Display.Error("Enter a valid amount.");
            }

            bool registered = authService.RegisterDoctor(username, password, fullName,
                                  spec, licence, dept, fee, phone, email, address, out string message);

            if (registered) Display.Success(message);
            else Display.Error(message);

            Display.Pause();
        }
    }
}
