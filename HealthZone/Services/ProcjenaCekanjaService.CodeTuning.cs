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
    }
}
