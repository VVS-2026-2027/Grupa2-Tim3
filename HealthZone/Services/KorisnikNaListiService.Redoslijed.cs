using HealthZone.Models;

namespace HealthZone.Services
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Projekat 2 – Ramiz Plančić: IzracunajRedoslijed (proširena GetSortiranaListaAsync)
    //
    // GetSortiranaListaAsync iz 1. dijela sortira listu po prioritetu pa datumu jednim LINQ
    // izrazom. Problem: pacijent sa prioritetom Nizak može čekati beskonačno ako stalno
    // dolaze pacijenti višeg prioriteta. Proširena verzija uvodi STARENJE PRIORITETA (aging):
    //   - pacijent koji čeka duže od 14 dana penje se za jedan nivo,
    //   - duže od 30 dana za dva nivoa (najviše do Visok),
    //   - pacijent koji je greškom dva puta na listi ostaje samo jednom (prvi unos),
    //   - null unosi se preskaču; pacijent bez učitanog korisnika/prioriteta je Nizak.
    // Sortiranje je ručno (bubble sort, stabilno): efektivni prioritet opadajuće, pa datum
    // prijave rastuće. "sada" se prosljeđuje kao parametar, da bi metoda bila deterministička.
    // ═══════════════════════════════════════════════════════════════════════════
    public partial class KorisnikNaListiService
    {
        private const string PorukaNemaListe = "Lista čekanja nije proslijeđena.";

        // ─── ORIGINALNA PROŠIRENA VERZIJA (V1, prije code tuning-a) ──────────
        public static List<KorisnikNaListi> IzracunajRedoslijed(IList<KorisnikNaListi> lista, DateTime sada)
        {
            if (lista == null)
                throw new Exception(PorukaNemaListe);

            // Uklanjanje null unosa i duplikata (isti pacijent dva puta)
            var jedinstveni = new List<KorisnikNaListi>();
            foreach (var k in lista)
            {
                if (k == null)
                    continue;

                bool duplikat = false;
                foreach (var j in jedinstveni)
                {
                    if (j.KorisnikID == k.KorisnikID)
                        duplikat = true;
                }

                if (!duplikat)
                    jedinstveni.Add(k);
            }

            // Bubble sort po efektivnom prioritetu (sa starenjem) i datumu prijave
            for (int i = 0; i < jedinstveni.Count - 1; i++)
            {
                for (int j = 0; j < jedinstveni.Count - 1 - i; j++)
                {
                    var a = jedinstveni[j];
                    var b = jedinstveni[j + 1];

                    int prioritetA = (int)(a.Korisnik?.Prioritet ?? Prioritet.Nizak);
                    double danaA = (sada - a.Datum).TotalDays;
                    if (danaA > 30)
                        prioritetA += 2;
                    else if (danaA > 14)
                        prioritetA += 1;
                    if (prioritetA > (int)Prioritet.Visok)
                        prioritetA = (int)Prioritet.Visok;

                    int prioritetB = (int)(b.Korisnik?.Prioritet ?? Prioritet.Nizak);
                    double danaB = (sada - b.Datum).TotalDays;
                    if (danaB > 30)
                        prioritetB += 2;
                    else if (danaB > 14)
                        prioritetB += 1;
                    if (prioritetB > (int)Prioritet.Visok)
                        prioritetB = (int)Prioritet.Visok;

                    if (prioritetB > prioritetA || (prioritetB == prioritetA && b.Datum < a.Datum))
                    {
                        jedinstveni[j] = b;
                        jedinstveni[j + 1] = a;
                    }
                }
            }

            return jedinstveni;
        }
    }
}
