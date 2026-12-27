using UnityEngine;

[System.Serializable]
public class VendingItem
{
    public string id;
    public string naziv;
    public int cena = 100;
    public int kolicina = 3;
    public int maxKapacitet = 5;
    public GameObject prefab3D;

    public bool ImaNaStanju => kolicina > 0;

    public void Refill()
    {
        kolicina = maxKapacitet;
    }
}