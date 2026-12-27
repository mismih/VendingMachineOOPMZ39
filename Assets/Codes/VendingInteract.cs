using UnityEngine;

public class VendingInteract : MonoBehaviour
{
    [Header("Povezivanje")]
    public GameObject vendingUI;
    public PlayerMovement playerScript;
    public float dometKlika = 3.5f;

    private bool meniJeOtvoren = false;

    void Update()
    {
        if (meniJeOtvoren && Input.GetKeyDown(KeyCode.Escape))
        {
            ZatvoriMeni();
            return;
        }

        if (!meniJeOtvoren && Input.GetMouseButtonDown(1))
        {
            Ray zrak = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            RaycastHit pogodak;

            if (Physics.Raycast(zrak, out pogodak, dometKlika))
            {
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

        if (playerScript != null) playerScript.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ZatvoriMeni()
    {
        meniJeOtvoren = false;
        vendingUI.SetActive(false);

        if (playerScript != null) playerScript.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}