using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    public Pathfinding pathfinding;

    public Waypoint start;
    public Waypoint end;
    public int i = 0;

    void Start()
    {
        List<Waypoint> path = pathfinding.FindPath(start, end);
        foreach (Waypoint w in path)
        {
            Debug.Log(w.gameObject.name);
        }
    }

    public void NPCMovement(Waypoint start, Waypoint end)
    {
  
        List<Waypoint> path = pathfinding.FindPath(start, end);

        if (i < path.Count && Vector3.Distance(transform.position, path[i].transform.position) < 0.01f)
            i++;
        else if (i >= path.Count)
            i = 0;

        if (i < path.Count)
            transform.position = Vector3.MoveTowards(transform.position, path[i].transform.position, 0.05f); //final value is speed
    }

    void Update()
    {
        NPCMovement(start, end);
    }
}
