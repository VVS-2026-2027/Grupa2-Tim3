using System.Globalization;
using System.Xml.Linq;
using HealthZone.Models;
using HealthZone.Services;

namespace HealthZone.Tests;

// ═══════════════════════════════════════════════════════════════════════════
// Projekat 2 – Irhad Breščić: WHITE-BOX testovi za ZauzetostMjeseca.JeMjesecZauzet
// (logika izdvojena iz TerminController.GetMjesecZauzet).
// Numeracija čvorova (1–16) odgovara kontrolnom grafu u izvještaju IrhadBresic.md.
// Podaci: TestData/xml/ZauzetostMjeseca_whitebox.xml (svaki scenarij ima id i opis).
// ═══════════════════════════════════════════════════════════════════════════
public static class ZauzetostMjesecaPodaci
{
    private const string Fajl = "ZauzetostMjeseca_whitebox.xml";

    public static IEnumerable<XElement> SviScenariji() => XmlLoader.Ucitaj(Fajl, "scenarij");

    // Validni: (id, termini, doktorId, godina, mjesec, očekivano)
    public static IEnumerable<object?[]> Validni(string grupa) =>
        SviScenariji().Where(x => (string)x.Attribute("grupa")! == grupa).Select(x => new object?[]
        {
            (string)x.Attribute("id")!, NapraviTermine(x), DoktorId(x),
            (int)x.Element("godina")!, (int)x.Element("mjesec")!, (bool)x.Element("ocekivano")!
        });

    // Izuzeci: (id, termini ili null, doktorId, godina, mjesec, poruka)
    public static IEnumerable<object?[]> Izuzeci(string grupa) =>
        SviScenariji().Where(x => (string)x.Attribute("grupa")! == grupa).Select(x => new object?[]
        {
            (string)x.Attribute("id")!, NapraviTermine(x), DoktorId(x),
            (int)x.Element("godina")!, (int)x.Element("mjesec")!, (string)x.Element("ocekivanaPoruka")!
        });

    public static string? DoktorId(XElement x)
    {
        var e = x.Element("doktorId")!;
        return (bool?)e.Attribute("null") == true ? null : e.Value;
    }

    // Grupa termina: isti broj termina u svakom od navedenih dana.
    // dani: "radni" | "vikend" | "svi" | "radniBez:k" (radni bez prvih k) | "a-b" | "d1,d2,..."
    public static IEnumerable<Termin>? NapraviTermine(XElement scenarij)
    {
        var termini = scenarij.Element("termini")!;
        if ((bool?)termini.Attribute("null") == true)
            return null;

        var lista = termini.Elements("grupa").SelectMany(NapraviGrupu).ToList();
        // iterator="true": lista se predaje kao lijeni IEnumerable (nije ICollection)
        return (bool?)termini.Attribute("iterator") == true ? lista.Select(t => t) : lista;
    }

    private static IEnumerable<Termin> NapraviGrupu(XElement g)
    {
        int godina = (int)g.Attribute("godina")!, mjesec = (int)g.Attribute("mjesec")!;
        int termina = (int)g.Attribute("termina")!, sat = (int)g.Attribute("sat")!;
        var status = Enum.Parse<Status>((string)g.Attribute("status")!);
        var doktor = (string)g.Attribute("doktor")!;

        return Dani((string)g.Attribute("dani")!, godina, mjesec)
            .SelectMany(dan => Enumerable.Range(0, termina).Select(i => new Termin
            {
                TerminId = dan * 100 + i,
                Datum = new DateTime(godina, mjesec, dan, sat, 0, 0),
                Vrijeme = new TimeOnly(8 + i % 8, 0),
                Status = status,
                DoktorID = doktor,
                PacijentID = "P" + i
            }));
    }

    private static IEnumerable<int> Dani(string spec, int godina, int mjesec)
    {
        var sviDani = Enumerable.Range(1, DateTime.DaysInMonth(godina, mjesec));
        bool radni(int d) => new DateTime(godina, mjesec, d).DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday);
        return spec switch
        {
            "radni" => sviDani.Where(radni),
            "vikend" => sviDani.Where(d => !radni(d)),
            "svi" => sviDani,
            _ when spec.StartsWith("radniBez:") => sviDani.Where(radni).Skip(int.Parse(spec[9..], CultureInfo.InvariantCulture)),
            _ when spec.Contains('-') => Enumerable.Range(int.Parse(spec.Split('-')[0]), int.Parse(spec.Split('-')[1]) - int.Parse(spec.Split('-')[0]) + 1),
            _ => spec.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)
        };
    }

    public static IEnumerable<object?[]> IskaziValidni() => Validni("NI");
    public static IEnumerable<object?[]> IskaziIzuzeci() => Izuzeci("NI-IZ");
    public static IEnumerable<object?[]> Grane() => Validni("GR");
    public static IEnumerable<object?[]> GraneIzuzeci() => Izuzeci("GR-IZ");
    public static IEnumerable<object?[]> UsloviMjesec() => Validni("UV-MJ");
    public static IEnumerable<object?[]> UsloviMjesecIzuzeci() => Izuzeci("UV-MJ-IZ");
    public static IEnumerable<object?[]> UsloviFilter() => Validni("UV-FILTER");
    public static IEnumerable<object?[]> UsloviSlotovi() => Validni("UV-SLOT");
    public static IEnumerable<object?[]> PetljaDani() => Validni("PE-DANI");
    public static IEnumerable<object?[]> PetljaTermini() => Validni("PE-TERMINI");
    public static IEnumerable<object?[]> TokPodataka() => Validni("TP");
    public static IEnumerable<object?[]> TokPodatakaIzuzeci() => Izuzeci("TP-IZ");
    public static IEnumerable<object?[]> Putevi() => Validni("PU");
    public static IEnumerable<object?[]> PuteviIzuzeci() => Izuzeci("PU-IZ");
}

[TestClass]
public class ZauzetostMjesecaWhiteBoxTests
{
    [ClassInitialize]
    public static void ClassInit(TestContext context)
    {
        Assert.IsTrue(Directory.Exists(Path.Combine(AppContext.BaseDirectory, "TestData")),
            "Folder TestData nije kopiran u output.");
    }

    // ── 1. POKRIVENOST ISKAZA ────────────────────────────────────────────────

    // White-box: POKRIVENOST ISKAZA. NI-01 izvršava sve iskaze validnog toka (petlja kroz dane,
    // brojanje radnih dana, LINQ brojanje, return), NI-02 iskaz "return false" (čvor 2).
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.IskaziValidni), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Iskazi"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Irhad Brescic")]
    [Priority(1)]
    public void JeMjesecZauzet_SviIskazi_VracaOcekivano(string id, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, id);
    }

    // White-box: POKRIVENOST ISKAZA. NI-03 i NI-04: oba throw iskaza (čvorovi 4 i 7).
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.IskaziIzuzeci), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Iskazi"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_ThrowIskazi_BacaException(string id, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // ── 2. POKRIVENOST GRANA ─────────────────────────────────────────────────

    // White-box: POKRIVENOST GRANA. GR-01: odluka "doktorId prazan" (čvor 1) = true sa null;
    // GR-02: ista odluka = false i validan mjesec koji NIJE zauzet.
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.Grane), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Grane"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_OdlukaDoktorId_VracaOcekivano(string id, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, id);
    }

    // White-box: POKRIVENOST GRANA. GR-03 (čvor 3 = true) i GR-04 (čvor 5 = true): grane sa izuzetkom.
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.GraneIzuzeci), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Grane"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_TrueGranaSaIzuzetkom_BacaException(string id, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // ── 3. POKRIVENOST USLOVA i MC/DC ────────────────────────────────────────

    // White-box: MC/DC za "mjesec < 1 (C1) || mjesec > 12 (C2)". UV-01 i UV-02: C1 = F, C2 = F
    // (granice 1 i 12) – bazni slučaj.
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.UsloviMjesec), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Uslovi"), TestCategory("MCDC")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_MjesecNaGranici_RacunaZauzetost(string id, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, id);
    }

    // White-box: MC/DC za mjesec. UV-03: C1 = T (0); UV-04: C1 = F, C2 = T (13).
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.UsloviMjesecIzuzeci), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Uslovi"), TestCategory("MCDC"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_MjesecIzvanOpsega_BacaException(string id, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // White-box: MC/DC za uslov filtera u Where lambdi
    // "DoktorID == doktorId (C1) && Year == godina (C2) && Month == mjesec (C3) && Status != Otkazan (C4)".
    // UV-05: svi tačni → true; UV-06..UV-09: tačno jedan uslov netačan → false (N + 1 = 5 testova).
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.UsloviFilter), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Uslovi"), TestCategory("MCDC")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_JedanUslovFilteraNetacan_TerminSeNeBroji(string id, IEnumerable<Termin>? termini,
        string? doktorId, int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, id);
    }

    // White-box: POKRIVENOST USLOVA za "g.Count() >= ukupnoSlotova" i "zauzeti >= radniDani":
    // UV-10/UV-11 6 i 8 termina po danu, UV-12 radniDani − 1 popunjenih, UV-13 popunjena subota
    // nadoknađuje radni dan (vikend dani se broje u zauzete – nalaz opisan u izvještaju).
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.UsloviSlotovi), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Uslovi"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_GranicaSlotovaIDana_VracaOcekivano(string id, IEnumerable<Termin>? termini,
        string? doktorId, int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, id);
    }

    // ── 4. POKRIVENOST PETLJI ────────────────────────────────────────────────

    // White-box: POKRIVENOST PETLJI – for kroz dane (čvor 9). Broj prolaza određuje kalendar, pa
    // 0/1/2 prolaza nisu mogući: testirani su minimum n = 28, 29, 30 i maksimum n = 31 (PE-01..PE-05).
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.PetljaDani), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Petlje"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_RazlicitBrojDanaUMjesecu_IspravnoBrojiRadneDane(string id, IEnumerable<Termin>? termini,
        string? doktorId, int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, id);
    }

    // White-box: POKRIVENOST PETLJI – implicitna petlja kroz termine (Where/GroupBy/Count, čvor 14):
    // 0 termina, 1 termin, mnogo termina (PE-06..PE-08).
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.PetljaTermini), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Petlje"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_RazlicitBrojTermina_VracaOcekivano(string id, IEnumerable<Termin>? termini,
        string? doktorId, int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, id);
    }

    // ── 5. TOK PODATAKA ──────────────────────────────────────────────────────

    // White-box: TOK PODATAKA. TP-01: radniDaniUMjesecu def(=0) → def(++) → use(return);
    // TP-02: zauzetiDaniCount def → use(return) kad nijedan dan nije popunjen.
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.TokPodataka), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("TokPodataka"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_DuPutevi_VracaOcekivano(string id, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, id);
    }

    // White-box: TOK PODATAKA. TP-03: parametar mjesec se koristi u validaciji, a nevalidna
    // vrijednost nikad ne stigne do upotrebe u new DateTime(...).
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.TokPodatakaIzuzeci), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("TokPodataka"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Irhad Brescic")]
    public void JeMjesecZauzet_NevalidanMjesecNeStizeDoDatuma_BacaException(string id, IEnumerable<Termin>? termini,
        string? doktorId, int godina, int mjesec, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // ── 6. BAZNI PUTEVI (V(G) = 8) ───────────────────────────────────────────

    // White-box: POKRIVENOST PUTEVA. PU-01 i PU-05..PU-08: bazni putevi bez izuzetka. Putevi P5–P8
    // prolaze iste grane, ali sa različitim brojem radnih dana / subota / nedjelja, pa su linearno
    // nezavisni (rang = 8).
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.Putevi), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Putevi"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Irhad Brescic")]
    [Priority(1)]
    public void JeMjesecZauzet_BazniPut_VracaOcekivano(string id, IEnumerable<Termin>? termini, string? doktorId,
        int godina, int mjesec, bool ocekivano)
    {
        // Act
        var rezultat = ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec);

        // Assert
        Assert.AreEqual(ocekivano, rezultat, id);
    }

    // White-box: POKRIVENOST PUTEVA. PU-02..PU-04: bazni putevi koji završavaju izuzetkom.
    [TestMethod]
    [DynamicData(nameof(ZauzetostMjesecaPodaci.PuteviIzuzeci), typeof(ZauzetostMjesecaPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Putevi"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Irhad Brescic")]
    [Priority(1)]
    public void JeMjesecZauzet_BazniPutSaIzuzetkom_BacaException(string id, IEnumerable<Termin>? termini,
        string? doktorId, int godina, int mjesec, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => ZauzetostMjeseca.JeMjesecZauzet(termini!, doktorId!, godina, mjesec));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }
}
