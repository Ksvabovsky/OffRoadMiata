using System.Collections.Generic;
using Unity.Splines.Examples;
using UnityEngine;

public class MapSegment : MonoBehaviour
{
    public int id ;

    public SegmentTrigger EnterTrigger;
    public SegmentTrigger ExitTrigger;

    public List<Road> roads = new List<Road>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        foreach (Road road in roads)
        {
            road.road_mesh = road.road_spline.LoftMesh;
            road.road_collider.sharedMesh = road.road_mesh;

        }
    }


    public void InitSegment(int id_)
    {
        

        id = id_;
        EnterTrigger.SegmentId = id;
        ExitTrigger.SegmentId = id;
    }

}

[System.Serializable]
public class Road
{
    public Mesh road_mesh;
    public LoftRoadBehaviour road_spline;
    public MeshCollider road_collider;
}
