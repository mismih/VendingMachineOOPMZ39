using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class VendingSlotUI
{
    public VendingItem proizvod;
    public Image slikaNaPolici; // Jedna od 20 slika iz tvog "Products" foldera
}

public class VendingMachineManager : MonoBehaviour
{
    [Header("Veza sa 3D svetom")]
    public VendingInteract vendingInteract; // Prevuci "vendings" objekat ovde
    public Transform tackaIzbacivanja;      // Gde će se kasnije stvoriti 3D objekat

    [Header("Displej i Korisnik")]
    public TextMeshProUGUI displejAparata;  // Mali ekran na aparatu
    public TextMeshProUGUI novacKorisnikaText;

    [Header("20 Slotova")]
    public List<VendingSlotUI> slotovi = new List<VendingSlotUI>();

    [Header("Admin Sistem (Key dugme)")]
    public string adminSifra = "1234";
    public GameObject passwordPanel;
    public TMP_InputField sifraInput;
    public GameObject adminPanel;
    public TextMeshProUGUI adminInfoText; // Prikazuje stanje proizvoda i apoena (10..500)

    private string trenutniUnos = "";

    void OnEnable()
    {
        // Svaki put kad se otvori Canvas, osveži stanje polica i novca
        ObrisiUnos();
        OsveziSve();
    }

    // --- KUCANJE NA TASTATURI APARATA ---

    public void UnesiBroj(string cifra)
    {
        if (trenutniUnos.Length >= 2) return;
        trenutniUnos += cifra;
        displejAparata.text = trenutniUnos;
    }

    public void ObrisiUnos()
    {
        trenutniUnos = "";
        if (displejAparata != null) displejAparata.text = "--";
    }

    public void PotvrdiKupovinu()
    {
        if (string.IsNullOrEmpty(trenutniUnos)) return;

        VendingSlotUI izabraniSlot = slotovi.Find(s => s.proizvod.id == trenutniUnos);

        if (izabraniSlot == null)
        {
            displejAparata.text = "ERR";
            trenutniUnos = "";
            return;
        }

        VendingItem item = izabraniSlot.proizvod;

        if (!item.ImaNaStanju)
        {
            displejAparata.text = "PRAZNO";
            trenutniUnos = "";
            return;
        }

        if (GameSession.Instance.novacKorisnika < item.cena)
        {
            displejAparata.text = $"CENA {item.cena}";
            trenutniUnos = "";
            return;
        }

        // 1. Skidanje novca i stanja
        GameSession.Instance.novacKorisnika -= item.cena;
        item.kolicina--;
        trenutniUnos = "";
        OsveziSve();

        // 2. OOP Spawn 3D objekta (čim kasnije dodaš prefab3D u Inspectoru, ovo radi samo!)
        if (item.prefab3D != null && tackaIzbacivanja != null)
        {
            Instantiate(item.prefab3D, tackaIzbacivanja.position, Quaternion.identity);
        }

        // 3. Zatvaranje menija i povratak u 3D svet
        if (vendingInteract != null)
        {
            vendingInteract.ZatvoriMeni();
        }
    }

    public void OsveziSve()
    {
        if (novacKorisnikaText != null && GameSession.Instance != null)
        {
            novacKorisnikaText.text = $"Novac: {GameSession.Instance.novacKorisnika} RSD";
        }

        string adminIzvestaj = "=== STANJE PROIZVODA ===\n";

        foreach (var slot in slotovi)
        {
            // Ako nema na stanju, slika se gasi i polje ostaje prazno!
            if (slot.slikaNaPolici != null)
            {
                slot.slikaNaPolici.gameObject.SetActive(slot.proizvod.ImaNaStanju);
            }

            adminIzvestaj += $"[{slot.proizvod.id}] {slot.proizvod.naziv}: {slot.proizvod.kolicina}/{slot.proizvod.maxKapacitet} | ";
        }

        if (GameSession.Instance != null)
        {
            adminIzvestaj += $"\n\n=== NOVAC KORISNIKA: {GameSession.Instance.novacKorisnika} RSD ===\n";
            adminIzvestaj += $"=== KASA APARATA (Ukupno: {GameSession.Instance.UkupnoNovcaUAparatu()} RSD) ===\n";

            foreach (var apoen in GameSession.Instance.kasaAparata)
            {
                adminIzvestaj += $"{apoen.vrednost} RSD: {apoen.kolicina} kom   ";
            }
        }

        if (adminInfoText != null)
        {
            adminInfoText.text = adminIzvestaj;
        }
    }

    // --- ADMIN PANEL (HEXTECH KEY) ---

    public void KlikNaKeyDugme()
    {
        // Ako je već ulogovan kao admin ranije u igri, otvara direktno panel!
        if (GameSession.Instance.isAdmin)
        {
            adminPanel.SetActive(true);
            OsveziSve();
        }
        else
        {
            sifraInput.text = "";
            passwordPanel.SetActive(true);
        }
    }

    public void ProveriAdminSifru()
    {
        if (sifraInput.text == adminSifra)
        {
            GameSession.Instance.isAdmin = true; // Globalno otključano za celu igru!
            passwordPanel.SetActive(false);
            adminPanel.SetActive(true);
            OsveziSve();
        }
        else
        {
            sifraInput.text = "";
        }
    }

    public void OdjaviAdmina()
    {
        GameSession.Instance.isAdmin = false;
        adminPanel.SetActive(false);
    }

    // Dugme "Refill All" u Admin panelu
    public void RefillSveProizvode()
    {
        foreach (var slot in slotovi)
        {
            slot.proizvod.Refill();
        }
        OsveziSve();
    }

    // Dugmići za dodavanje novčanica u kasu aparata (prosledi 10, 20, 50, 100, 200 ili 500)
    public void DodajApoenUAparat(int vrednostApoena)
    {
        GameSession.Instance.DodajNovcanicuUAparat(vrednostApoena, 1);
        OsveziSve();
    }
}