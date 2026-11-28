// int vs long arithmetic benchmark.  Run:  dotnet run -c Release [seed]
// Output: results_seed<seed>.csv  (columns: type,passes,rep,ms)
using System.Diagnostics;
using System.Globalization;
using System.Text;

const int N = 1_000_000;                                  // array length
int[] passCounts = { 1_000, 2_000, 4_000, 8_000, 16_000 }; // workloads 
const int Reps = 5;                                                  // repetitions per type per workload
int seed = args.Length > 0 ? int.Parse(args[0]) : 12345;  // use a different seed for the sensitivity check

// Same values in both arrays (only the element width differs)
var rng = new Random(seed);
int[] aInt = new int[N];
long[] aLong = new long[N];
for (int i = 0; i < N; i++) { aInt[i] = rng.Next(0, 1000); aLong[i] = aInt[i]; }

static int RunInt(int[] a, int passes)
{
    int acc = 0;
    for (int p = 0; p < passes; p++)
        for (int i = 0; i < a.Length; i++)
            acc = unchecked(acc * 31 + a[i]);             // one multiplication + one addition
    return acc;
}

static long RunLong(long[] a, int passes)
{
    long acc = 0;
    for (int p = 0; p < passes; p++)
        for (int i = 0; i < a.Length; i++)
            acc = unchecked(acc * 31 + a[i]);
    return acc;
}

// Warm-up (discarded)
Console.WriteLine($"Warm-up: {RunInt(aInt, 50)} {RunLong(aLong, 50)}");

var csv = new StringBuilder("type,passes,rep,ms\n");
foreach (int passes in passCounts)
{
    for (int rep = 1; rep <= Reps; rep++)
    {
        int ri = 0; long rl = 0; double msInt, msLong;
        // Alternate which type runs first, so drift (heat, background load) does not favour one type
        if (rep % 2 == 1)
        {
            (ri, msInt) = Time(() => RunInt(aInt, passes));
            (rl, msLong) = Time(() => RunLong(aLong, passes));
        }
        else
        {
            (rl, msLong) = Time(() => RunLong(aLong, passes));
            (ri, msInt) = Time(() => RunInt(aInt, passes));
        }

        // Cross-check: integer + and * wrap modulo 2^32, so the low 32 bits of the long
        // result must equal the int result. If not, the two loops did different work.
        if (unchecked((int)rl) != ri)
            throw new Exception($"Cross-check failed at passes={passes}, rep={rep}");

        csv.AppendLine(string.Create(CultureInfo.InvariantCulture, $"int,{passes},{rep},{msInt:F3}"));
        csv.AppendLine(string.Create(CultureInfo.InvariantCulture, $"long,{passes},{rep},{msLong:F3}"));
        // Printing the results stops the compiler removing the loops
        Console.WriteLine($"passes={passes} rep={rep}  int={msInt:F1} ms  long={msLong:F1} ms  (checksums {ri}, {rl})");
    }
}
File.WriteAllText($"results_seed{seed}.csv", csv.ToString());
Console.WriteLine($"Saved {Path.GetFullPath($"results_seed{seed}.csv")}");

static (T, double) Time<T>(Func<T> f)
{
    var sw = Stopwatch.StartNew();
    T r = f();
    sw.Stop();
    return (r, sw.Elapsed.TotalMilliseconds);
}
