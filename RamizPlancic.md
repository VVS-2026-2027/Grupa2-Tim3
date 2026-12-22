# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Ramiz Plančić
* **Broj indeksa:** 19107
* **Tim / Grupa:** Grupa2-Tim3
* **Analizirana metoda:** `KorisnikNaListiService.IzracunajRedoslijed()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira. 

Izvorna metoda `KorisnikNaListiService.GetSortiranaListaAsync` samo sortira listu po prioritetu i datumu i nema nijedno grananje (ručno V(G) = 1, alat 3), pa sam je proširio statičkom metodom `IzracunajRedoslijed(lista, sada)`. Proširena verzija prvo odbacuje `null` unose i duplikate, zatim primjenjuje starenje prioriteta (čeka li pacijent više od 14 dana, prioritet raste za jedan nivo, a više od 30 dana za dva, ali nikad iznad `Visok`) i na kraju sortira listu ručno napisanim bubble sortom. Trenutak `sada` se prima kao parametar umjesto `DateTime.Now` kako bi testovi uvijek davali isti rezultat. Izvorna metoda ostaje nepromijenjena, a nova se uspješno kompajlira i ima V(G) = 18 (alat: 22).

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `1d5ef88`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 18 | 22 | Razlika +4: alat broji i operatore `?.` (2×) i `??` (2×), koji u grafu nisu zasebni čvorovi |
| **Broj linija koda (LOC)** | - | 60 izvornih / 26 izvršnih | - |
| **Indeks održavanja (MI)** | - | 45 | - |
| **Dubina nasljeđivanja / Coupling** | - | 1 / 9 | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 

  ![Rukom nacrtan kontrolni graf (fotografija)](dodatak_izvjestaju/ramiz_plancic/cfg-rukom.jpg)

  $V(G) = E - N + 2 = 51 - 35 + 2 = 18$; binarne odluke: $P + 1 = 17 + 1 = 18$; broj regija: 18.

  Isti graf u digitalnom obliku (kod sa brojevima čvorova: [V1-cvorovi.md](dodatak_izvjestaju/ramiz_plancic/V1-cvorovi.md)):

  ![Kontrolni graf metode, digitalna verzija](dodatak_izvjestaju/ramiz_plancic/cfg-V1.png)

* **Screenshot IDE Code Metrics alata:**

  ![Visual Studio, Code Metrics Results: početno stanje (V1)](dodatak_izvjestaju/ramiz_plancic/code-metrics-pocetak.png)

* **Raspisane putanje u kontrolom grafu:** Zbog petlji je broj puteva neograničen, pa je raspisan bazni skup nezavisnih puteva; svaki od njih ima svoj test (TC-31–TC-47). Zapis `(…)×k` znači da se prolaz kroz petlju ponavlja k puta, a `…` su svi čvorovi redom između dva navedena.
  * **P1** (TC-31): 1 → 2 → 35
  * **P2** (TC-32): 1 → 3 → 4 → 12 → 13 → 34 → 35
  * **P3** (TC-33): 1 → 3 → (4 → 5) → 4 → 12 → 13 → 34 → 35
  * **P4** (TC-34): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → 4 → 12 → 13 → 34 → 35
  * **P5** (TC-35): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8 → 9) → 7 → 10) → 4 → 12 → 13 → 34 → 35
  * **P6** (TC-36): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35
  * **P7** (TC-37): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35
  * **P8** (TC-38): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 19 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35
  * **P9** (TC-39): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 21 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35
  * **P10** (TC-40): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 21 → 22 → 23 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35
  * **P11** (TC-41): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 21 → 22 → 24 → 25 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35
  * **P12** (TC-42): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 21 → 22 → 23 → 26 → … → 30 → 32) → 15 → 33) → 13 → 34 → 35
  * **P13** (TC-43): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 31 → 32) → 15 → 33) → 13 → 34 → 35
  * **P14** (TC-44): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35
  * **P15** (TC-45): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → … → 32) → 15 → 33) → 13 → 34 → 35
  * **P16** (TC-46): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8)×2 → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32)×2 → 15 → 33) → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35
  * **P17** (TC-47): 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → (7 → 8 → 9) → 7 → 10) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35

  V(G) = 18 je gornja granica, ali 18. nezavisni put nije izvodljiv: grane 8 → 9 i 10 → 4 se u svakom izvršavanju prođu jednak broj puta, jer se isti pacijent u listi `jedinstveni` nalazi najviše jednom.

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** V(G) = 18 (alat 22) je visoka kompleksnost koja po predavanju 7 zahtijeva cijepanje metode na manje dijelove. MI 45 jeste u zelenoj zoni Visual Studija (≥ 20), ali održivost ruši blok za starenje prioriteta koji se u V1 pojavljuje dva puta i sam nosi 6 od 17 odluka. Metoda je deterministička i lako testabilna bez mockova, no traži veliki broj testova, a jedan od nezavisnih puteva uopće nije izvodljiv.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `1764da8`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | Primijenjeno: TC-01 i TC-02 prolaze kroz svih 35 čvorova grafa | <code>IzracunajRedoslijed_<wbr>SviIskazi_<wbr>VracaOcekivani<wbr>Redoslijed</code><br><code>IzracunajRedoslijed_<wbr>ThrowIskaz_<wbr>BacaException</code> |
| **Branch (Decision) coverage** | Da | Primijenjeno: TC-03–TC-07 (uz TC-01 i TC-02) prolaze kroz sve grane (51) | <code>IzracunajRedoslijed_<wbr>Grana_<wbr>VracaOcekivani<wbr>Redoslijed</code> |
| **Condition coverage** | Da | Primijenjeno na uslov zamjene od tri dijela (TC-08–TC-11) i na granice starenja od 14 i 30 dana (TC-12–TC-19); svih 2³ = 8 kombinacija nije moguće, jer `prioritetB > prioritetA` i `prioritetB == prioritetA` ne mogu istovremeno biti tačni | <code>IzracunajRedoslijed_<wbr>UslovZamjeneMcdc_<wbr>VracaOcekivani<wbr>Redoslijed</code><br><code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> |
| **MCDC coverage** | Da | Primijenjeno: N + 1 = 4 testa za 3 uslova zamjene (TC-08–TC-11) | <code>IzracunajRedoslijed_<wbr>UslovZamjeneMcdc_<wbr>VracaOcekivani<wbr>Redoslijed</code> |
| **Loop coverage** | Da | Primijenjeno: traženje duplikata sa 0, 1, 2 i mnogo prolaza (TC-20–TC-23), sortiranje sa 0 i 1 (TC-03, TC-04), te 2, 3 i 15 pacijenata (TC-24–TC-27) | <code>IzracunajRedoslijed_<wbr>PetljaDuplikata_<wbr>VracaOcekivani<wbr>Redoslijed</code><br><code>IzracunajRedoslijed_<wbr>PetljaSortiranja_<wbr>VracaOcekivani<wbr>Redoslijed</code><br><code>IzracunajRedoslijed_<wbr>Grana_<wbr>VracaOcekivani<wbr>Redoslijed</code> |
| **Data flow coverage** | Da | Primijenjeno: parovi definicija–upotreba za `duplikat`, `prioritetA`, `prioritetB` i `lista` (TC-28–TC-30); ostale parove za prioritete pokrivaju TC-12–TC-19 i bazni putevi | <code>IzracunajRedoslijed_<wbr>DuPar_<wbr>VracaOcekivani<wbr>Redoslijed</code><br><code>IzracunajRedoslijed_<wbr>DuParNullLista_<wbr>BacaException</code><br><code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> |
| **Path coverage** | Da | Svi putevi se ne mogu testirati, jer je njihov broj zbog petlji neograničen; testirano je svih 17 izvodljivih nezavisnih puteva od V(G) = 18 (TC-31–TC-47) | <code>IzracunajRedoslijed_<wbr>BazniPutSaIzuzetkom_<wbr>BacaException</code><br><code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | <code>IzracunajRedoslijed_<wbr>SviIskazi_<wbr>VracaOcekivani<wbr>Redoslijed</code> | null, 1: A Srednji 40 d, 2: B Nizak 20 d, 3: A Visok 1 d, 4: C Visok 2 d, 5: D Visok 45 d, 6: E Nizak 1 d (ID unosa: pacijent, prioritet, koliko dana čeka) | `[5, 1, 4, 2, 6]` | Svi iskazi: null unos, duplikat, starenje +2 / +1 / bez, ograničenje na Visok za oba pacijenta, zamjena; put: 1 → 3 → (petlja 4)×7 → 4 → 12 → (petlja 13)×4 → 13 → 34 → 35; unutar toga: petlja 7 ukupno ×12, petlja 15 ukupno ×10 |
| **TC-02** | <code>IzracunajRedoslijed_<wbr>ThrowIskaz_<wbr>BacaException</code> | lista = null | `Exception`: „Lista čekanja nije proslijeđena.“ | throw: lista je null; put: 1 → 2 → 35 |
| **TC-03** | <code>IzracunajRedoslijed_<wbr>Grana_<wbr>VracaOcekivani<wbr>Redoslijed</code> | prazna lista | `[]` | prazna lista: obje petlje sortiranja bez prolaza; put: 1 → 3 → 4 → 12 → 13 → 34 → 35 |
| **TC-04** | <code>IzracunajRedoslijed_<wbr>Grana_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 7: A Nizak danas | `[7]` | jedan pacijent: unutrašnja foreach petlja bez prolaza, for i bez prolaza; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → 4 → 12 → 13 → 34 → 35 |
| **TC-05** | <code>IzracunajRedoslijed_<wbr>Grana_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 8: A Visok 1 d, 9: B Nizak 2 d | `[8, 9]` | dva različita pacijenta u ispravnom redoslijedu: nema zamjene; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-06** | <code>IzracunajRedoslijed_<wbr>Grana_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 10: A Nizak 1 d, 11: B Visok 2 d | `[11, 10]` | dva različita pacijenta u pogrešnom redoslijedu: zamjena; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 31 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-07** | <code>IzracunajRedoslijed_<wbr>Grana_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 12: A Nizak 5 d, 13: A Visok 1 d | `[12]` | drugi unos istog pacijenta se odbacuje (if !duplikat = false); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8 → 9) → 7 → 10) → 4 → 12 → 13 → 34 → 35 |
| **TC-08** | <code>IzracunajRedoslijed_<wbr>UslovZamjeneMcdc_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 14: A Nizak 3 d, 15: B Srednji 1 d | `[15, 14]` | MC/DC: C1 = T (b ima viši prioritet) → zamjena; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 31 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-09** | <code>IzracunajRedoslijed_<wbr>UslovZamjeneMcdc_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 16: A Srednji 1 d, 17: B Srednji 3 d | `[17, 16]` | MC/DC: C1 = F, C2 = T, C3 = T (isti prioritet, b se prijavio ranije) → zamjena; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → … → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-10** | <code>IzracunajRedoslijed_<wbr>UslovZamjeneMcdc_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 18: A Srednji 3 d, 19: B Srednji 1 d | `[18, 19]` | MC/DC: C1 = F, C2 = T, C3 = F (isti prioritet, a se prijavio ranije) → bez zamjene; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-11** | <code>IzracunajRedoslijed_<wbr>UslovZamjeneMcdc_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 20: A Visok 1 d, 21: B Nizak 3 d | `[20, 21]` | MC/DC: C1 = F, C2 = F, C3 = T (b niži prioritet iako ranije prijavljen) → bez zamjene; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-12** | <code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 22: S Srednji danas, 23: N Nizak 14 d | `[22, 23]` | tačno 14 dana: bez starenja (Nizak ostaje iza Srednji); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-13** | <code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 24: S Srednji danas, 25: N Nizak 14 d 1 min | `[25, 24]` | 14 dana + 1 min: +1 nivo (Nizak → Srednji, prijavljen ranije, pa ide naprijed); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 25 → 26 → 28 → … → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-14** | <code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 26: S Srednji danas, 27: N Nizak 13 d 23:59 h | `[26, 27]` | 13 dana 23:59: bez starenja; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-15** | <code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 28: V Visok danas, 29: N Nizak 30 d | `[28, 29]` | tačno 30 dana: samo +1 (Nizak → Srednji, ostaje iza Visok); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 25 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-16** | <code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 30: V Visok danas, 31: N Nizak 30 d 1 min | `[31, 30]` | 30 dana + 1 min: +2 (Nizak → Visok, prijavljen ranije, ide naprijed); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 23 → 26 → 28 → … → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-17** | <code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 32: V Visok 31 d, 33: S Srednji 40 d | `[33, 32]` | ograničenje: Visok + 2 = Visok, pa ranije prijavljeni Srednji + 2 (= Visok) ide prvi; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 21 → 22 → 23 → 26 → … → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-18** | <code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 34: V Visok danas, 35: S Srednji 20 d | `[35, 34]` | Srednji + 1 = Visok (tačno na granici, bez ograničavanja); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 25 → 26 → 28 → … → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-19** | <code>IzracunajRedoslijed_<wbr>GranicaStarenja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 36: X bez učitanog korisnika 2 d, 37: Y bez prioriteta 3 d, 38: S Srednji 1 d | `[38, 37, 36]` | pacijent bez učitanog korisnika i pacijent bez prioriteta se tretiraju kao Nizak; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8)×2 → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → … → 32) → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 31 → 32) → 15 → 33) → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 31 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-20** | <code>IzracunajRedoslijed_<wbr>PetljaDuplikata_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 39: A Nizak danas | `[39]` | unutrašnja petlja duplikata: 0 prolaza (prvi unos); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → 4 → 12 → 13 → 34 → 35 |
| **TC-21** | <code>IzracunajRedoslijed_<wbr>PetljaDuplikata_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 40: A Nizak 2 d, 41: B Nizak 1 d | `[40, 41]` | unutrašnja petlja: 1 prolaz; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-22** | <code>IzracunajRedoslijed_<wbr>PetljaDuplikata_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 42: A Nizak 3 d, 43: B Nizak 2 d, 44: A Visok 1 d | `[42, 43]` | unutrašnja petlja: 2 prolaza, duplikat na prvoj poziciji; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8 → 9) → (7 → 8) → 7 → 10) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-23** | <code>IzracunajRedoslijed_<wbr>PetljaDuplikata_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 12 različitih pacijenata (svi prioriteti, različit datum prijave) | `[56, 55, 53, 52, 50, 47, 54, 51, 49, 46, 48, 45]` | unutrašnja petlja: mnogo prolaza (12 različitih); put: 1 → 3 → (petlja 4)×12 → 4 → 12 → (petlja 13)×11 → 13 → 34 → 35; unutar toga: petlja 7 ukupno ×66, petlja 15 ukupno ×66 |
| **TC-24** | <code>IzracunajRedoslijed_<wbr>PetljaSortiranja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 57: A Nizak 1 d, 58: B Visok 1 d | `[58, 57]` | sortiranje: n = 2 (jedan prolaz vanjske, jedan unutrašnje); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 31 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-25** | <code>IzracunajRedoslijed_<wbr>PetljaSortiranja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 59: A Nizak 1 d, 60: B Srednji 1 d, 61: C Visok 1 d | `[61, 60, 59]` | sortiranje: n = 3, obrnut redoslijed (maksimalan broj zamjena); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8)×2 → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 31 → 32)×2 → 15 → 33) → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 31 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-26** | <code>IzracunajRedoslijed_<wbr>PetljaSortiranja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 62: C Visok 1 d, 63: B Srednji 1 d, 64: A Nizak 1 d | `[62, 63, 64]` | sortiranje: n = 3, već sortirano (0 zamjena); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8)×2 → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32)×2 → 15 → 33) → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-27** | <code>IzracunajRedoslijed_<wbr>PetljaSortiranja_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 15 različitih pacijenata (svi prioriteti, različit datum prijave) | `[76, 70, 75, 74, 68, 79, 73, 67, 77, 71, 65, 69, 78, 72, 66]` | sortiranje: mnogo elemenata (15, miješano); put: 1 → 3 → (petlja 4)×15 → 4 → 12 → (petlja 13)×14 → 13 → 34 → 35; unutar toga: petlja 7 ukupno ×105, petlja 15 ukupno ×105 |
| **TC-28** | <code>IzracunajRedoslijed_<wbr>DuPar_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 80: A Nizak 2 d, 81: B Nizak 1 d, 82: A Visok danas | `[80, 81]` | duplikat: def(false) → use(!duplikat) bez redefinicije; def(true) → use(!duplikat); put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8 → 9) → (7 → 8) → 7 → 10) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-29** | <code>IzracunajRedoslijed_<wbr>DuPar_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 83: A Srednji 1 d, 84: B Srednji 35 d | `[84, 83]` | prioritetA: def(osnovni) → use(poređenje) bez redefinicije; prioritetB: def → def(+=2) → def(=Visok) → use; put: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 23 → 26 → 27 → 28 → 31 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-30** | <code>IzracunajRedoslijed_<wbr>DuParNullLista_<wbr>BacaException</code> | lista = null | `Exception`: „Lista čekanja nije proslijeđena.“ | lista: def(parametar null) → use(provjera) – nema use u foreach; put: 1 → 2 → 35 |
| **TC-31** | <code>IzracunajRedoslijed_<wbr>BazniPutSaIzuzetkom_<wbr>BacaException</code> | lista = null | `Exception`: „Lista čekanja nije proslijeđena.“ | bazni put P1: 1 → 2 → 35 |
| **TC-32** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | prazna lista | `[]` | bazni put P2: 1 → 3 → 4 → 12 → 13 → 34 → 35 |
| **TC-33** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | null | `[]` | bazni put P3: 1 → 3 → (4 → 5) → 4 → 12 → 13 → 34 → 35 |
| **TC-34** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 85: A Nizak danas | `[85]` | bazni put P4: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → 4 → 12 → 13 → 34 → 35 |
| **TC-35** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 86: A Nizak danas, 87: A Nizak danas | `[86]` | bazni put P5: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8 → 9) → 7 → 10) → 4 → 12 → 13 → 34 → 35 |
| **TC-36** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 88: A Nizak 2 d, 89: B Nizak 1 d | `[88, 89]` | bazni put P6: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-37** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 90: A Nizak 31 d, 91: B Nizak 1 d | `[90, 91]` | bazni put P7: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-38** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 92: A Nizak 20 d, 93: B Nizak 1 d | `[92, 93]` | bazni put P8: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 19 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-39** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 94: A Srednji 31 d, 95: B Nizak 1 d | `[94, 95]` | bazni put P9: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 21 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-40** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 96: A Visok 40 d, 97: B Nizak 31 d | `[96, 97]` | bazni put P10: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 21 → 22 → 23 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-41** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 98: A Srednji 40 d, 99: B Nizak 20 d | `[98, 99]` | bazni put P11: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 21 → 22 → 24 → 25 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-42** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 100: A Visok 40 d, 101: B Srednji 31 d | `[100, 101]` | bazni put P12: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 17 → 20 → 21 → 22 → 23 → 26 → … → 30 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-43** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 102: A Nizak 1 d, 103: B Visok 1 d | `[103, 102]` | bazni put P13: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 31 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-44** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 104: A Visok 1 d, 105: B Nizak 1 d | `[104, 105]` | bazni put P14: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-45** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 106: A Nizak 1 d, 107: B Nizak 2 d | `[107, 106]` | bazni put P15: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → … → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-46** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 108: A Visok 3 d, 109: B Srednji 2 d, 110: C Nizak 1 d | `[108, 109, 110]` | bazni put P16: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8)×2 → 7 → 10 → 11) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32)×2 → 15 → 33) → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 32) → 15 → 33) → 13 → 34 → 35 |
| **TC-47** | <code>IzracunajRedoslijed_<wbr>BazniPut_<wbr>VracaOcekivani<wbr>Redoslijed</code> | 111: A Visok 2 d, 112: B Visok 1 d, 113: B Nizak danas | `[111, 112]` | bazni put P17: 1 → 3 → (4 → 5 → 6 → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → 7 → 10 → 11) → (4 → 5 → 6 → (7 → 8) → (7 → 8 → 9) → 7 → 10) → 4 → 12 → (13 → 14 → (15 → 16 → 18 → 20 → 22 → 24 → 26 → 28 → 29 → 30 → 32) → 15 → 33) → 13 → 34 → 35 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**

  ![Test Explorer i izvještaj o pokrivenosti koda](dodatak_izvjestaju/ramiz_plancic/testovi-i-pokrivenost.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** BenchmarkDotNet 0.15.2 sa `MemoryDiagnoser` (do 15 mjernih iteracija, po 512–2.097.152 poziva metode u svakoj); mjereno na računaru Ahmeda Spahića (Intel Core Ultra 7 355, Windows 11, .NET 9.0.23). Sirovi rezultati: [benchmark.md](dodatak_izvjestaju/ramiz_plancic/benchmark.md).


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `1d5ef88` | Početno stanje metode (vrijednosti su redom za 10 / 100 / 500 pacijenata na listi) | 0,314 / 24,157 / 1.033,798 μs | 368 / 2.232 / 8.424 B | 22 (ručno 18) | 45 |
| **1. Minimiziranje rada unutar petlje** | `38eb1c8` | Efektivni prioritet se računa jednom po pacijentu i čuva u nizu, umjesto kod svakog poređenja u sortiranju (V2) | 0,286 / 18,891 / 458,877 μs | 432 / 2.624 / 10.336 B | 18 | 47 |
| **2. Unaprijed izračunati rezultati** | `0893818` | Granice od 14 i 30 dana se izračunaju jednom kao datumi, umjesto oduzimanja datuma i `TotalDays` za svakog pacijenta (V3) | 0,282 / 17,871 / 454,270 μs | 432 / 2.624 / 10.336 B | 18 | 46 |
| **3. Prekid provjere čim je rezultat poznat** | `07273f8` | Traženje duplikata staje (`break`) na prvom pogotku, a sortiranje čim jedan prolaz nema nijednu zamjenu (V4) | 0,276 / 17,283 / 449,229 μs | 432 / 2.624 / 10.336 B | 19 | 44 |
| **4. Suplementarni indeks (HashSet)** | `e5aa2fa` | Petlja koja traži duplikate zamijenjena je provjerom u skupu `HashSet<string>` (V5) | 0,290 / 11,522 / 300,779 μs | 1.000 / 8.664 / 40.488 B | 17 | 46 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `e5aa2fa`

 **Kratka analiza (maksimalno 4 rečenice):** Najveće ubrzanje donose V2 i V5, jer uklanjaju rad koji raste kvadratno s brojem pacijenata: za 500 pacijenata vrijeme pada s 1.034 na 459 μs (V2), pa na 301 μs (V5), dok V3 i V4 daju tek oko 5 %. Zauzvrat memorija raste s 8.424 na 40.488 B zbog niza efektivnih prioriteta i `HashSet`-a, a za male liste (10 pacijenata) ukupna ušteda vremena je tek 8 %. Ciklomatska kompleksnost je pala s 22 na 17, jer se starenje više ne ponavlja i jer je nestala petlja za traženje duplikata. MI se gotovo nije promijenio (45 → 46), pošto su umjesto izbačenog koda dodani pomoćni niz i logička zastavica.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `da8c798`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Replace Magic Number | Data Level, stavka 1: *Replace a magic number with a named constant* (slajd 18) | Granice 14 i 30 zamijenjene konstantama `DanaZaJedanNivo` i `DanaZaDvaNivoa` (V6) |
| **2.** | Extract Method (×2) | Routine Level, stavka 1: *Extract a routine* (slajd 24); razlog: *A routine is too long* (slajd 5) | Uklanjanje duplikata i starenje prioriteta izdvojeni u `UkloniDuplikate` i `EfektivniPrioritet` (V6, sa korakom 1: V(G) 17 → 9, MI 46 → 52) |
| **3.** | Decompose Conditional | Statement Level, stavka 2: *Move a complex boolean expression into a well-named boolean function* (slajd 21) | Uslov zamjene od tri dijela izdvojen u `TrebaZamijeniti` (V7) |
| **4.** | Change Array to Object | Data Level, stavka 11: *Change an array to an object* (slajd 18); razlog: *Related data items that are used together are not organized into classes* (slajd 10) | Dva paralelna niza (pacijent i njegov prioritet), koja su se uvijek mijenjala zajedno, zamijenjena jednim nizom tipa `MjestoUredu` (V7, sa korakom 3: V(G) 9 → 6, MI 52 → 58) |
| **5.** | Substitute Algorithm | Routine Level, stavka 4: *Substitute a simple algorithm for a complex algorithm* (slajd 24); razlog: *A loop is too long or too deeply nested* (slajd 6) | Ručni bubble sort zamijenjen sa `OrderByDescending(…).ThenBy(…)`, koji isto čuva redoslijed jednakih elemenata (V8: V(G) 6 → 2, MI 58 → 70) |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 17 | 2 | −15 |
| **Broj linija koda (LOC)** | 52 izvorne / 24 izvršne | 17 izvornih / 5 izvršnih | −35 / −19 |
| **Indeks održavanja (MI)** | 46 | 70 | +24 |

 **Screenshot finalnog stanja Code Metrics alata:**

  ![Visual Studio, Code Metrics Results: konačno stanje (V8)](dodatak_izvjestaju/ramiz_plancic/code-metrics-kraj.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Glavna metoda se sada čita kao tri koraka — ukloni duplikate, izračunaj efektivni prioritet, sortiraj — pa je V(G) spao s 17 na 2, a MI porastao s 46 na 70, dok nijedna pomoćna metoda ne prelazi V(G) = 5. Zamjena bubble sorta LINQ sortiranjem donijela je i najveće ubrzanje: za 500 pacijenata 301 → 19,3 μs, oko 54× brže nego V1. Cijena je veća memorija (65.560 B) i malo sporiji rad na najmanjim listama (0,38 μs naspram 0,29 μs za 10 pacijenata).
