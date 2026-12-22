using HealthZone.Models;
using HealthZone.Services;

namespace HealthZone.Tests;

// ═══════════════════════════════════════════════════════════════════════════
// Regresija: svi scenariji (uključujući grupu RG) nad svim verzijama V1–V8.
// ═══════════════════════════════════════════════════════════════════════════
public static class ZauzetostMjesecaTuningPodaci
{
    private static readonly (string Naziv, Func<IEnumerable<Termin>, string, int, int, bool> Poziv)[] Verzije =
    {
        ("V1 original", ZauzetostMjeseca.JeMjesecZauzet),
        ("V2 radni dani formulom", ZauzetostMjeseca.JeMjesecZauzet2),
        ("V3 niz brojaca", ZauzetostMjeseca.JeMjesecZauzet3),
        ("V4 granice mjeseca", ZauzetostMjeseca.JeMjesecZauzet4),
        ("V5 rani izlaz", ZauzetostMjeseca.JeMjesecZauzet5),
        ("V6 refaktoring 1", ZauzetostMjeseca.JeMjesecZauzet6),
        ("V7 refaktoring 2", ZauzetostMjeseca.JeMjesecZauzet7),
        ("V8 refaktoring 3", ZauzetostMjeseca.JeMjesecZauzet8)
    };

    public static IEnumerable<object?[]> SveVerzijeValidni() =>
        from v in Verzije
        from x in ZauzetostMjesecaPodaci.SviScenariji()
        where x.Element("ocekivano") != null
        select new object?[]
        {
            v.Naziv, (string)x.Attribute("id")!, v.Poziv, ZauzetostMjesecaPodaci.NapraviTermine(x),
            ZauzetostMjesecaPodaci.DoktorId(x), (int)x.Element("godina")!, (int)x.Element("mjesec")!,
            (bool)x.Element("ocekivano")!
        };

    public static IEnumerable<object?[]> SveVerzijeIzuzeci() =>
        from v in Verzije
        from x in ZauzetostMjesecaPodaci.SviScenariji()
        where x.Element("ocekivanaPoruka") != null
        select new object?[]
        {
            v.Naziv, (string)x.Attribute("id")!, v.Poziv, ZauzetostMjesecaPodaci.NapraviTermine(x),
            ZauzetostMjesecaPodaci.DoktorId(x), (int)x.Element("godina")!, (int)x.Element("mjesec")!,
            (string)x.Element("ocekivanaPoruka")!
        };
}

[TestClass]
public class ZauzetostMjesecaTuningRegresijaTests
{
    // Regresija: svaka verzija za svaki validan scenarij vraća isto kao original.
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaTuningPodaci.SveVerzijeValidni), typeof(ZauzetostMjesecaTuningPodaci), DynamicDataSourceType.Method)]
    [TestCategory("Regresija"), TestCategory("CodeTuning")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzetVerzija_ValidanScenarij_VracaIstoKaoOriginal(string verzija, string id,
        Func<IEnumerable<Termin>, string, int, int, bool> poziv, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = poziv(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, $"{verzija} / {id}");
    }

    // Regresija: svaka verzija baca isti izuzetak sa istom porukom.
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaTuningPodaci.SveVerzijeIzuzeci), typeof(ZauzetostMjesecaTuningPodaci), DynamicDataSourceType.Method)]
    [TestCategory("Regresija"), TestCategory("CodeTuning"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzetVerzija_NevalidanScenarij_BacaIstiIzuzetak(string verzija, string id,
        Func<IEnumerable<Termin>, string, int, int, bool> poziv, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(() => poziv(termini!, doktorId!, godina, mjesec));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, $"{verzija} / {id}");
    }
}
