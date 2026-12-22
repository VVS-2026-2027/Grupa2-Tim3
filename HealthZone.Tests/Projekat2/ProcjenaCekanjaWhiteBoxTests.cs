using System.Xml.Linq;
using HealthZone.Models;
using HealthZone.Services;

namespace HealthZone.Tests;

// ═══════════════════════════════════════════════════════════════════════════
// Projekat 2 – Ahmed Spahić: WHITE-BOX testovi za proširenu metodu
// ProcjenaCekanjaService.IzracunajMinuteCekanja(IList<KorisnikNaListi>, string, int, int)
//
// Numeracija čvorova (1–25) odgovara kontrolnom grafu u izvještaju AhmedSpahic.md.
// Svi ulazi i očekivanja su u TestData/xml/ProcjenaCekanjaService_whitebox.xml;
// svaki scenarij ima id (npr. TC-10) i opis slučaja koji pokriva.
// ═══════════════════════════════════════════════════════════════════════════

// ─── Izvori podataka ────────────────────────────────────────────────────────
public static class ProcjenaCekanjaWhiteBoxPodaci
{
    private const string Fajl = "ProcjenaCekanjaService_whitebox.xml";

    // Validni scenariji: (id, lista, korisnikId, trajanje, minutaRadnogDana, očekivane minute)
    public static IEnumerable<object[]> Validni(string grupa) =>
        Scenariji(grupa).Select(x => new object[]
        {
            (string)x.Attribute("id")!, NapraviListu(x), (string)x.Element("korisnikId")!,
            (int)x.Element("trajanjePregledaMin")!, (int)x.Element("minutaRadnogDana")!,
            (int)x.Element("ocekivaneMinute")!
        });

    // Scenariji sa izuzetkom: (id, lista ili null, korisnikId, trajanje, minutaRadnogDana, poruka)
    public static IEnumerable<object?[]> Izuzeci(string grupa) =>
        Scenariji(grupa).Select(x => new object?[]
        {
            (string)x.Attribute("id")!, NapraviListu(x), (string)x.Element("korisnikId")!,
            (int)x.Element("trajanjePregledaMin")!, (int)x.Element("minutaRadnogDana")!,
            (string)x.Element("ocekivanaPoruka")!
        });

    // Svi scenariji iz fajla (koristi i regresijski test code tuning verzija).
    public static IEnumerable<XElement> SviScenariji() => XmlLoader.Ucitaj(Fajl, "scenarij");

    private static IEnumerable<XElement> Scenariji(string grupa) =>
        SviScenariji().Where(x => (string)x.Attribute("grupa")! == grupa);

    // Fiksno vrijeme umjesto DateTime.Now: podaci moraju biti isti pri svakom učitavanju, inače
    // Test Explorer ne može povezati scenarij sa rezultatom i ostavlja ga kao "Not Run".
    private static readonly DateTime Sada = new(2026, 12, 21, 8, 0, 0);

    // Gradi listu čekanja. prioritet="bezKorisnika" → Korisnik = null (navigacija nije učitana),
    // prioritet="bezPrioriteta" → Korisnik postoji, ali Prioritet = null.
    public static List<KorisnikNaListi>? NapraviListu(XElement scenarij)
    {
        var pacijenti = scenarij.Element("pacijenti")!;
        if ((bool?)pacijenti.Attribute("null") == true)
            return null;

        return pacijenti.Elements("pacijent")
            .Select((p, i) => new KorisnikNaListi
            {
                KorisnikNaListiID = i + 1,
                ListaID = 1,
                KorisnikID = (string)p.Attribute("korisnikId")!,
                Datum = Sada.AddHours(-(int)p.Attribute("prijavaPrijeSati")!),
                Korisnik = NapraviKorisnika((string)p.Attribute("korisnikId")!, (string)p.Attribute("prioritet")!)
            })
            .ToList();
    }

    // SecurityStamp i ConcurrencyStamp su postavljeni jer ih IdentityUser inače puni nasumičnim Guid-om.
    private static Korisnik? NapraviKorisnika(string id, string prioritet) =>
        prioritet == "bezKorisnika" ? null : new Korisnik
        {
            Id = id, Ime = id, Prezime = id,
            Prioritet = prioritet == "bezPrioriteta" ? null : Enum.Parse<Prioritet>(prioritet),
            SecurityStamp = id, ConcurrencyStamp = id
        };

    // Grupe scenarija po white-box tehnici (DynamicData traži metodu bez parametara).
    public static IEnumerable<object[]> IskaziValidni() => Validni("NI");
    public static IEnumerable<object?[]> IskaziIzuzeci() => Izuzeci("NI-IZ");
    public static IEnumerable<object[]> GraneSwitch() => Validni("GR-SWITCH");
    public static IEnumerable<object[]> GranePauza() => Validni("GR-PAUZA");
    public static IEnumerable<object[]> GranePacijentIza() => Validni("GR-IZA");
    public static IEnumerable<object[]> GraneWhile() => Validni("GR-WHILE");
    public static IEnumerable<object?[]> GraneIzuzeci() => Izuzeci("GR-IZ");
    public static IEnumerable<object[]> UsloviRadnoVrijemeValidni() => Validni("UV-RV");
    public static IEnumerable<object?[]> UsloviRadnoVrijemeIzuzeci() => Izuzeci("UV-RV-IZ");
    public static IEnumerable<object[]> UsloviNullPrioritet() => Validni("UV-NULL");
    public static IEnumerable<object[]> PetljaForeach() => Validni("PE-FOR");
    public static IEnumerable<object?[]> PetljaForeachNulaProlaza() => Izuzeci("PE-FOR-0");
    public static IEnumerable<object[]> PetljaWhile() => Validni("PE-WHILE");
    public static IEnumerable<object[]> TokPodatakaMinuteRada() => Validni("TP-MR");
    public static IEnumerable<object?[]> TokPodatakaPronadjen() => Izuzeci("TP-PR");
    public static IEnumerable<object[]> PuteviValidni() => Validni("PU");
    public static IEnumerable<object?[]> PuteviIzuzeci() => Izuzeci("PU-IZ");
}

// ─── Testovi ────────────────────────────────────────────────────────────────
[TestClass]
public class ProcjenaCekanjaWhiteBoxTests
{
    private ProcjenaCekanjaService _servis = null!;

    [ClassInitialize]
    public static void ClassInit(TestContext context)
    {
        Assert.IsTrue(Directory.Exists(Path.Combine(AppContext.BaseDirectory, "TestData")),
            "Folder TestData nije kopiran u output.");
    }

    [TestInitialize]
    public void Setup() => _servis = new ProcjenaCekanjaService();

    [TestCleanup]
    public void Cleanup() => _servis = null!;

    // ── 1. POKRIVENOST ISKAZA (statement coverage) ───────────────────────────

    // White-box: POKRIVENOST ISKAZA. Slučaj TC-01: jedan scenarij izvršava SVE iskaze
    // validnog toka – sva tri case-a switch-a, dodavanje pauze, pacijent iza traženog
    // i tijelo while petlje (prelazak na sljedeći dan).
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.IskaziValidni), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Iskazi"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    [Priority(1)]
    public void IzracunajMinuteCekanja_SviIskaziValidnogToka_VracaUkupnoCekanje(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // White-box: POKRIVENOST ISKAZA. Slučajevi TC-02..TC-05: svaki od četiri throw iskaza
    // (čvorovi 2, 4, 7 i 20) izvršen je po jednom.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.IskaziIzuzeci), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Iskazi"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_SviThrowIskazi_BacaException(string id,
        List<KorisnikNaListi>? lista, string korisnikId, int trajanje, int minutaRadnogDana, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => _servis.IzracunajMinuteCekanja(lista!, korisnikId, trajanje, minutaRadnogDana));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // ── 2. POKRIVENOST GRANA / ODLUKA (branch/decision coverage) ─────────────

    // White-box: POKRIVENOST GRANA. Slučajevi TC-06..TC-08: switch (čvor 13) – svaka od tri
    // grane: case Visok (14), case Srednji (15) i default (16).
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.GraneSwitch), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Grane"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_SwitchPoPrioritetuPacijentaIspred_VracaTrajanjeTogPrioriteta(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // White-box: POKRIVENOST GRANA. Slučajevi TC-09 (false) i TC-10 (true): odluka
    // "obavljeniPregledi % 4 == 0" (čvor 17) – pauza se ne dodaje / dodaje.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.GranePauza), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Grane"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_OdlukaOPauzi_DodajePauzuSamoNakonCetvrtogPregleda(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // White-box: POKRIVENOST GRANA. Slučaj TC-11: odluke "p.KorisnikID == korisnikId" (čvor 10)
    // = false i "!pronadjen" (čvor 12) = false za pacijenta koji je IZA traženog.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.GranePacijentIza), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Grane"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_PacijentIzaTrazenog_NeUlaziUCekanje(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // White-box: POKRIVENOST GRANA. Slučajevi TC-12 (false) i TC-13 (true): odluka while petlje
    // "minuteRada >= kapacitetDana" (čvor 22) pri prvoj provjeri.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.GraneWhile), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Grane"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_OdlukaOPrelaskuDana_PrenosiNaSljedeciDanSamoKadPosaoNeStane(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // White-box: POKRIVENOST GRANA. Slučajevi TC-14..TC-17: true grana svake odluke koja baca
    // izuzetak (čvorovi 1, 3, 5/6 i 19). False grane pokrivaju validni testovi iznad.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.GraneIzuzeci), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Grane"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_TrueGranaOdlukeSaIzuzetkom_BacaException(string id,
        List<KorisnikNaListi>? lista, string korisnikId, int trajanje, int minutaRadnogDana, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => _servis.IzracunajMinuteCekanja(lista!, korisnikId, trajanje, minutaRadnogDana));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // ── 3. POKRIVENOST USLOVA i MC/DC ────────────────────────────────────────

    // White-box: POKRIVENOST USLOVA / MC/DC. Složena odluka
    // "minutaRadnogDana < 0 (C1) || minutaRadnogDana >= 480 (C2)". Slučajevi TC-18 i TC-19:
    // C1 = false, C2 = false → odluka false (bazni MC/DC slučaj), na obje granice (0 i 479).
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.UsloviRadnoVrijemeValidni), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Uslovi"), TestCategory("MCDC")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_ObaUslovaRadnogVremenaFalse_RacunaCekanje(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // White-box: POKRIVENOST USLOVA / MC/DC. Slučaj TC-20: C1 = true (C2 se zbog short-circuit
    // evaluacije ne računa) i slučaj TC-21: C1 = false, C2 = true. Uz TC-18 svaki uslov
    // samostalno mijenja ishod odluke → MC/DC sa N + 1 = 3 testa.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.UsloviRadnoVrijemeIzuzeci), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Uslovi"), TestCategory("MCDC"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_JedanUslovRadnogVremenaTrue_BacaException(string id,
        List<KorisnikNaListi>? lista, string korisnikId, int trajanje, int minutaRadnogDana, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => _servis.IzracunajMinuteCekanja(lista!, korisnikId, trajanje, minutaRadnogDana));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // White-box: POKRIVENOST USLOVA (skriveni uslovi). Izraz "p.Korisnik?.Prioritet ?? Nizak"
    // ima dva uslova koje Code Metrics broji, a crtež grafa ne: TC-22 Korisnik == null,
    // TC-23 Prioritet == null (oba → Nizak), TC-24 prioritet postavljen (Visok).
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.UsloviNullPrioritet), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Uslovi"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_NullKorisnikIliPrioritet_TretiraSeKaoNizak(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // ── 4. POKRIVENOST PETLJI (loop coverage) ────────────────────────────────

    // White-box: POKRIVENOST PETLJI – foreach (čvor 9), jednostavna petlja. Slučajevi TC-25..TC-30:
    // 1 prolaz, 2 prolaza, n-1 / n / n+1 pregleda oko granice pauze (n = 4) i m = 8.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.PetljaForeach), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Petlje"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_ForeachRazlicitBrojProlaza_VracaZbirPregledaIPauza(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // White-box: POKRIVENOST PETLJI – foreach, slučaj TC-31: 0 prolaza (prazna lista) –
    // tijelo petlje se preskače, pacijent ne može biti pronađen.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.PetljaForeachNulaProlaza), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Petlje"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_ForeachNulaProlaza_BacaException(string id,
        List<KorisnikNaListi>? lista, string korisnikId, int trajanje, int minutaRadnogDana, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => _servis.IzracunajMinuteCekanja(lista!, korisnikId, trajanje, minutaRadnogDana));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // White-box: POKRIVENOST PETLJI – while (čvor 22). Slučajevi TC-32..TC-36: 0 prolaza na granici
    // (kapacitet - 1), 1 prolaz kad je posao tačno = kapacitet, 1 tipičan prolaz, 2 prolaza,
    // m = 4 prolaza. Petlje su povezane i zavisne (while koristi minuteRada iz foreach-a), pa je
    // foreach postavljen na mali, tipičan broj prolaza (kao za ugniježđene petlje).
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.PetljaWhile), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Petlje"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_WhileRazlicitBrojDana_DodajeNeradnoVrijemeZaSvakuNoc(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // ── 5. POKRIVENOST TOKA PODATAKA (data flow / DU putevi) ─────────────────

    // White-box: TOK PODATAKA (data flow, DU putanje) za varijablu minuteRada: svaka njena
    // definicija stiže do upotrebe. TC-37: def(= 0, čvor 8) → return (24); TC-38: def(+= trajanje,
    // 17) → while (22); TC-39: def(+= pauza, 18) → return (24); TC-40: def(-= kapacitet, 23) →
    // return (24).
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.TokPodatakaMinuteRada), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("TokPodataka"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_DuPuteviMinuteRada_VracaIspravnoCekanje(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // White-box: TOK PODATAKA za varijablu pronadjen. Slučaj TC-41: def(pronadjen = false) stiže
    // do use(if !pronadjen poslije petlje) bez redefinicije, jer traženi nije na listi.
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.TokPodatakaPronadjen), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("TokPodataka"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ahmed Spahic")]
    public void IzracunajMinuteCekanja_PronadjenNikadPostavljen_BacaException(string id,
        List<KorisnikNaListi>? lista, string korisnikId, int trajanje, int minutaRadnogDana, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => _servis.IzracunajMinuteCekanja(lista!, korisnikId, trajanje, minutaRadnogDana));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }

    // ── 6. POKRIVENOST PUTEVA – bazni skup nezavisnih puteva (V(G) = 13) ─────

    // White-box: POKRIVENOST PUTEVA. Slučajevi TC-47..TC-54: bazni putevi P6–P13 koji završavaju
    // povratnom vrijednošću (čvor 24). P13 (traženi je dva puta na listi) je potreban da bi
    // skup imao 13 linearno nezavisnih puteva (rang matrice prolazaka granama = V(G) = 13).
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.PuteviValidni), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Putevi"), TestCategory("DataDriven")]
    [TestProperty("Autor", "Ahmed Spahic")]
    [Priority(1)]
    public void IzracunajMinuteCekanja_BazniPutSaPovratnomVrijednoscu_VracaOcekivaneMinute(string id,
        List<KorisnikNaListi> lista, string korisnikId, int trajanje, int minutaRadnogDana, int ocekivaneMinute)
    {
        // Act
        var rezultat = _servis.IzracunajMinuteCekanja(lista, korisnikId, trajanje, minutaRadnogDana);

        // Assert
        Assert.AreEqual(ocekivaneMinute, rezultat, id);
    }

    // White-box: POKRIVENOST PUTEVA. Slučajevi TC-42..TC-46: bazni putevi P1–P5 koji završavaju
    // izuzetkom (čvorovi 2, 4, 7, 20).
    [TestMethod]
    [DynamicData(nameof(ProcjenaCekanjaWhiteBoxPodaci.PuteviIzuzeci), typeof(ProcjenaCekanjaWhiteBoxPodaci), DynamicDataSourceType.Method)]
    [TestCategory("WhiteBox"), TestCategory("Putevi"), TestCategory("Izuzetak")]
    [TestProperty("Autor", "Ahmed Spahic")]
    [Priority(1)]
    public void IzracunajMinuteCekanja_BazniPutSaIzuzetkom_BacaException(string id,
        List<KorisnikNaListi>? lista, string korisnikId, int trajanje, int minutaRadnogDana, string ocekivanaPoruka)
    {
        // Act
        var izuzetak = Assert.ThrowsException<Exception>(
            () => _servis.IzracunajMinuteCekanja(lista!, korisnikId, trajanje, minutaRadnogDana));

        // Assert
        Assert.AreEqual(ocekivanaPoruka, izuzetak.Message, id);
    }
}
