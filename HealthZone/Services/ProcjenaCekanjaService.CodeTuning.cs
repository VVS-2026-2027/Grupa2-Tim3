using HealthZone.Models;

namespace HealthZone.Services
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Projekat 2 – Ahmed Spahić: CODE TUNING metode IzracunajMinuteCekanja
    //
    // Polazna verzija je IzracunajMinuteCekanja(IList<KorisnikNaListi>, ...) u
    // ProcjenaCekanjaService.cs. Svaka tehnika je primijenjena na prethodnu verziju i
    // sačuvana kao nova metoda sa rednim brojem, kako traži specifikacija.
    // Sve verzije moraju vraćati ISTI rezultat kao polazna; to provjerava
    // ProcjenaCekanjaTuningRegresijaTests.
    // ═══════════════════════════════════════════════════════════════════════════
    public partial class ProcjenaCekanjaService
    {
        // ─── VERZIJA 2 ───────────────────────────────────────────────────────
        // Tehnika: TUNING LOGIČKIH IZRAZA – prekid provjere čim je rezultat poznat.
        // Promjena: umjesto zastavice "pronadjen" koja se provjerava u svakoj iteraciji
        // (i petlja ide do kraja liste), petlja se prekida (break) čim nađe traženog
        // pacijenta. Pacijenti iza njega se više ne obilaze.
        public int IzracunajMinuteCekanja2(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
            int trajanjePregledaMin, int minutaRadnogDana)
        {
            if (pacijentiNaListi == null)
                throw new Exception(PorukaNemaListe);

            if (trajanjePregledaMin <= 0)
                throw new Exception(PorukaNevalidnoTrajanje);

            if (minutaRadnogDana < 0 || minutaRadnogDana >= RadniDanMin)
                throw new Exception(PorukaIzvanRadnogVremena);

            var sortirana = pacijentiNaListi
                .OrderByDescending(p => (int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak))
                .ThenBy(p => p.Datum)
                .ToList();

            bool pronadjen = false;
            int minuteRada = 0;
            int obavljeniPregledi = 0;

            foreach (var p in sortirana)
            {
                if (p.KorisnikID == korisnikId)
                {
                    pronadjen = true;
                    break;                                  // ← TUNING: prekid čim je rezultat poznat
                }

                int trajanje;
                switch (p.Korisnik?.Prioritet ?? Prioritet.Nizak)
                {
                    case Prioritet.Visok:
                        trajanje = trajanjePregledaMin * ProcenatHitni / 100;
                        break;
                    case Prioritet.Srednji:
                        trajanje = trajanjePregledaMin * ProcenatRedovni / 100;
                        break;
                    default:
                        trajanje = trajanjePregledaMin * ProcenatKontrolni / 100;
                        break;
                }

                minuteRada += trajanje;
                obavljeniPregledi++;

                if (obavljeniPregledi % PreglediDoPauze == 0)
                    minuteRada += TrajanjePauzeMin;
            }

            if (!pronadjen)
                throw new Exception(PorukaPacijentNijeNaListi);

            int cekanje = 0;
            int kapacitetDana = RadniDanMin - minutaRadnogDana;
            while (minuteRada >= kapacitetDana)
            {
                cekanje += kapacitetDana + NeradnoVrijemeMin;
                minuteRada -= kapacitetDana;
                kapacitetDana = RadniDanMin;
            }

            return cekanje + minuteRada;
        }

        // ─── VERZIJA 3 ───────────────────────────────────────────────────────
        // Tehnika: TUNING PETLJI – minimiziranje rada unutar petlje (uz lookup tabelu).
        // Promjena: trajanje pregleda po prioritetu ne zavisi od pacijenta nego samo od
        // trajanjePregledaMin, pa se tri množenja/dijeljenja i switch iz svake iteracije
        // zamjenjuju tabelom koja se izračuna JEDNOM prije petlje. U petlji ostaje samo
        // čitanje iz niza po indeksu prioriteta (Nizak = 0, Srednji = 1, Visok = 2).
        // Pretpostavka: Prioritet ima samo te tri vrijednosti (enum), pa indeks ne izlazi iz niza.
        public int IzracunajMinuteCekanja3(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
            int trajanjePregledaMin, int minutaRadnogDana)
        {
            if (pacijentiNaListi == null)
                throw new Exception(PorukaNemaListe);

            if (trajanjePregledaMin <= 0)
                throw new Exception(PorukaNevalidnoTrajanje);

            if (minutaRadnogDana < 0 || minutaRadnogDana >= RadniDanMin)
                throw new Exception(PorukaIzvanRadnogVremena);

            // ← TUNING: računa se jednom, izvan petlje (indeks = (int)Prioritet)
            int[] trajanjePoPrioritetu =
            {
                trajanjePregledaMin * ProcenatKontrolni / 100,
                trajanjePregledaMin * ProcenatRedovni / 100,
                trajanjePregledaMin * ProcenatHitni / 100
            };

            var sortirana = pacijentiNaListi
                .OrderByDescending(p => (int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak))
                .ThenBy(p => p.Datum)
                .ToList();

            bool pronadjen = false;
            int minuteRada = 0;
            int obavljeniPregledi = 0;

            foreach (var p in sortirana)
            {
                if (p.KorisnikID == korisnikId)
                {
                    pronadjen = true;
                    break;
                }

                minuteRada += trajanjePoPrioritetu[(int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak)];
                obavljeniPregledi++;

                if (obavljeniPregledi % PreglediDoPauze == 0)
                    minuteRada += TrajanjePauzeMin;
            }

            if (!pronadjen)
                throw new Exception(PorukaPacijentNijeNaListi);

            int cekanje = 0;
            int kapacitetDana = RadniDanMin - minutaRadnogDana;
            while (minuteRada >= kapacitetDana)
            {
                cekanje += kapacitetDana + NeradnoVrijemeMin;
                minuteRada -= kapacitetDana;
                kapacitetDana = RadniDanMin;
            }

            return cekanje + minuteRada;
        }

        // ─── VERZIJA 4 ───────────────────────────────────────────────────────
        // Tehnika: TUNING IZRAZA – redukcija jačine operacija.
        // Promjene:
        //   a) operacija modulo (%) i grananje za pauzu u SVAKOJ iteraciji zamijenjeni su
        //      jednim cjelobrojnim dijeljenjem POSLIJE petlje (broj pauza = pregledi / 4);
        //   b) while petlja koja oduzima dan po dan zamijenjena je zatvorenom formulom
        //      (jedno dijeljenje i jedan ostatak), pa broj operacija više ne raste s brojem dana.
        public int IzracunajMinuteCekanja4(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
            int trajanjePregledaMin, int minutaRadnogDana)
        {
            if (pacijentiNaListi == null)
                throw new Exception(PorukaNemaListe);

            if (trajanjePregledaMin <= 0)
                throw new Exception(PorukaNevalidnoTrajanje);

            if (minutaRadnogDana < 0 || minutaRadnogDana >= RadniDanMin)
                throw new Exception(PorukaIzvanRadnogVremena);

            int[] trajanjePoPrioritetu =
            {
                trajanjePregledaMin * ProcenatKontrolni / 100,
                trajanjePregledaMin * ProcenatRedovni / 100,
                trajanjePregledaMin * ProcenatHitni / 100
            };

            var sortirana = pacijentiNaListi
                .OrderByDescending(p => (int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak))
                .ThenBy(p => p.Datum)
                .ToList();

            bool pronadjen = false;
            int minuteRada = 0;
            int obavljeniPregledi = 0;

            foreach (var p in sortirana)
            {
                if (p.KorisnikID == korisnikId)
                {
                    pronadjen = true;
                    break;
                }

                minuteRada += trajanjePoPrioritetu[(int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak)];
                obavljeniPregledi++;
            }

            if (!pronadjen)
                throw new Exception(PorukaPacijentNijeNaListi);

            // ← TUNING a): jedna operacija umjesto % u svakoj iteraciji
            minuteRada += obavljeniPregledi / PreglediDoPauze * TrajanjePauzeMin;

            // ← TUNING b): zatvorena formula umjesto petlje dan po dan
            int kapacitetDana = RadniDanMin - minutaRadnogDana;
            if (minuteRada < kapacitetDana)
                return minuteRada;

            int visak = minuteRada - kapacitetDana;
            return kapacitetDana + NeradnoVrijemeMin
                   + visak / RadniDanMin * (RadniDanMin + NeradnoVrijemeMin)
                   + visak % RadniDanMin;
        }

        // ─── VERZIJA 5 ───────────────────────────────────────────────────────
        // Tehnika: TUNING LOGIČKIH IZRAZA – korištenje lazy evaluacije (računa se samo ono
        // što je potrebno). Usput nestaju i alokacije koje pravi LINQ sortiranje.
        // Promjena: za čekanje nije potreban cijeli sortiran redoslijed, nego samo ZBIR
        // trajanja i BROJ pacijenata koji su ispred traženog (zbir ne zavisi od redoslijeda).
        // Zato se umjesto OrderByDescending().ThenBy().ToList() (O(n log n), nova lista,
        // lambde, enumeratori) rade dva prolaza for petljom bez alokacija (O(n)):
        //   1. prolaz: nađi traženog pacijenta,
        //   2. prolaz: saberi samo one koji su po ključu sortiranja ispred njega.
        // Ključ je isti kao kod stabilnog sortiranja: prioritet (opadajuće), datum (rastuće),
        // pa originalni indeks u listi.
        public int IzracunajMinuteCekanja5(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
            int trajanjePregledaMin, int minutaRadnogDana)
        {
            if (pacijentiNaListi == null)
                throw new Exception(PorukaNemaListe);

            if (trajanjePregledaMin <= 0)
                throw new Exception(PorukaNevalidnoTrajanje);

            if (minutaRadnogDana < 0 || minutaRadnogDana >= RadniDanMin)
                throw new Exception(PorukaIzvanRadnogVremena);

            int[] trajanjePoPrioritetu =
            {
                trajanjePregledaMin * ProcenatKontrolni / 100,
                trajanjePregledaMin * ProcenatRedovni / 100,
                trajanjePregledaMin * ProcenatHitni / 100
            };

            int brojPacijenata = pacijentiNaListi.Count;

            // ← TUNING: 1. prolaz – traženi pacijent (ako je više puta na listi, uzima se
            //   unos koji bi u sortiranoj listi bio prvi).
            int indeksTrazenog = -1;
            int prioritetTrazenog = 0;
            DateTime datumTrazenog = default;
            for (int i = 0; i < brojPacijenata; i++)
            {
                var p = pacijentiNaListi[i];
                if (p.KorisnikID != korisnikId)
                    continue;

                int prioritet = (int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak);
                if (indeksTrazenog == -1 || prioritet > prioritetTrazenog
                    || (prioritet == prioritetTrazenog && p.Datum < datumTrazenog))
                {
                    indeksTrazenog = i;
                    prioritetTrazenog = prioritet;
                    datumTrazenog = p.Datum;
                }
            }

            if (indeksTrazenog == -1)
                throw new Exception(PorukaPacijentNijeNaListi);

            // ← TUNING: 2. prolaz – samo zbir i broj, bez sortiranja i bez nove liste
            int minuteRada = 0;
            int obavljeniPregledi = 0;
            for (int i = 0; i < brojPacijenata; i++)
            {
                var p = pacijentiNaListi[i];
                int prioritet = (int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak);
                bool ispred = prioritet > prioritetTrazenog
                    || (prioritet == prioritetTrazenog
                        && (p.Datum < datumTrazenog || (p.Datum == datumTrazenog && i < indeksTrazenog)));

                if (ispred)
                {
                    minuteRada += trajanjePoPrioritetu[prioritet];
                    obavljeniPregledi++;
                }
            }

            minuteRada += obavljeniPregledi / PreglediDoPauze * TrajanjePauzeMin;

            int kapacitetDana = RadniDanMin - minutaRadnogDana;
            if (minuteRada < kapacitetDana)
                return minuteRada;

            int visak = minuteRada - kapacitetDana;
            return kapacitetDana + NeradnoVrijemeMin
                   + visak / RadniDanMin * (RadniDanMin + NeradnoVrijemeMin)
                   + visak % RadniDanMin;
        }
    }
}
