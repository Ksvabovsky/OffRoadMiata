using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.Events;

public class SteeringWheel : XRBaseInteractable
{
    private static SteeringWheel Instance;

    [Header("Settings")]
    [SerializeField] private Transform wheelTransform;
    [SerializeField] private float maxSteeringAngle = 450f; // Limit w jedn¹ stronê (np. 450 stopni = 1.25 obrotu)

    [Header("Events")]
    public UnityEvent<float> onWheelRotated; // Przesy³a wartoœæ od -1 do 1

    private float handAngleAtGrab = 0.0f;
    private float totalSteeringAngle = 0.0f;

    private void Awake()
    {
        base.Awake();

        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        handAngleAtGrab = FindWheelAngle();
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        // Nie resetujemy totalSteeringAngle, aby kierownica zosta³a w pozycji, w której j¹ puszczono
    }

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);
        if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Dynamic && isSelected)
        {
            RotateWheel();
        }
    }

    private void RotateWheel()
    {
        float newHandAngle = FindWheelAngle();
        
        // Obliczamy ró¿nicê k¹ta, u¿ywaj¹c Mathf.DeltaAngle, 
        // aby automatycznie obs³u¿yæ przeskok miêdzy 180 a -180 stopni.
        float angleDifference = Mathf.DeltaAngle(handAngleAtGrab, newHandAngle);

        // Obliczamy nowy potencjalny k¹t ca³kowity i nak³adamy limit (Clamp)
        float newTotalAngle = Mathf.Clamp(totalSteeringAngle + angleDifference, -maxSteeringAngle, maxSteeringAngle);
        
        // Obliczamy realn¹ ró¿nicê (ile kierownica faktycznie mo¿e siê obróciæ przed uderzeniem w limit)
        float actualDelta = newTotalAngle - totalSteeringAngle;

        // Obracamy model kierownicy
        wheelTransform.Rotate(wheelTransform.forward, actualDelta, Space.World);

        // Aktualizujemy dane
        totalSteeringAngle = newTotalAngle;
        handAngleAtGrab = newHandAngle;

        // Wywo³ujemy event z wartoœci¹ -1 do 1
        onWheelRotated.Invoke(GetAngle());
    }

    private float FindWheelAngle()
    {
        float totalAngle = 0;
        int count = 0;
        foreach (IXRSelectInteractor interactor in interactorsSelecting)
        {
            Vector3 direction = FindLocalPoint(interactor.transform.position);
            totalAngle += ConvertToAngle(direction);
            count++;
        }

        return count > 0 ? totalAngle / count : 0;
    }

    private Vector3 FindLocalPoint(Vector3 position)
    {
        return transform.InverseTransformPoint(position).normalized;
    }

    private float ConvertToAngle(Vector3 direction)
    {
        return Vector2.SignedAngle(Vector2.right, new Vector2(direction.x, direction.y));
    }

    // --- Publiczne API ---

    public static SteeringWheel GetInstance() => Instance;

    /// <summary>
    /// Zwraca wartoœæ wejœciow¹ kierownicy w zakresie od -1 (max lewo) do 1 (max prawo).
    /// </summary>
    public float GetAngle()
    {
        return totalSteeringAngle / maxSteeringAngle;
    }
}