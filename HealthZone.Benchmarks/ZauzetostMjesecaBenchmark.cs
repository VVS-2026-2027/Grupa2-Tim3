using BenchmarkDotNet.Attributes;
using HealthZone.Models;
using HealthZone.Services;

namespace HealthZone.Benchmarks;

// ═══════════════════════════════════════════════════════════════════════════
// Projekat 2 – Irhad Breščić: mjerenje code tuning-a metode JeMjesecZauzet.
// Ulaz: termini za 5 doktora kroz 3 mjeseca, BrojTerminaPoDanu termina po radnom danu
// (5 = mjesec nije zauzet, 7 = zauzet). Traženi doktor je D1, mjesec april 2026.
// Fiksni seed, pa svako pokretanje mjeri isti ulaz. [MemoryDiagnoser] daje alociranu memoriju.
// ═══════════════════════════════════════════════════════════════════════════
[MemoryDiagnoser]
[RankColumn]
public class ZauzetostMjesecaBenchmark
{
    private const int Godina = 2026;
    private const int Mjesec = 4;
    private List<Termin> _termini = null!;

    [Params(5, 7)]
    public int BrojTerminaPoDanu;

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(42);
        _termini = new List<Termin>();
        int id = 1;
        for (int m = 3; m <= 5; m++)
            for (int dan = 1; dan <= DateTime.DaysInMonth(Godina, m); dan++)
            {
                var datum = new DateTime(Godina, m, dan, 8, 0, 0);
                if (datum.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                    continue;
                for (int d = 1; d <= 5; d++)
                    for (int i = 0; i < BrojTerminaPoDanu; i++)
                        _termini.Add(new Termin
                        {
                            TerminId = id++,
                            Datum = datum.AddHours(i),
                            Vrijeme = new TimeOnly(8 + i, 0),
                            DoktorID = "D" + d,
                            PacijentID = "P" + random.Next(1000),
                            Status = random.Next(20) == 0 && d != 1 ? Status.Otkazan : Status.Potvrdjen
                        });
            }
    }

    [Benchmark(Baseline = true, Description = "V1 original")]
    public bool V1() => ZauzetostMjeseca.JeMjesecZauzet(_termini, "D1", Godina, Mjesec);

    [Benchmark(Description = "V2 radni dani formulom")]
    public bool V2() => ZauzetostMjeseca.JeMjesecZauzet2(_termini, "D1", Godina, Mjesec);

    [Benchmark(Description = "V3 niz brojaca")]
    public bool V3() => ZauzetostMjeseca.JeMjesecZauzet3(_termini, "D1", Godina, Mjesec);

    [Benchmark(Description = "V4 granice mjeseca")]
    public bool V4() => ZauzetostMjeseca.JeMjesecZauzet4(_termini, "D1", Godina, Mjesec);

    [Benchmark(Description = "V5 rani izlaz")]
    public bool V5() => ZauzetostMjeseca.JeMjesecZauzet5(_termini, "D1", Godina, Mjesec);

    [Benchmark(Description = "V8 konacna (refaktoring)")]
    public bool V8() => ZauzetostMjeseca.JeMjesecZauzet8(_termini, "D1", Godina, Mjesec);
}
