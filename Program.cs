using System.Globalization;

namespace Final
{
    class Program
    {
        // Fixed-capacity parallel arrays to store recorded practice sessions in memory.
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
                int menuChoice = ReadIntInRange("Select an option (0-5): ", 0, 5);

                switch (menuChoice)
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
        static int ReadIntInRange(string prompt, int minValue, int maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                // Return the lower bound safely if standard input reaches EOF.
                if (input == null)
                {
                    return minValue;
                }

                int parsedValue;
                if (int.TryParse(input.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedValue)
                    && parsedValue >= minValue
                    && parsedValue <= maxValue)
                {
                    return parsedValue;
                }

                Console.WriteLine($"Invalid input. Please enter a whole number between {minValue} and {maxValue}.");
            }
        }

        // Reads a validated finite decimal number within the given inclusive range.
        static double ReadDoubleInRange(string prompt, double minValue, double maxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                // Return NaN as a safe sentinel if standard input reaches EOF.
                if (input == null)
                {
                    return double.NaN;
                }

                double parsedValue;
                if (double.TryParse(input.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue)
                    && double.IsFinite(parsedValue)
                    && parsedValue >= minValue
                    && parsedValue <= maxValue)
                {
                    return parsedValue;
                }

                Console.WriteLine($"Invalid input. Please enter a number between {minValue} and {maxValue} (use '.' for decimals).");
            }
        }

        // Reads a validated positive finite decimal number (returns 0 only on EOF).
        static double ReadPositiveDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                // Return 0 as a safe sentinel if standard input reaches EOF.
                if (input == null)
                {
                    return 0;
                }

                double parsedValue;
                if (double.TryParse(input.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out parsedValue)
                    && double.IsFinite(parsedValue)
                    && parsedValue > 0)
                {
                    return parsedValue;
                }

                Console.WriteLine("Invalid input. Please enter a positive number greater than 0 (use '.' for decimals).");
            }
        }

        // Reads a non-empty text string from the user (returns empty string only on EOF).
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

                string trimmedInput = input.Trim();
                if (trimmedInput.Length > 0)
                {
                    return trimmedInput;
                }

                Console.WriteLine("Invalid input. Value cannot be empty.");
            }
        }

        // Section 1: Tempo Calculator
        static void RunTempoCalculator()
        {
            bool isInSubmenu = true;

            while (isInSubmenu)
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

                int submenuChoice = ReadIntInRange("Select an option (0-3): ", 0, 3);

                switch (submenuChoice)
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
                        isInSubmenu = false;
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
            if (!double.IsFinite(inputBpm))
            {
                Console.WriteLine("Calculation cancelled: no BPM entered.");
                return;
            }

            Console.WriteLine("Select reference note value:");
            for (int i = 0; i < noteNames.Length; i++)
            {
                Console.WriteLine($"{i + 1}) {noteNames[i]}");
            }

            int noteChoice = ReadIntInRange("Reference note (1-5): ", 1, noteNames.Length);
            int selectedIndex = noteChoice - 1;
            double selectedMultiplier = noteMultipliers[selectedIndex];

            // Guard against division by zero.
            if (selectedMultiplier <= 0)
            {
                Console.WriteLine("Calculation error: invalid note multiplier.");
                return;
            }

            // Convert the input tempo to the equivalent quarter-note BPM first.
            double quarterNoteBpm = inputBpm / selectedMultiplier;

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

            // Guard against division by zero if input stream ends unexpectedly.
            if (bpm <= 0)
            {
                Console.WriteLine("Calculation cancelled: BPM must be greater than 0.");
                return;
            }

            double milliseconds = 60000.0 / bpm;

            // Guard against numeric overflow to Infinity or NaN.
            if (!double.IsFinite(milliseconds))
            {
                Console.WriteLine("Calculation error: BPM value is too small and caused an overflow.");
                return;
            }

            Console.WriteLine($"At {bpm:0.##} BPM, one beat is {milliseconds:F2} ms.");
        }

        // Calculates total beats as BPM multiplied by duration in minutes.
        static void RunTotalBeatsCalculator()
        {
            Console.WriteLine();
            Console.WriteLine("--- Total Beats Calculator ---");
            double bpm = ReadPositiveDouble("Enter BPM: ");
            if (bpm <= 0)
            {
                Console.WriteLine("Calculation cancelled: BPM must be greater than 0.");
                return;
            }

            double durationMinutes = ReadPositiveDouble("Enter duration in minutes: ");
            if (durationMinutes <= 0)
            {
                Console.WriteLine("Calculation cancelled: duration must be greater than 0.");
                return;
            }

            double totalBeats = bpm * durationMinutes;

            // Guard against numeric overflow to Infinity or NaN.
            if (!double.IsFinite(totalBeats))
            {
                Console.WriteLine("Calculation error: result is too large to display.");
                return;
            }

            Console.WriteLine($"Total beats for {durationMinutes:0.##} minute(s) at {bpm:0.##} BPM: {totalBeats:F2}");
        }

        // Section 2: Practice Session Tracker
        static void RunPracticeSessionTracker()
        {
            bool isInSubmenu = true;

            while (isInSubmenu)
            {
                Console.WriteLine();
                Console.WriteLine("------------------------------------");
                Console.WriteLine("      PRACTICE SESSION TRACKER      ");
                Console.WriteLine("------------------------------------");
                Console.WriteLine("1) Record Practice Session");
                Console.WriteLine("2) View Recorded Sessions");
                Console.WriteLine("0) Back to Main Menu");
                Console.WriteLine("------------------------------------");

                int submenuChoice = ReadIntInRange("Select an option (0-2): ", 0, 2);

                switch (submenuChoice)
                {
                    case 1:
                        RecordPracticeSession();
                        break;
                    case 2:
                        DisplayRecordedSessions();
                        break;
                    case 0:
                        isInSubmenu = false;
                        break;
                }
            }
        }

        // Records a single practice session into the parallel arrays.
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
            if (exerciseName.Length == 0)
            {
                Console.WriteLine("Recording cancelled: exercise name cannot be empty.");
                return;
            }

            double durationMinutes = ReadDoubleInRange("Enter practice duration in minutes (0.1-1440): ", 0.1, 1440);
            if (!double.IsFinite(durationMinutes) || durationMinutes <= 0)
            {
                Console.WriteLine("Recording cancelled: duration must be greater than 0.");
                return;
            }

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

            if (shortestIndex < 0 || longestIndex < 0 || !double.IsFinite(totalDuration) || !double.IsFinite(averageDuration))
            {
                Console.WriteLine("Unable to calculate statistics from the recorded data.");
                return;
            }

            Console.WriteLine($"Total recorded sessions : {sessionCount}");
            Console.WriteLine($"Total practice duration : {totalDuration:F2} minute(s)");
            Console.WriteLine($"Average session duration: {averageDuration:F2} minute(s)");
            Console.WriteLine($"Shortest session        : {sessionExercises[shortestIndex]} ({sessionDurations[shortestIndex]:0.##} minute(s))");
            Console.WriteLine($"Longest session         : {sessionExercises[longestIndex]} ({sessionDurations[longestIndex]:0.##} minute(s))");
        }

        // Calculates the total duration across recorded sessions using a loop.
        static double CalculateTotalDuration(double[] durations, int count)
        {
            if (durations == null || count <= 0)
            {
                return 0;
            }

            int safeCount = count > durations.Length ? durations.Length : count;
            double totalDuration = 0;

            for (int i = 0; i < safeCount; i++)
            {
                totalDuration += durations[i];
            }

            return totalDuration;
        }

        // Calculates the average duration across recorded sessions.
        static double CalculateAverageDuration(double[] durations, int count)
        {
            if (durations == null || count <= 0)
            {
                return 0;
            }

            int safeCount = count > durations.Length ? durations.Length : count;
            double totalDuration = CalculateTotalDuration(durations, safeCount);
            return totalDuration / safeCount;
        }

        // Finds the array index of the shortest practice session (returns -1 if empty).
        static int FindShortestSessionIndex(double[] durations, int count)
        {
            if (durations == null || count <= 0)
            {
                return -1;
            }

            int safeCount = count > durations.Length ? durations.Length : count;
            int shortestIndex = 0;

            for (int i = 1; i < safeCount; i++)
            {
                if (durations[i] < durations[shortestIndex])
                {
                    shortestIndex = i;
                }
            }

            return shortestIndex;
        }

        // Finds the array index of the longest practice session (returns -1 if empty).
        static int FindLongestSessionIndex(double[] durations, int count)
        {
            if (durations == null || count <= 0)
            {
                return -1;
            }

            int safeCount = count > durations.Length ? durations.Length : count;
            int longestIndex = 0;

            for (int i = 1; i < safeCount; i++)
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

            bool isInSubmenu = true;

            while (isInSubmenu)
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

                int rhythmChoice = ReadIntInRange("Select a rhythm (0-5): ", 0, rhythmNames.Length);

                if (rhythmChoice == 0)
                {
                    isInSubmenu = false;
                }
                else
                {
                    int selectedIndex = rhythmChoice - 1;
                    DisplayRhythmGrid(
                        rhythmNames[selectedIndex],
                        rhythmDescriptions[selectedIndex],
                        hiHatPatterns[selectedIndex],
                        snarePatterns[selectedIndex],
                        kickPatterns[selectedIndex]);
                }
            }
        }

        // Displays a single drum groove using an aligned 4/4 eighth-note text grid.
        static void DisplayRhythmGrid(string rhythmName, string description, string hiHatPattern, string snarePattern, string kickPattern)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {rhythmName} ---");
            Console.WriteLine(description);
            Console.WriteLine();
            Console.WriteLine("Count : | 1 | & | 2 | & | 3 | & | 4 | & |");
            Console.WriteLine($"Hi-Hat: {hiHatPattern}");
            Console.WriteLine($"Snare : {snarePattern}");
            Console.WriteLine($"Kick  : {kickPattern}");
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

            bool isInSubmenu = true;

            while (isInSubmenu)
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

                int rudimentChoice = ReadIntInRange("Select a rudiment (0-5): ", 0, rudimentNames.Length);

                if (rudimentChoice == 0)
                {
                    isInSubmenu = false;
                }
                else
                {
                    int selectedIndex = rudimentChoice - 1;
                    DisplayRudiment(
                        rudimentNames[selectedIndex],
                        rudimentStickings[selectedIndex],
                        rudimentExplanations[selectedIndex]);
                }
            }
        }

        // Displays a single rudiment's sticking pattern and explanation.
        static void DisplayRudiment(string rudimentName, string stickingPattern, string explanation)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {rudimentName} ---");
            Console.WriteLine($"Sticking   : {stickingPattern}");
            Console.WriteLine($"Explanation: {explanation}");
            Console.WriteLine("Legend     : R = Right hand, L = Left hand");
        }
    }
}
