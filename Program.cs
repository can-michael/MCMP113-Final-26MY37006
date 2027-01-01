namespace Final
{
    class Program
    {
        // Fixed-capacity arrays to store recorded practice sessions.
        const int MaxSessions = 50;
        static string[] sessionExercises = new string[MaxSessions];
        static double[] sessionDurations = new double[MaxSessions];
        static int sessionCount = 0;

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

        // Section 1: Tempo Calculator
        static void RunTempoCalculator()
        {
            bool inSubmenu = true;

            while (inSubmenu)
            {
                Console.WriteLine();
                Console.WriteLine("------------------------------------");
                Console.WriteLine("          TEMPO CALCULATOR          ");
                Console.WriteLine("------------------------------------");
                Console.WriteLine("1) Tempo Subdivision Converter");
                Console.WriteLine("2) BPM to Milliseconds");
                Console.WriteLine("3) Total Beats Calculator");
                Console.WriteLine("0) Back to Main Menu");
                Console.WriteLine("------------------------------------");

                int choice = ReadIntInRange("Select an option (0-3): ", 0, 3);

                switch (choice)
                {
                    case 1:
                        RunTempoSubdivisionConverter();
                        break;
                    case 2:
                        RunBpmToMilliseconds();
                        break;
                    case 3:
                        RunTotalBeatsCalculator();
                        break;
                    case 0:
                        inSubmenu = false;
                        break;
                }
            }
        }

        // Converts a reference BPM (10-200) across common note subdivisions.
        static void RunTempoSubdivisionConverter()
        {
            string[] noteNames =
            {
                "Half note",
                "Quarter note",
                "Eighth note",
                "Eighth-note triplet",
                "Sixteenth note"
            };

            // Number of subdivisions per quarter-note beat.
            double[] noteMultipliers = { 0.5, 1.0, 2.0, 3.0, 4.0 };

            Console.WriteLine();
            Console.WriteLine("--- Tempo Subdivision Converter ---");
            double inputBpm = ReadDoubleInRange("Enter BPM (10-200): ", 10, 200);

            Console.WriteLine("Select reference note value:");
            for (int i = 0; i < noteNames.Length; i++)
            {
                Console.WriteLine($"{i + 1}) {noteNames[i]}");
            }

            int noteChoice = ReadIntInRange("Reference note (1-5): ", 1, noteNames.Length);
            int selectedIndex = noteChoice - 1;

            // Convert the input tempo to the equivalent quarter-note BPM first.
            double quarterNoteBpm = inputBpm / noteMultipliers[selectedIndex];

            Console.WriteLine();
            Console.WriteLine($"Equivalent tempos for {inputBpm:0.##} BPM ({noteNames[selectedIndex]}):");
            for (int i = 0; i < noteNames.Length; i++)
            {
                double equivalentBpm = quarterNoteBpm * noteMultipliers[i];
                Console.WriteLine($"- {noteNames[i]}: {equivalentBpm:F2} BPM");
            }
        }

        // Calculates milliseconds per beat using 60000 / BPM.
        static void RunBpmToMilliseconds()
        {
            Console.WriteLine();
            Console.WriteLine("--- BPM to Milliseconds ---");
            double bpm = ReadPositiveDouble("Enter BPM: ");
            double milliseconds = 60000.0 / bpm;

            Console.WriteLine($"At {bpm:0.##} BPM, one beat is {milliseconds:F2} ms.");
        }

        // Calculates total beats as BPM multiplied by duration in minutes.
        static void RunTotalBeatsCalculator()
        {
            Console.WriteLine();
            Console.WriteLine("--- Total Beats Calculator ---");
            double bpm = ReadPositiveDouble("Enter BPM: ");
            double durationMinutes = ReadPositiveDouble("Enter duration in minutes: ");
            double totalBeats = bpm * durationMinutes;

            Console.WriteLine($"Total beats for {durationMinutes:0.##} minute(s) at {bpm:0.##} BPM: {totalBeats:F2}");
        }

        // Section 2: Practice Session Tracker
        static void RunPracticeSessionTracker()
        {
            bool inSubmenu = true;

            while (inSubmenu)
            {
                Console.WriteLine();
                Console.WriteLine("------------------------------------");
                Console.WriteLine("      PRACTICE SESSION TRACKER      ");
                Console.WriteLine("------------------------------------");
                Console.WriteLine("1) Record Practice Session");
                Console.WriteLine("2) View Recorded Sessions");
                Console.WriteLine("0) Back to Main Menu");
                Console.WriteLine("------------------------------------");

                int choice = ReadIntInRange("Select an option (0-2): ", 0, 2);

                switch (choice)
                {
                    case 1:
                        RecordPracticeSession();
                        break;
                    case 2:
                        DisplayRecordedSessions();
                        break;
                    case 0:
                        inSubmenu = false;
                        break;
                }
            }
        }

        // Records a single practice session into the session arrays.
        static void RecordPracticeSession()
        {
            Console.WriteLine();
            Console.WriteLine("--- Record Practice Session ---");

            if (sessionCount >= MaxSessions)
            {
                Console.WriteLine($"Session storage is full (maximum {MaxSessions} sessions). Cannot add more sessions.");
                return;
            }

            string exerciseName = ReadNonEmptyString("Enter exercise name: ");
            double durationMinutes = ReadPositiveDouble("Enter practice duration in minutes: ");

            sessionExercises[sessionCount] = exerciseName;
            sessionDurations[sessionCount] = durationMinutes;
            sessionCount++;

            Console.WriteLine($"Session recorded ({sessionCount}/{MaxSessions}): {exerciseName} - {durationMinutes:0.##} minute(s).");
        }

        // Displays all recorded practice sessions.
        static void DisplayRecordedSessions()
        {
            Console.WriteLine();
            Console.WriteLine("--- Recorded Practice Sessions ---");

            if (sessionCount == 0)
            {
                Console.WriteLine("No practice sessions recorded yet.");
                return;
            }

            for (int i = 0; i < sessionCount; i++)
            {
                Console.WriteLine($"{i + 1}) {sessionExercises[i]} - {sessionDurations[i]:0.##} minute(s)");
            }
        }

        // Section 3: Practice Statistics
        static void ShowPracticeStatistics()
        {
            Console.WriteLine();
            Console.WriteLine("------------------------------------");
            Console.WriteLine("         PRACTICE STATISTICS        ");
            Console.WriteLine("------------------------------------");

            if (sessionCount == 0)
            {
                Console.WriteLine("No practice sessions recorded yet. Record a session first to view statistics.");
                return;
            }

            double totalDuration = CalculateTotalDuration(sessionDurations, sessionCount);
            double averageDuration = CalculateAverageDuration(sessionDurations, sessionCount);
            int shortestIndex = FindShortestSessionIndex(sessionDurations, sessionCount);
            int longestIndex = FindLongestSessionIndex(sessionDurations, sessionCount);

            Console.WriteLine($"Total recorded sessions : {sessionCount}");
            Console.WriteLine($"Total practice duration : {totalDuration:F2} minute(s)");
            Console.WriteLine($"Average session duration: {averageDuration:F2} minute(s)");
            Console.WriteLine($"Shortest session        : {sessionExercises[shortestIndex]} ({sessionDurations[shortestIndex]:0.##} minute(s))");
            Console.WriteLine($"Longest session         : {sessionExercises[longestIndex]} ({sessionDurations[longestIndex]:0.##} minute(s))");
        }

        // Calculates the total duration across recorded sessions using a loop.
        static double CalculateTotalDuration(double[] durations, int count)
        {
            double total = 0;

            for (int i = 0; i < count; i++)
            {
                total += durations[i];
            }

            return total;
        }

        // Calculates the average duration across recorded sessions.
        static double CalculateAverageDuration(double[] durations, int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            double total = CalculateTotalDuration(durations, count);
            return total / count;
        }

        // Finds the array index of the shortest practice session.
        static int FindShortestSessionIndex(double[] durations, int count)
        {
            int shortestIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (durations[i] < durations[shortestIndex])
                {
                    shortestIndex = i;
                }
            }

            return shortestIndex;
        }

        // Finds the array index of the longest practice session.
        static int FindLongestSessionIndex(double[] durations, int count)
        {
            int longestIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (durations[i] > durations[longestIndex])
                {
                    longestIndex = i;
                }
            }

            return longestIndex;
        }

        // Section 4: Basic Rhythm Library
        static void ShowBasicRhythmLibrary()
        {
            string[] rhythmNames =
            {
                "Basic Rock Beat",
                "Double-Kick Rock Groove",
                "Four-on-the-Floor Groove",
                "Syncopated Pop Groove",
                "Half-Time Groove"
            };

            string[] rhythmDescriptions =
            {
                "Standard 4/4 rock groove with eighth notes on hi-hat, snare on beats 2 and 4, and kick on beats 1 and 3.",
                "Rock groove adding an extra eighth-note kick on the 'and' of beat 3 for forward drive.",
                "Steady quarter-note kick on every beat, widely used in pop, dance, and disco.",
                "Syncopated groove with off-beat kicks on the 'and' of beats 2 and 3.",
                "Heavy half-time feel placing the snare backbeat on beat 3."
            };

            string[] hiHatPatterns =
            {
                "| x | x | x | x | x | x | x | x |",
                "| x | x | x | x | x | x | x | x |",
                "| x | x | x | x | x | x | x | x |",
                "| x | x | x | x | x | x | x | x |",
                "| x | x | x | x | x | x | x | x |"
            };

            string[] snarePatterns =
            {
                "| - | - | o | - | - | - | o | - |",
                "| - | - | o | - | - | - | o | - |",
                "| - | - | o | - | - | - | o | - |",
                "| - | - | o | - | - | - | o | - |",
                "| - | - | - | - | o | - | - | - |"
            };

            string[] kickPatterns =
            {
                "| o | - | - | - | o | - | - | - |",
                "| o | - | - | - | o | o | - | - |",
                "| o | - | o | - | o | - | o | - |",
                "| o | - | - | o | - | o | - | - |",
                "| o | - | - | - | - | - | o | - |"
            };

            bool inSubmenu = true;

            while (inSubmenu)
            {
                Console.WriteLine();
                Console.WriteLine("------------------------------------");
                Console.WriteLine("        BASIC RHYTHM LIBRARY        ");
                Console.WriteLine("------------------------------------");

                for (int i = 0; i < rhythmNames.Length; i++)
                {
                    Console.WriteLine($"{i + 1}) {rhythmNames[i]}");
                }

                Console.WriteLine("0) Back to Main Menu");
                Console.WriteLine("------------------------------------");

                int choice = ReadIntInRange("Select a rhythm (0-5): ", 0, rhythmNames.Length);

                if (choice == 0)
                {
                    inSubmenu = false;
                }
                else
                {
                    int index = choice - 1;
                    DisplayRhythmGrid(
                        rhythmNames[index],
                        rhythmDescriptions[index],
                        hiHatPatterns[index],
                        snarePatterns[index],
                        kickPatterns[index]);
                }
            }
        }

        // Displays a single drum groove using an aligned 4/4 eighth-note text grid.
        static void DisplayRhythmGrid(string name, string description, string hiHat, string snare, string kick)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {name} ---");
            Console.WriteLine(description);
            Console.WriteLine();
            Console.WriteLine("Count : | 1 | & | 2 | & | 3 | & | 4 | & |");
            Console.WriteLine($"Hi-Hat: {hiHat}");
            Console.WriteLine($"Snare : {snare}");
            Console.WriteLine($"Kick  : {kick}");
            Console.WriteLine("Legend: x = Hi-Hat hit, o = Snare/Kick hit, - = Rest");
        }

        // Section 5: Rudiment Library
        static void ShowRudimentLibrary()
        {
            string[] rudimentNames =
            {
                "Single Stroke Roll",
                "Double Stroke Roll",
                "Paradiddle",
                "Double Paradiddle",
                "Triple Paradiddle"
            };

            string[] rudimentStickings =
            {
                "R L R L R L R L",
                "R R L L R R L L",
                "R L R R  L R L L",
                "R L R L R R  L R L R L L",
                "R L R L R L R R  L R L R L R L L"
            };

            string[] rudimentExplanations =
            {
                "Alternates single hits between right and left hands. Builds even hand speed, timing, and control.",
                "Plays two consecutive hits per hand. Develops rebound control and smooth rolling speed.",
                "Combines two alternating strokes with a double stroke, switching the lead hand each grouping.",
                "Plays four alternating strokes followed by a double stroke (six notes per grouping). Great for 6/8 and triplet feels.",
                "Plays six alternating strokes followed by a double stroke (eight notes per grouping). Builds endurance and smooth hand switching."
            };

            bool inSubmenu = true;

            while (inSubmenu)
            {
                Console.WriteLine();
                Console.WriteLine("------------------------------------");
                Console.WriteLine("          RUDIMENT LIBRARY          ");
                Console.WriteLine("------------------------------------");

                for (int i = 0; i < rudimentNames.Length; i++)
                {
                    Console.WriteLine($"{i + 1}) {rudimentNames[i]}");
                }

                Console.WriteLine("0) Back to Main Menu");
                Console.WriteLine("------------------------------------");

                int choice = ReadIntInRange("Select a rudiment (0-5): ", 0, rudimentNames.Length);

                if (choice == 0)
                {
                    inSubmenu = false;
                }
                else
                {
                    int index = choice - 1;
                    DisplayRudiment(
                        rudimentNames[index],
                        rudimentStickings[index],
                        rudimentExplanations[index]);
                }
            }
        }

        // Displays a single rudiment's sticking pattern and explanation.
        static void DisplayRudiment(string name, string sticking, string explanation)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {name} ---");
            Console.WriteLine($"Sticking   : {sticking}");
            Console.WriteLine($"Explanation: {explanation}");
            Console.WriteLine("Legend     : R = Right hand, L = Left hand");
        }
    }
}
