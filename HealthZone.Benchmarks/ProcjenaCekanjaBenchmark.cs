using BenchmarkDotNet.Attributes;
using HealthZone.Models;
using HealthZone.Services;

namespace HealthZone.Benchmarks;

// ═══════════════════════════════════════════════════════════════════════════
// Projekat 2 – Ahmed Spahić: mjerenje code tuning-a metode IzracunajMinuteCekanja.
//
// BenchmarkDotNet svaku metodu pokreće VELIKI broj puta (warmup + desetine iteracija sa po
// hiljadama/milionima poziva), računa srednje vrijeme po pozivu, standardnu devijaciju i –
// zbog [MemoryDiagnoser] – alociranu memoriju po pozivu (kolona "Allocated").
//
// Ulaz: lista čekanja sa N pacijenata (N = 10, 100, 1000), fiksni seed da bi svako
// pokretanje mjerilo isti ulaz. Traženi pacijent je u sredini liste.
// ═══════════════════════════════════════════════════════════════════════════
[MemoryDiagnoser]
[RankColumn]
public class ProcjenaCekanjaBenchmark
{
    private const int TrajanjePregledaMin = 20;
    private const int MinutaRadnogDana = 120;   // 10:00

    private readonly ProcjenaCekanjaService _servis = new();
    private List<KorisnikNaListi> _lista = null!;
    private string _trazeniId = null!;

    [Params(10, 100, 1000)]
    public int BrojPacijenata;

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(42);
        var pocetak = new DateTime(2026, 12, 1, 8, 0, 0);
        _lista = new List<KorisnikNaListi>(BrojPacijenata);

        for (int i = 0; i < BrojPacijenata; i++)
        {
            // Raspodjela prioriteta: 20 % Visok, 40 % Srednji, 40 % Nizak.
            int r = random.Next(100);
            var prioritet = r < 20 ? Prioritet.Visok : r < 60 ? Prioritet.Srednji : Prioritet.Nizak;
            var id = $"P{i}";
            _lista.Add(new KorisnikNaListi
            {
                KorisnikNaListiID = i + 1,
                ListaID = 1,
                KorisnikID = id,
                Datum = pocetak.AddMinutes(random.Next(60 * 24 * 14)),
                Korisnik = new Korisnik { Id = id, Ime = id, Prezime = id, Prioritet = prioritet }
            });
        }

        _trazeniId = _lista[BrojPacijenata / 2].KorisnikID;
    }

    [Benchmark(Baseline = true, Description = "V1 original")]
    public int V1() => _servis.IzracunajMinuteCekanja(_lista, _trazeniId, TrajanjePregledaMin, MinutaRadnogDana);

    [Benchmark(Description = "V2 prekid petlje")]
    public int V2() => _servis.IzracunajMinuteCekanja2(_lista, _trazeniId, TrajanjePregledaMin, MinutaRadnogDana);

    [Benchmark(Description = "V3 rad izvan petlje")]
    public int V3() => _servis.IzracunajMinuteCekanja3(_lista, _trazeniId, TrajanjePregledaMin, MinutaRadnogDana);

    [Benchmark(Description = "V4 redukcija jacine")]
    public int V4() => _servis.IzracunajMinuteCekanja4(_lista, _trazeniId, TrajanjePregledaMin, MinutaRadnogDana);

    [Benchmark(Description = "V5 bez sortiranja")]
    public int V5() => _servis.IzracunajMinuteCekanja5(_lista, _trazeniId, TrajanjePregledaMin, MinutaRadnogDana);

    [Benchmark(Description = "V8 refaktorisana")]
    public int V8() => _servis.IzracunajMinuteCekanja8(_lista, _trazeniId, TrajanjePregledaMin, MinutaRadnogDana);
}
