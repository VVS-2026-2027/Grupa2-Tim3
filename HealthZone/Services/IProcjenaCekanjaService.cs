using HealthZone.Models;

namespace HealthZone.Services
{
    public interface IProcjenaCekanjaService
    {
        // Procjena koliko minuta pacijent čeka na pregled, prema poziciji na listi čekanja.
        int IzracunajMinuteCekanja(int pozicija, int trajanjePregledaMin);

        // Projekat 2: proširena procjena (prioriteti, pauze doktora, radno vrijeme).
        int IzracunajMinuteCekanja(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
            int trajanjePregledaMin, int minutaRadnogDana);
    }
}
