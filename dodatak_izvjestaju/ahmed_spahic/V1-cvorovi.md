# `ProcjenaCekanjaService.IzracunajMinuteCekanja` (V1) sa brojevima čvorova

Autor: Ahmed Spahić. Brojevi u komentarima su čvorovi kontrolnog grafa `cfg-V1.png`; kod je isti kao u repozitoriju.

```csharp
           public int IzracunajMinuteCekanja(IList<KorisnikNaListi> pacijentiNaListi, string korisnikId,
               int trajanjePregledaMin, int minutaRadnogDana)
           {
/* 1    */     if (pacijentiNaListi == null)
/* 2    */         throw new Exception(PorukaNemaListe);

/* 3    */     if (trajanjePregledaMin <= 0)
/* 4    */         throw new Exception(PorukaNevalidnoTrajanje);

/* 5, 6 */     if (minutaRadnogDana < 0 || minutaRadnogDana >= RadniDanMin)
/* 7    */         throw new Exception(PorukaIzvanRadnogVremena);

/* 8    */     var sortirana = pacijentiNaListi
/* 8    */         .OrderByDescending(p => (int)(p.Korisnik?.Prioritet ?? Prioritet.Nizak))
/* 8    */         .ThenBy(p => p.Datum)
/* 8    */         .ToList();

/* 8    */     bool pronadjen = false;
/* 8    */     int minuteRada = 0;
/* 8    */     int obavljeniPregledi = 0;

/* 9    */     foreach (var p in sortirana)
               {
/* 10   */         if (p.KorisnikID == korisnikId)
/* 11   */             pronadjen = true;

/* 12   */         if (!pronadjen)
                   {
                       int trajanje;
/* 13   */             switch (p.Korisnik?.Prioritet ?? Prioritet.Nizak)
                       {
                           case Prioritet.Visok:
/* 14   */                     trajanje = trajanjePregledaMin * ProcenatHitni / 100;
                               break;
                           case Prioritet.Srednji:
/* 15   */                     trajanje = trajanjePregledaMin * ProcenatRedovni / 100;
                               break;
                           default:
/* 16   */                     trajanje = trajanjePregledaMin * ProcenatKontrolni / 100;
                               break;
                       }

/* 17   */             minuteRada += trajanje;
/* 17   */             obavljeniPregledi++;

/* 17   */             if (obavljeniPregledi % PreglediDoPauze == 0)
/* 18   */                 minuteRada += TrajanjePauzeMin;
                   }
               }

/* 19   */     if (!pronadjen)
/* 20   */         throw new Exception(PorukaPacijentNijeNaListi);

/* 21   */     int cekanje = 0;
/* 21   */     int kapacitetDana = RadniDanMin - minutaRadnogDana;
/* 22   */     while (minuteRada >= kapacitetDana)
               {
/* 23   */         cekanje += kapacitetDana + NeradnoVrijemeMin;
/* 23   */         minuteRada -= kapacitetDana;
/* 23   */         kapacitetDana = RadniDanMin;
               }

/* 24   */     return cekanje + minuteRada;
           }
```

- Čvor 5 je uslov `minutaRadnogDana < 0`, a čvor 6 uslov `minutaRadnogDana >= RadniDanMin` (*short-circuit*: drugi se računa samo ako je prvi netačan).
- Čvor 17 je sabiranje trajanja i provjera `obavljeniPregledi % 4 == 0`.
- Čvor 25 je kraj: zajednički izlaz za `return` i sve `throw` iskaze.
