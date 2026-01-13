using System.Collections;
using TMPro;
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    private static RaceManager instance;

    private PlayerCarController playerCarController;

    public CounterScirpt counter;

    private Coroutine countdown_coro;

    [Header("Stan Wyœcigu")]
    [SerializeField]
    private RaceState state;

    private bool isTimerRunning = false;
    private float startTime;
    private float finalTime;

    public string TimeTestString;

    public TMP_Text state_text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        instance = this; 
    }
    void Start()
    {
        state = RaceState.Menu;
        state_text.text = "Press A to hold HandBrake";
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
       countdown_coro =  StartCoroutine(Countdown());
    }

    public void GotIntoCar()
    {
        state = RaceState.WaitForBrake;
        playerCarController.enabled = true;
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
        StartCoroutine (CheckFalstart());

        state = RaceState.countdown5;
        state_text.text = "5";
        if (counter)
        {
            counter.Seg1On();
        }

        yield return new WaitForSeconds(1);

        state = RaceState.countdown4;
        state_text.text = "4";
        if (counter)
        {
            counter.Seg2On();
        }

        yield return new WaitForSeconds(1);

        state = RaceState.countdown3;
        state_text.text = "3";
        if (counter)
        {
            counter.Seg3On();
        }

        yield return new WaitForSeconds(1);
        state = RaceState.countdown2;
        state_text.text = "2";
        if (counter)
        {
            counter.Seg4On();
        }

        yield return new WaitForSeconds(1);

        state = RaceState.countdown1;
        state_text.text = "1";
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
        state_text.text = "Start";
        yield return new WaitForSeconds(1);
        state_text.gameObject.SetActive(false);

        yield return null;
    }

    public IEnumerator CheckFalstart()
    {
        Car_Drive_Script car = playerCarController.GetComponent<Car_Drive_Script>();

        Debug.Log("CheckingFalstart");

        float timeCheck = 0f;
        while (timeCheck < 5f) {
            yield return new WaitForSeconds(0.2f);
            timeCheck += 0.2f;
            float speed = car.GetSpeed();
            Debug.Log(speed);
            if(speed > 1f)
            {
                StartRace();
                StopCoroutine(countdown_coro);
                state_text.text = "Falstart +10s";
                yield return new WaitForSeconds(1);
                state_text.gameObject.SetActive(false);
                startTime -= 10f;
                break;

            }
        }
        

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