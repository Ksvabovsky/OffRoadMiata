using UnityEngine;
using System.Collections;

public class SimplePatrol : MonoBehaviour
{
    public float walkDistance = 1.0f; // Dystans 1 metr
    public float walkSpeed = 1.5f;    // Prêdkoœæ chodzenia
    public float rotationSpeed = 300f; // Jak szybko ma siê obracaæ

    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingToTarget = true;
    private bool isRotating = false;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        startPosition = transform.position;
        // Obliczamy punkt docelowy (1 metr przed startem)
        targetPosition = startPosition + transform.forward * walkDistance;
    }

    void Update()
    {
        if (isRotating) return; // Jeœli siê obracamy, nie chodŸ

        MoveNPC();
    }

    void MoveNPC()
    {
        Vector3 destination = movingToTarget ? targetPosition : startPosition;

        // Ruch w stronê celu
        transform.position = Vector3.MoveTowards(transform.position, destination, walkSpeed * Time.deltaTime);

        // W³¹cz animacjê chodzenia
        anim.SetBool("isWalking", true);

        // SprawdŸ, czy dotarliœmy do celu
        if (Vector3.Distance(transform.position, destination) < 0.01f)
        {
            StartCoroutine(RotateNPC());
        }
    }

    IEnumerator RotateNPC()
    {
        isRotating = true;
        anim.SetBool("isWalking", false); // Zatrzymaj animacjê chodzenia podczas obrotu

        // Wyznaczamy now¹ rotacjê (odwrócenie o 180 stopni)
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = transform.rotation * Quaternion.Euler(0, 180, 0);

        float elapsed = 0;
        while (elapsed < 1f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, endRotation, rotationSpeed * Time.deltaTime);
            elapsed += Time.deltaTime;

            // Jeœli prawie skoñczyliœmy obrót, przerwij pêtlê
            if (Quaternion.Angle(transform.rotation, endRotation) < 1f) break;
            yield return null;
        }

        transform.rotation = endRotation;
        movingToTarget = !movingToTarget; // Zmieñ kierunek
        isRotating = false;
    }
}