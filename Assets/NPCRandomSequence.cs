using UnityEngine;

public class NPCRandomSequence : MonoBehaviour
{
    private Animator anim;

    [Header("Zakres stania (sekundy)")]
    public float minStandTime = 2.0f;
    public float maxStandTime = 5.0f;

    [Header("Zakres klaskania (sekundy)")]
    public float minClapTime = 3.0f;
    public float maxClapTime = 8.0f;

    [Header("Losowy start")]
    public float maxStartOffset = 2.0f;

    private float timer;
    private bool currentlyClapping = false;

    void Start()
    {
        anim = GetComponent<Animator>();

        timer = Random.Range(0f, maxStartOffset);


        currentlyClapping = (Random.value > 0.5f);
        anim.SetBool("isClapping", currentlyClapping);
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            ToggleAction();
        }
    }

    void ToggleAction()
    {
        currentlyClapping = !currentlyClapping;
        anim.SetBool("isClapping", currentlyClapping);


        if (currentlyClapping)
        {
            timer = Random.Range(minClapTime, maxClapTime);
        }
        else
        {
            timer = Random.Range(minStandTime, maxStandTime);
        }
    }
}