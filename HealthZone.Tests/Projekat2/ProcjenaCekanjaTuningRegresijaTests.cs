using HealthZone.Models;
using HealthZone.Services;

namespace HealthZone.Tests;

// ═══════════════════════════════════════════════════════════════════════════
// Projekat 2 – Ahmed Spahić: REGRESIJA za code tuning i refaktoring.
// Code tuning i refaktoring ne smiju mijenjati ponašanje, pa se SVI white-box scenariji
// (plus rubni scenariji grupe RG) izvršavaju nad svakom verzijom metode i porede sa istim
// očekivanim vrijednostima.
// ═══════════════════════════════════════════════════════════════════════════
public static class ProcjenaCekanjaTuningPodaci
{
    private delegate int Verzija(ProcjenaCekanjaService s, IList<KorisnikNaListi> lista, string korisnikId,
        int trajanje, int minuta);

    private static readonly (string Naziv, Verzija Poziv)[] Verzije =
    {
        ("V1 original", (s, l, k, t, m) => s.IzracunajMinuteCekanja(l, k, t, m)),
        ("V2 prekid petlje", (s, l, k, t, m) => s.IzracunajMinuteCekanja2(l, k, t, m)),
        ("V3 rad izvan petlje", (s, l, k, t, m) => s.IzracunajMinuteCekanja3(l, k, t, m)),
        ("V4 redukcija jacine", (s, l, k, t, m) => s.IzracunajMinuteCekanja4(l, k, t, m)),
        ("V5 bez sortiranja", (s, l, k, t, m) => s.IzracunajMinuteCekanja5(l, k, t, m)),
        ("V6 refaktoring 1", (s, l, k, t, m) => s.IzracunajMinuteCekanja6(l, k, t, m)),
        ("V7 refaktoring 2", (s, l, k, t, m) => s.IzracunajMinuteCekanja7(l, k, t, m)),
        ("V8 refaktoring 3", (s, l, k, t, m) => s.IzracunajMinuteCekanja8(l, k, t, m)),
    };

    // Kombinacija svaka verzija × svaki scenarij (validni: očekivane minute; izuzeci: poruka).
    public static IEnumerable<object?[]> SveVerzijeValidni() =>
        from v in Verzije
        from x in ProcjenaCekanjaWhiteBoxPodaci.SviScenariji()
        where x.Element("ocekivaneMinute") != null
        select new object?[]
        {
            v.Naziv, (string)x.Attribute("id")!, v.Poziv, ProcjenaCekanjaWhiteBoxPodaci.NapraviListu(x),
            (string)x.Element("korisnikId")!, (int)x.Element("trajanjePregledaMin")!,
            (int)x.Element("minutaRadnogDana")!, (int)x.Element("ocekivaneMinute")!
        };

    public static IEnumerable<object?[]> SveVerzijeIzuzeci() =>
        from v in Verzije
        from x in ProcjenaCekanjaWhiteBoxPodaci.SviScenariji()
        where x.Element("ocekivanaPoruka") != null
        select new object?[]
        {
            v.Naziv, (string)x.Attribute("id")!, v.Poziv, ProcjenaCekanjaWhiteBoxPodaci.NapraviListu(x),
            (string)x.Element("korisnikId")!, (int)x.Element("trajanjePregledaMin")!,
            (int)x.Element("minutaRadnogDana")!, (string)x.Element("ocekivanaPoruka")!
        };

    public static int Pozovi(object poziv, ProcjenaCekanjaService s, IList<KorisnikNaListi> lista,
        string korisnikId, int trajanje, int minuta)
        => ((Verzija)poziv)(s, lista, korisnikId, trajanje, minuta);
}

[TestClass]
public class ProcjenaCekanjaTuningRegresijaTests
{
    private ProcjenaCekanjaService _servis = null!;

    [TestInitialize]
    public void Setup() => _servis = new ProcjenaCekanjaService();

    // Regresija: svaka tuning/refaktoring verzija za svaki validni white-box scenarij
    // vraća isto čekanje kao originalna metoda.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaTuningPodaci.SveVerzijeValidni), typeof(ProcjenaCekanjaTuningPodaci), DynamicDataSourceType.Method)]
    [TestCategory("Regresija"), TestCategory("CodeTuning"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanjaVerzija_ValidanScenarij_VracaIstoKaoOriginal(string verzija, string id,
        object poziv, List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minuta, int ocekivaneMinute)
    {
        // Act
        var rezultat = ProcjenaCekanjaTuningPodaci.Pozovi(poziv, _servis, lista, korisnikId, trajanje, minuta);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, $"{verzija} / {id}");
    }

    // Regresija: svaka verzija baca isti izuzetak sa istom porukom za nevalidne scenarije.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaTuningPodaci.SveVerzijeIzuzeci), typeof(ProcjenaCekanjaTuningPodaci), DynamicDataSourceType.Method)]
    [TestCategory("Regresija"), TestCategory("CodeTuning"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanjaVerzija_NevalidanScenarij_BacaIstiIzuzetak(string verzija, string id,
        object poziv, List<KorisnikNaListi>? lista, string korisnikId, int trajanje, int minuta, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => ProcjenaCekanjaTuningPodaci.Pozovi(poziv, _servis, lista!, korisnikId, trajanje, minuta));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, $"{verzija} / {id}");
    }
}
