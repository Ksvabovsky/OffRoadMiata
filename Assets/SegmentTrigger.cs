using UnityEngine;

public class SegmentTrigger : MonoBehaviour
{
    MapManager mapManager;

    public int SegmentId;

    public enum TriggerType { Enter, Exit } // Definicja opcji
    public TriggerType mode;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mapManager = MapManager.GetInstance();


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (mode == TriggerType.Enter) {
                mapManager.SpawnSegment(SegmentId + 1);
            }
            else
            {
                mapManager.RemoveOldSegment(SegmentId - 1);
            }
        }
    }
}
