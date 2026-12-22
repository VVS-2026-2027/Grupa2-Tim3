# `KorisnikNaListiService.IzracunajRedoslijed` (V1) sa brojevima čvorova

Autor: Ramiz Plančić. Brojevi u komentarima su čvorovi kontrolnog grafa `cfg-V1.png`; kod je isti kao u repozitoriju.

```csharp
                 public static List<KorisnikNaListi> IzracunajRedoslijed(IList<KorisnikNaListi> lista, DateTime sada)
                 {
/* 1          */     if (lista == null)
/* 2          */         throw new Exception(PorukaNemaListe);

                     // Uklanjanje null unosa i duplikata (isti pacijent dva puta)
/* 3          */     var jedinstveni = new List<KorisnikNaListi>();
/* 4          */     foreach (var k in lista)
                     {
/* 5          */         if (k == null)
                             continue;

/* 6          */         bool duplikat = false;
/* 7          */         foreach (var j in jedinstveni)
                         {
/* 8          */             if (j.KorisnikID == k.KorisnikID)
/* 9          */                 duplikat = true;
                         }

/* 10         */         if (!duplikat)
/* 11         */             jedinstveni.Add(k);
                     }

                     // Bubble sort po efektivnom prioritetu (sa starenjem) i datumu prijave
/* 12, 13, 33 */     for (int i = 0; i < jedinstveni.Count - 1; i++)
                     {
/* 14, 15, 32 */         for (int j = 0; j < jedinstveni.Count - 1 - i; j++)
                         {
/* 16         */             var a = jedinstveni[j];
/* 16         */             var b = jedinstveni[j + 1];

/* 16         */             int prioritetA = (int)(a.Korisnik?.Prioritet ?? Prioritet.Nizak);
/* 16         */             double danaA = (sada - a.Datum).TotalDays;
/* 16         */             if (danaA > 30)
/* 17         */                 prioritetA += 2;
/* 18         */             else if (danaA > 14)
/* 19         */                 prioritetA += 1;
/* 20         */             if (prioritetA > (int)Prioritet.Visok)
/* 21         */                 prioritetA = (int)Prioritet.Visok;

/* 22         */             int prioritetB = (int)(b.Korisnik?.Prioritet ?? Prioritet.Nizak);
/* 22         */             double danaB = (sada - b.Datum).TotalDays;
/* 22         */             if (danaB > 30)
/* 23         */                 prioritetB += 2;
/* 24         */             else if (danaB > 14)
/* 25         */                 prioritetB += 1;
/* 26         */             if (prioritetB > (int)Prioritet.Visok)
/* 27         */                 prioritetB = (int)Prioritet.Visok;

/* 28, 29, 30 */             if (prioritetB > prioritetA || (prioritetB == prioritetA && b.Datum < a.Datum))
                             {
/* 31         */                 jedinstveni[j] = b;
/* 31         */                 jedinstveni[j + 1] = a;
                             }
                         }
                     }

/* 34         */     return jedinstveni;
                 }
```

- Vanjska `for` petlja: 12 je `i = 0`, 13 uslov, 33 korak `i++`; unutrašnja: 14 je `j = 0`, 15 uslov, 32 korak `j++`.
- Čvor 16 računa osnovni prioritet za `a` i provjerava `danaA > 30`; čvor 22 isto za `b`.
- Čvor 28 je uslov `prioritetB > prioritetA`, 29 `prioritetB == prioritetA`, a 30 `b.Datum < a.Datum` (*short-circuit*).
- Čvor 35 je kraj: zajednički izlaz za `return` i `throw`.
