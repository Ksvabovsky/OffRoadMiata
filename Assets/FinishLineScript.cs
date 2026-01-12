using UnityEngine;

public class FinishLineScript : MonoBehaviour
{
    RaceManager raceManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        raceManager = RaceManager.GetRaceManagerInstance();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            raceManager.FinishRace();
        }
    }
}