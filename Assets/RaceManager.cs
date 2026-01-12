using System.Collections;
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    private static RaceManager instance;

    private PlayerCarController playerCarController;

    public CounterScirpt counter;

    private Coroutine countdown;

    [Header("Stan Wyœcigu")]
    [SerializeField]
    private RaceState state;

    private bool isTimerRunning = false;
    private float startTime;
    private float finalTime;

    public string TimeTestString;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        instance = this; 
    }
    void Start()
    {
        state = RaceState.WaitForBrake;
        playerCarController = PlayerCarController.instance;
        playerCarController.OnCarActive += StartCountDown;
    }

    // Update is called once per frame
    void Update()
    {
        TimeTestString = GetFormattedTime();
    }

    public void StartCountDown()
    {
        StartCoroutine(Countdown());
    }

    public void StartRace()
    {
        state = RaceState.start;
        if (isTimerRunning) return;
        isTimerRunning = true;
        startTime = Time.time;
        Debug.Log("Start");
    }

    public void FinishRace()
    {
        state = RaceState.finish;
        if (!isTimerRunning) return;
        isTimerRunning = false;
        finalTime = Time.time - startTime;
        Debug.Log("Finish");
    }

    public IEnumerator Countdown()
    {
        state = RaceState.countdown5;
        if (counter)
        {
            counter.Seg1On();
        }

        yield return new WaitForSeconds(1);

        state = RaceState.countdown4;
        if (counter)
        {
            counter.Seg2On();
        }

        yield return new WaitForSeconds(1);

        state = RaceState.countdown3;
        if (counter)
        {
            counter.Seg3On();
        }

        yield return new WaitForSeconds(1);
        state = RaceState.countdown2;
        if (counter)
        {
            counter.Seg4On();
        }

        yield return new WaitForSeconds(1);

        state = RaceState.countdown1;
        if (counter)
        {
            counter.Seg5On();
        }

        yield return new WaitForSeconds(1);

        if (counter)
        {
            counter.Seg6On();
        }
        StartRace();

        yield return null;
    }

    public float GetCurrentTime() => isTimerRunning ? Time.time - startTime : finalTime;

    public string GetFormattedTime()
    {
        float t = GetCurrentTime();
        int minutes = Mathf.FloorToInt(t / 60);
        int seconds = Mathf.FloorToInt(t % 60);
        int milliseconds = Mathf.FloorToInt((t * 100) % 100);
        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }

    public static RaceManager GetRaceManagerInstance()
    {
        return instance;
    }
}

public enum RaceState
{
    Menu,
    WaitForBrake,
    countdown5,
    countdown4,
    countdown3,
    countdown2,
    countdown1,
    start,
    finish,
}