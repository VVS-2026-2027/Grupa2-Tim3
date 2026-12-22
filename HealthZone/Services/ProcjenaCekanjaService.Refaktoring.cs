using HealthZone.Models;

namespace HealthZone.Services
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Projekat 2 – Ahmed Spahić: REFAKTORING nakon code tuning-a
    //
    // Polazi se od najbrže verzije (IzracunajMinuteCekanja5). Ponašanje se NE mijenja
    // (iste vrijednosti i isti izuzeci za sve scenarije), mijenja se samo struktura koda.
    // Svaki korak je nova metoda (6, 7, 8) da bi se metrike mogle porediti korak po korak.
    // Uz svaku promjenu je navedena stavka iz checkliste za refaktoring (Predavanje 8-1).
    // ═══════════════════════════════════════════════════════════════════════════
    public partial class ProcjenaCekanjaService
    {
        // ─── VERZIJA 6 ───────────────────────────────────────────────────────
        // [Routine Level] Extract a routine: tri provjere ulaza izdvojene u ValidirajUlaz.
        public int IzracunajMinuteCekanja6(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
            int trajanjePregledaMin, int minutaRadnogDana)
        {
            ValidirajUlaz(pacijentiNaListi, trajanjePregledaMin, minutaRadnogDana);

            int[] trajanjePoPrioritetu =
            {
                trajanjePregledaMin * ProcenatKontrolni / 100,
                trajanjePregledaMin * ProcenatRedovni / 100,
                trajanjePregledaMin * ProcenatHitni / 100
            };

            int brojPacijenata = pacijentiNaListi.Count;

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

        // ─── VERZIJA 7 ───────────────────────────────────────────────────────
        // [Data Level]      Replace an expression with a routine: izraz
        //                   (int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak) ponavljao se 2 puta
        //                   → PrioritetPacijenta(p).
        // [Routine Level]   Extract a routine: pravljenje tabele trajanja → TrajanjaPoPrioritetu.
        // [Statement Level] Move a complex boolean expression into a well-named boolean
        //                   function: uslov "ispred" → JeIspred(...).
        public int IzracunajMinuteCekanja7(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
            int trajanjePregledaMin, int minutaRadnogDana)
        {
            ValidirajUlaz(pacijentiNaListi, trajanjePregledaMin, minutaRadnogDana);

            int[] trajanjePoPrioritetu = TrajanjaPoPrioritetu(trajanjePregledaMin);
            int brojPacijenata = pacijentiNaListi.Count;

            int indeksTrazenog = -1;
            int prioritetTrazenog = 0;
            DateTime datumTrazenog = default;
            for (int i = 0; i < brojPacijenata; i++)
            {
                var p = pacijentiNaListi[i];
                if (p.KorisnikID != korisnikId)
                    continue;

                int prioritet = PrioritetPacijenta(p);
                if (indeksTrazenog == -1
                    || JeIspred(prioritet, p.Datum, i, prioritetTrazenog, datumTrazenog, indeksTrazenog))
                {
                    indeksTrazenog = i;
                    prioritetTrazenog = prioritet;
                    datumTrazenog = p.Datum;
                }
            }

            if (indeksTrazenog == -1)
                throw new Exception(PorukaPacijentNijeNaListi);

            int minuteRada = 0;
            int obavljeniPregledi = 0;
            for (int i = 0; i < brojPacijenata; i++)
            {
                var p = pacijentiNaListi[i];
                int prioritet = PrioritetPacijenta(p);
                if (JeIspred(prioritet, p.Datum, i, prioritetTrazenog, datumTrazenog, indeksTrazenog))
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

        // ─── VERZIJA 8 (konačna) ─────────────────────────────────────────────
        // [Data Level]      Replace a traditional record with a data class: prioritet, datum i indeks
        //                   su uvijek išli zajedno (3 varijable, 6 parametara u JeIspred)
        //                   → readonly record struct MjestoNaListi sa vlastitom metodom JeIspred.
        // [Routine Level]   Extract a routine (×3): PronadjiMjestoTrazenog, SaberiMinuteRadaIspred,
        //                   PretvoriUKalendarskeMinute. Glavna metoda se sada čita kao algoritam.
        // [Data Level]      Rename a variable with a clearer name: "visak" → "minutePoslijeDanas".
        // [Data Level]      Introduce an intermediate variable: "dodatniDani", "minuteZadnjegDana".
        public int IzracunajMinuteCekanja8(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
            int trajanjePregledaMin, int minutaRadnogDana)
        {
            ValidirajUlaz(pacijentiNaListi, trajanjePregledaMin, minutaRadnogDana);

            var trazeni = PronadjiMjestoTrazenog(pacijentiNaListi, korisnikId)
                ?? throw new Exception(PorukaPacijentNijeNaListi);

            int minuteRada = SaberiMinuteRadaIspred(pacijentiNaListi, trazeni,
                TrajanjaPoPrioritetu(trajanjePregledaMin));

            return PretvoriUKalendarskeMinute(minuteRada, minutaRadnogDana);
        }

        // ─── Pomoćne metode nastale refaktoringom ────────────────────────────

        private static void ValidirajUlaz(IList<KorisnikNaListi>? pacijentiNaListi, int trajanjePregledaMin,
            int minutaRadnogDana)
        {
            if (pacijentiNaListi == null)
                throw new Exception(PorukaNemaListe);

            if (trajanjePregledaMin <= 0)
                throw new Exception(PorukaNevalidnoTrajanje);

            if (minutaRadnogDana < 0 || minutaRadnogDana >= RadniDanMin)
                throw new Exception(PorukaIzvanRadnogVremena);
        }

        // Indeks u nizu = (int)Prioritet: Nizak = 0, Srednji = 1, Visok = 2.
        private static int[] TrajanjaPoPrioritetu(int trajanjePregledaMin) => new[]
        {
            trajanjePregledaMin * ProcenatKontrolni / 100,
            trajanjePregledaMin * ProcenatRedovni / 100,
            trajanjePregledaMin * ProcenatHitni / 100
        };

        // Pacijent bez učitanog korisnika ili bez prioriteta tretira se kao Nizak
        // (isto kao u KorisnikNaListiService.GetSortiranaListaAsync).
        private static int PrioritetPacijenta(KorisnikNaListi pacijent)
            => (int)(pacijent.Korisnik?.Prioritet ?? Prioritet.Nizak);

        // Verzija 7: ključ sortiranja kao 6 zasebnih parametara (smell: preduga lista parametara).
        private static bool JeIspred(int prioritet, DateTime datum, int indeks,
            int prioritetDrugog, DateTime datumDrugog, int indeksDrugog)
            => prioritet > prioritetDrugog
               || (prioritet == prioritetDrugog
                   && (datum < datumDrugog || (datum == datumDrugog && indeks < indeksDrugog)));

        // Verzija 8: povezani podaci objedinjeni u jedan tip.
        private readonly record struct MjestoNaListi(int Prioritet, DateTime Datum, int Indeks)
        {
            // Redoslijed na listi: viši prioritet, pa raniji datum prijave, pa raniji unos.
            public bool JeIspred(MjestoNaListi drugo)
                => Prioritet != drugo.Prioritet ? Prioritet > drugo.Prioritet
                 : Datum != drugo.Datum ? Datum < drugo.Datum
                 : Indeks < drugo.Indeks;
        }

        private static MjestoNaListi Mjesto(IList<KorisnikNaListi> lista, int indeks)
            => new(PrioritetPacijenta(lista[indeks]), lista[indeks].Datum, indeks);

        // Ako je pacijent više puta na listi, vraća unos koji bi u sortiranoj listi bio prvi.
        private static MjestoNaListi? PronadjiMjestoTrazenog(IList<KorisnikNaListi> lista, string korisnikId)
        {
            MjestoNaListi? najbolje = null;
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].KorisnikID != korisnikId)
                    continue;

                var mjesto = Mjesto(lista, i);
                if (najbolje is not { } dosadasnje || mjesto.JeIspred(dosadasnje))
                    najbolje = mjesto;
            }

            return najbolje;
        }

        // Zbir trajanja svih pregleda ispred traženog + pauze (jedna nakon svaka 4 pregleda).
        private static int SaberiMinuteRadaIspred(IList<KorisnikNaListi> lista, MjestoNaListi trazeni,
            int[] trajanjePoPrioritetu)
        {
            int minuteRada = 0;
            int brojPregleda = 0;
            for (int i = 0; i < lista.Count; i++)
            {
                var mjesto = Mjesto(lista, i);
                if (!mjesto.JeIspred(trazeni))
                    continue;

                minuteRada += trajanjePoPrioritetu[mjesto.Prioritet];
                brojPregleda++;
            }

            return minuteRada + brojPregleda / PreglediDoPauze * TrajanjePauzeMin;
        }

        // Pretvara minute rada doktora u kalendarske minute čekanja (noći se preskaču).
        private static int PretvoriUKalendarskeMinute(int minuteRada, int minutaRadnogDana)
        {
            int preostaloDanas = RadniDanMin - minutaRadnogDana;
            if (minuteRada < preostaloDanas)
                return minuteRada;

            int minutePoslijeDanas = minuteRada - preostaloDanas;
            int dodatniDani = minutePoslijeDanas / RadniDanMin;
            int minuteZadnjegDana = minutePoslijeDanas % RadniDanMin;

            return preostaloDanas + NeradnoVrijemeMin
                   + dodatniDani * (RadniDanMin + NeradnoVrijemeMin)
                   + minuteZadnjegDana;
        }
    }
}
