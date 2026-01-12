using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    TMP_Text timerText;

    RaceManager raceMgr;

    private void Start()
    {
        timerText = GetComponent<TMP_Text>();
        raceMgr = RaceManager.GetRaceManagerInstance();
    }

    void Update()
    {
        if (raceMgr != null && timerText != null)
        {
            timerText.text = raceMgr.GetFormattedTime();

        }
    }
}