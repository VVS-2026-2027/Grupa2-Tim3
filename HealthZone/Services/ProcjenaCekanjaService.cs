using HealthZone.Models;

namespace HealthZone.Services
{
    public partial class ProcjenaCekanjaService : IProcjenaCekanjaService
    {
        // Prva validna pozicija na listi čekanja (pacijent koji je sljedeći na redu).
        private const int PrvaPozicija = 1;

        private const string PorukaNevalidnaPozicija = "Pozicija na listi mora biti veća od 0.";
        private const string PorukaNevalidnoTrajanje = "Trajanje pregleda mora biti veće od 0.";

        // ─── Projekat 2: konstante proširene procjene čekanja ────────────────
        // Radno vrijeme ambulante je 08:00–16:00 (480 min), ostatak dana (960 min) je neradno.
        private const int RadniDanMin = 480;
        private const int NeradnoVrijemeMin = 960;

        // Trajanje pregleda u procentima osnovnog trajanja, po prioritetu pacijenta.
        private const int ProcenatHitni = 150;      // Prioritet.Visok – hitan pregled traje duže
        private const int ProcenatRedovni = 100;    // Prioritet.Srednji – redovan pregled
        private const int ProcenatKontrolni = 75;   // Prioritet.Nizak ili bez prioriteta – kontrola

        // Nakon svakih 4 obavljena pregleda doktor ima pauzu od 15 minuta.
        private const int PreglediDoPauze = 4;
        private const int TrajanjePauzeMin = 15;

        private const string PorukaNemaListe = "Lista čekanja nije proslijeđena.";
        private const string PorukaIzvanRadnogVremena = "Trenutno vrijeme mora biti unutar radnog vremena (0–479 min).";
        private const string PorukaPacijentNijeNaListi = "Pacijent nije na listi čekanja.";

        // Pacijent čeka dok se ne obave pregledi svih koji su ispred njega na listi.
        public int IzracunajMinuteCekanja(int pozicija, int trajanjePregledaMin)
        {
            if (pozicija < PrvaPozicija)
                throw new Exception(PorukaNevalidnaPozicija);

            if (trajanjePregledaMin <= 0)
                throw new Exception(PorukaNevalidnoTrajanje);

            return BrojPacijenataIspred(pozicija) * trajanjePregledaMin;
        }

        private static int BrojPacijenataIspred(int pozicija) => pozicija - PrvaPozicija;

        // ─── Projekat 2: PROŠIRENA PROCJENA ČEKANJA (originalna verzija, prije code tuning-a) ──
        //
        // TDD verzija iznad pretpostavlja da svi pregledi traju jednako i da doktor radi bez
        // prekida. Proširena verzija računa stvarno čekanje pacijenta korisnikId na listi:
        //   1. lista se sortira kao u KorisnikNaListiService.GetSortiranaListaAsync
        //      (prioritet Visok > Srednji > Nizak, pa raniji datum prijave),
        //   2. svaki pacijent ispred traje prema svom prioritetu (150 % / 100 % / 75 %),
        //   3. nakon svakih 4 pregleda doktor ima pauzu od 15 min,
        //   4. ako posao ne stane u ostatak radnog dana, čekanje se prenosi na sljedeći radni dan
        //      (dodaje se 960 min neradnog vremena za svaku noć).
        // minutaRadnogDana = koliko je minuta prošlo od početka radnog dana (0 = 08:00).
        public int IzracunajMinuteCekanja(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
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
                    pronadjen = true;

                if (!pronadjen)
                {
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
    }
}
