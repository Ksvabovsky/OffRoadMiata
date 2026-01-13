using UnityEngine;

public class CarTeleporter : MonoBehaviour
{
    [SerializeField] private Transform xrOrigin;   // Przeci¹gnij tutaj swój XR Origin
    [SerializeField] private Transform driverSeat; // Pusty obiekt (Empty) umieszczony tam, gdzie ma byæ g³owa gracza w aucie
    public RaceManager raceManager;

    public GameObject Title;

    private void Start()
    {
        raceManager = RaceManager.GetRaceManagerInstance();
    }

    public void TeleportToCar()
    {
        Title.SetActive(false);

        if (xrOrigin != null && driverSeat != null)
        {
            // Przenosimy ca³y XR Origin do pozycji siedzenia
            xrOrigin.parent = driverSeat;
            xrOrigin.localPosition = Vector3.zero;
            xrOrigin.localEulerAngles = Vector3.zero;

            Debug.Log("Gracz przeteleportowany do samochodu.");
        }

        raceManager.GotIntoCar();
    }
}