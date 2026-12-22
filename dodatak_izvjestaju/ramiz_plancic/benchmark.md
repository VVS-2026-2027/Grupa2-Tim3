# ListaCekanjaRedoslijedBenchmark: sirovi rezultati (BenchmarkDotNet)

Izmjereno 22.12.2026. na računaru Ahmeda Spahića (Intel Core Ultra 7 355, laptop na bateriji). Pokretanje:

```bash
dotnet run -c Release --project HealthZone.Benchmarks -- --filter "*ListaCekanjaRedoslijedBenchmark*"
```

```
BenchmarkDotNet v0.15.2, Windows 11 (10.0.26300.10251)
Unknown processor
.NET SDK 10.0.405
  [Host]     : .NET 9.0.23 (9.0.2326.52216), X64 RyuJIT AVX2
  DefaultJob : .NET 9.0.23 (9.0.2326.52216), X64 RyuJIT AVX2
```

| Method | BrojPacijenata | Mean | Error | StdDev | Ratio | Rank | Gen0 | Gen1 | Allocated | Alloc Ratio |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 'V1 original' | 10 | 314.4 ns | 1.77 ns | 1.38 ns | 1.00 | 2 | 0.0587 | - | 368 B | 1.00 |
| 'V2 kesirani prioriteti' | 10 | 286.2 ns | 2.84 ns | 2.66 ns | 0.91 | 1 | 0.0687 | - | 432 B | 1.17 |
| 'V3 granice datuma' | 10 | 281.7 ns | 1.68 ns | 1.57 ns | 0.90 | 1 | 0.0687 | - | 432 B | 1.17 |
| 'V4 prekid petlji' | 10 | 276.4 ns | 1.42 ns | 1.26 ns | 0.88 | 1 | 0.0687 | - | 432 B | 1.17 |
| 'V5 HashSet indeks' | 10 | 289.9 ns | 0.68 ns | 0.57 ns | 0.92 | 1 | 0.1593 | - | 1000 B | 2.72 |
| 'V8 konacna (refaktoring)' | 10 | 378.6 ns | 1.29 ns | 1.15 ns | 1.20 | 3 | 0.3338 | 0.0010 | 2096 B | 5.70 |
| 'V1 original' | 100 | 24,156.9 ns | 138.97 ns | 116.05 ns | 1.00 | 6 | 0.3357 | - | 2232 B | 1.00 |
| 'V2 kesirani prioriteti' | 100 | 18,891.4 ns | 192.98 ns | 171.07 ns | 0.78 | 5 | 0.3967 | - | 2624 B | 1.18 |
| 'V3 granice datuma' | 100 | 17,870.7 ns | 83.51 ns | 74.03 ns | 0.74 | 4 | 0.3967 | - | 2624 B | 1.18 |
| 'V4 prekid petlji' | 100 | 17,283.4 ns | 66.68 ns | 62.37 ns | 0.72 | 3 | 0.3967 | - | 2624 B | 1.18 |
| 'V5 HashSet indeks' | 100 | 11,522.4 ns | 42.52 ns | 39.78 ns | 0.48 | 2 | 1.3733 | 0.0153 | 8664 B | 3.88 |
| 'V8 konacna (refaktoring)' | 100 | 3,334.4 ns | 8.87 ns | 7.86 ns | 0.14 | 1 | 2.2354 | 0.0343 | 14024 B | 6.28 |
| 'V1 original' | 500 | 1,033,798.0 ns | 6,412.64 ns | 5,998.38 ns | 1.00 | 4 | - | - | 8424 B | 1.00 |
| 'V2 kesirani prioriteti' | 500 | 458,877.2 ns | 1,900.44 ns | 1,684.69 ns | 0.44 | 3 | 1.4648 | - | 10336 B | 1.23 |
| 'V3 granice datuma' | 500 | 454,269.9 ns | 2,085.78 ns | 1,951.04 ns | 0.44 | 3 | 1.4648 | - | 10336 B | 1.23 |
| 'V4 prekid petlji' | 500 | 449,229.0 ns | 1,651.52 ns | 1,464.03 ns | 0.43 | 3 | 1.4648 | - | 10336 B | 1.23 |
| 'V5 HashSet indeks' | 500 | 300,778.9 ns | 1,294.16 ns | 1,210.55 ns | 0.29 | 2 | 6.3477 | 0.4883 | 40488 B | 4.81 |
| 'V8 konacna (refaktoring)' | 500 | 19,309.6 ns | 193.45 ns | 180.96 ns | 0.02 | 1 | 10.4370 | 0.7324 | 65560 B | 7.78 |
