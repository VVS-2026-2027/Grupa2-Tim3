using BenchmarkDotNet.Attributes;
using HealthZone.Models;
using HealthZone.Services;

namespace HealthZone.Benchmarks;

// ═══════════════════════════════════════════════════════════════════════════
// Projekat 2 – Ramiz Plančić: mjerenje code tuning-a metode IzracunajRedoslijed.
// Ulaz: lista čekanja sa N unosa (≈ 5 % duplikata), datumi prijave unutar 45 dana prije
// "sada" (pa starenje radi), sva tri prioriteta. Fiksni seed. [MemoryDiagnoser] daje alokacije.
// ═══════════════════════════════════════════════════════════════════════════
[MemoryDiagnoser]
[RankColumn]
public class ListaCekanjaRedoslijedBenchmark
{
    private static readonly DateTime Sada = new(2026, 12, 15, 12, 0, 0);
    private List<KorisnikNaListi> _lista = null!;

    [Params(10, 100, 500)]
    public int BrojPacijenata;

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(42);
        var prioriteti = new[] { Prioritet.Nizak, Prioritet.Srednji, Prioritet.Visok };
        _lista = new List<KorisnikNaListi>(BrojPacijenata);
        for (int i = 0; i < BrojPacijenata; i++)
        {
            var id = random.Next(20) == 0 && i > 0 ? "P" + random.Next(i) : "P" + i;
            _lista.Add(new KorisnikNaListi
            {
                KorisnikNaListiID = i + 1,
                ListaID = 1,
                KorisnikID = id,
                Datum = Sada.AddMinutes(-random.Next(60 * 24 * 45)),
                Korisnik = new Korisnik { Id = id, Ime = id, Prezime = id, Prioritet = prioriteti[random.Next(3)] }
            });
        }
    }

    [Benchmark(Baseline = true, Description = "V1 original")]
    public int V1() => KorisnikNaListiService.IzracunajRedoslijed(_lista, Sada).Count;

    [Benchmark(Description = "V2 kesirani prioriteti")]
    public int V2() => KorisnikNaListiService.IzracunajRedoslijed2(_lista, Sada).Count;

    [Benchmark(Description = "V3 granice datuma")]
    public int V3() => KorisnikNaListiService.IzracunajRedoslijed3(_lista, Sada).Count;

    [Benchmark(Description = "V4 prekid petlji")]
    public int V4() => KorisnikNaListiService.IzracunajRedoslijed4(_lista, Sada).Count;

    [Benchmark(Description = "V5 HashSet indeks")]
    public int V5() => KorisnikNaListiService.IzracunajRedoslijed5(_lista, Sada).Count;

    [Benchmark(Description = "V8 konacna (refaktoring)")]
    public int V8() => KorisnikNaListiService.IzracunajRedoslijed8(_lista, Sada).Count;
}
