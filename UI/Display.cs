namespace OOP_Mid.UI
{
    public static class Display
    {
        public static void WriteSlow(string text, int delay = 30)
        {
            for (int i = 0; i < text.Length; i++)
            {
                Console.Write(text[i]);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }

        public static void WriteColor(string text, ConsoleColor color, bool newLine = true)
        {
            Console.ForegroundColor = color;
            if (newLine) Console.WriteLine(text);
            else Console.Write(text);
            Console.ResetColor();
        }

        public static void Header(string title)
        {
            Console.WriteLine();
            WriteColor($"  {title}", ConsoleColor.Cyan);
            WriteColor($"  {new string('-', title.Length)}", ConsoleColor.DarkGray);
            Console.WriteLine();
        }

        public static void SubHeader(string title)
        {
            Console.WriteLine();
            WriteColor($"  -- {title}", ConsoleColor.Yellow);
        }

        public static void MenuOption(int num, string label)
            => WriteColor($"  [{num}] {label}", ConsoleColor.White);

        public static void Divider()
        {
            Console.WriteLine();
            WriteColor("  " + new string('-', 40), ConsoleColor.DarkGray);
        }

        public static void Success(string msg) => WriteColor($"  OK  {msg}", ConsoleColor.Green);
        public static void Error(string msg) => WriteColor($"  !!  {msg}", ConsoleColor.Red);
        public static void Warning(string msg) => WriteColor($"  **  {msg}", ConsoleColor.Yellow);
        public static void Info(string msg) => WriteColor($"  --  {msg}", ConsoleColor.DarkGray);

        public static void Pause()
        {
            Console.WriteLine();
            WriteColor("  Press any key to continue...", ConsoleColor.DarkGray);
            Console.ReadKey(true);
        }

        public static string GetInput(string prompt)
        {
            WriteColor($"  {prompt}: ", ConsoleColor.Cyan, false);
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }

        public static string GetSensitiveInput(string prompt)
        {
            WriteColor($"  {prompt}: ", ConsoleColor.Cyan, false);
            string input = string.Empty;
            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) break;
                if (key.Key == ConsoleKey.Backspace && input.Length > 0)
                {
                    input = input[..^1];
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    input += key.KeyChar;
                    Console.Write("*");
                }
            }
            Console.WriteLine();
            return input;
        }

        public static int GetMenuChoice(int min, int max)
        {
            while (true)
            {
                WriteColor($"  Choice [{min}-{max}]: ", ConsoleColor.Yellow, false);
                if (int.TryParse(Console.ReadLine(), out int ch) && ch >= min && ch <= max)
                    return ch;
                Error("Invalid choice.");
            }
        }

        // Simple asterisk bar for trends
       

        public static void AnimatedStartup()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine();
            WriteSlow("  ******************************************", 5);
            WriteSlow("  *                                        *", 5);
            WriteSlow("  *    EPILEPSY MANAGEMENT SYSTEM          *", 5);
            WriteSlow("  *    Hospital Management  --  OOP        *", 5);
            WriteSlow("  *                                        *", 5);
            WriteSlow("  ******************************************", 5);
            Console.ResetColor();
            Console.WriteLine();
            WriteSlow("  Starting up...", 40);
            Thread.Sleep(600);
        }

        public static void AnimatedShutdown()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine();
            WriteSlow("  Saving data...", 40);
            Thread.Sleep(300);
            WriteSlow("  Closing connections...", 40);
            Thread.Sleep(300);
            WriteSlow("  Goodbye.", 60);
            Console.ResetColor();
            Thread.Sleep(500);
        }
    }
}
