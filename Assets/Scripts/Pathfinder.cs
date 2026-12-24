using System.Collections.Generic;
using UnityEngine;

public class Pathfinder : MonoBehaviour
{   private class NodeData
    {
        public float gCost = float.PositiveInfinity;
        public float hCost;
        public float fCost => gCost + hCost;
        public Waypoint parent;
    }
    public Waypoint[] waypoints;
    public Waypoint testStart;
    public Waypoint testTarget;
    private List<Waypoint> path;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        waypoints = FindObjectsByType<Waypoint>(FindObjectsSortMode.None);
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.T))
        {
            path = FindPath(testStart, testTarget);
        }
    }

    public List<Waypoint> FindPath(Waypoint start, Waypoint target)
    {
        Dictionary<Waypoint, NodeData> nodeData = new Dictionary<Waypoint, NodeData>();
        List<Waypoint> openList = new List<Waypoint>();
        HashSet<Waypoint> closedSet = new HashSet<Waypoint>();

        foreach(Waypoint waypoint in waypoints)
        {
            nodeData.Add(waypoint, new NodeData());
        }

        nodeData[start].gCost = 0;
        nodeData[start].hCost = Vector2.Distance(start.transform.position, target.transform.position);

        openList.Add(start);

        while(openList.Count > 0)
        {
            Waypoint current = openList[0];

            foreach(Waypoint waypoint in openList)
            {
                if(nodeData[current].fCost > nodeData[waypoint].fCost) current = waypoint;
            }

            openList.Remove(current);
            closedSet.Add(current);

            if(current == target)
            {
                Debug.Log("Знайдено маршрут, довжина: " + nodeData[current].gCost);
                return ReconstructPath(start, target, nodeData);   
            }

            foreach(Waypoint waypoint in current.neighbors)
            {
                if(closedSet.Contains(waypoint)) continue;
                float tentativeGCost = nodeData[current].gCost + Vector2.Distance(current.transform.position, waypoint.transform.position);
                if(tentativeGCost < nodeData[waypoint].gCost)
                {
                    nodeData[waypoint].gCost = tentativeGCost;
                    nodeData[waypoint].hCost = Vector2.Distance(waypoint.transform.position, target.transform.position);
                    nodeData[waypoint].parent = current;
                    if(!openList.Contains(waypoint)) openList.Add(waypoint);
                }
            }
        }

        return null;
    }

    private List<Waypoint> ReconstructPath(Waypoint start, Waypoint target, Dictionary<Waypoint, NodeData> nodeData)
    {
        List<Waypoint> route = new List<Waypoint>();

        Waypoint current = target;
        while (nodeData[current].parent != null)
        {
            route.Add(current);
            current = nodeData[current].parent;
        }

        route.Reverse();
        return route;
    }

    void OnDrawGizmos()
    {
        if(path == null || path.Count == 0) return;
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(testStart.transform.position, path[0].transform.position);
        for(int i = 0; i < path.Count - 1; i++)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(path[i].transform.position, path[i+1].transform.position);
        }
    }
}


