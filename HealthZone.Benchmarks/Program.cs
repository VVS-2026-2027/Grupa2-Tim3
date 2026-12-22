using BenchmarkDotNet.Running;

// Pokretanje svih benchmarka:   dotnet run -c Release --project HealthZone.Benchmarks -- --filter *
// Brže (bez posebnog procesa):  ... -- --filter * --inProcess
BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
