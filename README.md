# int vs long arithmetic in C# – reproducibility package

Student research project, Architecture of Computers, Vistula University 2026/27.

## Files
- `Program.cs`, `IntVsLongBenchmark.csproj` – the benchmark (.NET 10, console app)
- `results_seed12345.csv` – raw timings of the run reported in the paper (type, passes, repetition, milliseconds)
- `analyze.py` – computes means, standard deviations, ratios and draws `figure1.png`
- `figure1.png` – Figure 1 of the paper

## How to run
1. Install the .NET SDK (version 10, or change `TargetFramework` in the .csproj to your version).
2. Build in **Release** and run **without the debugger**: in Visual Studio choose Release, then Ctrl+F5; or in a terminal run `dotnet run -c Release`. Plug the computer in and close other programs. The run takes roughly 10 minutes.
3. The program writes `results_seed12345.csv`.
4. `pip install matplotlib`, then `python analyze.py results_seed12345.csv` prints the table values and saves `figure1.png`.

## What the program does
For each workload (1,000 ... 16,000 passes) and each of 5 repetitions it times `acc = acc*31 + a[i]` over 1,000,000 elements with `int` and with `long` (run order alternates between repetitions). The results are printed so the compiler cannot remove the loops, and cross-checked: the low 32 bits of the `long` result must equal the `int` result, otherwise the program stops.

## Limitations
One machine, one runtime, one operation mix. `int[]` is 4 MB and `long[]` is 8 MB, so memory footprint differs between the two conditions. A second run with a different seed was planned but could not be completed (see the paper, Section 4.2).
