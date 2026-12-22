# Izvještaj – Projektni zadatak II (Verifikacija i validacija softvera)

* **Ime i prezime studenta:** Ahmed Spahić
* **Broj indeksa:** 19838
* **Tim / Grupa:** Grupa2-Tim3
* **Analizirana metoda:** `ProcjenaCekanjaService.IzracunajMinuteCekanja()` 


> **Napomena za studente:** Popunjavajte isključivo polja označena u uglastim zagradama `[...]`. Držite se ograničenja broja rečenica - duži generički tekstovi se neće čitati niti bodovati. Svi dokazi (slike, logovi) moraju biti commitovani u repozitorij u folderu `/dodatak_izvjestaju/ime_studenta`.

---

## 0. Proširenje metode

U slučaju da je kompleksnost odabrane metode manja od 7, potrebno je proširiti i obrazložiti na koji je način to urađeno. Metoda mora da se kompajlira. 

Metoda iz 1. dijela projekta, `IzracunajMinuteCekanja(int pozicija, int trajanjePregledaMin)`, ima samo dvije `if` provjere i nijednu petlju (V(G) = 3). Zato sam dodao novu verziju istog naziva (*overload*), koja umjesto pozicije prima cijelu listu čekanja: `(IList<KorisnikNaListi>, string, int, int)`. Nova metoda:

* sortira listu po prioritetu, pa po datumu prijave, i tako sama odredi ko je ispred pacijenta,
* sabira trajanje pregleda svih koji su ispred njega (visok prioritet traje 150 %, srednji 100 %, a nizak 75 % osnovnog trajanja),
* nakon svaka 4 pregleda dodaje pauzu od 15 minuta,
* posao koji ne stane u radni dan od 480 minuta prenosi na sljedeći dan, pa dodaje i 960 minuta kada ambulanta ne radi.

Tako je metoda dobila `if`, `switch`, `foreach` i `while`, pa je V(G) = 13 (Visual Studio računa 18). Stara metoda i njeni testovi nisu mijenjani, a cijelo rješenje se kompajlira.

## 1. McCabe metrika i kontrolni graf 

**Početni Git commit hash (baseline):** `f0463cd`

### 1.1. Poređenje ručnog proračuna i IDE alata

| Metrika | Ručni proračun | Rezultat IDE alata (Code Metrics) | Napomena / Razlika |
| :--- | :---: | :---: | :--- |
| **Ciklomatska kompleksnost ($V(G)$)** | 13 | 18 | Razlika +5: alat broji i operatore `?.` (2×) i `??` (2×), koji u grafu nisu zasebni čvorovi, a `switch` broji kao 3 umjesto 2 (računa i `default`) |
| **Broj linija koda (LOC)** | - | 75 izvornih / 24 izvršne | - |
| **Indeks održavanja (MI)** | - | 47 | - |
| **Dubina nasljeđivanja / Coupling** | - | 1 / 12 | - |

### 1.2. Kontrolni graf i IDE Code Metrics
* **Rukom nacrtan kontrolni graf (CFG):** 

  ![Rukom nacrtan kontrolni graf](dodatak_izvjestaju/ahmed_spahic/cfg-rukom.jpg)

  $V(G) = E - N + 2 = 36 - 25 + 2 = 13$; binarne odluke: $P + 1 = 12 + 1 = 13$; broj regija: 13 (na crtežu nije upisana oznaka R9, to je regija desno od čvora 16).

* **Screenshot IDE Code Metrics alata:**

  ![Visual Studio, Code Metrics Results: početno stanje (V1)](dodatak_izvjestaju/ahmed_spahic/code-metrics-pocetak.png)

* **Raspisane putanje u kontrolom grafu:** Zbog petlji `foreach` i `while` broj puteva je neograničen, pa je raspisan bazni skup od V(G) = 13 nezavisnih puteva; svaki od njih ima svoj test (TC-42–TC-54). Zapis `(…)×k` znači da se prolaz kroz petlju ponavlja k puta, a `…` su svi čvorovi redom između dva navedena.
  * **P1** (TC-42): 1 → 2 → 25
  * **P2** (TC-43): 1 → 3 → 4 → 25
  * **P3** (TC-44): 1 → 3 → 5 → 7 → 25
  * **P4** (TC-45): 1 → 3 → 5 → 6 → 7 → 25
  * **P5** (TC-46): 1 → 3 → 5 → 6 → 8 → 9 → 19 → 20 → 25
  * **P6** (TC-47): 1 → 3 → 5 → 6 → 8 → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25
  * **P7** (TC-48): 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 14 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25
  * **P8** (TC-49): 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25
  * **P9** (TC-50): 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 16 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25
  * **P10** (TC-51): 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25
  * **P11** (TC-52): 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → (22 → 23) → 22 → 24 → 25
  * **P12** (TC-53): 1 → 3 → 5 → 6 → 8 → (9 → 10 → 11 → 12) → (9 → 10 → 12) → 9 → 19 → 21 → 22 → 24 → 25
  * **P13** (TC-54): 1 → 3 → 5 → 6 → 8 → (9 → 10 → 11 → 12)×2 → 9 → 19 → 21 → 22 → 24 → 25

### 1.3. Diskusija kvaliteta koda
 **Kratka analiza (maksimalno 3 rečenice):** V(G) = 13 je iznad preporučene granice od 10, što je po Predavanju 7 „alarm za pojačanu kontrolu i podjelu modula“, a za testiranje znači da bazni skup ima 13 nezavisnih puteva. MI = 47 je po skali Visual Studija još u zelenoj zoni (od 20 naviše), ali je znatno manji nego kod stare metode (76), jer nova metoda radi četiri posla odjednom: provjerava ulaz, sortira listu, sabira preglede i računa radne dane. Testirati je ipak lako, jer sve dobija kroz parametre i ne koristi bazu ni druge servise, pa mockovi nisu potrebni.

---

## 2. White-box testiranje

 **Git commit hash sa implementiranim testovima:** `da4820e`

### 2.1. Primijenjene tehnike i pokrivenost (Code Coverage)

| Tehnika testiranja | Primjenjiva? (Da/Ne) | Obrazloženje (ako nije primjenjiva) |Naziv unit test metoda u kodu |
| :--- | :---: | :--- | :---: |
| **Statement coverage** | Da | Primijenjeno: TC-01–TC-05 prolaze kroz svih 25 čvorova grafa | <code>IzracunajMinute<wbr>Cekanja_<wbr>SviIskaziValidnogToka_<wbr>VracaUkupnoCekanje</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>SviThrowIskazi_<wbr>BacaException</code> |
| **Branch (Decision) coverage** | Da | Primijenjeno: TC-06–TC-17 (uz TC-01–TC-05) prolaze kroz svih 36 grana, a `switch` ima test za sva tri izlaza | <code>IzracunajMinute<wbr>Cekanja_<wbr>SwitchPoPrioritetu<wbr>PacijentaIspred_<wbr>VracaTrajanjeTog<wbr>Prioriteta</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>OdlukaOPauzi_<wbr>DodajePauzuSamoNakon<wbr>CetvrtogPregleda</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>PacijentIzaTrazenog_<wbr>NeUlaziUCekanje</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>OdlukaOPrelaskuDana_<wbr>PrenosiNaSljedeciDan<wbr>SamoKadPosaoNeStane</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>TrueGranaOdlukeSa<wbr>Izuzetkom_<wbr>BacaException</code> |
| **Condition coverage** | Da | Primijenjeno na `minuta < 0 \|\| minuta >= 480` (TC-18–TC-21) i na `?.` / `??` (TC-22–TC-24); od 2² = 4 kombinacije (T, T) nije moguća, jer minuta ne može biti i < 0 i ≥ 480 | <code>IzracunajMinute<wbr>Cekanja_<wbr>ObaUslovaRadnogVremena<wbr>False_<wbr>RacunaCekanje</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>JedanUslovRadnog<wbr>VremenaTrue_<wbr>BacaException</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>NullKorisnikIli<wbr>Prioritet_<wbr>TretiraSeKaoNizak</code> |
| **MCDC coverage** | Da | Primijenjeno: N + 1 = 3 testa za 2 uslova: TC-18 (F, F), TC-20 (T, –) i TC-21 (F, T) | <code>IzracunajMinute<wbr>Cekanja_<wbr>ObaUslovaRadnogVremena<wbr>False_<wbr>RacunaCekanje</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>JedanUslovRadnog<wbr>VremenaTrue_<wbr>BacaException</code> |
| **Loop coverage** | Da | Primijenjeno: `foreach` sa 0, 1 i 2 prolaza, te sa n−1, n, n+1 i m pregleda ispred (n = 4, nakon toga ide pauza); `while` sa 0, 1, 2 i m = 4 prolaza | <code>IzracunajMinute<wbr>Cekanja_<wbr>ForeachRazlicitBroj<wbr>Prolaza_<wbr>VracaZbirPregledaI<wbr>Pauza</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>ForeachNulaProlaza_<wbr>BacaException</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>WhileRazlicitBrojDana_<wbr>DodajeNeradnoVrijemeZa<wbr>SvakuNoc</code> |
| **Data flow coverage** | Da | Primijenjeno: parovi definicija–upotreba za `minuteRada` i `pronadjen` (TC-37–TC-41); par `minuteRada = 0` → `minuteRada -= …` nije izvodljiv, jer je kapacitet dana uvijek bar 1 min | <code>IzracunajMinute<wbr>Cekanja_<wbr>DuPuteviMinuteRada_<wbr>VracaIspravnoCekanje</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>PronadjenNikad<wbr>Postavljen_<wbr>BacaException</code> |
| **Path coverage** | Da | Svi putevi se ne mogu testirati, jer je njihov broj zbog petlji neograničen; zato je primijenjen bazni skup od 13 nezavisnih puteva (TC-42–TC-54) | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaIzuzetkom_<wbr>BacaException</code><br><code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaPovratnom<wbr>Vrijednoscu_<wbr>VracaOcekivaneMinute</code> |

### 2.2. Dizajnirani testni slučajevi (Pregled)

| ID testa | Naziv unit test metode u kodu | Ulazni parametri | Očekivani izlaz / ponašanje | Koju granu / putanju pokriva (čvorovi sa CFG-a) |
| :--- | :--- | :--- | :--- | :--- |
| **TC-01** | <code>IzracunajMinute<wbr>Cekanja_<wbr>SviIskaziValidnogToka_<wbr>VracaUkupnoCekanje</code> | A Visok, B Srednji, C Nizak, D bez prioriteta, K Nizak, E Nizak; T = 20, m = 400 (K je traženi pacijent, T trajanje pregleda, m minuta radnog dana) | `1055` | Svi iskazi validnog toka: sva 3 prioriteta, pauza, pacijent iza K, prelazak na sljedeći dan; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 14 → 17) → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 12 → 13 → 16 → 17) → (9 → 10 → 12 → 13 → 16 → 17 → 18) → (9 → 10 → 11 → 12) → (9 → 10 → 12) → 9 → 19 → 21 → (22 → 23) → 22 → 24 → 25 |
| **TC-02** | <code>IzracunajMinute<wbr>Cekanja_<wbr>SviThrowIskazi_<wbr>BacaException</code> | lista = null; T = 20, m = 0 | `Exception`: „Lista čekanja nije proslijeđena.“ | throw: lista je null; put: 1 → 2 → 25 |
| **TC-03** | <code>IzracunajMinute<wbr>Cekanja_<wbr>SviThrowIskazi_<wbr>BacaException</code> | K Srednji; T = 0, m = 0 | `Exception`: „Trajanje pregleda mora biti veće od 0.“ | throw: trajanje 0; put: 1 → 3 → 4 → 25 |
| **TC-04** | <code>IzracunajMinute<wbr>Cekanja_<wbr>SviThrowIskazi_<wbr>BacaException</code> | K Srednji; T = 20, m = -1 | `Exception`: „Trenutno vrijeme mora biti unutar radnog vremena (0–479 min).“ | throw: minuta izvan radnog vremena; put: 1 → 3 → 5 → 7 → 25 |
| **TC-05** | <code>IzracunajMinute<wbr>Cekanja_<wbr>SviThrowIskazi_<wbr>BacaException</code> | prazna lista; T = 20, m = 0 | `Exception`: „Pacijent nije na listi čekanja.“ | throw: pacijent nije na listi (prazna lista); put: 1 → 3 → 5 → 6 → 8 → 9 → 19 → 20 → 25 |
| **TC-06** | <code>IzracunajMinute<wbr>Cekanja_<wbr>SwitchPoPrioritetu<wbr>PacijentaIspred_<wbr>VracaTrajanjeTog<wbr>Prioriteta</code> | A Visok, K Nizak; T = 20, m = 0 | `30` | case Visok; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 14 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-07** | <code>IzracunajMinute<wbr>Cekanja_<wbr>SwitchPoPrioritetu<wbr>PacijentaIspred_<wbr>VracaTrajanjeTog<wbr>Prioriteta</code> | A Srednji, K Nizak; T = 20, m = 0 | `20` | case Srednji; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-08** | <code>IzracunajMinute<wbr>Cekanja_<wbr>SwitchPoPrioritetu<wbr>PacijentaIspred_<wbr>VracaTrajanjeTog<wbr>Prioriteta</code> | A Nizak, K Nizak; T = 20, m = 0 | `15` | default (Nizak); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 16 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-09** | <code>IzracunajMinute<wbr>Cekanja_<wbr>OdlukaOPauzi_<wbr>DodajePauzuSamoNakon<wbr>CetvrtogPregleda</code> | 3 × Srednji, K Srednji; T = 20, m = 0 | `60` | if pauza = false (3 pregleda); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-10** | <code>IzracunajMinute<wbr>Cekanja_<wbr>OdlukaOPauzi_<wbr>DodajePauzuSamoNakon<wbr>CetvrtogPregleda</code> | 4 × Srednji, K Srednji; T = 20, m = 0 | `95` | if pauza = true (4 pregleda); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-11** | <code>IzracunajMinute<wbr>Cekanja_<wbr>PacijentIzaTrazenog_<wbr>NeUlaziUCekanje</code> | K Visok, X Nizak; T = 20, m = 0 | `0` | if !pronadjen = false za pacijenta iza K; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 11 → 12) → (9 → 10 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-12** | <code>IzracunajMinute<wbr>Cekanja_<wbr>OdlukaOPrelaskuDana_<wbr>PrenosiNaSljedeciDan<wbr>SamoKadPosaoNeStane</code> | 1 × Srednji, K Srednji; T = 20, m = 459 | `20` | while = false (posao stane u ostatak dana); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-13** | <code>IzracunajMinute<wbr>Cekanja_<wbr>OdlukaOPrelaskuDana_<wbr>PrenosiNaSljedeciDan<wbr>SamoKadPosaoNeStane</code> | 1 × Srednji, K Srednji; T = 20, m = 470 | `980` | while = true (prelazak na sljedeći dan); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → (22 → 23) → 22 → 24 → 25 |
| **TC-14** | <code>IzracunajMinute<wbr>Cekanja_<wbr>TrueGranaOdlukeSa<wbr>Izuzetkom_<wbr>BacaException</code> | lista = null; T = 20, m = 0 | `Exception`: „Lista čekanja nije proslijeđena.“ | if lista == null = true; put: 1 → 2 → 25 |
| **TC-15** | <code>IzracunajMinute<wbr>Cekanja_<wbr>TrueGranaOdlukeSa<wbr>Izuzetkom_<wbr>BacaException</code> | K Srednji; T = -5, m = 0 | `Exception`: „Trajanje pregleda mora biti veće od 0.“ | if trajanje <= 0 = true; put: 1 → 3 → 4 → 25 |
| **TC-16** | <code>IzracunajMinute<wbr>Cekanja_<wbr>TrueGranaOdlukeSa<wbr>Izuzetkom_<wbr>BacaException</code> | K Srednji; T = 20, m = 480 | `Exception`: „Trenutno vrijeme mora biti unutar radnog vremena (0–479 min).“ | if minuta izvan radnog vremena = true; put: 1 → 3 → 5 → 6 → 7 → 25 |
| **TC-17** | <code>IzracunajMinute<wbr>Cekanja_<wbr>TrueGranaOdlukeSa<wbr>Izuzetkom_<wbr>BacaException</code> | A Srednji; T = 20, m = 0 | `Exception`: „Pacijent nije na listi čekanja.“ | if !pronadjen poslije petlje = true; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → 9 → 19 → 20 → 25 |
| **TC-18** | <code>IzracunajMinute<wbr>Cekanja_<wbr>ObaUslovaRadnogVremena<wbr>False_<wbr>RacunaCekanje</code> | 1 × Srednji, K Srednji; T = 20, m = 0 | `20` | C1=F, C2=F: minuta 0 (donja granica); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-19** | <code>IzracunajMinute<wbr>Cekanja_<wbr>ObaUslovaRadnogVremena<wbr>False_<wbr>RacunaCekanje</code> | 1 × Srednji, K Srednji; T = 20, m = 479 | `980` | C1=F, C2=F: minuta 479 (gornja granica); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → (22 → 23) → 22 → 24 → 25 |
| **TC-20** | <code>IzracunajMinute<wbr>Cekanja_<wbr>JedanUslovRadnog<wbr>VremenaTrue_<wbr>BacaException</code> | 1 × Srednji, K Srednji; T = 20, m = -1 | `Exception`: „Trenutno vrijeme mora biti unutar radnog vremena (0–479 min).“ | C1=T (C2 se ne računa): minuta -1; put: 1 → 3 → 5 → 7 → 25 |
| **TC-21** | <code>IzracunajMinute<wbr>Cekanja_<wbr>JedanUslovRadnog<wbr>VremenaTrue_<wbr>BacaException</code> | 1 × Srednji, K Srednji; T = 20, m = 480 | `Exception`: „Trenutno vrijeme mora biti unutar radnog vremena (0–479 min).“ | C1=F, C2=T: minuta 480; put: 1 → 3 → 5 → 6 → 7 → 25 |
| **TC-22** | <code>IzracunajMinute<wbr>Cekanja_<wbr>NullKorisnikIli<wbr>Prioritet_<wbr>TretiraSeKaoNizak</code> | X bez učitanog korisnika, K Nizak; T = 20, m = 0 | `15` | Korisnik == null → Nizak; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 16 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-23** | <code>IzracunajMinute<wbr>Cekanja_<wbr>NullKorisnikIli<wbr>Prioritet_<wbr>TretiraSeKaoNizak</code> | X bez prioriteta, K Nizak; T = 20, m = 0 | `15` | Korisnik.Prioritet == null → Nizak; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 16 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-24** | <code>IzracunajMinute<wbr>Cekanja_<wbr>NullKorisnikIli<wbr>Prioritet_<wbr>TretiraSeKaoNizak</code> | K Nizak, X Visok; T = 20, m = 0 | `30` | Prioritet postavljen (Visok) pobjeđuje raniji datum; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 14 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-25** | <code>IzracunajMinute<wbr>Cekanja_<wbr>ForeachRazlicitBroj<wbr>Prolaza_<wbr>VracaZbirPregledaI<wbr>Pauza</code> | K Srednji; T = 20, m = 0 | `0` | 1 prolaz (samo K); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-26** | <code>IzracunajMinute<wbr>Cekanja_<wbr>ForeachRazlicitBroj<wbr>Prolaza_<wbr>VracaZbirPregledaI<wbr>Pauza</code> | 1 × Srednji, K Srednji; T = 20, m = 0 | `20` | 2 prolaza; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-27** | <code>IzracunajMinute<wbr>Cekanja_<wbr>ForeachRazlicitBroj<wbr>Prolaza_<wbr>VracaZbirPregledaI<wbr>Pauza</code> | 3 × Srednji, K Srednji; T = 20, m = 0 | `60` | n-1 = 3 pregleda ispred (prije pauze); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-28** | <code>IzracunajMinute<wbr>Cekanja_<wbr>ForeachRazlicitBroj<wbr>Prolaza_<wbr>VracaZbirPregledaI<wbr>Pauza</code> | 4 × Srednji, K Srednji; T = 20, m = 0 | `95` | n = 4 pregleda ispred (tačno pauza); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-29** | <code>IzracunajMinute<wbr>Cekanja_<wbr>ForeachRazlicitBroj<wbr>Prolaza_<wbr>VracaZbirPregledaI<wbr>Pauza</code> | 5 × Srednji, K Srednji; T = 20, m = 0 | `115` | n+1 = 5 pregleda ispred; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-30** | <code>IzracunajMinute<wbr>Cekanja_<wbr>ForeachRazlicitBroj<wbr>Prolaza_<wbr>VracaZbirPregledaI<wbr>Pauza</code> | 8 × Srednji, K Srednji; T = 20, m = 0 | `190` | m = 8 pregleda ispred (dvije pauze); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-31** | <code>IzracunajMinute<wbr>Cekanja_<wbr>ForeachNulaProlaza_<wbr>BacaException</code> | prazna lista; T = 20, m = 0 | `Exception`: „Pacijent nije na listi čekanja.“ | 0 prolaza (prazna lista); put: 1 → 3 → 5 → 6 → 8 → 9 → 19 → 20 → 25 |
| **TC-32** | <code>IzracunajMinute<wbr>Cekanja_<wbr>WhileRazlicitBrojDana_<wbr>DodajeNeradnoVrijemeZa<wbr>SvakuNoc</code> | 1 × Srednji, K Srednji; T = 20, m = 459 | `20` | 0 prolaza, najveći posao koji stane (kapacitet-1); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-33** | <code>IzracunajMinute<wbr>Cekanja_<wbr>WhileRazlicitBrojDana_<wbr>DodajeNeradnoVrijemeZa<wbr>SvakuNoc</code> | 1 × Srednji, K Srednji; T = 20, m = 460 | `980` | 1 prolaz, posao tačno = kapacitet; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → (22 → 23) → 22 → 24 → 25 |
| **TC-34** | <code>IzracunajMinute<wbr>Cekanja_<wbr>WhileRazlicitBrojDana_<wbr>DodajeNeradnoVrijemeZa<wbr>SvakuNoc</code> | 2 × Srednji, K Srednji; T = 20, m = 450 | `1000` | 1 prolaz, tipičan; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×2 → (9 → 10 → 11 → 12) → 9 → 19 → 21 → (22 → 23) → 22 → 24 → 25 |
| **TC-35** | <code>IzracunajMinute<wbr>Cekanja_<wbr>WhileRazlicitBrojDana_<wbr>DodajeNeradnoVrijemeZa<wbr>SvakuNoc</code> | 5 × Srednji, K Srednji; T = 120, m = 400 | `2535` | 2 prolaza; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → (22 → 23)×2 → 22 → 24 → 25 |
| **TC-36** | <code>IzracunajMinute<wbr>Cekanja_<wbr>WhileRazlicitBrojDana_<wbr>DodajeNeradnoVrijemeZa<wbr>SvakuNoc</code> | 9 × Srednji, K Srednji; T = 240, m = 0 | `6030` | m = 4 prolaza; put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → (22 → 23)×4 → 22 → 24 → 25 |
| **TC-37** | <code>IzracunajMinute<wbr>Cekanja_<wbr>DuPuteviMinuteRada_<wbr>VracaIspravnoCekanje</code> | K Srednji; T = 20, m = 100 | `0` | minuteRada: def (=0) → use (return); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-38** | <code>IzracunajMinute<wbr>Cekanja_<wbr>DuPuteviMinuteRada_<wbr>VracaIspravnoCekanje</code> | 2 × Srednji, K Srednji; T = 20, m = 100 | `40` | minuteRada: def (+= trajanje) → use (while) → use (return); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×2 → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-39** | <code>IzracunajMinute<wbr>Cekanja_<wbr>DuPuteviMinuteRada_<wbr>VracaIspravnoCekanje</code> | 4 × Srednji, K Srednji; T = 20, m = 100 | `95` | minuteRada: def (+= pauza) → use (return); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-40** | <code>IzracunajMinute<wbr>Cekanja_<wbr>DuPuteviMinuteRada_<wbr>VracaIspravnoCekanje</code> | 2 × Srednji, K Srednji; T = 20, m = 450 | `1000` | minuteRada: def (-= u while) → use (return); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×2 → (9 → 10 → 11 → 12) → 9 → 19 → 21 → (22 → 23) → 22 → 24 → 25 |
| **TC-41** | <code>IzracunajMinute<wbr>Cekanja_<wbr>PronadjenNikad<wbr>Postavljen_<wbr>BacaException</code> | A Visok, B Nizak; T = 20, m = 0 | `Exception`: „Pacijent nije na listi čekanja.“ | pronadjen: def (=false) → use (if !pronadjen poslije petlje); put: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 14 → 17) → (9 → 10 → 12 → 13 → 16 → 17) → 9 → 19 → 20 → 25 |
| **TC-42** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaIzuzetkom_<wbr>BacaException</code> | lista = null; T = 20, m = 0 | `Exception`: „Lista čekanja nije proslijeđena.“ | bazni put P1: 1 → 2 → 25 |
| **TC-43** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaIzuzetkom_<wbr>BacaException</code> | K Srednji; T = 0, m = 0 | `Exception`: „Trajanje pregleda mora biti veće od 0.“ | bazni put P2: 1 → 3 → 4 → 25 |
| **TC-44** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaIzuzetkom_<wbr>BacaException</code> | K Srednji; T = 20, m = -1 | `Exception`: „Trenutno vrijeme mora biti unutar radnog vremena (0–479 min).“ | bazni put P3: 1 → 3 → 5 → 7 → 25 |
| **TC-45** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaIzuzetkom_<wbr>BacaException</code> | K Srednji; T = 20, m = 480 | `Exception`: „Trenutno vrijeme mora biti unutar radnog vremena (0–479 min).“ | bazni put P4: 1 → 3 → 5 → 6 → 7 → 25 |
| **TC-46** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaIzuzetkom_<wbr>BacaException</code> | prazna lista; T = 20, m = 0 | `Exception`: „Pacijent nije na listi čekanja.“ | bazni put P5: 1 → 3 → 5 → 6 → 8 → 9 → 19 → 20 → 25 |
| **TC-47** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaPovratnom<wbr>Vrijednoscu_<wbr>VracaOcekivaneMinute</code> | K Srednji; T = 20, m = 0 | `0` | bazni put P6: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-48** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaPovratnom<wbr>Vrijednoscu_<wbr>VracaOcekivaneMinute</code> | A Visok, K Nizak; T = 20, m = 0 | `30` | bazni put P7: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 14 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-49** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaPovratnom<wbr>Vrijednoscu_<wbr>VracaOcekivaneMinute</code> | A Srednji, K Nizak; T = 20, m = 0 | `20` | bazni put P8: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-50** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaPovratnom<wbr>Vrijednoscu_<wbr>VracaOcekivaneMinute</code> | A Nizak, K Nizak; T = 20, m = 0 | `15` | bazni put P9: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 16 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-51** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaPovratnom<wbr>Vrijednoscu_<wbr>VracaOcekivaneMinute</code> | 4 × Srednji, K Srednji; T = 20, m = 0 | `95` | bazni put P10: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17)×3 → (9 → 10 → 12 → 13 → 15 → 17 → 18) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-52** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaPovratnom<wbr>Vrijednoscu_<wbr>VracaOcekivaneMinute</code> | 1 × Srednji, K Srednji; T = 20, m = 470 | `980` | bazni put P11: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 12 → 13 → 15 → 17) → (9 → 10 → 11 → 12) → 9 → 19 → 21 → (22 → 23) → 22 → 24 → 25 |
| **TC-53** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaPovratnom<wbr>Vrijednoscu_<wbr>VracaOcekivaneMinute</code> | K Visok, X Nizak; T = 20, m = 0 | `0` | bazni put P12: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 11 → 12) → (9 → 10 → 12) → 9 → 19 → 21 → 22 → 24 → 25 |
| **TC-54** | <code>IzracunajMinute<wbr>Cekanja_<wbr>BazniPutSaPovratnom<wbr>Vrijednoscu_<wbr>VracaOcekivaneMinute</code> | K Srednji, K Srednji; T = 20, m = 0 | `0` | bazni put P13: 1 → 3 → 5 → 6 → 8 → (9 → 10 → 11 → 12)×2 → 9 → 19 → 21 → 22 → 24 → 25 |

### 2.3. Dokaz izvršavanja i pokrivenosti
 **Screenshot Test Runner-a i Code Coverage alata:**

  White-box testovi TC-01–TC-54 iz tabele 2.2, svi prolaze:

  ![Rezultat pokretanja white-box testova](dodatak_izvjestaju/ahmed_spahic/testovi.png)

  Pokrivenost klase `ProcjenaCekanjaService`, 100 % linija i 100 % grana:

  ![Izvještaj o pokrivenosti koda](dodatak_izvjestaju/ahmed_spahic/pokrivenost.png)

---

## 3. Code Tuning (Optimizacija performansi)

 **Alat korišten za mjerenje:** BenchmarkDotNet 0.15.2 sa `MemoryDiagnoser` (15–100 mjernih iteracija, po 32.768–33.554.432 poziva metode u svakoj); Intel Core Ultra 7 355, Windows 11, .NET 9.0.23. Sirovi rezultati: [benchmark.md](dodatak_izvjestaju/ahmed_spahic/benchmark.md).


### 3.1. Pregled primijenjenih tehnika i rezultata mjerenja

| Faza / Tehnika tuninga | Git Commit Hash | Opis izmjene (1 rečenica) | Vrijeme izvršavanja ($\mu s$ / $ms$) | Alocirana memorija (B / KB) | McCabe ($V(G)$) | Indeks održavanja (MI) |
| :--- | :---: | :--- | :---: | :---: | :---: | :---: |
| **0. Baseline (prije tuninga)** | `f0463cd` | Početno stanje metode (vrijednosti su redom za N = 10 / 100 / 1000 pacijenata na listi) | 0,152 / 2,013 / 28,388 μs | 824 / 3.704 / 32.504 B | 18 (ručno 13) | 47 |
| **1. Prekid provjere čim je rezultat poznat** | `7d5a046` | Petlja se prekida (`break`) čim nađe traženog pacijenta, umjesto da sa zastavicom ide do kraja liste (V2) | 0,171 (medijan 0,143) / 1,950 / 28,039 μs | 824 / 3.704 / 32.504 B | 17 | 47 |
| **2. Minimiziranje rada unutar petlje (lookup tabela)** | `6cee53d` | Trajanja za tri prioriteta se izračunaju jednom prije petlje u niz `int[3]`, umjesto `switch`-a u svakoj iteraciji (V3) | 0,149 / 1,907 / 27,355 μs | 864 / 3.744 / 32.544 B | 14 | 47 |
| **3. Redukcija jačine operacija** | `32237cc` | `%` u svakoj iteraciji zamijenjen je jednim dijeljenjem poslije petlje, a `while` dan po dan formulom sa `/` i `%` (V4) | 0,146 / 1,892 / 27,403 μs | 864 / 3.744 / 32.544 B | 13 | 49 |
| **4. Lazy evaluacija (bez sortiranja)** | `b884efe` | Umjesto sortiranja cijele liste, u dva prolaza se nađe traženi pacijent i saberu samo pregledi ispred njega (V5) | 0,027 / 0,248 / 2,834 μs | 40 / 40 / 40 B | 23 | 42 |

### 3.2. Diskusija (Performanse vs. Kvalitet koda)
 **Git commit hash sa implementiranim promjenama:** `b884efe`

 **Kratka analiza (maksimalno 4 rečenice):** Prve tri tehnike (V2–V4) su zajedno ubrzale metodu samo 3–6 %, jer najviše vremena odlazi na sortiranje liste, a one mijenjaju samo petlju i računanje poslije nje; usput su uklonile dio grananja, pa je V(G) pao sa 18 na 13, a MI porastao sa 47 na 49. Najviše je donijela lazy evaluacija (V5): umjesto da sortira cijelu listu, metoda dva puta prođe kroz nju, pa je 6–10 puta brža (za 1000 pacijenata 2,83 umjesto 28,39 μs) i alocira 40 B umjesto 32.504 B. Cijena je lošiji kod, jer redoslijed koji je prije određivao LINQ sada određuju ručno napisani uslovi sa `&&` i `||`, pa je V(G) porastao na 23, a MI pao na 42. Najbrža verzija je tako ujedno najteža za održavanje, i zato poslije tuninga slijedi refaktoring.

---

## 4. Refaktoring

 **Finalni Git commit hash (nakon refaktoringa):** `e2045b2`

### 4.1. Pregled refaktoring koraka po checklisti

| Redni br. | Naziv refaktoring tehnike | Stavka iz checkliste (Predavanje 8-1) | Kratki opis promjene u kodu |
| :---: | :--- | :--- | :--- |
| **1.** | Extract Method | Routine Level, stavka 1: *Extract a routine* (slajd 24); razlog: *A routine is too long* (slajd 5) | Tri provjere ulaza izdvojene u `ValidirajUlaz` (V6: V(G) 23 → 19, MI 42 → 44) |
| **2.** | Replace Expression with Method | Data Level, stavka 4: *Replace an expression with a routine* (slajd 18); razlog: *Code is duplicated* (slajd 4) | Izraz `(int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak)`, napisan na dva mjesta, zamijenjen metodom `PrioritetPacijenta` (V7) |
| **3.** | Extract Method | Routine Level, stavka 1: *Extract a routine* (slajd 24); razlog: *A routine is too long* (slajd 5) | Računanje trajanja za tri prioriteta izdvojeno u `TrajanjaPoPrioritetu` (V7) |
| **4.** | Decompose Conditional | Statement Level, stavka 2: *Move a complex boolean expression into a well-named boolean function* (slajd 21) | Uslov „pacijent je ispred traženog“ izdvojen u `JeIspred` (V7, zajedno sa koracima 2 i 3: V(G) 19 → 9, MI 44 → 46) |
| **5.** | Replace Record with Data Class | Data Level, stavka 13: *Replace a traditional record with a data class* (slajd 18); razlog: *A parameter list has too many parameters* (slajd 7) i *Related data items that are used together are not organized into classes* (slajd 10) | Prioritet, datum i indeks, koji su uvijek išli zajedno, objedinjeni u `record struct MjestoNaListi`, pa `JeIspred` ima 1 umjesto 6 parametara (V8) |
| **6.** | Extract Method (×3) | Routine Level, stavka 1: *Extract a routine* (slajd 24); razlog: *A loop is too long or too deeply nested* (slajd 6) | Obje petlje i preračunavanje dana izdvojeni u `PronadjiMjestoTrazenog`, `SaberiMinuteRadaIspred` i `PretvoriUKalendarskeMinute` (V8, sa korakom 5: V(G) 9 → 2, MI 46 → 72) |
| **7.** | Rename Variable, Introduce Variable | Data Level, stavka 2: *Rename a variable with a clearer or more informative name* (slajd 18) i stavka 5: *Introduce an intermediate variable* (slajd 18) | `visak` preimenovan u `minutePoslijeDanas`, a međurezultati dobili imena `dodatniDani` i `minuteZadnjegDana` (V8) |

### 4.2. Poređenje metrika (Poslije tuninga vs. Poslije refaktoringa)

| Metrika (Code Metrics) | Poslije Code Tuninga (Faza 3) | Poslije Refaktoringa (Faza 4) | Promjena ($\Delta$) |
| :--- | :---: | :---: | :---: |
| **Ciklomatska kompleksnost ($V(G)$)** | 23 | 2 | −21 |
| **Broj linija koda (LOC)** | 85 izvornih / 31 izvršna | 21 izvorna / 4 izvršne | −64 / −27 |
| **Indeks održavanja (MI)** | 42 | 72 | +30 |

 **Screenshot finalnog stanja Code Metrics alata:**

  ![Visual Studio, Code Metrics Results: konačno stanje (V8)](dodatak_izvjestaju/ahmed_spahic/code-metrics-kraj.png)

### 4.3. Zaključak o refaktoringu
 **Kratka analiza (maksimalno 3 rečenice):** Glavna metoda sada ima četiri jasna koraka (provjeri ulaz, nađi pacijenta, saberi minute ispred njega, pretvori ih u kalendarsko vrijeme), pa je V(G) pao sa 23 na 2, a MI porastao sa 42 na 72. Složenost nije nestala, nego je podijeljena na male metode od kojih nijedna nema V(G) veći od 5, pa se svaka može zasebno pročitati, razumjeti i izmijeniti. Cijena je mala: V8 je 8–34 % sporija od V5 (za 1000 pacijenata 3,45 umjesto 2,83 μs), ali je i dalje 4–8 puta brža od polazne metode.
