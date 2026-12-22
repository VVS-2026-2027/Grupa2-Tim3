using HealthZone.Models;

namespace HealthZone.Services
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Projekat 2 – Irhad Breščić: REFAKTORING nakon code tuning-a (polazi od V5).
    // Ponašanje se ne mijenja; svaki korak je nova metoda (6, 7, 8) radi poređenja metrika.
    // ═══════════════════════════════════════════════════════════════════════════
    public static partial class ZauzetostMjeseca
    {
        // [Data Level] Replace a magic number with a named constant: 7 → SlotovaPoDanu,
        // 20 → RadnihDanaUCetiriSedmice, 29 → PrviDanPoslijeCetiriSedmice.
        private const int SlotovaPoDanu = 7; // mora biti isto kao sviSlotovi.length u JS-u
        private const int RadnihDanaUCetiriSedmice = 20;
        private const int PrviDanPoslijeCetiriSedmice = 29;

        // ─── VERZIJA 6 ───────────────────────────────────────────────────────
        // [Data Level]    Replace a magic number with a named constant (7, 20, 29).
        // [Routine Level] Extract a routine: validacija → ValidirajUlaz,
        //                 brojanje radnih dana → BrojRadnihDana.
        public static bool JeMjesecZauzet6(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
        {
            if (string.IsNullOrEmpty(doktorId))
                return false;

            ValidirajUlaz(termini, mjesec);

            int radniDaniUMjesecu = BrojRadnihDana(godina, mjesec);

            if (termini is ICollection<Termin> kolekcija && kolekcija.Count < radniDaniUMjesecu * SlotovaPoDanu)
                return false;

            var pocetakMjeseca = new DateTime(godina, mjesec, 1);
            var pocetakSljedeceg = pocetakMjeseca.AddMonths(1);

            var terminaPoDanu = new int[32];
            foreach (var t in termini)
            {
                if (t.Status != Status.Otkazan && t.Datum >= pocetakMjeseca && t.Datum < pocetakSljedeceg
                    && t.DoktorID == doktorId)
                    terminaPoDanu[t.Datum.Day]++;
            }

            int zauzetiDaniCount = 0;
            int brojDana = DateTime.DaysInMonth(godina, mjesec);
            for (int dan = 1; dan <= brojDana; dan++)
            {
                if (terminaPoDanu[dan] >= SlotovaPoDanu && ++zauzetiDaniCount >= radniDaniUMjesecu)
                    return true;
            }

            return false;
        }

        // ─── VERZIJA 7 ───────────────────────────────────────────────────────
        // [Statement Level] Move a complex boolean expression into a well-named boolean
        //                   function: uslov od 4 dijela → JeAktivanTerminDoktora.
        // [Statement Level] Ista stavka: provjera ukupnog broja termina → NemaDovoljnoTermina.
        // [Routine Level]   Extract a routine: brojanje termina po danu → TerminaPoDanu.
        public static bool JeMjesecZauzet7(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
        {
            if (string.IsNullOrEmpty(doktorId))
                return false;

            ValidirajUlaz(termini, mjesec);

            int radniDaniUMjesecu = BrojRadnihDana(godina, mjesec);
            if (NemaDovoljnoTermina(termini, radniDaniUMjesecu))
                return false;

            var terminaPoDanu = TerminaPoDanu(termini, doktorId, godina, mjesec);

            int zauzetiDaniCount = 0;
            int brojDana = DateTime.DaysInMonth(godina, mjesec);
            for (int dan = 1; dan <= brojDana; dan++)
            {
                if (terminaPoDanu[dan] >= SlotovaPoDanu && ++zauzetiDaniCount >= radniDaniUMjesecu)
                    return true;
            }

            return false;
        }

        // ─── VERZIJA 8 (konačna) ─────────────────────────────────────────────
        // [Routine Level]   Extract a routine: brojanje popunjenih dana → ImaDovoljnoPopunjenihDana.
        // [Statement Level] Return as soon as you know the answer: tri izlaza su sada guard
        //                   clause-ovi na vrhu, a zadnja linija je čitljiva rečenica.
        // [Data Level]      Use a local variable for local purposes / ne mijenjati brojač unutar
        //                   uslova (++ u if-u iz V5 je uklonjen, jer otežava čitanje).
        public static bool JeMjesecZauzet8(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
        {
            if (string.IsNullOrEmpty(doktorId))
                return false;

            ValidirajUlaz(termini, mjesec);

            int radniDani = BrojRadnihDana(godina, mjesec);
            if (NemaDovoljnoTermina(termini, radniDani))
                return false;

            var terminaPoDanu = TerminaPoDanu(termini, doktorId, godina, mjesec);
            return ImaDovoljnoPopunjenihDana(terminaPoDanu, DateTime.DaysInMonth(godina, mjesec), radniDani);
        }

        // ─── Pomoćne metode nastale refaktoringom ────────────────────────────

        private static void ValidirajUlaz(IEnumerable<Termin>? termini, int mjesec)
        {
            if (termini == null)
                throw new Exception(PorukaNemaTermina);

            if (mjesec < 1 || mjesec > 12)
                throw new Exception(PorukaNevalidanMjesec);
        }

        // Svaki mjesec ima bar 4 pune sedmice (20 radnih dana); broje se još dani 29.–31.
        private static int BrojRadnihDana(int godina, int mjesec)
        {
            int brojDana = DateTime.DaysInMonth(godina, mjesec);
            int radniDani = RadnihDanaUCetiriSedmice;
            for (int dan = PrviDanPoslijeCetiriSedmice; dan <= brojDana; dan++)
            {
                if (JeRadniDan(new DateTime(godina, mjesec, dan).DayOfWeek))
                    radniDani++;
            }

            return radniDani;
        }

        private static bool JeRadniDan(DayOfWeek dan) => dan != DayOfWeek.Saturday && dan != DayOfWeek.Sunday;

        // Ako ukupno termina ima manje od radniDani × 7, mjesec sigurno nije zauzet.
        private static bool NemaDovoljnoTermina(IEnumerable<Termin> termini, int radniDani)
            => termini is ICollection<Termin> kolekcija && kolekcija.Count < radniDani * SlotovaPoDanu;

        private static bool JeAktivanTerminDoktora(Termin t, string doktorId, DateTime pocetakMjeseca,
            DateTime pocetakSljedeceg)
            => t.Status != Status.Otkazan
               && t.Datum >= pocetakMjeseca && t.Datum < pocetakSljedeceg
               && t.DoktorID == doktorId;

        // Indeks niza = dan u mjesecu (1–31); indeks 0 se ne koristi.
        private static int[] TerminaPoDanu(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
        {
            var pocetakMjeseca = new DateTime(godina, mjesec, 1);
            var pocetakSljedeceg = pocetakMjeseca.AddMonths(1);

            var terminaPoDanu = new int[32];
            foreach (var t in termini)
            {
                if (JeAktivanTerminDoktora(t, doktorId, pocetakMjeseca, pocetakSljedeceg))
                    terminaPoDanu[t.Datum.Day]++;
            }

            return terminaPoDanu;
        }

        private static bool ImaDovoljnoPopunjenihDana(int[] terminaPoDanu, int brojDana, int potrebnoDana)
        {
            int popunjeniDani = 0;
            for (int dan = 1; dan <= brojDana; dan++)
            {
                if (terminaPoDanu[dan] < SlotovaPoDanu)
                    continue;

                popunjeniDani++;
                if (popunjeniDani >= potrebnoDana)
                    return true;
            }

            return false;
        }
    }
}
