using UnityEngine;

[System.Serializable]
public class VendingItem
{
    public string id;             // "1", "2", ... "20"
    public string naziv;          // Npr. "Doritos", "Sprite", "Zippo"
    public int cena = 100;
    public int kolicina = 3;
    public int maxKapacitet = 5;  // Za Refill dugme u Admin panelu
    public GameObject prefab3D;   // Ovde ćeš kasnije prevući 3D model!

    public bool ImaNaStanju => kolicina > 0;

    public void Refill()
    {
        kolicina = maxKapacitet;
    }
}