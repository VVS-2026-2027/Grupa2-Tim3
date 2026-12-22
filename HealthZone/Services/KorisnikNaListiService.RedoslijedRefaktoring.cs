using HealthZone.Models;

namespace HealthZone.Services
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Projekat 2 – Ramiz Plančić: REFAKTORING nakon code tuning-a (polazi od V5).
    // Ponašanje se ne mijenja; svaki korak je nova metoda (6, 7, 8) radi poređenja metrika.
    // ═══════════════════════════════════════════════════════════════════════════
    public partial class KorisnikNaListiService
    {
        // [Data Level] Replace a magic number with a named constant (14, 30).
        private const int DanaZaJedanNivo = 14;
        private const int DanaZaDvaNivoa = 30;

        // ─── VERZIJA 6 ───────────────────────────────────────────────────────
        // [Data Level]    Replace a magic number with a named constant: 14, 30.
        // [Routine Level] Extract a routine: uklanjanje duplikata → UkloniDuplikate,
        //                 starenje prioriteta → EfektivniPrioritet.
        public static List<KorisnikNaListi> IzracunajRedoslijed6(IList<KorisnikNaListi> lista, DateTime sada)
        {
            if (lista == null)
                throw new Exception(PorukaNemaListe);

            var jedinstveni = UkloniDuplikate(lista);

            var granicaDvaNivoa = sada.AddDays(-DanaZaDvaNivoa);
            var granicaJedanNivo = sada.AddDays(-DanaZaJedanNivo);

            var efektivni = new int[jedinstveni.Count];
            for (int i = 0; i < jedinstveni.Count; i++)
                efektivni[i] = EfektivniPrioritet(jedinstveni[i], granicaJedanNivo, granicaDvaNivoa);

            bool bilaZamjena = true;
            for (int i = 0; i < jedinstveni.Count - 1 && bilaZamjena; i++)
            {
                bilaZamjena = false;
                for (int j = 0; j < jedinstveni.Count - 1 - i; j++)
                {
                    if (efektivni[j + 1] > efektivni[j]
                        || (efektivni[j + 1] == efektivni[j] && jedinstveni[j + 1].Datum < jedinstveni[j].Datum))
                    {
                        (jedinstveni[j], jedinstveni[j + 1]) = (jedinstveni[j + 1], jedinstveni[j]);
                        (efektivni[j], efektivni[j + 1]) = (efektivni[j + 1], efektivni[j]);
                        bilaZamjena = true;
                    }
                }
            }

            return jedinstveni;
        }

        // ─── VERZIJA 7 ───────────────────────────────────────────────────────
        // [Statement Level] Move a complex boolean expression into a well-named boolean
        //                   function: uslov zamjene → TrebaZamijeniti.
        // [Data Level]      Change an array to an object / povezani podaci u jedan tip: dva
        //                   paralelna niza (pacijent, efektivni prioritet) koja su se uvijek
        //                   zamjenjivala zajedno → niz MjestoUredu.
        public static List<KorisnikNaListi> IzracunajRedoslijed7(IList<KorisnikNaListi> lista, DateTime sada)
        {
            if (lista == null)
                throw new Exception(PorukaNemaListe);

            var mjesta = NapraviMjesta(UkloniDuplikate(lista), sada);

            bool bilaZamjena = true;
            for (int i = 0; i < mjesta.Length - 1 && bilaZamjena; i++)
            {
                bilaZamjena = false;
                for (int j = 0; j < mjesta.Length - 1 - i; j++)
                {
                    if (TrebaZamijeniti(mjesta[j], mjesta[j + 1]))
                    {
                        (mjesta[j], mjesta[j + 1]) = (mjesta[j + 1], mjesta[j]);
                        bilaZamjena = true;
                    }
                }
            }

            return mjesta.Select(m => m.Pacijent).ToList();
        }

        // ─── VERZIJA 8 (konačna) ─────────────────────────────────────────────
        // [Routine Level] Substitute a simple algorithm for a complex algorithm: ručni bubble
        //                 sort (dvije ugniježđene petlje, zastavica) → stabilno LINQ sortiranje
        //                 (OrderByDescending + ThenBy čuva redoslijed jednakih, isto kao bubble
        //                 sort koji mijenja samo strogo "bolje"). Kriterij sortiranja je sada
        //                 napisan deklarativno, na jednom mjestu.
        public static List<KorisnikNaListi> IzracunajRedoslijed8(IList<KorisnikNaListi> lista, DateTime sada)
        {
            if (lista == null)
                throw new Exception(PorukaNemaListe);

            return NapraviMjesta(UkloniDuplikate(lista), sada)
                .OrderByDescending(m => m.EfektivniPrioritet)
                .ThenBy(m => m.Pacijent.Datum)
                .Select(m => m.Pacijent)
                .ToList();
        }

        // ─── Pomoćni tip i metode nastale refaktoringom ──────────────────────

        private readonly record struct MjestoUredu(KorisnikNaListi Pacijent, int EfektivniPrioritet);

        // Prvi unos svakog pacijenta ostaje, null unosi i kasniji duplikati se izbacuju.
        private static List<KorisnikNaListi> UkloniDuplikate(IList<KorisnikNaListi> lista)
        {
            var jedinstveni = new List<KorisnikNaListi>(lista.Count);
            var vidjeniPacijenti = new HashSet<string>();
            foreach (var k in lista)
            {
                if (k != null && vidjeniPacijenti.Add(k.KorisnikID))
                    jedinstveni.Add(k);
            }

            return jedinstveni;
        }

        // Starenje: prijava prije granice od 30 dana → +2 nivoa, prije granice od 14 → +1.
        private static int EfektivniPrioritet(KorisnikNaListi pacijent, DateTime granicaJedanNivo,
            DateTime granicaDvaNivoa)
        {
            int prioritet = (int)(pacijent.Korisnik?.Prioritet ?? Prioritet.Nizak);
            if (pacijent.Datum < granicaDvaNivoa)
                prioritet += 2;
            else if (pacijent.Datum < granicaJedanNivo)
                prioritet += 1;

            return Math.Min(prioritet, (int)Prioritet.Visok);
        }

        private static MjestoUredu[] NapraviMjesta(List<KorisnikNaListi> pacijenti, DateTime sada)
        {
            var granicaDvaNivoa = sada.AddDays(-DanaZaDvaNivoa);
            var granicaJedanNivo = sada.AddDays(-DanaZaJedanNivo);

            var mjesta = new MjestoUredu[pacijenti.Count];
            for (int i = 0; i < pacijenti.Count; i++)
                mjesta[i] = new MjestoUredu(pacijenti[i],
                    EfektivniPrioritet(pacijenti[i], granicaJedanNivo, granicaDvaNivoa));

            return mjesta;
        }

        // Drugi ide ispred prvog ako ima viši efektivni prioritet, ili isti a raniju prijavu.
        private static bool TrebaZamijeniti(MjestoUredu prvi, MjestoUredu drugi)
            => drugi.EfektivniPrioritet > prvi.EfektivniPrioritet
               || (drugi.EfektivniPrioritet == prvi.EfektivniPrioritet && drugi.Pacijent.Datum < prvi.Pacijent.Datum);
    }
}
