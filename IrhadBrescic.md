# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Irhad Breščić
* **Broj indeksa:** 19837
* **Tim / Grupa:** Grupa2-Tim3 (HealthZone)
* **Analizirana metoda:** `ZauzetostMjeseca.JeMjesecZauzet()`

---

## 0. Proširenje metode

Logika je izdvojena iz akcije `TerminController.GetMjesecZauzet` (CC 8 u Code Metrics) u čistu statičku metodu, da se može testirati i mjeriti bez kontrolera i mockova. Kompleksnost je već bila iznad 7, pa proširenje nije bilo obavezno. Dodane su dvije provjere ulaza koje kontroler nije imao: `termini == null` i `mjesec` izvan opsega 1–12 (ranije je `new DateTime(godina, 13, 1)` bacao `ArgumentOutOfRangeException`). Kontroler sada poziva ovu metodu.

```csharp
public static bool JeMjesecZauzet(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
{
/* 1 */     if (string.IsNullOrEmpty(doktorId))
/* 2 */         return false;
/* 3 */     if (termini == null)
/* 4 */         throw new Exception(PorukaNemaTermina);
/* 5, 6 */  if (mjesec < 1 || mjesec > 12)
/* 7 */         throw new Exception(PorukaNevalidanMjesec);

/* 8 */     int ukupnoSlotova = 7;
            int radniDaniUMjesecu = 0;
            var pocetak = new DateTime(godina, mjesec, 1);
            var kraj = pocetak.AddMonths(1).AddDays(-1);

/* 9, 13 */ for (var d = pocetak; d <= kraj; d = d.AddDays(1))              // 13 = inkrement
/* 10, 11 */    if (d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday)
/* 12 */            radniDaniUMjesecu++;

/* 14 */    var zauzetiDaniCount = termini
                .Where(t => t.DoktorID == doktorId && t.Datum.Year == godina &&
                            t.Datum.Month == mjesec && t.Status != Status.Otkazan)
                .GroupBy(t => t.Datum.Date)
                .Count(g => g.Count() >= ukupnoSlotova);

/* 15 */    return zauzetiDaniCount >= radniDaniUMjesecu;
/* 16 */    // zajednički izlaz
}
```

---

## 1. McCabe metrika i kontrolni graf

**Početni Git commit hash (baseline):** `99d844d`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 8 | 11 | Alat broji i tri operatora `&&` u lambdi metode `Where`; u grafu je LINQ lanac jedan čvor (14). |
| **Broj linija koda (LOC)** | - | 13 | Lines of Executable code (Lines of Source code: 37) |
| **Indeks održavanja (MI)** | - | 54 | - |
| **Dubina nasljeđivanja / Coupling** | - | 1 / 9 | Dubinu alat računa samo za klasu (`ZauzetostMjeseca`), a coupling je za metodu. |

Ručni proračun:

* V(G) = E − N + 2 = 22 − 16 + 2 = **8**
* V(G) = P + 1 = 7 + 1 = **8** (predikatni čvorovi: 1, 3, 5, 6, 9, 10, 11)
* V(G) = R = **8** (broj regija grafa, uključujući vanjsku)

### 1.2. Kontrolni graf i IDE Code Metrics

* **Rukom nacrtan kontrolni graf (CFG):**
  ![Rukom nacrtan kontrolni graf](dodatak_izvjestaju/irhad_brescic/graf-rukom.jpg)

  Digitalna verzija istog grafa:

  ![Kontrolni graf V1](dodatak_izvjestaju/irhad_brescic/kontrolni-graf-V1.png)
* **Screenshot IDE Code Metrics alata:**
  ![Code Metrics za V1](dodatak_izvjestaju/irhad_brescic/metrike-v1.png)
* **Raspisane putanje u kontrolnom grafu:**

| Putanja | Čvorovi |
| :--- | :--- |
| P1 – prazan `doktorId` | 1→2→16 |
| P2 – `termini == null` | 1→3→4→16 |
| P3 – `mjesec < 1` | 1→3→5→7→16 |
| P4 – `mjesec > 12` | 1→3→5→6→7→16 |
| P5 – februar 2026 | S(20, 4, 4) |
| P6 – februar 2028 | S(21, 4, 4) |
| P7 – mart 2026 | S(22, 4, 5) |
| P8 – august 2026 | S(21, 5, 5) |

**S(r, s, n)** je skraćeni zapis validne putanje: 1→3→5→6→8→(petlja)→9→14→15→16, gdje petlja ima *r* prolaza kroz radni dan (9→10→11→12→13), *s* prolaza kroz subotu (9→10→13) i *n* prolaza kroz nedjelju (9→10→11→13).

Redoslijed prolaza određuje kalendar: 4 moguće dužine mjeseca × 7 mogućih početnih dana = 28 validnih putanja, pa su sa P1–P4 izvodljive ukupno **32 putanje**. Testiran je bazni skup od V(G) = 8 linearno nezavisnih putanja (rang matrice putanja × grane je 8).

### 1.3. Diskusija kvaliteta koda

**Kratka analiza (maksimalno 3 rečenice):** CC 11 je malo iznad preporučene granice 10, jer metoda radi tri stvari: provjerava ulaz, broji radne dane i broji popunjene dane. MI 54 pokazuje da je metoda održiva, ali da ima prostora za poboljšanje izdvajanjem tih dijelova. Testabilnost je dobra jer je metoda čista funkcija bez zavisnosti, pa je bazni skup pokriven sa samo 8 putanja.

---

## 2. White-box testiranje

**Git commit hash sa implementiranim testovima:** `085466e`

Testovi su u `HealthZone.Tests/Projekat2/ZauzetostMjesecaWhiteBoxTests.cs`, a podaci u `HealthZone.Tests/TestData/xml/ZauzetostMjeseca_whitebox.xml`.

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) | Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :--- |
| **Statement coverage** | Da | / | `JeMjesecZauzet_SviIskazi_VracaOcekivano`<br>`JeMjesecZauzet_ThrowIskazi_BacaException` |
| **Branch (Decision) coverage** | Da | / | `JeMjesecZauzet_OdlukaDoktorId_VracaOcekivano`<br>`JeMjesecZauzet_TrueGranaSaIzuzetkom_BacaException` |
| **Condition coverage** | Da | / | `JeMjesecZauzet_MjesecNaGranici_RacunaZauzetost`<br>`JeMjesecZauzet_MjesecIzvanOpsega_BacaException`<br>`JeMjesecZauzet_GranicaSlotovaIDana_VracaOcekivano` |
| **MCDC coverage** | Da | / | `JeMjesecZauzet_MjesecNaGranici_RacunaZauzetost`<br>`JeMjesecZauzet_MjesecIzvanOpsega_BacaException`<br>`JeMjesecZauzet_JedanUslovFilteraNetacan_TerminSeNeBroji` |
| **Loop coverage** | Da | `for` ima 28–31 prolaz, pa slučajevi sa 0, 1 i 2 prolaza nisu izvodljivi; testirane su sve četiri dužine. Za prolaz kroz termine testirano je 0, 1 i mnogo. | `JeMjesecZauzet_RazlicitBrojDanaUMjesecu_IspravnoBrojiRadneDane`<br>`JeMjesecZauzet_RazlicitBrojTermina_VracaOcekivano` |
| **Data flow coverage** | Da | / | `JeMjesecZauzet_DuPutevi_VracaOcekivano`<br>`JeMjesecZauzet_NevalidanMjesecNeStizeDoDatuma_BacaException` |
| **Path coverage** | Da (bazni skup) | Od 32 izvodljive putanje testiran je bazni skup od 8, jer ostale samo mijenjaju raspored istih grana petlje. | `JeMjesecZauzet_BazniPut_VracaOcekivano`<br>`JeMjesecZauzet_BazniPutSaIzuzetkom_BacaException` |

MC/DC za složene uslove:

| Uslov | Testovi |
| :--- | :--- |
| `mjesec < 1 \|\| mjesec > 12` | F/F: UV-01, UV-02; T/–: UV-03; F/T: UV-04 |
| filter u `Where` (4 uslova, N + 1 = 5 testova) | svi T: UV-05; po jedan F: UV-06 (doktor), UV-07 (godina), UV-08 (mjesec), UV-09 (status) |
| `≠ Subota && ≠ Nedjelja` | T/T, F/– i T/F nastupaju u svakom validnom mjesecu (npr. NI-01), jer petlja prolazi radne dane, subote i nedjelje |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **NI-01** | `JeMjesecZauzet_SviIskazi_VracaOcekivano` | doktorId = "D1", 2/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 2/2026) | `true` | S(20, 4, 4) |
| **NI-02** | `JeMjesecZauzet_SviIskazi_VracaOcekivano` | doktorId = "", 2/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 2/2026) | `false` | 1→2→16 |
| **NI-03** | `JeMjesecZauzet_ThrowIskazi_BacaException` | doktorId = "D1", 2/2026; termini: null | `Exception`: „Lista termina nije proslijeđena." | 1→3→4→16 |
| **NI-04** | `JeMjesecZauzet_ThrowIskazi_BacaException` | doktorId = "D1", 13/2026; termini: prazna lista | `Exception`: „Mjesec mora biti između 1 i 12." | 1→3→5→6→7→16 |
| **GR-01** | `JeMjesecZauzet_OdlukaDoktorId_VracaOcekivano` | doktorId = null, 2/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 2/2026) | `false` | 1→2→16 |
| **GR-02** | `JeMjesecZauzet_OdlukaDoktorId_VracaOcekivano` | doktorId = "D1", 2/2026; termini: radni dani osim prvog × 7 (D1, Potvrdjen, 2/2026) | `false` | S(20, 4, 4) |
| **GR-03** | `JeMjesecZauzet_TrueGranaSaIzuzetkom_BacaException` | doktorId = "D1", 4/2026; termini: null | `Exception`: „Lista termina nije proslijeđena." | 1→3→4→16 |
| **GR-04** | `JeMjesecZauzet_TrueGranaSaIzuzetkom_BacaException` | doktorId = "D1", 0/2026; termini: prazna lista | `Exception`: „Mjesec mora biti između 1 i 12." | 1→3→5→7→16 |
| **UV-01** | `JeMjesecZauzet_MjesecNaGranici_RacunaZauzetost` | doktorId = "D1", 1/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 1/2026) | `true` | S(22, 5, 4) |
| **UV-02** | `JeMjesecZauzet_MjesecNaGranici_RacunaZauzetost` | doktorId = "D1", 12/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 12/2026) | `true` | S(23, 4, 4) |
| **UV-03** | `JeMjesecZauzet_MjesecIzvanOpsega_BacaException` | doktorId = "D1", 0/2026; termini: prazna lista | `Exception`: „Mjesec mora biti između 1 i 12." | 1→3→5→7→16 |
| **UV-04** | `JeMjesecZauzet_MjesecIzvanOpsega_BacaException` | doktorId = "D1", 13/2026; termini: prazna lista | `Exception`: „Mjesec mora biti između 1 i 12." | 1→3→5→6→7→16 |
| **UV-05** | `JeMjesecZauzet_JedanUslovFilteraNetacan_TerminSeNeBroji` | doktorId = "D1", 4/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 4/2026) | `true` | S(22, 4, 4) |
| **UV-06** | `JeMjesecZauzet_JedanUslovFilteraNetacan_TerminSeNeBroji` | doktorId = "D1", 4/2026; termini: svi radni dani × 7 (D2, Potvrdjen, 4/2026) | `false` | S(22, 4, 4) |
| **UV-07** | `JeMjesecZauzet_JedanUslovFilteraNetacan_TerminSeNeBroji` | doktorId = "D1", 4/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 4/2025) | `false` | S(22, 4, 4) |
| **UV-08** | `JeMjesecZauzet_JedanUslovFilteraNetacan_TerminSeNeBroji` | doktorId = "D1", 4/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 5/2026) | `false` | S(22, 4, 4) |
| **UV-09** | `JeMjesecZauzet_JedanUslovFilteraNetacan_TerminSeNeBroji` | doktorId = "D1", 4/2026; termini: svi radni dani × 7 (D1, Otkazan, 4/2026) | `false` | S(22, 4, 4) |
| **UV-10** | `JeMjesecZauzet_GranicaSlotovaIDana_VracaOcekivano` | doktorId = "D1", 4/2026; termini: svi radni dani × 6 (D1, Potvrdjen, 4/2026) | `false` | S(22, 4, 4) |
| **UV-11** | `JeMjesecZauzet_GranicaSlotovaIDana_VracaOcekivano` | doktorId = "D1", 4/2026; termini: svi radni dani × 8 (D1, Potvrdjen, 4/2026) | `true` | S(22, 4, 4) |
| **UV-12** | `JeMjesecZauzet_GranicaSlotovaIDana_VracaOcekivano` | doktorId = "D1", 4/2026; termini: radni dani osim prvog × 7 (D1, Potvrdjen, 4/2026) | `false` | S(22, 4, 4) |
| **UV-13** | `JeMjesecZauzet_GranicaSlotovaIDana_VracaOcekivano` | doktorId = "D1", 4/2026; termini: radni dani osim prvog × 7 (D1, Potvrdjen, 4/2026); subota 4. × 7 (D1, Potvrdjen, 4/2026) | `true` | S(22, 4, 4) |
| **PE-01** | `JeMjesecZauzet_RazlicitBrojDanaUMjesecu_IspravnoBrojiRadneDane` | doktorId = "D1", 2/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 2/2026) | `true` | S(20, 4, 4) |
| **PE-02** | `JeMjesecZauzet_RazlicitBrojDanaUMjesecu_IspravnoBrojiRadneDane` | doktorId = "D1", 2/2028; termini: svi radni dani × 7 (D1, Potvrdjen, 2/2028) | `true` | S(21, 4, 4) |
| **PE-03** | `JeMjesecZauzet_RazlicitBrojDanaUMjesecu_IspravnoBrojiRadneDane` | doktorId = "D1", 4/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 4/2026) | `true` | S(22, 4, 4) |
| **PE-04** | `JeMjesecZauzet_RazlicitBrojDanaUMjesecu_IspravnoBrojiRadneDane` | doktorId = "D1", 3/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 3/2026) | `true` | S(22, 4, 5) |
| **PE-05** | `JeMjesecZauzet_RazlicitBrojDanaUMjesecu_IspravnoBrojiRadneDane` | doktorId = "D1", 8/2026; termini: radni dani osim prvog × 7 (D1, Potvrdjen, 8/2026) | `false` | S(21, 5, 5) |
| **PE-06** | `JeMjesecZauzet_RazlicitBrojTermina_VracaOcekivano` | doktorId = "D1", 4/2026; termini: prazna lista | `false` | S(22, 4, 4) |
| **PE-07** | `JeMjesecZauzet_RazlicitBrojTermina_VracaOcekivano` | doktorId = "D1", 4/2026; termini: 1. u mjesecu × 1 (D1, Potvrdjen, 4/2026) | `false` | S(22, 4, 4) |
| **PE-08** | `JeMjesecZauzet_RazlicitBrojTermina_VracaOcekivano` | doktorId = "D1", 4/2026; termini: svi dani × 7 (D1, Potvrdjen, 4/2026); svi dani × 7 (D2, Potvrdjen, 4/2026); svi dani × 7 (D3, Potvrdjen, 4/2026) | `true` | S(22, 4, 4) |
| **TP-01** | `JeMjesecZauzet_DuPutevi_VracaOcekivano` | doktorId = "D1", 2/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 2/2026) | `true` | S(20, 4, 4) |
| **TP-02** | `JeMjesecZauzet_DuPutevi_VracaOcekivano` | doktorId = "D1", 2/2026; termini: svi radni dani × 3 (D1, Potvrdjen, 2/2026) | `false` | S(20, 4, 4) |
| **TP-03** | `JeMjesecZauzet_NevalidanMjesecNeStizeDoDatuma_BacaException` | doktorId = "D1", -1/2026; termini: prazna lista | `Exception`: „Mjesec mora biti između 1 i 12." | 1→3→5→7→16 |
| **PU-01** | `JeMjesecZauzet_BazniPut_VracaOcekivano` | doktorId = "", 2/2026; termini: prazna lista | `false` | 1→2→16 |
| **PU-02** | `JeMjesecZauzet_BazniPutSaIzuzetkom_BacaException` | doktorId = "D1", 2/2026; termini: null | `Exception`: „Lista termina nije proslijeđena." | 1→3→4→16 |
| **PU-03** | `JeMjesecZauzet_BazniPutSaIzuzetkom_BacaException` | doktorId = "D1", 0/2026; termini: prazna lista | `Exception`: „Mjesec mora biti između 1 i 12." | 1→3→5→7→16 |
| **PU-04** | `JeMjesecZauzet_BazniPutSaIzuzetkom_BacaException` | doktorId = "D1", 13/2026; termini: prazna lista | `Exception`: „Mjesec mora biti između 1 i 12." | 1→3→5→6→7→16 |
| **PU-05** | `JeMjesecZauzet_BazniPut_VracaOcekivano` | doktorId = "D1", 2/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 2/2026) | `true` | S(20, 4, 4) |
| **PU-06** | `JeMjesecZauzet_BazniPut_VracaOcekivano` | doktorId = "D1", 2/2028; termini: svi radni dani × 7 (D1, Potvrdjen, 2/2028) | `true` | S(21, 4, 4) |
| **PU-07** | `JeMjesecZauzet_BazniPut_VracaOcekivano` | doktorId = "D1", 3/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 3/2026) | `true` | S(22, 4, 5) |
| **PU-08** | `JeMjesecZauzet_BazniPut_VracaOcekivano` | doktorId = "D1", 8/2026; termini: svi radni dani × 7 (D1, Potvrdjen, 8/2026) | `true` | S(21, 5, 5) |

**Nalaz (UV-13):** popunjena subota se broji kao zauzet dan, pa metoda vraća `true` iako jedan radni dan ima slobodnih termina. Isto ponašanje je imao i kontroler iz 1. dijela, pa je zadržano i zabilježeno kao potencijalni defekt.

### 2.3. Dokaz izvršavanja i pokrivenosti

**Screenshot Test Runner-a i Code Coverage alata:**
  ![Test Explorer: 416 testova, svi prolaze](dodatak_izvjestaju/irhad_brescic/testovi.png)

  Od 416 testova, 40 su white-box testovi za V1, a 376 regresijski (47 scenarija × 8 verzija).

  ![Code Coverage: 100 % linija i 100 % grana](dodatak_izvjestaju/irhad_brescic/coverage.png)

  Klasa `ZauzetostMjeseca` (V1–V8 i pomoćne metode) ima pokriveno 245/245 linija i 212/212 grana. Ciklomatska kompleksnost na ovoj slici je broj grana koji računa coverlet (za V1: 10 odluka × 2 = 20), pa se razlikuje od Code Metrics (10 + 1 = 11).

---

## 3. Code Tuning (Optimizacija performansi)

**Alat korišten za mjerenje:** BenchmarkDotNet 0.15.2 sa `[MemoryDiagnoser]`, Release build, 4 warmup i 12 mjernih iteracija po metodi; broj poziva po iteraciji bira BenchmarkDotNet.

Ulaz su termini za 5 doktora kroz mart–maj 2026, sa 5 (mjesec nije zauzet) ili 7 (zauzet) termina po radnom danu. Mjereno na: Windows 11 (Arm64, virtuelna mašina na Macu), .NET 9.0.23. Puni rezultati: [`benchmark-ZauzetostMjeseca.md`](dodatak_izvjestaju/irhad_brescic/benchmark-ZauzetostMjeseca.md).

### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja, 5 / 7 termina po danu ($\mu s$) | Alocirana memorija (B) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** – `JeMjesecZauzet` | `99d844d` | Početno stanje metode | 28.53 / 37.12 | 6840 | 11 | 54 |
| **1. Unaprijed izračunat rezultat i redukcija jačine** – `JeMjesecZauzet2` | `c827fc2` | Prve 4 sedmice uvijek imaju 20 radnih dana, pa petlja ide samo kroz dane od 29. do kraja mjeseca. | 27.57 / 37.39 | 6840 | 13 | 53 |
| **2. Niz brojača umjesto `GroupBy`** – `JeMjesecZauzet3` | `6be26fe` | LINQ grupisanje je zamijenjeno nizom `int[32]` u kojem je indeks dan u mjesecu. | 23.00 / 32.00 | 192 | 17 | 51 |
| **3. Minimiziranje rada unutar petlje i uređivanje testova** – `JeMjesecZauzet4` | `59aa25d` | Datum se poredi sa granicama mjeseca izračunatim jednom, a poređenje stringa je zadnje. | 17.31 / 24.50 | 192 | 17 | 50 |
| **4. Prekid čim je rezultat poznat** – `JeMjesecZauzet5` | `f4d7bb2` | Vraća `false` ako ukupno nema dovoljno termina, a brojanje staje čim je popunjeno dovoljno dana. | 17.38 / 24.44 | 192 | 20 | 48 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)

**Git commit hash sa implementiranim promjenama:** `f4d7bb2`

**Kratka analiza (maksimalno 4 rečenice):** Niz brojača je smanjio alokaciju sa 6840 B na 192 B i vrijeme za 14–19 %, jer `GroupBy` pravi grupu za svaki dan iako treba samo broj termina. Vrijeme je najviše skratila faza 3 (još 23–25 %), jer se datum svakog termina poredi sa dvije unaprijed izračunate granice umjesto da se razlaže na godinu i mjesec, pa je metoda ukupno oko 1.5–1.6 puta brža. Faze 1 i 4 nemaju značajan efekat: petlja od najviše 31 dana nije usko grlo pored oko 2000 termina, a prekid ne preskače skupi prolaz kroz termine. CC je porastao sa 11 na 20, a MI pao sa 54 na 48, jer su LINQ pozivi zamijenjeni eksplicitnim petljama i dodatnim uslovima.

---

## 4. Refaktoring

**Finalni Git commit hash (nakon refaktoringa):** `af85a17`

Refaktoring polazi od zadnje tuning verzije (`JeMjesecZauzet5`), a koraci su sačuvani kao `JeMjesecZauzet6`, `7` i `8`.

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** (V6) | Replace Magic Number | Stavka 1 (Data Level) – *Replace a magic number with a named constant* | `7`, `20` i `29` su postali `SlotovaPoDanu`, `RadnihDanaUCetiriSedmice` i `PrviDanPoslijeCetiriSedmice`. |
| **2.** (V6) | Extract Method | Stavka 21 (Routine Level) – *Extract a routine* | Izdvojene su metode `ValidirajUlaz` i `BrojRadnihDana`. |
| **3.** (V7) | Extract Boolean Function | Stavka 15 (Statement Level) – *Move a complex boolean expression into a well-named boolean function* | Uslov filtera je izdvojen u `JeAktivanTerminDoktora`. |
| **4.** (V7) | Extract Boolean Function | Stavka 15 (Statement Level) – *Move a complex boolean expression into a well-named boolean function* | Provjera ukupnog broja termina je izdvojena u `NemaDovoljnoTermina`. |
| **5.** (V7) | Extract Method | Stavka 21 (Routine Level) – *Extract a routine* | Brojanje termina po danu je izdvojeno u `TerminaPoDanu`. |
| **6.** (V8) | Extract Method | Stavka 21 (Routine Level) – *Extract a routine* | Brojanje popunjenih dana je izdvojeno u `ImaDovoljnoPopunjenihDana`, bez `++` unutar uslova. |

Stavke su numerisane redom kroz checkliste iz predavanja: Data Level 1–13, Statement Level 14–20, Routine Level od 21.

Uticaj koraka na metrike glavne metode:

| Metoda | CC | MI |
| :--- | :---: | :---: |
| `JeMjesecZauzet5` (poslije tuninga) | 20 | 48 |
| `JeMjesecZauzet6` | 12 | 54 |
| `JeMjesecZauzet7` | 6 | 60 |
| `JeMjesecZauzet8` (konačna) | 3 | 68 |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (`JeMjesecZauzet5`) | Poslije Refaktoringa (`JeMjesecZauzet8`) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 20 | 3 | −17 |
| **Broj linija koda (LOC)** (Lines of Executable code) | 20 | 6 | −14 |
| **Indeks održavanja (MI)** | 48 | 68 | +20 |

**Screenshot finalnog stanja Code Metrics alata:**
  ![Code Metrics za sve verzije, uključujući JeMjesecZauzet8](dodatak_izvjestaju/irhad_brescic/metrike-v8.png)

### 4.3. Zaključak o refaktoringu

**Kratka analiza (maksimalno 3 rečenice):** Glavna metoda je pala na CC 3 i MI 68 i čita se kao niz koraka, a nijedna pomoćna metoda nema CC veći od 4. Ukupna kompleksnost nije nestala nego je raspoređena: zbir CC-a svih metoda je 25, naspram 20 prije refaktoringa. Performanse su ostale iste kao poslije tuninga (17.51 / 24.51 µs i 192 B), a svih 47 scenarija daje isti rezultat u svih 8 verzija.
