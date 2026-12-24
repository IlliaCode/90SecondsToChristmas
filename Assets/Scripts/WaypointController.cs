using UnityEngine;

public class WaypointController : MonoBehaviour
{
    public Waypoint[] waypoints;
    public BoxCollider2D collider;
    public LayerMask wallsMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waypoints = FindObjectsByType<Waypoint>(FindObjectsSortMode.None);
        GenerateGraph();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private bool IsPathClear(Waypoint from, Waypoint to)
    {
        Vector2 direction = to.transform.position - from.transform.position;
        float distance = Vector2.Distance(from.transform.position, to.transform.position);

        Vector2 size  = collider.size;
        Vector2 offset = collider.offset;
        Vector3 origin = from.transform.position + new Vector3(offset.x, offset.y, 0);
        RaycastHit2D hit = Physics2D.BoxCast(origin, size, 0, direction.normalized, distance, wallsMask);

        return !hit.collider;
    }

    private void GenerateGraph()
    {
        for(int i = 0; i < waypoints.Length; i++)
        {
            for(int j = i + 1; j < waypoints.Length; j++)
            {
                if(IsPathClear(waypoints[i], waypoints[j]))
                {
                    waypoints[i].neighbors.Add(waypoints[j]);
                    waypoints[j].neighbors.Add(waypoints[i]);
                }
            }
        }
    }

    void OnDrawGizmos()
    {
        for(int i = 0; i < waypoints.Length; i++)
        {
            Gizmos.color = waypoints[i].neighbors.Count != 0 ? Color.green : Color.red;
            Gizmos.DrawSphere(waypoints[i].transform.position, 0.15f);
            Gizmos.color = Color.yellow;
            if(waypoints[i].neighbors.Count != 0)
            {
                for(int j = 0; j < waypoints[i].neighbors.Count; j++)
                {
                    Gizmos.DrawLine(waypoints[i].transform.position, waypoints[i].neighbors[j].transform.position);
                }
            }
        }
    }
}
