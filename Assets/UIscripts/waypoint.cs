using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class waypoint : MonoBehaviour
{
    public Transform NextWaypoint;

    private float FillerCount;

    public GameObject WaypointIndicatorObj;
    private WaypointIndicator WaypointIndicator;
    // Start is called before the first frame update
    void Start()
    {
        WaypointIndicatorObj = GameObject.Find("WaypointIndicatorObj");
        WaypointIndicator = WaypointIndicatorObj.GetComponent<WaypointIndicator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "WayPointIndicator")
        {
            WaypointIndicator.Waypoint = NextWaypoint;
        }
    }
}
