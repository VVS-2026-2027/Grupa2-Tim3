using HealthZone.Models;
using HealthZone.Services;

namespace HealthZone.Tests;

// ═══════════════════════════════════════════════════════════════════════════
// Projekat 2 – Ramiz Plančić: REGRESIJA za code tuning i refaktoring.
// Code tuning i refaktoring ne smiju mijenjati ponašanje, pa se SVI white-box scenariji
// (plus rubni scenariji grupe RG) izvršavaju nad svakom verzijom metode i porede sa istim
// očekivanim vrijednostima.
// ═══════════════════════════════════════════════════════════════════════════
public static class ListaCekanjaRedoslijedTuningPodaci
{
    private static readonly (string Naziv, Func<IList<KorisnikNaListi>, DateTime, List<KorisnikNaListi>> Poziv)[] Verzije =
    {
        ("V1 original", KorisnikNaListiService.IzracunajRedoslijed),
        ("V2 kesirani prioriteti", KorisnikNaListiService.IzracunajRedoslijed2),
        ("V3 granice datuma", KorisnikNaListiService.IzracunajRedoslijed3),
        ("V4 prekid petlji", KorisnikNaListiService.IzracunajRedoslijed4),
        ("V5 HashSet indeks", KorisnikNaListiService.IzracunajRedoslijed5),
        ("V6 refaktoring 1", KorisnikNaListiService.IzracunajRedoslijed6),
        ("V7 refaktoring 2", KorisnikNaListiService.IzracunajRedoslijed7),
        ("V8 refaktoring 3", KorisnikNaListiService.IzracunajRedoslijed8),
    };

    public static IEnumerable<object?[]> SveVerzijeValidni() =>
        from v in Verzije
        from x in ListaCekanjaRedoslijedPodaci.SviScenariji()
        where x.Element("ocekivano") != null
        select new object?[]
        {
            v.Naziv, (string)x.Attribute("id")!, v.Poziv, ListaCekanjaRedoslijedPodaci.Lista(x),
            ListaCekanjaRedoslijedPodaci.Sada(), ListaCekanjaRedoslijedPodaci.Redoslijed((string)x.Element("ocekivano")!)
        };

    public static IEnumerable<object?[]> SveVerzijeIzuzeci() =>
        from v in Verzije
        from x in ListaCekanjaRedoslijedPodaci.SviScenariji()
        where x.Element("ocekivanaPoruka") != null
        select new object?[]
        {
            v.Naziv, (string)x.Attribute("id")!, v.Poziv, ListaCekanjaRedoslijedPodaci.Lista(x),
            ListaCekanjaRedoslijedPodaci.Sada(), (string)x.Element("ocekivanaPoruka")!
        };
}

[TestClass]
public class ListaCekanjaRedoslijedTuningRegresijaTests
{
    // Regresija: svaka verzija za svaki validan scenarij vraća isti redoslijed kao original.
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedTuningPodaci.SveVerzijeValidni), typeof(ListaCekanjaRedoslijedTuningPodaci), DynamicDataSourceType.Method)]
    [TestCategory("Regresija"), TestCategory("CodeTuning")]
    [TestProperty("Autor", "Ramiz Plancic")]
    public void IzracunajRedoslijedVerzija_ValidanScenarij_VracaIstiRedoslijedKaoOriginal(string verzija, string id,
        Func<IList<KorisnikNaListi>, DateTime, List<KorisnikNaListi>> poziv, IList<KorisnikNaListi>? lista,
        DateTime sada, int[] ocekivaniRedoslijed)
    {
        // Act
        var red = poziv(lista!, sada);

        // Assert
        CollectionAssert.AreEqual(ocekivaniRedoslijed, red.Select(k => k.KorisnikNaListiID).ToArray(), $"{verzija} / {id}");
    }

    // Regresija: svaka verzija baca isti izuzetak sa istom porukom.
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedTuningPodaci.SveVerzijeIzuzeci), typeof(ListaCekanjaRedoslijedTuningPodaci), DynamicDataSourceType.Method)]
    [TestCategory("Regresija"), TestCategory("CodeTuning"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ramiz Plancic")]
    public void IzracunajRedoslijedVerzija_NevalidanScenarij_BacaIstiIzuzetak(string verzija, string id,
        Func<IList<KorisnikNaListi>, DateTime, List<KorisnikNaListi>> poziv, IList<KorisnikNaListi>? lista,
        DateTime sada, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(() => poziv(lista!, sada));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, $"{verzija} / {id}");
    }
}
