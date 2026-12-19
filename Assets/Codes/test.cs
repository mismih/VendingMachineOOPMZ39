using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Podešavanja")]
    public float brzinaKretanja = 6f;
    public float visinaSkoka = 1.5f; // Novo: koliko visoko skačeš
    public float osetljivostMisa = 2f;
    public float gravitacija = -9.81f;
    public Transform kamera;

    private CharacterController controller;
    private float vertikalnaBrzina;
    private float rotacijaGoreDole = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // 1. Gledanje mišem
        float misX = Input.GetAxis("Mouse X") * osetljivostMisa;
        float misY = Input.GetAxis("Mouse Y") * osetljivostMisa;

        rotacijaGoreDole -= misY;
        rotacijaGoreDole = Mathf.Clamp(rotacijaGoreDole, -90f, 90f);

        kamera.localRotation = Quaternion.Euler(rotacijaGoreDole, 0f, 0f);
        transform.Rotate(Vector3.up * misX);

        // 2. Kretanje (WASD ili strelice)
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 pokret = transform.right * x + transform.forward * z;
        controller.Move(pokret * brzinaKretanja * Time.deltaTime);

        // 3. Provera tla i skakanje (Jump = Space)
        if (controller.isGrounded && vertikalnaBrzina < 0)
        {
            vertikalnaBrzina = -2f;
        }

        if (Input.GetButtonDown("Jump") && controller.isGrounded)
        {
            vertikalnaBrzina = Mathf.Sqrt(visinaSkoka * -2f * gravitacija);
        }

        // 4. Gravitacija
        vertikalnaBrzina += gravitacija * Time.deltaTime;
        controller.Move(Vector3.up * vertikalnaBrzina * Time.deltaTime);
    }
}