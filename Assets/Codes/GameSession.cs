using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ApoenNovca
{
    public int vrednost;
    public int kolicina;
}

public class GameSession : MonoBehaviour
{
    public static GameSession Instance { get; private set; }

    [Header("Globalni status")]
    public bool isAdmin = false;
    public int novacKorisnika = 1000;

    [Header("Kasa u aparatu (Apoeni)")]
    public List<ApoenNovca> kasaAparata = new List<ApoenNovca>()
    {
        new ApoenNovca { vrednost = 10, kolicina = 10 },
        new ApoenNovca { vrednost = 20, kolicina = 10 },
        new ApoenNovca { vrednost = 50, kolicina = 5 },
        new ApoenNovca { vrednost = 100, kolicina = 5 },
        new ApoenNovca { vrednost = 200, kolicina = 2 },
        new ApoenNovca { vrednost = 500, kolicina = 1 }
    };

    private static readonly int[] DozvoljeniApoeni = { 500, 200, 100, 50, 20, 10 };

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool JeDozvoljenApoen(int vrednost)
    {
        return Array.IndexOf(DozvoljeniApoeni, vrednost) >= 0;
    }

    public int UkupnoNovcaUAparatu()
    {
        int ukupno = 0;
        foreach (var apoen in kasaAparata)
        {
            if (apoen != null && JeDozvoljenApoen(apoen.vrednost) && apoen.kolicina > 0)
            {
                ukupno += apoen.vrednost * apoen.kolicina;
            }
        }
        return ukupno;
    }

    public void DodajNovcanicuUAparat(int vrednost, int komada = 1)
    {
        if (!JeDozvoljenApoen(vrednost) || komada <= 0) return;

        ApoenNovca nadjeni = kasaAparata.Find(a => a != null && a.vrednost == vrednost);
        if (nadjeni != null)
        {
            nadjeni.kolicina += komada;
        }
    }

    public bool PokusajVratiKusur(int iznosKusura, out Dictionary<int, int> vraceniApoeni)
    {
        vraceniApoeni = new Dictionary<int, int>();

        if (iznosKusura < 0) return false;
        if (iznosKusura == 0) return true;
        if (iznosKusura % 10 != 0) return false;
        if (iznosKusura > UkupnoNovcaUAparatu()) return false;

        int cilj = iznosKusura / 10;
        int inf = int.MaxValue / 2;

        int[] dp = new int[cilj + 1];
        int[] korisceniApoen = new int[cilj + 1];
        int[] prethodni = new int[cilj + 1];

        for (int i = 1; i <= cilj; i++)
        {
            dp[i] = inf;
            prethodni[i] = -1;
        }

        dp[0] = 0;

        foreach (int vrednost in DozvoljeniApoeni)
        {
            ApoenNovca apoen = kasaAparata.Find(a => a != null && a.vrednost == vrednost);
            if (apoen == null || apoen.kolicina <= 0) continue;

            int korak = vrednost / 10;
            if (korak > cilj) continue;

            int[] noviDp = (int[])dp.Clone();
            int[] noviApoen = (int[])korisceniApoen.Clone();
            int[] noviPrethodni = (int[])prethodni.Clone();

            for (int s = 0; s <= cilj; s++)
            {
                if (dp[s] == inf) continue;

                int maxKomada = Math.Min(apoen.kolicina, (cilj - s) / korak);
                for (int k = 1; k <= maxKomada; k++)
                {
                    int sledeci = s + k * korak;
                    if (dp[s] + k < noviDp[sledeci])
                    {
                        noviDp[sledeci] = dp[s] + k;
                        noviApoen[sledeci] = vrednost;
                        noviPrethodni[sledeci] = s;
                    }
                }
            }

            dp = noviDp;
            korisceniApoen = noviApoen;
            prethodni = noviPrethodni;
        }

        if (dp[cilj] == inf) return false;

        int trenutno = cilj;
        while (trenutno > 0)
        {
            int p = prethodni[trenutno];
            int vrednost = korisceniApoen[trenutno];
            int komada = (trenutno - p) / (vrednost / 10);

            if (vraceniApoeni.ContainsKey(vrednost))
                vraceniApoeni[vrednost] += komada;
            else
                vraceniApoeni[vrednost] = komada;

            trenutno = p;
        }

        foreach (var par in vraceniApoeni)
        {
            ApoenNovca apoen = kasaAparata.Find(a => a != null && a.vrednost == par.Key);
            if (apoen != null)
            {
                apoen.kolicina -= par.Value;
            }
        }

        return true;
    }
}