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
    }
}
