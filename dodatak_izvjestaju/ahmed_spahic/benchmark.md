# ProcjenaCekanjaBenchmark: sirovi rezultati (BenchmarkDotNet)

Izmjereno 22.12.2026. na mom računaru (Intel Core Ultra 7 355, laptop na bateriji). Pokretanje:

```bash
dotnet run -c Release --project HealthZone.Benchmarks -- --filter "*ProcjenaCekanjaBenchmark*"
```

```
BenchmarkDotNet v0.15.2, Windows 11 (10.0.26300.10251)
Unknown processor
.NET SDK 10.0.405
  [Host]     : .NET 9.0.23 (9.0.2326.52216), X64 RyuJIT AVX2
  DefaultJob : .NET 9.0.23 (9.0.2326.52216), X64 RyuJIT AVX2
```

| Method | BrojPacijenata | Mean | Error | StdDev | Median | Ratio | RatioSD | Rank | Gen0 | Gen1 | Allocated | Alloc Ratio |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 'V1 original' | 10 | 151.90 ns | 2.837 ns | 2.654 ns | 151.76 ns | 1.00 | 0.02 | 3 | 0.1311 | - | 824 B | 1.00 |
| 'V2 prekid petlje' | 10 | 170.54 ns | 15.036 ns | 44.334 ns | 142.64 ns | 1.12 | 0.29 | 3 | 0.1311 | - | 824 B | 1.00 |
| 'V3 rad izvan petlje' | 10 | 149.43 ns | 2.896 ns | 3.766 ns | 148.68 ns | 0.98 | 0.03 | 3 | 0.1376 | - | 864 B | 1.05 |
| 'V4 redukcija jacine' | 10 | 146.37 ns | 0.769 ns | 0.681 ns | 146.52 ns | 0.96 | 0.02 | 3 | 0.1376 | - | 864 B | 1.05 |
| 'V5 bez sortiranja' | 10 | 26.58 ns | 0.537 ns | 0.679 ns | 26.55 ns | 0.18 | 0.01 | 1 | 0.0063 | - | 40 B | 0.05 |
| 'V8 refaktorisana' | 10 | 35.54 ns | 0.700 ns | 1.004 ns | 35.43 ns | 0.23 | 0.01 | 2 | 0.0063 | - | 40 B | 0.05 |
| 'V1 original' | 100 | 2,012.95 ns | 39.516 ns | 51.382 ns | 2,002.80 ns | 1.00 | 0.04 | 3 | 0.5875 | - | 3704 B | 1.00 |
| 'V2 prekid petlje' | 100 | 1,949.53 ns | 37.906 ns | 49.288 ns | 1,950.32 ns | 0.97 | 0.03 | 3 | 0.5894 | 0.0019 | 3704 B | 1.00 |
| 'V3 rad izvan petlje' | 100 | 1,906.53 ns | 21.706 ns | 19.242 ns | 1,902.66 ns | 0.95 | 0.03 | 3 | 0.5951 | 0.0019 | 3744 B | 1.01 |
| 'V4 redukcija jacine' | 100 | 1,891.62 ns | 13.277 ns | 12.419 ns | 1,892.07 ns | 0.94 | 0.02 | 3 | 0.5951 | 0.0019 | 3744 B | 1.01 |
| 'V5 bez sortiranja' | 100 | 248.37 ns | 1.539 ns | 1.439 ns | 248.64 ns | 0.12 | 0.00 | 1 | 0.0062 | - | 40 B | 0.01 |
| 'V8 refaktorisana' | 100 | 267.25 ns | 0.893 ns | 0.835 ns | 267.09 ns | 0.13 | 0.00 | 2 | 0.0062 | - | 40 B | 0.01 |
| 'V1 original' | 1000 | 28,387.60 ns | 476.011 ns | 445.261 ns | 28,254.46 ns | 1.00 | 0.02 | 3 | 5.1575 | 0.4578 | 32504 B | 1.000 |
| 'V2 prekid petlje' | 1000 | 28,039.30 ns | 551.633 ns | 566.486 ns | 28,006.72 ns | 0.99 | 0.02 | 3 | 5.1575 | 0.4578 | 32504 B | 1.000 |
| 'V3 rad izvan petlje' | 1000 | 27,354.56 ns | 485.978 ns | 430.807 ns | 27,405.80 ns | 0.96 | 0.02 | 3 | 5.1575 | - | 32544 B | 1.001 |
| 'V4 redukcija jacine' | 1000 | 27,403.35 ns | 539.858 ns | 600.051 ns | 27,288.62 ns | 0.97 | 0.03 | 3 | 5.1575 | 0.0305 | 32544 B | 1.001 |
| 'V5 bez sortiranja' | 1000 | 2,833.85 ns | 40.783 ns | 43.637 ns | 2,820.67 ns | 0.10 | 0.00 | 1 | 0.0038 | - | 40 B | 0.001 |
| 'V8 refaktorisana' | 1000 | 3,446.60 ns | 9.191 ns | 8.598 ns | 3,447.03 ns | 0.12 | 0.00 | 2 | 0.0038 | - | 40 B | 0.001 |
