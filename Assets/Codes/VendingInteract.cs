using UnityEngine;

public class VendingInteract : MonoBehaviour
{
    [Header("Povezivanje")]
    public GameObject vendingUI;       // Ovde prevuci VendingUI panel
    public PlayerMovement playerScript; // Ovde prevuci Player objekat
    public float dometKlika = 3.5f;    // Koliko blizu moraš da priđeš

    private bool meniJeOtvoren = false;

    void Update()
    {
        // Zatvaranje menija na ESC
        if (meniJeOtvoren && Input.GetKeyDown(KeyCode.Escape))
        {
            ZatvoriMeni();
            return;
        }

        // Levi klik mišem kada je meni zatvoren
        if (!meniJeOtvoren && Input.GetMouseButtonDown(1))
        {
            // Ispaljuje nevidljivi zrak iz samog centra kamere
            Ray zrak = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit pogodak;

            if (Physics.Raycast(zrak, out pogodak, dometKlika))
            {
                // Proverava da li smo kliknuli baš na ovaj vending machine
                if (pogodak.transform == transform || pogodak.transform.IsChildOf(transform))
                {
                    OtvoriMeni();
                }
            }
        }
    }

    public void OtvoriMeni()
    {
        meniJeOtvoren = true;
        vendingUI.SetActive(true);
        
        // Zaustavlja okretanje kamere i kretanje igrača
        if (playerScript != null) playerScript.enabled = false;

        // Otključava i prikazuje kursor miša za kliktanje po 2D meniju
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ZatvoriMeni()
    {
        meniJeOtvoren = false;
        vendingUI.SetActive(false);

        // Vraća kontrolu igraču
        if (playerScript != null) playerScript.enabled = true;

        // Ponovo zaključava kursor u centar ekrana
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}