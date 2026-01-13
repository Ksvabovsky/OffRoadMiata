using TMPro;
using UnityEngine;

public class Car_Drive_Script : MonoBehaviour
{
    Rigidbody rb;

    [Header("Ustawienia Samochodu")]
    [SerializeField] Transform massCenter;
    [SerializeField] Vector2 steeringInput;
    [SerializeField] float brakeInput;
    [SerializeField] bool handBrakeInput;

    [Header("Skrzynia Biegów Settings")]
    [SerializeField] bool isManual = false; // Prze³¹cznik trybu
    [SerializeField] float[] gearRatios = { 3.5f, 2.5f, 1.8f, 1.4f, 1.0f };
    [SerializeField] float reverseGearRatio = 3.4f; // Prze³o¿enie wstecznego
    [SerializeField] float finalDriveRatio = 3.4f;
    [SerializeField] float shiftDelay = 0.5f;

    [Header("Silnik Settings")]
    public AnimationCurve enginePowerCurve;
    [SerializeField] float minRPM = 800f;
    [SerializeField] float maxRPM = 7000f;
    [SerializeField] float shiftUpRPM = 6500f;
    [SerializeField] float shiftDownRPM = 2500f;

    [Header("Podgl¹d (Read Only)")]
    public float engineRPM;
    public int currentGear = 0; // 0 = 1. bieg, -1 = Wsteczny
    public float currentTorque;
    float lastShiftTime;

    [Header("Sterowanie")]
    [SerializeField] float Turn;
    [SerializeField] float brakeStrength = 2000f;

    float Xinput;
    float Yinput;
    bool braking;

    [Header("Licznik")]
    [SerializeField] float speedKmh;
    [SerializeField] TMP_Text dashboardText; // Zmieni³em nazwê ze speedmeter, bo wyœwietla wiêcej info
    [SerializeField] TMP_Text gearText;
    [SerializeField] TMP_Text rpmText;

    [SerializeField] Axle[] axles;

    [Header("Efekty")]
    [SerializeField] float skidThreshold = 0.4f; // 0 = idealna przyczepnoœæ, 1 = ca³kowity brak
    public GameObject trailPrefab;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = massCenter != null ? massCenter.localPosition : new Vector3(0, -0.5f, 0);

        InitiateTrails();

        // Domyœlna krzywa mocy, jeœli zapomnisz ustawiæ w inspektorze
        if (enginePowerCurve.length == 0)
        {
            enginePowerCurve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(800, 100), new Keyframe(4000, 300), new Keyframe(7000, 250), new Keyframe(8000, 0));
        }
    }

    void FixedUpdate()
    {
        Yinput = steeringInput.y;
        Xinput = steeringInput.x;

        // 1. Oblicz œrednie RPM kó³ napêdowych
        float averageWheelRPM = 0;
        int motorWheelsCount = 0;
        foreach (Axle axle in axles)
        {
            if (axle.motor)
            {
                averageWheelRPM += (Mathf.Abs(axle.leftWheel.rpm) + Mathf.Abs(axle.rightWheel.rpm)) / 2f;
                motorWheelsCount++;
            }
        }
        if (motorWheelsCount > 0) averageWheelRPM /= motorWheelsCount;

        // 2. Oblicz RPM Silnika
        float currentRatio = GetCurrentGearRatio(); // Pobiera ratio (np. 3.5 lub reverseGearRatio)
        float targetRPM = averageWheelRPM * Mathf.Abs(currentRatio) * finalDriveRatio;

        engineRPM = Mathf.SmoothStep(engineRPM, Mathf.Max(minRPM, targetRPM), Time.fixedDeltaTime * 10f);
        engineRPM = Mathf.Clamp(engineRPM, 0, maxRPM + 500f);

        // 3. Skrzynia biegów
        if (!isManual) AutomaticTransmissionLogic();

        // 4. OPÓR POWIETRZA (Zawsze dzia³a, niezale¿nie od silnika)
        float speed = rb.linearVelocity.magnitude;
        float airResistanceForce = speed * speed * 0.5f;
        rb.AddForce(-rb.linearVelocity.normalized * airResistanceForce);

        // 5. OBLICZANIE MOMENTU (LOGIKA SILNIKA)
        float torqueFromCurve = enginePowerCurve.Evaluate(engineRPM);
        float engineFriction = (engineRPM / maxRPM) * 50f; // Opór w³asny silnika

        if (engineRPM >= maxRPM)
        {
            currentTorque = 0; // Odciêcie paliwa
        }
        else
        {
            // multiplier: 1 dla biegów > 0, -1 dla wstecznego (-1)
            float multiplier = (currentGear == -1) ? -1f : 1f;

            // Finalny wzór: (Moc z krzywej * Gaz - Opór silnika) * Prze³o¿enia * Kierunek
            // U¿ywamy Mathf.Abs(currentRatio), bo kierunek za³atwia multiplier
            float rawEngineTorque = (torqueFromCurve * Mathf.Abs(Yinput)) - engineFriction;

            // Nie pozwalamy, by opór silnika zacz¹³ krêciæ ko³ami w drug¹ stronê
            rawEngineTorque = Mathf.Max(0, rawEngineTorque);

            currentTorque = rawEngineTorque * Mathf.Abs(currentRatio) * finalDriveRatio * multiplier * Mathf.Sign(Yinput);

            // Jeœli gracz nie naciska gazu, moment napêdowy to 0 (zostaje tylko brakeTorque jako engine braking)
            if (Mathf.Abs(Yinput) < 0.05f) currentTorque = 0;
        }



        foreach (Axle axle in axles)
        {
            if (axle.motor)
            {
                axle.leftWheel.motorTorque = currentTorque;
                axle.rightWheel.motorTorque = currentTorque;
            }

            if (axle.steering)
            {
                axle.leftWheel.steerAngle = Turn * Xinput;
                axle.rightWheel.steerAngle = Turn * Xinput;
            }

            if (handBrakeInput)
            {
                axle.leftWheel.brakeTorque = 5000f;
                axle.rightWheel.brakeTorque = 5000f;
            }
            else
            {
                // Hamowanie
                if (brakeInput > 0.1f)
                {
                    axle.leftWheel.brakeTorque = brakeStrength * brakeInput;
                    axle.rightWheel.brakeTorque = brakeStrength * brakeInput;
                }
                else
                {
                    axle.leftWheel.brakeTorque = (Yinput == 0) ? 50f : 0f; // Hamowanie silnikiem
                    axle.rightWheel.brakeTorque = (Yinput == 0) ? 50f : 0f;

                }
            }
            

            axle.SetMeshesToColliders();
            axle.UpdateTrails(skidThreshold);
        }

        UpdateUI();
    }

    float GetCurrentGearRatio()
    {
        if (currentGear == -1) return reverseGearRatio; // Wsteczny
        if (currentGear >= 0 && currentGear < gearRatios.Length) return gearRatios[currentGear];
        return 0; // Neutral (jeœli byœ chcia³ dodaæ)
    }

    void AutomaticTransmissionLogic()
    {
        if (Time.time < lastShiftTime + shiftDelay) return;

        // Automat zazwyczaj nie wrzuca wstecznego sam z siebie w tej logice
        if (engineRPM > shiftUpRPM && currentGear < gearRatios.Length - 1 && currentGear >= 0)
        {
            currentGear++;
            lastShiftTime = Time.time;
        }
        else if (engineRPM < shiftDownRPM && currentGear > 0)
        {
            currentGear--;
            lastShiftTime = Time.time;
        }
    }

    public void ShiftUp()
    {
        if (Time.time < lastShiftTime + shiftDelay) return;

        if (currentGear < gearRatios.Length - 1)
        {
            currentGear++;
            lastShiftTime = Time.time;
        }
    }

    public void ShiftDown()
    {
        if (Time.time < lastShiftTime + shiftDelay) return;

        if (currentGear > -1) // Pozwalamy zejœæ do -1 (Wsteczny)
        {
            currentGear--;
            lastShiftTime = Time.time;
        }
    }

    void UpdateUI()
    {
        speedKmh = Mathf.Round(rb.linearVelocity.magnitude * 3.6f);
        if (dashboardText) dashboardText.text = speedKmh.ToString();

        if (gearText)
        {
            if (currentGear == -1) gearText.text = "R";
            else if (currentGear == 0 && isManual && currentTorque == 0) gearText.text = "N"; // Opcjonalny neutral
            else gearText.text = (currentGear + 1).ToString();
        }

        if (rpmText) rpmText.text = (Mathf.Round(engineRPM / 100) * 100).ToString();
    }

    public void SetInputValues(Vector2 steering, float brake, bool handbrake)
    {
        steeringInput = steering;
        brakeInput = brake;
        handBrakeInput = handbrake;
    }

    public float GetYInput()
    {
        return steeringInput.y;
    }

    public float GetSpeed()
    {
        return speedKmh;
    }

    public void InitiateTrails()
    {
        foreach (Axle axle in axles)
        {
            if (axle.leftWheel && trailPrefab)
                axle.leftWheelTrail = Instantiate(trailPrefab, axle.leftWheel.transform.position - Vector3.up * axle.leftWheel.radius, Quaternion.identity, axle.leftWheel.transform).GetComponent<TrailRenderer>();

            if (axle.rightWheel && trailPrefab)
                axle.rightWheelTrail = Instantiate(trailPrefab, axle.rightWheel.transform.position - Vector3.up * axle.rightWheel.radius, Quaternion.identity, axle.rightWheel.transform).GetComponent<TrailRenderer>();
        }
    }
}

// Klasa Axle pozostaje bez zmian
[System.Serializable]
public class Axle
{
    public WheelCollider leftWheel;
    public WheelCollider rightWheel;
    public Transform leftWheelMesh;
    public Transform rightWheelMesh;
    public bool motor;
    public bool steering;
    public TrailRenderer leftWheelTrail;
    public TrailRenderer rightWheelTrail;

    public void SetMeshesToColliders()
    {
        MeshToCollider(leftWheel, leftWheelMesh);
        MeshToCollider(rightWheel, rightWheelMesh);
    }

    public void MeshToCollider(WheelCollider collider, Transform wheelMesh)
    {
        if (wheelMesh)
        {
            Vector3 position;
            Quaternion rotation;
            collider.GetWorldPose(out position, out rotation);
            wheelMesh.transform.position = position;
            wheelMesh.transform.rotation = rotation;
        }
    }

    public void UpdateTrails(float threshold)
    {
        UpdateWheelTrail(leftWheel, leftWheelTrail, threshold);
        UpdateWheelTrail(rightWheel, rightWheelTrail, threshold);
    }

    private void UpdateWheelTrail(WheelCollider wheel, TrailRenderer trail, float threshold)
    {
        if (trail == null) return;

        WheelHit hit;
        // Sprawdzamy, czy ko³o w ogóle dotyka ziemi
        if (wheel.GetGroundHit(out hit))
        {
            // Obliczamy sumaryczny poœlizg (bezwzglêdny)
            float totalSlip = Mathf.Abs(hit.forwardSlip) + Mathf.Abs(hit.sidewaysSlip);

            // Jeœli poœlizg przekracza próg, w³¹czamy rysowanie œladu
            trail.emitting = totalSlip > threshold;
        }
        else
        {
            // Jeœli ko³o jest w powietrzu, wy³¹czamy œlad
            trail.emitting = false;
        }
    }
}