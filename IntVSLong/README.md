# int vs long arithmetic in C# – reproducibility package

Student research project, Architecture of Computers, Vistula University 2026/27.
Paper: "Does long Arithmetic Run Slower Than int in C#? A Controlled Measurement Study".

## Files
All project files are in the `IntVSLong` folder.
- `Program.cs`, `IntVSLong.csproj` – the benchmark (.NET 10 console app)
- `results_seed12345.csv` – raw timings of the run reported in the paper (columns: type, passes, repetition, milliseconds)
- `analyze.py` – computes means, standard deviations, ratios and medians from the CSV, and draws Figure 1 (`figure1.png`)

## How to run
1. Install the .NET SDK (version 10, or change `TargetFramework` in the .csproj to your installed version).
2. Build in **Release** and run **without the debugger**: in Visual Studio choose Release, then press Ctrl+F5; or in a terminal run `dotnet run -c Release`. Plug the computer in and close other programs. The run takes roughly 10 minutes.
3. The program writes `results_seed12345.csv` (the path is printed at the end of the run).
4. To reproduce Table 2 and Figure 1 of the paper: `pip install matplotlib`, then `python analyze.py results_seed12345.csv`.

## What the program does
For each workload (1,000, 2,000, 4,000, 8,000 and 16,000 passes) and each of 5 repetitions it times the loop `acc = acc*31 + a[i]` over 1,000,000 elements, once with `int` and once with `long` (the run order alternates between repetitions). A 50-pass warm-up is discarded. The results are printed so the compiler cannot remove the loops, and cross-checked: the low 32 bits of the `long` result must equal the `int` result, otherwise the program stops.

## Limitations
One machine, one runtime, one operation mix. `int[]` is 4 MB and `long[]` is 8 MB, so memory footprint differs between the two conditions. A planned sensitivity check, repeating the largest workload (16,000 passes) with a different random array, could not be completed (see the paper, Section 4.2); all reported data come from one run with seed 12345
