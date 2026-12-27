using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class VendingSlotUI
{
    public VendingItem proizvod;
    public Image slikaNaPolici;
    public TMP_InputField adminKolicinaInput;
}

public class VendingMachineManager : MonoBehaviour
{
    [Header("Veza sa 3D svetom")]
    public VendingInteract vendingInteract;
    public Transform tackaIzbacivanja;

    [Header("Displej i Korisnik")]
    public TextMeshProUGUI displejAparata;
    public TextMeshProUGUI novacKorisnikaText;

    [Header("20 Slotova")]
    public List<VendingSlotUI> slotovi = new List<VendingSlotUI>();

    [Header("Login Panel (Katanac)")]
    public string adminSifra = "1234";
    public GameObject passwordPanel;
    public TMP_InputField sifraInput;

    [Header("Admin Panel")]
    public GameObject adminPanel;
    public TextMeshProUGUI adminKorisnikNovacText;
    public TextMeshProUGUI adminAparatNovacText;

    private string trenutniUnos = "";

    void Awake()
    {
        SakrijSvePanele();
    }

    void OnEnable()
    {
        SakrijSvePanele();
        ObrisiUnos();
        OsveziSve();
    }

    public void SakrijSvePanele()
    {
        if (passwordPanel != null) passwordPanel.SetActive(false);
        if (adminPanel != null) adminPanel.SetActive(false);
    }

    public void UnesiBroj(string cifra)
    {
        if (trenutniUnos.Length >= 2) return;
        trenutniUnos += cifra;
        Debug.Log($"[UNOS] Dodata cifra: '{cifra}' | Trenutni unos: '{trenutniUnos}'");

        if (displejAparata != null)
            displejAparata.text = trenutniUnos;
        else
            Debug.LogWarning("VendingMachineManager: Nije povezan 'Displej Aparata' u Inspectoru.");
    }

    public void ObrisiUnos()
    {
        trenutniUnos = "";
        if (displejAparata != null) displejAparata.text = "--";
        Debug.Log("[UNOS] Obrisano.");
    }

    public void PotvrdiKupovinu()
    {
        Debug.Log($"[KUPOVINA] Pokusaj kupovine za ID: '{trenutniUnos}'");
        if (string.IsNullOrEmpty(trenutniUnos)) return;

        if (GameSession.Instance == null)
        {
            Debug.LogError("VendingMachineManager: GameSession.Instance je null! Proveri da li objekat GameManager ima skriptu GameSession.");
            return;
        }

        VendingSlotUI izabraniSlot = slotovi.Find(s => s != null && s.proizvod != null && s.proizvod.id == trenutniUnos);

        if (izabraniSlot == null)
        {
            Debug.LogWarning($"[KUPOVINA] ERR - Nije pronadjen proizvod sa ID: '{trenutniUnos}'");
            if (displejAparata != null) displejAparata.text = "ERR";
            trenutniUnos = "";
            return;
        }

        VendingItem item = izabraniSlot.proizvod;
        int uplaceno = GameSession.Instance.novacKorisnika;
        Debug.Log($"[KUPOVINA] Pronadjen proizvod ID='{item.id}', cena={item.cena}, kolicina={item.kolicina}, novac korisnika={uplaceno}");

        if (!item.ImaNaStanju)
        {
            Debug.LogWarning($"[KUPOVINA] PRAZNO - Nema na stanju ID='{item.id}'");
            if (displejAparata != null) displejAparata.text = "PRAZNO";
            trenutniUnos = "";
            return;
        }

        if (uplaceno < item.cena)
        {
            Debug.LogWarning($"[KUPOVINA] Nema dovoljno novca. Cena: {item.cena}, Korisnik ima: {uplaceno}");
            if (displejAparata != null) displejAparata.text = $"CENA {item.cena}";
            trenutniUnos = "";
            return;
        }

        int kusur = uplaceno - item.cena;
        if (!GameSession.Instance.PokusajVratiKusur(kusur, out Dictionary<int, int> vraceniApoeni))
        {
            if (kusur % 10 != 0)
                Debug.LogWarning($"[KUSUR] Nije moguce vratiti {kusur} RSD jer dozvoljeni apoeni su samo 10, 20, 50, 100, 200 i 500.");
            else
                Debug.LogWarning($"[KUSUR] Aparat nema odgovarajuce apoene da vrati kusur od {kusur} RSD.");

            if (displejAparata != null) displejAparata.text = "NEMA KUSURA";
            trenutniUnos = "";
            return;
        }

        GameSession.Instance.novacKorisnika = kusur;
        item.kolicina--;

        if (kusur > 0)
        {
            string detaljiKusura = string.Join(", ", vraceniApoeni.OrderByDescending(p => p.Key).Select(p => $"{p.Value}x{p.Key}"));
            Debug.Log($"[KUSUR] Vraceno {kusur} RSD: {detaljiKusura}");
        }
        else
        {
            Debug.Log("[KUSUR] Nema kusura (0 RSD).");
        }

        Debug.Log($"[KUPOVINA] USPESNO! Kupljen ID='{item.id}' za {item.cena} RSD. Preostalo korisniku: {GameSession.Instance.novacKorisnika} RSD. Preostala kolicina: {item.kolicina}");
        trenutniUnos = "";
        OsveziSve();

        if (item.prefab3D != null && tackaIzbacivanja != null)
        {
            Instantiate(item.prefab3D, tackaIzbacivanja.position, Quaternion.identity);
            Debug.Log($"[3D] Izbacen prefab '{item.prefab3D.name}' na poziciju {tackaIzbacivanja.position}");
        }
        else
        {
            Debug.LogWarning("[3D] Nije izbacen objekat jer je prefab3D ili tackaIzbacivanja null.");
        }

        SakrijSvePanele();

        if (vendingInteract != null)
        {
            vendingInteract.ZatvoriMeni();
        }
    }

    public void OsveziSve()
    {
        if (GameSession.Instance != null)
        {
            if (novacKorisnikaText != null)
                novacKorisnikaText.text = $"{GameSession.Instance.novacKorisnika} RSD";

            if (adminKorisnikNovacText != null)
                adminKorisnikNovacText.text = $"{GameSession.Instance.novacKorisnika} RSD";

            if (adminAparatNovacText != null)
                adminAparatNovacText.text = $"{GameSession.Instance.UkupnoNovcaUAparatu()} RSD";

            Debug.Log($"[OSVEZI] Korisnik: {GameSession.Instance.novacKorisnika} RSD | Aparat: {GameSession.Instance.UkupnoNovcaUAparatu()} RSD");
        }

        foreach (var slot in slotovi)
        {
            if (slot == null || slot.proizvod == null) continue;

            if (slot.slikaNaPolici != null)
                slot.slikaNaPolici.gameObject.SetActive(slot.proizvod.ImaNaStanju);

            if (slot.adminKolicinaInput != null)
                slot.adminKolicinaInput.text = slot.proizvod.kolicina.ToString();
        }
    }

    public void KlikNaKeyDugme()
    {
        if (GameSession.Instance != null && GameSession.Instance.isAdmin)
        {
            if (passwordPanel != null) passwordPanel.SetActive(false);

            if (adminPanel != null)
            {
                adminPanel.SetActive(true);
                OsveziSve();
            }
            else
            {
                Debug.LogWarning("VendingMachineManager: Nije povezan 'Admin Panel' u Inspectoru.");
            }
        }
        else
        {
            if (adminPanel != null) adminPanel.SetActive(false);
            if (sifraInput != null) sifraInput.text = "";

            if (passwordPanel != null)
                passwordPanel.SetActive(true);
            else
                Debug.LogWarning("VendingMachineManager: Nije povezan 'Password Panel' u Inspectoru.");
        }
    }

    public void ProveriAdminSifru()
    {
        if (sifraInput == null)
        {
            Debug.LogWarning("VendingMachineManager: Nije povezan 'Sifra Input' u Inspectoru.");
            return;
        }

        if (sifraInput.text.Trim() == adminSifra)
        {
            if (GameSession.Instance != null) GameSession.Instance.isAdmin = true;
            if (passwordPanel != null) passwordPanel.SetActive(false);
            if (adminPanel != null) adminPanel.SetActive(true);
            OsveziSve();
            Debug.Log("[LOGIN] Tacna sifra, otvoren AdminPanel.");
        }
        else
        {
            sifraInput.text = "";
            if (sifraInput.placeholder is TextMeshProUGUI placeholderText)
                placeholderText.text = "Pogrešna šifra!";
            Debug.LogWarning("[LOGIN] Pogresna sifra.");
        }
    }

    public void ZatvoriPasswordPanel()
    {
        if (passwordPanel != null) passwordPanel.SetActive(false);
    }

    public void SacuvajIZatvoriAdmin()
    {
        foreach (var slot in slotovi)
        {
            if (slot == null || slot.proizvod == null) continue;

            if (slot.adminKolicinaInput != null && int.TryParse(slot.adminKolicinaInput.text, out int novaKolicina))
            {
                slot.proizvod.kolicina = Mathf.Max(0, novaKolicina);
            }
        }

        OsveziSve();
        if (adminPanel != null) adminPanel.SetActive(false);
        Debug.Log("[ADMIN] Sacuvano i zatvoreno.");
    }

    public void DodajNovacKorisniku(int vrednost)
    {
        Debug.Log($"[ON CLICK KORISNIK] Kliknuto dugme za dodavanje: +{vrednost} RSD");
        if (GameSession.Instance == null)
        {
            Debug.LogError("VendingMachineManager: GameSession.Instance je null!");
            return;
        }

        int staroStanje = GameSession.Instance.novacKorisnika;
        GameSession.Instance.novacKorisnika += vrednost;
        Debug.Log($"[ON CLICK KORISNIK] Ubaceno: {vrednost} RSD | Staro stanje: {staroStanje} RSD | Novo stanje: {GameSession.Instance.novacKorisnika} RSD");
        OsveziSve();
    }

    public void DodajApoenUAparat(int vrednostApoena)
    {
        Debug.Log($"[ON CLICK APARAT] Kliknuto dugme za ubacivanje apoena u aparat: +{vrednostApoena} RSD");
        if (GameSession.Instance == null)
        {
            Debug.LogError("VendingMachineManager: GameSession.Instance je null!");
            return;
        }

        int staroStanje = GameSession.Instance.UkupnoNovcaUAparatu();
        GameSession.Instance.DodajNovcanicuUAparat(vrednostApoena, 1);
        Debug.Log($"[ON CLICK APARAT] Ubacen apoen: {vrednostApoena} RSD (x1) | Staro ukupno: {staroStanje} RSD | Novo ukupno: {GameSession.Instance.UkupnoNovcaUAparatu()} RSD");
        OsveziSve();
    }

    public void RefillSveProizvode()
    {
        foreach (var slot in slotovi)
        {
            if (slot == null || slot.proizvod == null) continue;
            slot.proizvod.Refill();
        }
        OsveziSve();
        Debug.Log("[ADMIN] Svi proizvodi dopunjeni.");
    }

    public void OdjaviAdmina()
    {
        if (GameSession.Instance != null) GameSession.Instance.isAdmin = false;
        if (adminPanel != null) adminPanel.SetActive(false);
        Debug.Log("[ADMIN] Admin odjavljen.");
    }
}