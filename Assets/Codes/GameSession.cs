using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ApoenNovca
{
    public int vrednost; // 10, 20, 50, 100, 200, 500
    public int kolicina; // Koliko komada te novčanice ima u aparatu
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

    void Awake()
    {
        // Singleton: garantuje da postoji samo jedan i da je dostupan svuda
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

    public int UkupnoNovcaUAparatu()
    {
        int ukupno = 0;
        foreach (var apoen in kasaAparata)
        {
            ukupno += apoen.vrednost * apoen.kolicina;
        }
        return ukupno;
    }

    public void DodajNovcanicuUAparat(int vrednost, int komada = 1)
    {
        ApoenNovca nadjeni = kasaAparata.Find(a => a.vrednost == vrednost);
        if (nadjeni != null)
        {
            nadjeni.kolicina += komada;
        }
    }
}