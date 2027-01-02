# Drum Practice Assistant

**Course:** MCMP113 – Introduction to Basic Algorithms and Programming  
**Student Number:** 26MY37006  
**Framework:** C# Console Application (.NET 10)  
**Repository:** https://github.com/can-michael/MCMP113-Final-26MY37006

## Purpose

Drum Practice Assistant is an interactive C# console application designed to support daily drum practice. It combines tempo conversion tools, in-memory practice session logging, basic session statistics, a 4/4 drum groove library, and a sticking rudiment library in a single beginner-friendly program built with standard C# constructs (loops, arrays, methods, `switch`, `if/else`, and `TryParse`) without LINQ, custom classes, or external packages.

## Complete Menu Tree

```text
DRUM PRACTICE ASSISTANT (Main Menu)
├── 1) Tempo Calculator
│   ├── 1) Tempo Subdivision Converter
│   ├── 2) BPM to Milliseconds
│   ├── 3) Total Beats Calculator
│   └── 0) Back to Main Menu
├── 2) Practice Session Tracker
│   ├── 1) Record Practice Session
│   ├── 2) View Recorded Sessions
│   └── 0) Back to Main Menu
├── 3) Practice Statistics
├── 4) Basic Rhythm Library
│   ├── 1) Basic Rock Beat
│   ├── 2) Double-Kick Rock Groove
│   ├── 3) Four-on-the-Floor Groove
│   ├── 4) Syncopated Pop Groove
│   ├── 5) Half-Time Groove
│   └── 0) Back to Main Menu
├── 5) Rudiment Library
│   ├── 1) Single Stroke Roll
│   ├── 2) Double Stroke Roll
│   ├── 3) Paradiddle
│   ├── 4) Double Paradiddle
│   ├── 5) Triple Paradiddle
│   └── 0) Back to Main Menu
└── 0) Exit
```

## Features

1. **Tempo Calculator**
   - **Tempo Subdivision Converter:** Accepts a BPM value between `10` and `200` and a reference note value (Half note, Quarter note, Eighth note, Eighth-note triplet, or Sixteenth note), then calculates and displays equivalent tempos for all five subdivisions.
   - **BPM to Milliseconds:** Converts a positive BPM value into milliseconds per beat using `60000 / BPM`.
   - **Total Beats Calculator:** Calculates total beats played as `BPM * duration (in minutes)`.
2. **Practice Session Tracker**
   - Records an exercise name and practice duration (`0.1` to `1440` minutes).
   - Lists all recorded sessions in order.
   - Safely handles empty records, invalid inputs, and full storage capacity.
3. **Practice Statistics**
   - Processes recorded session arrays with loops and helper methods to display total sessions, total practice duration, average session duration, shortest session, and longest session.
   - Handles empty data safely without crashing.
4. **Basic Rhythm Library**
   - Displays five 4/4 drum grooves (`Basic Rock Beat`, `Double-Kick Rock Groove`, `Four-on-the-Floor Groove`, `Syncopated Pop Groove`, `Half-Time Groove`) with short descriptions and aligned Hi-Hat, Snare, and Kick text grids.
5. **Rudiment Library**
   - Displays five standard drum rudiments (`Single Stroke Roll`, `Double Stroke Roll`, `Paradiddle`, `Double Paradiddle`, `Triple Paradiddle`) with their `R`/`L` sticking patterns and short explanations.
6. **Input Validation & Reliability**
   - Uses `int.TryParse` and `double.TryParse` with `CultureInfo.InvariantCulture` (`NumberStyles.Float` / `NumberStyles.Integer`), rejecting non-numeric text, comma decimals, `NaN`, `Infinity`, `-Infinity`, out-of-range values, and empty inputs.
   - Guards against division by zero, numeric overflow, empty/out-of-bounds arrays, and unexpected EOF on standard input.

## Data Storage Note

Practice sessions are stored **in memory** using fixed-capacity parallel arrays (`MaxSessions = 50`). Recorded sessions are available across the Practice Session Tracker and Practice Statistics while the application is running, and they are cleared when the program exits.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/) (pinned in `global.json` to `10.0.405`; project targets `net10.0` with `Nullable` disabled and `InvariantGlobalization` enabled).

## How to Clone and Run

```bash
git clone https://github.com/can-michael/MCMP113-Final-26MY37006.git
cd MCMP113-Final-26MY37006
dotnet build
dotnet run
```

## AI Usage Disclosure

AI assistance (Antigravity / Gemini) was used during development for code generation, input-validation hardening, testing, and documentation under the course constraints. Every prompt and its corresponding changes and tests are recorded transparently in the `prompts/` directory:

- `prompts/P01.json` — Main menu, input validation helpers, `.NET 10` project settings, Tempo Calculator submenu, and Practice Session Tracker.
- `prompts/P02.json` — Practice Statistics, Basic Rhythm Library, and Rudiment Library.
- `prompts/P03.json` — Input validation and reliability audit, edge-case fixes, and `README.md` documentation.
