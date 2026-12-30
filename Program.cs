namespace Final
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                DisplayMainMenu();
                int choice = ReadIntInRange("Select an option (0-5): ", 0, 5);

                switch (choice)
                {
                    case 1:
                        RunTempoCalculator();
                        break;
                    case 2:
                        RunPracticeSessionTracker();
                        break;
                    case 3:
                        ShowPracticeStatistics();
                        break;
                    case 4:
                        ShowBasicRhythmLibrary();
                        break;
                    case 5:
                        ShowRudimentLibrary();
                        break;
                    case 0:
                        Console.WriteLine("Exiting Drum Practice Assistant. Goodbye!");
                        isRunning = false;
                        break;
                }
            }
        }

        // Displays the main menu options.
        static void DisplayMainMenu()
        {
            Console.WriteLine();
            Console.WriteLine("====================================");
            Console.WriteLine("      DRUM PRACTICE ASSISTANT       ");
            Console.WriteLine("====================================");
            Console.WriteLine("1) Tempo Calculator");
            Console.WriteLine("2) Practice Session Tracker");
            Console.WriteLine("3) Practice Statistics");
            Console.WriteLine("4) Basic Rhythm Library");
            Console.WriteLine("5) Rudiment Library");
            Console.WriteLine("0) Exit");
            Console.WriteLine("====================================");
        }

        // Reads a validated integer within the given inclusive range.
        static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                {
                    return min;
                }

                int value;
                if (int.TryParse(input.Trim(), out value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Invalid input. Please enter a whole number between {min} and {max}.");
            }
        }

        // Reads a validated decimal number within the given inclusive range.
        static double ReadDoubleInRange(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                {
                    return min;
                }

                double value;
                if (double.TryParse(input.Trim(), out value) && double.IsFinite(value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Invalid input. Please enter a number between {min} and {max}.");
            }
        }

        // Reads a validated positive decimal number.
        static double ReadPositiveDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                {
                    return 0;
                }

                double value;
                if (double.TryParse(input.Trim(), out value) && double.IsFinite(value) && value > 0)
                {
                    return value;
                }

                Console.WriteLine("Invalid input. Please enter a number greater than 0.");
            }
        }

        // Reads a non-empty text string from the user.
        static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (input == null)
                {
                    return "";
                }

                string trimmed = input.Trim();
                if (trimmed.Length > 0)
                {
                    return trimmed;
                }

                Console.WriteLine("Invalid input. Value cannot be empty.");
            }
        }

        // Section 1: Tempo Calculator (placeholder)
        static void RunTempoCalculator()
        {
            Console.WriteLine();
            Console.WriteLine("Tempo Calculator is not implemented yet.");
        }

        // Section 2: Practice Session Tracker (placeholder)
        static void RunPracticeSessionTracker()
        {
            Console.WriteLine();
            Console.WriteLine("Practice Session Tracker is not implemented yet.");
        }

        // Section 3: Practice Statistics (placeholder)
        static void ShowPracticeStatistics()
        {
            Console.WriteLine();
            Console.WriteLine("Practice Statistics is not implemented yet.");
        }

        // Section 4: Basic Rhythm Library (placeholder)
        static void ShowBasicRhythmLibrary()
        {
            Console.WriteLine();
            Console.WriteLine("Basic Rhythm Library is not implemented yet.");
        }

        // Section 5: Rudiment Library (placeholder)
        static void ShowRudimentLibrary()
        {
            Console.WriteLine();
            Console.WriteLine("Rudiment Library is not implemented yet.");
        }
    }
}
