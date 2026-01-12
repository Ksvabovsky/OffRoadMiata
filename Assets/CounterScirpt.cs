using UnityEngine;

public class CounterScirpt : MonoBehaviour
{
    private RaceManager raceManager;

    public MeshRenderer seg1;
    public MeshRenderer seg2;
    public MeshRenderer seg3;
    public MeshRenderer seg4;
    public MeshRenderer seg5;
    public MeshRenderer seg6;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        raceManager = RaceManager.GetRaceManagerInstance();
        raceManager.counter = this;

        seg1.material.color = Color.black;
        seg2.material.color = Color.black;
        seg3.material.color = Color.black;
        seg4.material.color = Color.black;
        seg5.material.color = Color.black;
        seg6.material.color = Color.black;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Seg1On() {
    
        seg1.material.color = Color.orange;
    }

    public void Seg2On() {  seg2.material.color = Color.red;}

    public void Seg3On() {  seg3.material.color = Color.red;}

    public void Seg4On() {  seg4.material.color = Color.red;}

    public void Seg5On() {  seg5.material.color = Color.red;}

    public void Seg6On() {  seg6.material.color = Color.red;}

    public void OnDestroy()
    {
        raceManager.counter = null;
    }
}
