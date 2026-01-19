using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Priority_Queue;

public class Pathfinding : MonoBehaviour
{
    public Waypoint[] waypoints;

    public float Heuristic(Waypoint wp1, Waypoint wp2)
    {
        return Vector3.Distance(wp1.transform.position, wp2.transform.position);
    }

    private List<Waypoint> ReconstructPath(Dictionary<Waypoint, Waypoint> cameFrom, Waypoint current, Waypoint start)
    {
        List<Waypoint> path = new List<Waypoint>();
        while (current != start)
        {
            path.Add(current);
            current = cameFrom[current];
        }
        path.Add(start);
        path.Reverse();
        return path;
    }

    public List<Waypoint> FindPath(Waypoint start, Waypoint end)
    {
        List<Waypoint> closedSet = new List<Waypoint>();

        SimplePriorityQueue<Waypoint> openSet = new SimplePriorityQueue<Waypoint>();
        openSet.Enqueue(start, Heuristic(start, end));

        Dictionary<Waypoint, Waypoint> cameFrom = new Dictionary<Waypoint, Waypoint>();

        Dictionary<Waypoint, float> gScore = new Dictionary<Waypoint, float>();
        foreach(Waypoint w in waypoints)
        {
            gScore.Add(w, Mathf.Infinity);
        }
        gScore[start] = 0;

        while (openSet.Count > 0)
        {
            Waypoint current = openSet.Dequeue();
            if (current == end)
            {
                return ReconstructPath(cameFrom, current, start);
            }
            closedSet.Add(current);
            foreach (Waypoint neighbour in current.edges)
            {
                if (closedSet.Contains(neighbour))
                    continue;
                if (!openSet.Contains(neighbour))
                    openSet.Enqueue(neighbour, gScore[neighbour] + Heuristic(neighbour, end));
                float tentativeScore = gScore[current] + Heuristic(current, neighbour);
                if (tentativeScore >= gScore[neighbour])
                    continue;
                cameFrom[neighbour] = current;
                gScore[neighbour] = tentativeScore;
                openSet.UpdatePriority(neighbour, gScore[neighbour] + Heuristic(neighbour, end));
            }
        }
        return new List<Waypoint>();
    }

        public Waypoint NextWaypoint(Transform wpoint)
    {
        Waypoint[] allWaypoints = waypoints;
        Waypoint nextWaypoint = null;
        float distance = float.MaxValue;

        foreach (Waypoint waypoint in allWaypoints)
        {
            if (distance > Vector3.Distance(wpoint.position, waypoint.transform.position))
            {
                distance = Vector3.Distance(wpoint.position, waypoint.transform.position);
                nextWaypoint = waypoint;
            }
        }
        return nextWaypoint;
    }
}
