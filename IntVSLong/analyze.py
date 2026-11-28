"""Turns results_seed<seed>.csv into Table 2 numbers and Figure 1.
Usage: python analyze.py results_seed12345.csv     (needs matplotlib: pip install matplotlib)"""
import csv, sys, statistics as st, math
from collections import defaultdict

data = defaultdict(list)
with open(sys.argv[1]) as f:
    for r in csv.DictReader(f):
        data[(r["type"], int(r["passes"]))].append(float(r["ms"]))
passes = sorted({p for _, p in data})

print(f"{'Passes':>8} {'int mean':>10} {'int sd':>8} {'long mean':>10} {'long sd':>8} {'ratio':>7} {'diff ms':>9} {'combined sd':>12} {'diff>sd?':>9} {'median ratio':>13}")
rows = []
for p in passes:
    i, l = data[("int", p)], data[("long", p)]
    mi, ml, si, sl = st.mean(i), st.mean(l), st.stdev(i), st.stdev(l)
    comb = math.sqrt(si**2 + sl**2)
    rows.append((p, mi, si, ml, sl))
    print(f"{p:>8} {mi:>10.1f} {si:>8.1f} {ml:>10.1f} {sl:>8.1f} {ml/mi:>7.3f} {ml-mi:>9.1f} {comb:>12.1f} {str(abs(ml-mi)>comb):>9} {st.median(l)/st.median(i):>13.3f}")

ratios = [ml/mi for _, mi, _, ml, _ in rows]
print(f"\nRatio range: {min(ratios):.3f} - {max(ratios):.3f}, mean {st.mean(ratios):.3f}")
print("Doubling factors (should be about 2.0 if time is linear in passes):")
for k in range(1, len(rows)):
    print(f"  {rows[k][0]:>6}/{rows[k-1][0]:<6} int {rows[k][1]/rows[k-1][1]:.2f}   long {rows[k][3]/rows[k-1][3]:.2f}")

import matplotlib; matplotlib.use("Agg")
import matplotlib.pyplot as plt
x = [r[0] for r in rows]
plt.figure(figsize=(6, 4))
plt.errorbar(x, [r[1] for r in rows], yerr=[r[2] for r in rows], marker="o", capsize=3, label="int")
plt.errorbar(x, [r[3] for r in rows], yerr=[r[4] for r in rows], marker="s", capsize=3, label="long")
plt.xlabel("Number of passes over the array"); plt.ylabel("Mean time (ms)")
plt.title("Mean time vs workload (error bars: 1 SD, n = 5)"); plt.legend(); plt.grid(alpha=.3)
plt.tight_layout(); plt.savefig("figure1.png", dpi=200)
print("Saved figure1.png")