using HealthZone.Models;

namespace HealthZone.Services
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Projekat 2 – Irhad Breščić: CODE TUNING metode JeMjesecZauzet
    // Svaka tehnika je primijenjena na prethodnu verziju i sačuvana kao nova metoda (2–5).
    // Sve verzije vraćaju isti rezultat (provjerava ZauzetostMjesecaTuningRegresijaTests).
    // ═══════════════════════════════════════════════════════════════════════════
    public static partial class ZauzetostMjeseca
    {
        // ─── VERZIJA 2 ───────────────────────────────────────────────────────
        // Tehnika: TUNING IZRAZA – unaprijed izračunat rezultat + redukcija jačine operacija.
        // Svaki mjesec ima bar 4 pune sedmice = 20 radnih dana, pa petlja ide samo kroz
        // 0–3 preostala dana (29., 30., 31.). Dan u sedmici se ne računa za svaki datum
        // (DateTime.AddDays + DayOfWeek), nego jednom, pa se uvećava sa +1 (mod 7).
        public static bool JeMjesecZauzet2(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
        {
            if (string.IsNullOrEmpty(doktorId))
                return false;

            if (termini == null)
                throw new Exception(PorukaNemaTermina);

            if (mjesec < 1 || mjesec > 12)
                throw new Exception(PorukaNevalidanMjesec);

            int ukupnoSlotova = 7;

            // ← TUNING: 4 pune sedmice = 20 radnih dana, petlja samo kroz preostale dane
            int brojDana = DateTime.DaysInMonth(godina, mjesec);
            int radniDaniUMjesecu = 20;
            int danUSedmici = (int)new DateTime(godina, mjesec, 29 > brojDana ? brojDana : 29).DayOfWeek;
            for (int dan = 29; dan <= brojDana; dan++)
            {
                if (danUSedmici != (int)DayOfWeek.Saturday && danUSedmici != (int)DayOfWeek.Sunday)
                    radniDaniUMjesecu++;
                danUSedmici = danUSedmici == 6 ? 0 : danUSedmici + 1;
            }

            var zauzetiDaniCount = termini
                .Where(t =>
                    t.DoktorID == doktorId &&
                    t.Datum.Year == godina &&
                    t.Datum.Month == mjesec &&
                    t.Status != Status.Otkazan)
                .GroupBy(t => t.Datum.Date)
                .Count(g => g.Count() >= ukupnoSlotova);

            return zauzetiDaniCount >= radniDaniUMjesecu;
        }

        // ─── VERZIJA 3 ───────────────────────────────────────────────────────
        // Tehnika: TUNING PODATAKA – niz brojača umjesto GroupBy (.NET: bez LINQ alokacija).
        // Where/GroupBy/Count pravi grupe (liste) za svaki dan. Za odluku treba samo BROJ
        // termina po danu, pa je dovoljan niz int[32] (indeks = dan u mjesecu) i jedan prolaz.
        public static bool JeMjesecZauzet3(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
        {
            if (string.IsNullOrEmpty(doktorId))
                return false;

            if (termini == null)
                throw new Exception(PorukaNemaTermina);

            if (mjesec < 1 || mjesec > 12)
                throw new Exception(PorukaNevalidanMjesec);

            int ukupnoSlotova = 7;

            int brojDana = DateTime.DaysInMonth(godina, mjesec);
            int radniDaniUMjesecu = 20;
            int danUSedmici = (int)new DateTime(godina, mjesec, 29 > brojDana ? brojDana : 29).DayOfWeek;
            for (int dan = 29; dan <= brojDana; dan++)
            {
                if (danUSedmici != (int)DayOfWeek.Saturday && danUSedmici != (int)DayOfWeek.Sunday)
                    radniDaniUMjesecu++;
                danUSedmici = danUSedmici == 6 ? 0 : danUSedmici + 1;
            }

            // ← TUNING: brojač po danu umjesto grupa
            var terminaPoDanu = new int[32];
            foreach (var t in termini)
            {
                if (t.DoktorID == doktorId && t.Datum.Year == godina && t.Datum.Month == mjesec
                    && t.Status != Status.Otkazan)
                    terminaPoDanu[t.Datum.Day]++;
            }

            int zauzetiDaniCount = 0;
            for (int dan = 1; dan <= brojDana; dan++)
                if (terminaPoDanu[dan] >= ukupnoSlotova)
                    zauzetiDaniCount++;

            return zauzetiDaniCount >= radniDaniUMjesecu;
        }

        // ─── VERZIJA 4 ───────────────────────────────────────────────────────
        // Tehnika: TUNING PETLJI – minimiziranje rada unutar petlje, i
        // TUNING LOGIČKIH IZRAZA – uređivanje testova (najjeftiniji prvi).
        // t.Datum.Year i t.Datum.Month svaki put iznova razlažu datum na dijelove; zamijenjeni
        // su jednim poređenjem sa granicama mjeseca izračunatim jednom, prije petlje.
        // Redoslijed: enum (Status) → DateTime (dva poređenja long vrijednosti) → string
        // (DoktorID, najskuplje poređenje), pa short-circuit odbaci većinu termina prije
        // poređenja stringova.
        public static bool JeMjesecZauzet4(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
        {
            if (string.IsNullOrEmpty(doktorId))
                return false;

            if (termini == null)
                throw new Exception(PorukaNemaTermina);

            if (mjesec < 1 || mjesec > 12)
                throw new Exception(PorukaNevalidanMjesec);

            int ukupnoSlotova = 7;

            int brojDana = DateTime.DaysInMonth(godina, mjesec);
            int radniDaniUMjesecu = 20;
            int danUSedmici = (int)new DateTime(godina, mjesec, 29 > brojDana ? brojDana : 29).DayOfWeek;
            for (int dan = 29; dan <= brojDana; dan++)
            {
                if (danUSedmici != (int)DayOfWeek.Saturday && danUSedmici != (int)DayOfWeek.Sunday)
                    radniDaniUMjesecu++;
                danUSedmici = danUSedmici == 6 ? 0 : danUSedmici + 1;
            }

            // ← TUNING: granice mjeseca jednom, izvan petlje
            var pocetakMjeseca = new DateTime(godina, mjesec, 1);
            var pocetakSljedeceg = pocetakMjeseca.AddMonths(1);

            var terminaPoDanu = new int[32];
            foreach (var t in termini)
            {
                // ← TUNING: najjeftiniji test prvi, string na kraju
                if (t.Status != Status.Otkazan && t.Datum >= pocetakMjeseca && t.Datum < pocetakSljedeceg
                    && t.DoktorID == doktorId)
                    terminaPoDanu[t.Datum.Day]++;
            }

            int zauzetiDaniCount = 0;
            for (int dan = 1; dan <= brojDana; dan++)
                if (terminaPoDanu[dan] >= ukupnoSlotova)
                    zauzetiDaniCount++;

            return zauzetiDaniCount >= radniDaniUMjesecu;
        }

        // ─── VERZIJA 5 ───────────────────────────────────────────────────────
        // Tehnika: TUNING LOGIČKIH IZRAZA – prekid provjere čim je rezultat poznat.
        // a) Ako svih termina (bilo kojeg doktora) ima manje od radniDani × 7, nemoguće je da
        //    radniDani dana imaju po 7 termina → odmah false, bez prolaska kroz listu.
        // b) Brojanje popunjenih dana staje čim dostigne broj radnih dana.
        public static bool JeMjesecZauzet5(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
        {
            if (string.IsNullOrEmpty(doktorId))
                return false;

            if (termini == null)
                throw new Exception(PorukaNemaTermina);

            if (mjesec < 1 || mjesec > 12)
                throw new Exception(PorukaNevalidanMjesec);

            int ukupnoSlotova = 7;

            int brojDana = DateTime.DaysInMonth(godina, mjesec);
            int radniDaniUMjesecu = 20;
            int danUSedmici = (int)new DateTime(godina, mjesec, 29 > brojDana ? brojDana : 29).DayOfWeek;
            for (int dan = 29; dan <= brojDana; dan++)
            {
                if (danUSedmici != (int)DayOfWeek.Saturday && danUSedmici != (int)DayOfWeek.Sunday)
                    radniDaniUMjesecu++;
                danUSedmici = danUSedmici == 6 ? 0 : danUSedmici + 1;
            }

            // ← TUNING a): rezultat je poznat bez prolaska kroz termine
            if (termini is ICollection<Termin> kolekcija && kolekcija.Count < radniDaniUMjesecu * ukupnoSlotova)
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
            for (int dan = 1; dan <= brojDana; dan++)
            {
                if (terminaPoDanu[dan] >= ukupnoSlotova && ++zauzetiDaniCount >= radniDaniUMjesecu)
                    return true;                            // ← TUNING b): prekid čim je poznato
            }

            return false;
        }
    }
}
