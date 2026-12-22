using HealthZone.Models;

namespace HealthZone.Services
{
    // ═══════════════════════════════════════════════════════════════════════════
    // Projekat 2 – Ramiz Plančić: CODE TUNING metode IzracunajRedoslijed.
    // Svaka tehnika je primijenjena na prethodnu verziju i sačuvana kao nova metoda sa rednim brojem.
    // Sve verzije vraćaju isti redoslijed (ListaCekanjaRedoslijedTuningRegresijaTests).
    // ═══════════════════════════════════════════════════════════════════════════
    public partial class KorisnikNaListiService
    {
        // ─── VERZIJA 2 ───────────────────────────────────────────────────────
        // Tehnika: TUNING PETLJI – minimiziranje rada unutar petlje (uz keširanje rezultata).
        // V1 računa efektivni prioritet oba pacijenta u SVAKOM poređenju unutrašnje petlje,
        // tj. ~n² puta. Ovdje se računa jednom po pacijentu u niz `efektivni`, a kod zamjene
        // mjesta se zamjenjuju i vrijednosti u nizu.
        public static List<KorisnikNaListi> IzracunajRedoslijed2(IList<KorisnikNaListi> lista, DateTime sada)
        {
            if (lista == null)
                throw new Exception(PorukaNemaListe);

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

            // ← TUNING: efektivni prioritet jednom po pacijentu
            var efektivni = new int[jedinstveni.Count];
            for (int i = 0; i < jedinstveni.Count; i++)
            {
                int prioritet = (int)(jedinstveni[i].Korisnik?.Prioritet ?? Prioritet.Nizak);
                double dana = (sada - jedinstveni[i].Datum).TotalDays;
                if (dana > 30)
                    prioritet += 2;
                else if (dana > 14)
                    prioritet += 1;
                if (prioritet > (int)Prioritet.Visok)
                    prioritet = (int)Prioritet.Visok;
                efektivni[i] = prioritet;
            }

            for (int i = 0; i < jedinstveni.Count - 1; i++)
            {
                for (int j = 0; j < jedinstveni.Count - 1 - i; j++)
                {
                    if (efektivni[j + 1] > efektivni[j]
                        || (efektivni[j + 1] == efektivni[j] && jedinstveni[j + 1].Datum < jedinstveni[j].Datum))
                    {
                        (jedinstveni[j], jedinstveni[j + 1]) = (jedinstveni[j + 1], jedinstveni[j]);
                        (efektivni[j], efektivni[j + 1]) = (efektivni[j + 1], efektivni[j]);
                    }
                }
            }

            return jedinstveni;
        }

        // ─── VERZIJA 3 ───────────────────────────────────────────────────────
        // Tehnika: TUNING IZRAZA – unaprijed izračunati rezultati (granice datuma).
        // (sada − Datum).TotalDays pravi TimeSpan i dijeli u double za svakog pacijenta.
        // Granice 14 i 30 dana se izračunaju jednom kao datumi, pa ostaje samo poređenje
        // dva DateTime-a: dana > 30  ⇔  Datum < sada − 30 dana.
        public static List<KorisnikNaListi> IzracunajRedoslijed3(IList<KorisnikNaListi> lista, DateTime sada)
        {
            if (lista == null)
                throw new Exception(PorukaNemaListe);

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

            // ← TUNING: granice jednom, izvan petlje
            var granica30 = sada.AddDays(-30);
            var granica14 = sada.AddDays(-14);

            var efektivni = new int[jedinstveni.Count];
            for (int i = 0; i < jedinstveni.Count; i++)
            {
                int prioritet = (int)(jedinstveni[i].Korisnik?.Prioritet ?? Prioritet.Nizak);
                var datum = jedinstveni[i].Datum;
                if (datum < granica30)
                    prioritet += 2;
                else if (datum < granica14)
                    prioritet += 1;
                if (prioritet > (int)Prioritet.Visok)
                    prioritet = (int)Prioritet.Visok;
                efektivni[i] = prioritet;
            }

            for (int i = 0; i < jedinstveni.Count - 1; i++)
            {
                for (int j = 0; j < jedinstveni.Count - 1 - i; j++)
                {
                    if (efektivni[j + 1] > efektivni[j]
                        || (efektivni[j + 1] == efektivni[j] && jedinstveni[j + 1].Datum < jedinstveni[j].Datum))
                    {
                        (jedinstveni[j], jedinstveni[j + 1]) = (jedinstveni[j + 1], jedinstveni[j]);
                        (efektivni[j], efektivni[j + 1]) = (efektivni[j + 1], efektivni[j]);
                    }
                }
            }

            return jedinstveni;
        }

        // ─── VERZIJA 4 ───────────────────────────────────────────────────────
        // Tehnika: TUNING LOGIČKIH IZRAZA – prekid provjere čim je rezultat poznat.
        // a) traženje duplikata staje (break) čim se nađe prvi isti pacijent,
        // b) bubble sort staje čim jedan prolaz ne napravi nijednu zamjenu (lista je sortirana);
        //    za već skoro sortiranu listu (tipično: novi pacijenti se dodaju na kraj) to je
        //    1–2 prolaza umjesto n − 1.
        public static List<KorisnikNaListi> IzracunajRedoslijed4(IList<KorisnikNaListi> lista, DateTime sada)
        {
            if (lista == null)
                throw new Exception(PorukaNemaListe);

            var jedinstveni = new List<KorisnikNaListi>();
            foreach (var k in lista)
            {
                if (k == null)
                    continue;

                bool duplikat = false;
                foreach (var j in jedinstveni)
                {
                    if (j.KorisnikID == k.KorisnikID)
                    {
                        duplikat = true;
                        break;                              // ← TUNING a)
                    }
                }

                if (!duplikat)
                    jedinstveni.Add(k);
            }

            var granica30 = sada.AddDays(-30);
            var granica14 = sada.AddDays(-14);

            var efektivni = new int[jedinstveni.Count];
            for (int i = 0; i < jedinstveni.Count; i++)
            {
                int prioritet = (int)(jedinstveni[i].Korisnik?.Prioritet ?? Prioritet.Nizak);
                var datum = jedinstveni[i].Datum;
                if (datum < granica30)
                    prioritet += 2;
                else if (datum < granica14)
                    prioritet += 1;
                if (prioritet > (int)Prioritet.Visok)
                    prioritet = (int)Prioritet.Visok;
                efektivni[i] = prioritet;
            }

            bool bilaZamjena = true;
            for (int i = 0; i < jedinstveni.Count - 1 && bilaZamjena; i++)   // ← TUNING b)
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

        // ─── VERZIJA 5 ───────────────────────────────────────────────────────
        // Tehnika: TUNING PODATAKA – korištenje suplementarnog indeksa (HashSet).
        // Provjera duplikata je i dalje prolazila kroz sve dosad dodane pacijente (O(n²)).
        // HashSet<string> sa KorisnikID-evima daje provjeru u O(1).
        public static List<KorisnikNaListi> IzracunajRedoslijed5(IList<KorisnikNaListi> lista, DateTime sada)
        {
            if (lista == null)
                throw new Exception(PorukaNemaListe);

            var jedinstveni = new List<KorisnikNaListi>(lista.Count);
            var vidjeniPacijenti = new HashSet<string>();                     // ← TUNING
            foreach (var k in lista)
            {
                if (k != null && vidjeniPacijenti.Add(k.KorisnikID))
                    jedinstveni.Add(k);
            }

            var granica30 = sada.AddDays(-30);
            var granica14 = sada.AddDays(-14);

            var efektivni = new int[jedinstveni.Count];
            for (int i = 0; i < jedinstveni.Count; i++)
            {
                int prioritet = (int)(jedinstveni[i].Korisnik?.Prioritet ?? Prioritet.Nizak);
                var datum = jedinstveni[i].Datum;
                if (datum < granica30)
                    prioritet += 2;
                else if (datum < granica14)
                    prioritet += 1;
                if (prioritet > (int)Prioritet.Visok)
                    prioritet = (int)Prioritet.Visok;
                efektivni[i] = prioritet;
            }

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
    }
}
