using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPathfunction : MonoBehaviour
{
 // Array of waypoints to walk from one to the next one
    [SerializeField]
    public Transform[] waypoints;

    // Walk speed that can be set in Inspector
    [SerializeField]
    public float moveSpeed = 2f;

    // Index of current waypoint from which Enemy walks
    // to the next one
    public int waypointIndex = 0;

    public float speed;

    public float rotationModifier;


	// Use this for initialization
	private void Start () {

        // Set position of Enemy as position of the first waypoint
        transform.position = waypoints[waypointIndex].transform.position;
	}
	
	// Update is called once per frame
	private void Update () {
        if (waypointIndex >= waypoints.Length) { return; }
        //LOOK AT WAYPOINT PLEASE
       if (rotationModifier == 0)
        {
            Vector3 vectorToTarget = waypoints[waypointIndex].transform.position - transform.position;
            float angle = Mathf.Atan2(vectorToTarget.y, vectorToTarget.x) * Mathf.Rad2Deg - rotationModifier;
            Quaternion q = Quaternion.AngleAxis(angle, Vector3.forward);
            transform.rotation = Quaternion.Slerp(transform.rotation, q, Time.deltaTime * speed);
        }
        // Move Enemy
        Move();
	}

    // Method that actually make Enemy walk
    private void Move()
    {
        // If Enemy didn't reach last waypoint it can move
        // If enemy reached last waypoint then it stops
        if (waypointIndex <= waypoints.Length - 1)
        {

            // Move Enemy from current waypoint to the next one
            // using MoveTowards method
            transform.position = Vector2.MoveTowards(transform.position,
               waypoints[waypointIndex].transform.position,
               moveSpeed * Time.deltaTime);

            // If Enemy reaches position of waypoint he walked towards
            // then waypointIndex is increased by 1
            // and Enemy starts to walk to the next waypoint
            if (transform.position == waypoints[waypointIndex].transform.position)
            {
                waypointIndex += 1;
                print("waypointreached");
            }
        }
    }
}
