using System.Globalization;
using System.Xml.Linq;
using HealthZone.Models;
using HealthZone.Services;

namespace HealthZone.Tests;

// ═══════════════════════════════════════════════════════════════════════════
// Projekat 2 – Ramiz Plančić: WHITE-BOX testovi za KorisnikNaListiService.IzracunajRedoslijed.
// Numeracija čvorova (1–35) odgovara kontrolnom grafu u izvještaju RamizPlancic.md.
// Podaci: TestData/xml/ListaCekanjaRedoslijed_whitebox.xml (svaki scenarij ima id i opis).
// ═══════════════════════════════════════════════════════════════════════════
public static class ListaCekanjaRedoslijedPodaci
{
    private const string Fajl = "ListaCekanjaRedoslijed_whitebox.xml";

    public static IEnumerable<XElement> SviScenariji() => XmlLoader.Ucitaj(Fajl, "scenarij");

    // Trenutak "sada" je fiksan (atribut korijena), da bi testovi bili deterministički.
    public static DateTime Sada() => DateTime.Parse(
        (string)XmlLoader.Ucitaj(Fajl, "scenariji").Single().Attribute("sada")!, CultureInfo.InvariantCulture);

    // Validni: (id, lista, sada, očekivani KorisnikNaListiID-evi po redu)
    public static IEnumerable<object?[]> Validni(string grupa) =>
        SviScenariji().Where(x => (string)x.Attribute("grupa")! == grupa).Select(x => new object?[]
        {
            (string)x.Attribute("id")!, Lista(x), Sada(), Redoslijed((string)x.Element("ocekivano")!)
        });

    // Izuzeci: (id, lista, sada, poruka)
    public static IEnumerable<object?[]> Izuzeci(string grupa) =>
        SviScenariji().Where(x => (string)x.Attribute("grupa")! == grupa).Select(x => new object?[]
        {
            (string)x.Attribute("id")!, Lista(x), Sada(), (string)x.Element("ocekivanaPoruka")!
        });

    public static int[] Redoslijed(string tekst) =>
        tekst.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();

    // <k id korisnik prioritet="Nizak|Srednji|Visok|null|bezKorisnika" prije="d.hh:mm" /> ili <k null="true" />
    public static IList<KorisnikNaListi>? Lista(XElement scenarij)
    {
        var e = scenarij.Element("lista")!;
        if ((bool?)e.Attribute("null") == true)
            return null;

        var sada = Sada();
        return e.Elements("k").Select(k => (bool?)k.Attribute("null") == true ? null! : NapraviUnos(k, sada)).ToList();
    }

    private static KorisnikNaListi NapraviUnos(XElement k, DateTime sada)
    {
        var korisnikId = (string?)k.Attribute("korisnik");
        var prioritet = (string)k.Attribute("prioritet")!;
        return new KorisnikNaListi
        {
            KorisnikNaListiID = (int)k.Attribute("id")!,
            KorisnikID = korisnikId!,
            ListaID = 1,
            Datum = sada - TimeSpan.Parse((string)k.Attribute("prije")!, CultureInfo.InvariantCulture),
            // SecurityStamp i ConcurrencyStamp su fiksni jer ih IdentityUser inače puni nasumičnim Guid-om, a
            // Test Explorer scenarije sa promjenjivim podacima ne može povezati sa rezultatom ("Not Run").
            Korisnik = prioritet == "bezKorisnika" ? null : new Korisnik
            {
                Id = korisnikId ?? "bez-id",
                Ime = "Ime",
                Prezime = "Prezime",
                Prioritet = prioritet == "null" ? null : Enum.Parse<Prioritet>(prioritet),
                SecurityStamp = "stamp",
                ConcurrencyStamp = "stamp"
            }
        };
    }

    public static IEnumerable<object?[]> IskaziValidni() => Validni("NI");
    public static IEnumerable<object?[]> Grane() => Validni("GR");
    public static IEnumerable<object?[]> UsloviZamjena() => Validni("UV-ZAMJENA");
    public static IEnumerable<object?[]> UsloviStarenje() => Validni("UV-STARENJE");
    public static IEnumerable<object?[]> PetljaDuplikati() => Validni("PE-DUPLIKATI");
    public static IEnumerable<object?[]> PetljaSortiranje() => Validni("PE-SORT");
    public static IEnumerable<object?[]> TokPodataka() => Validni("TP");
    public static IEnumerable<object?[]> Putevi() => Validni("PU");
    public static IEnumerable<object?[]> IskaziIzuzeci() => Izuzeci("NI-IZ");
    public static IEnumerable<object?[]> TokPodatakaIzuzeci() => Izuzeci("TP-IZ");
    public static IEnumerable<object?[]> PuteviIzuzeci() => Izuzeci("PU-IZ");
}

[TestClass]
public class ListaCekanjaRedoslijedWhiteBoxTests
{
    private static int[] Ids(List<KorisnikNaListi> red) => red.Select(k => k.KorisnikNaListiID).ToArray();

    // White-box: POKRIVENOST ISKAZA (statement coverage). TC-01 (7 unosa) izvršava sve iskaze
    // validnog toka: continue za null (čvor 5), duplikat = true (9), Add (11), starenje +2 i +1
    // (17, 19, 23, 25), ograničenje na Visok za a i za b (21, 27) i zamjenu (31).
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.IskaziValidni), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Iskazi"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(1)]
    public void IzracunajRedoslijed_SviIskazi_VracaOcekivaniRedoslijed(string id, IList<KorisnikNaListi>? lista, DateTime sada, int[] ocekivaniRedoslijed)
    {
        // Act
        var red = KorisnikNaListiService.IzracunajRedoslijed(lista!, sada);

        // Assert
        CollectionAssert.AreEqual(ocekivaniRedoslijed, Ids(red), id);
    }

    // White-box: POKRIVENOST GRANA (branch coverage). TC-03: prazna lista; TC-04: jedan pacijent
    // (petlje sortiranja bez prolaza); TC-05: bez zamjene; TC-06: sa zamjenom; TC-07: odbačen
    // duplikat. Zajedno sa TC-01 i TC-02 pokrivena je svaka od 51 grane grafa.
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.Grane), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Grane"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(1)]
    public void IzracunajRedoslijed_Grana_VracaOcekivaniRedoslijed(string id, IList<KorisnikNaListi>? lista, DateTime sada, int[] ocekivaniRedoslijed)
    {
        // Act
        var red = KorisnikNaListiService.IzracunajRedoslijed(lista!, sada);

        // Assert
        CollectionAssert.AreEqual(ocekivaniRedoslijed, Ids(red), id);
    }

    // White-box: POKRIVENOST USLOVA i MC/DC za uslov zamjene "pB > pA (C1) || (pB == pA (C2) &&
    // b.Datum < a.Datum (C3))" (čvorovi 28–30). N + 1 = 4 testa: TC-08 C1 = T; TC-09 C1 = F, C2 =
    // T, C3 = T; TC-10 C1 = F, C2 = T, C3 = F; TC-11 C1 = F, C2 = F. Uticaj C1 pokazuje par
    // TC-08/TC-11, C2 par TC-09/TC-11, a C3 par TC-09/TC-10.
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.UsloviZamjena), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Uslovi"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(1)]
    public void IzracunajRedoslijed_UslovZamjeneMcdc_VracaOcekivaniRedoslijed(string id, IList<KorisnikNaListi>? lista, DateTime sada, int[] ocekivaniRedoslijed)
    {
        // Act
        var red = KorisnikNaListiService.IzracunajRedoslijed(lista!, sada);

        // Assert
        CollectionAssert.AreEqual(ocekivaniRedoslijed, Ids(red), id);
    }

    // White-box: POKRIVENOST USLOVA (granične vrijednosti) za starenje dana > 14 i dana > 30.
    // TC-12: tačno 14 dana; TC-13: 14 dana i 1 min; TC-14: 13 dana i 23:59; TC-15: tačno 30 dana;
    // TC-16: 30 dana i 1 min; TC-17 i TC-18: ograničenje na Visok; TC-19: pacijent bez korisnika i
    // pacijent bez prioriteta (Nizak).
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.UsloviStarenje), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Granice"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(1)]
    public void IzracunajRedoslijed_GranicaStarenja_VracaOcekivaniRedoslijed(string id, IList<KorisnikNaListi>? lista, DateTime sada, int[] ocekivaniRedoslijed)
    {
        // Act
        var red = KorisnikNaListiService.IzracunajRedoslijed(lista!, sada);

        // Assert
        CollectionAssert.AreEqual(ocekivaniRedoslijed, Ids(red), id);
    }

    // White-box: POKRIVENOST PETLJI (loop coverage), ugniježđene petlje: unutrašnja foreach petlja
    // koja traži duplikate (čvor 7) sa 0 (TC-20), 1 (TC-21), 2 (TC-22) i do 11 prolaza (TC-23).
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.PetljaDuplikati), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Petlje"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(2)]
    public void IzracunajRedoslijed_PetljaDuplikata_VracaOcekivaniRedoslijed(string id, IList<KorisnikNaListi>? lista, DateTime sada, int[] ocekivaniRedoslijed)
    {
        // Act
        var red = KorisnikNaListiService.IzracunajRedoslijed(lista!, sada);

        // Assert
        CollectionAssert.AreEqual(ocekivaniRedoslijed, Ids(red), id);
    }

    // White-box: POKRIVENOST PETLJI – ugniježđene, zavisne petlje bubble sort-a (čvorovi 13 i 15, j
    // < n − 1 − i). TC-24: n = 2 (po jedan prolaz); TC-25: n = 3 obrnuto (najviše zamjena); TC-26:
    // n = 3 već sortirano (0 zamjena); TC-27: n = 15. Petlje bez prolaza (n = 0 i n = 1) pokrivaju
    // TC-03 i TC-04.
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.PetljaSortiranje), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Petlje"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(2)]
    public void IzracunajRedoslijed_PetljaSortiranja_VracaOcekivaniRedoslijed(string id, IList<KorisnikNaListi>? lista, DateTime sada, int[] ocekivaniRedoslijed)
    {
        // Act
        var red = KorisnikNaListiService.IzracunajRedoslijed(lista!, sada);

        // Assert
        CollectionAssert.AreEqual(ocekivaniRedoslijed, Ids(red), id);
    }

    // White-box: TOK PODATAKA (data flow, DU putanje). TC-28: duplikat def(false, čvor 6) → use(10)
    // i def(true, 9) → use(10); TC-29: prioritetA def(16) → use(28) bez redefinicije, prioritetB
    // def(22) → def(+= 2, 23) → def(= Visok, 27) → use(28).
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.TokPodataka), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("TokPodataka"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(2)]
    public void IzracunajRedoslijed_DuPar_VracaOcekivaniRedoslijed(string id, IList<KorisnikNaListi>? lista, DateTime sada, int[] ocekivaniRedoslijed)
    {
        // Act
        var red = KorisnikNaListiService.IzracunajRedoslijed(lista!, sada);

        // Assert
        CollectionAssert.AreEqual(ocekivaniRedoslijed, Ids(red), id);
    }

    // White-box: POKRIVENOST PUTEVA (path coverage). TC-32..TC-47: bazni putevi P2–P17. V(G) = 18,
    // ali je izvodljivo samo 17 linearno nezavisnih puteva: grana 8 → 9 (duplikat = true) i grana
    // 10 → 4 (odbacivanje) se uvijek izvrše isti broj puta, jer lista jedinstvenih nikad ne sadrži
    // istog pacijenta dva puta.
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.Putevi), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Putevi"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(1)]
    public void IzracunajRedoslijed_BazniPut_VracaOcekivaniRedoslijed(string id, IList<KorisnikNaListi>? lista, DateTime sada, int[] ocekivaniRedoslijed)
    {
        // Act
        var red = KorisnikNaListiService.IzracunajRedoslijed(lista!, sada);

        // Assert
        CollectionAssert.AreEqual(ocekivaniRedoslijed, Ids(red), id);
    }

    // White-box: POKRIVENOST ISKAZA. TC-02: throw iskaz (čvor 2).
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.IskaziIzuzeci), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Iskazi"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(1)]
    public void IzracunajRedoslijed_ThrowIskaz_BacaException(string id, IList<KorisnikNaListi>? lista, DateTime sada, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(() => KorisnikNaListiService.IzracunajRedoslijed(lista!, sada));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // White-box: TOK PODATAKA. TC-30: lista def(null) → use(provjera, čvor 1); nevalidna vrijednost
    // ne stiže do upotrebe u foreach petlji (čvor 4).
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.TokPodatakaIzuzeci), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("TokPodataka"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(2)]
    public void IzracunajRedoslijed_DuParNullLista_BacaException(string id, IList<KorisnikNaListi>? lista, DateTime sada, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(() => KorisnikNaListiService.IzracunajRedoslijed(lista!, sada));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // White-box: POKRIVENOST PUTEVA. TC-31: bazni put P1 (1-2-35), lista je null.
    [TestMethod]
    [DynamicData(nameof(ListaCekanjaRedoslijedPodaci.PuteviIzuzeci), typeof(ListaCekanjaRedoslijedPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Putevi"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ramiz Plancic")]
    [Priority(1)]
    public void IzracunajRedoslijed_BazniPutSaIzuzetkom_BacaException(string id, IList<KorisnikNaListi>? lista, DateTime sada, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(() => KorisnikNaListiService.IzracunajRedoslijed(lista!, sada));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }
}
