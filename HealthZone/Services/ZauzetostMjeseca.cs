using HealthZone.Models;

namespace HealthZone.Services
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Projekat 2 – Irhad Breščić: JeMjesecZauzet
    //
    // Logika je izdvojena iz TerminController.GetMjesecZauzet (1. dio projekta) u čistu
    // statičku metodu, da bi se mogla testirati bez HTTP-a/kontrolera i mjeriti bez mockova.
    // Kontroler sada samo učita termine i pozove ovu metodu (ponašanje je isto).
    // Proširenje u odnosu na kontroler: validacija liste termina i broja mjeseca
    // (ranije bi new DateTime(godina, 13, 1) bacio ArgumentOutOfRangeException).
    // ═══════════════════════════════════════════════════════════════════════════
    public static partial class ZauzetostMjeseca
    {
        private const string PorukaNemaTermina = "Lista termina nije proslijeđena.";
        private const string PorukaNevalidanMjesec = "Mjesec mora biti između 1 i 12.";

        // ─── ORIGINALNA VERZIJA (V1, prije code tuning-a) ────────────────────
        // Mjesec je zauzet ako je broj dana sa svih 7 slotova zauzetih (neotkazani termini
        // tog doktora) veći ili jednak broju radnih dana (pon–pet) u mjesecu.
        public static bool JeMjesecZauzet(IEnumerable<Termin> termini, string doktorId, int godina, int mjesec)
        {
            if (string.IsNullOrEmpty(doktorId))
                return false;

            if (termini == null)
                throw new Exception(PorukaNemaTermina);

            if (mjesec < 1 || mjesec > 12)
                throw new Exception(PorukaNevalidanMjesec);

            int ukupnoSlotova = 7; // mora biti isto kao sviSlotovi.length u JS-u

            // Broj radnih dana u tom mjesecu (pon–pet)
            int radniDaniUMjesecu = 0;
            var pocetak = new DateTime(godina, mjesec, 1);
            var kraj = pocetak.AddMonths(1).AddDays(-1);

            for (var d = pocetak; d <= kraj; d = d.AddDays(1))
                if (d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday)
                    radniDaniUMjesecu++;

            var zauzetiDaniCount = termini
                .Where(t =>
                    t.DoktorID == doktorId &&
                    t.Datum.Year == godina &&
                    t.Datum.Month == mjesec &&
                    t.Status != Status.Otkazan)
                .GroupBy(t => t.Datum.Date)
                .Count(g => g.Count() >= ukupnoSlotova);

            // Smatra se da je mjesec zauzet ako su svi radni dani popunjeni
            return zauzetiDaniCount >= radniDaniUMjesecu;
        }
    }
}
