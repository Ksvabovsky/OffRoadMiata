using UnityEngine;

public class Car_Audio_System : MonoBehaviour
{
    [Header("Referencje")]
    [SerializeField] private Car_Drive_Script carDrive;
    [SerializeField] private AudioSource idleSource;   // Suzuki Swift (800 RPM)
    [SerializeField] private AudioSource highSource;   // Mazda High (4000+ RPM)
    [SerializeField] private AudioSource bassSource;   // Bass/Load Layer

    [Header("Ustawienia Pitch (Wysokoœæ tonu)")]
    [SerializeField] private float minPitch = 0.7f;
    [SerializeField] private float maxPitch = 2.2f;

    [Header("Ustawienia Miksu")]
    [SerializeField] private float crossfadeStart = 2500f; // Kiedy wchodzi High Source
    [SerializeField] private float crossfadeFull = 5500f;  // Kiedy High Source dominuje

    void Update()
    {
        if (carDrive == null) return;

        float rpm = carDrive.engineRPM;
        float rpmRatio = Mathf.InverseLerp(800, 7200, rpm); // Normalizacja 0-1

        // --- 1. WYSOKOŒÆ TONU (PITCH) ---
        // Wszystkie Ÿród³a rosn¹ wraz z RPM, aby zachowaæ harmoniê
        float pitch = Mathf.Lerp(minPitch, maxPitch, rpmRatio);
        idleSource.pitch = pitch;
        highSource.pitch = pitch * 0.95f; // Lekkie przesuniêcie dla realizmu
        bassSource.pitch = pitch * 0.8f;  // Bas roœnie wolniej

        // --- 2. G£OŒNOŒÆ I CROSSFADE ---
        // Obliczamy przejœcie miêdzy Idle a High
        float highAlpha = Mathf.InverseLerp(crossfadeStart, crossfadeFull, rpm);
        float idleAlpha = 1f - highAlpha;

        // Ustawiamy g³oœnoœæ warstw
        idleSource.volume = idleAlpha * 0.7f;
        highSource.volume = highAlpha * 0.9f;

        // Basowa warstwa (BassSource) dzia³a najlepiej w œrodkowym zakresie
        // U¿ywamy funkcji Sinus, aby by³a najg³oœniejsza przy ok. 3500-4000 RPM
        float bassVol = Mathf.Sin(rpmRatio * Mathf.PI);
        bassSource.volume = bassVol * 0.5f;

        // --- 3. EFEKT OBCI¥¯ENIA (LOAD) ---
        // Sprawdzamy czy gracz wciska gaz (Yinput)
        float throttle = Mathf.Abs(carDrive.GetYInput());
        // Zwiêkszamy g³oœnoœæ wszystkich Ÿróde³ o 20%, gdy gaz jest wciœniêty
        float loadMultiplier = Mathf.Lerp(0.8f, 1.2f, throttle);

        idleSource.volume *= loadMultiplier;
        highSource.volume *= loadMultiplier;
        bassSource.volume *= loadMultiplier;
    }
}