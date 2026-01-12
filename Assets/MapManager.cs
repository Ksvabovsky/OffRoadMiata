using System.Collections.Generic;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    public static MapManager Instance;

    public GameObject[] terrainPrefabs; // Lista Twoich prefabów
    public Transform playerTransform;   // Referencja do gracza
    public float spawnDistance = -100f;   // D³ugoœæ jednego segmentu (jeœli s¹ równe)
    public int trackLenght;

    [SerializeField]
    private List<int> trackIDsList = new List<int>();

    [SerializeField]
    private List<GameObject> activeSegments = new List<GameObject>();
    [SerializeField]
    private Vector3 nextSpawnPoint = Vector3.zero;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Spawning pierwszych 3 segmentów na start, ¿eby gracz nie spad³
        PrepareTrack(trackLenght);


        SpawnSegment(1);
    }

    public void PrepareTrack(int segments)
    {
        trackIDsList.Add(0);

        for (int i = 1; i < segments; i++)
        {
            int index = Random.Range(1, terrainPrefabs.Length);

            if (i > 0 && index == trackIDsList[i-1])
            {
                while (index == trackIDsList[i - 1])
                {
                    index = Random.Range(1, terrainPrefabs.Length);
                }
                
            }
            trackIDsList.Add((int)index);

        }

        trackIDsList.Add(0);
    }

    public void SpawnSegment(int segmentNr)
    {
        Debug.Log("spawn "+ segmentNr);

        // Tworzenie nowego segmentu
        GameObject segment = Instantiate(terrainPrefabs[trackIDsList[segmentNr]], nextSpawnPoint, Quaternion.identity);
        MapSegment mapseg = segment.GetComponent<MapSegment>();
        mapseg.InitSegment(segmentNr);
        
        activeSegments.Add(segment);

        // Ustawienie punktu dla nastêpnego segmentu
        // Zak³adaj¹c, ¿e ka¿dy prefab ma dziecko o nazwie "EndPoint"
       // Transform endPoint = segment.transform.Find("EndPoint");
       nextSpawnPoint = nextSpawnPoint + new Vector3(0f,0f,100f);
    }

    public void RemoveOldSegment(int segmentNr)
    {
        Debug.Log("delete" + segmentNr);

        if(segmentNr >= 0)
        {
            Destroy(activeSegments[0]);
            activeSegments.RemoveAt(0);
        }

          
    }

    public static MapManager GetInstance()
    {
        return Instance;
    }
}
