using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float viewRadius = 5f;
    public float speed = 5f;
    public LayerMask wallsMask;
    public PlayerController player;
    private Rigidbody2D rb;
    private bool canSeePlayer;
    private GameObject playerObj;
    public Transform[] patrolPoints;
    private Pathfinder pathfinder;
    private List<Waypoint> currentPath;
    private int currentPathIndex;
    private BoxCollider2D collider;
    private Waypoint[] waypoints;
    public GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        pathfinder = GetComponent<Pathfinder>();
        collider = GetComponent<BoxCollider2D>();
        playerObj = player.gameObject;
        waypoints = pathfinder.waypoints;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(gameManager.gameOver || gameManager.win)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        canSeePlayer = CanSeePlayer();
        if (canSeePlayer)
        {
            currentPath = null;
            MoveTo(playerObj.transform.position);
        }
        else
        {
            Patrol();
        }
    }

    private bool CanSeePlayer()
    {
        Vector2 direction = playerObj.transform.position - transform.position;
        float distance = Vector2.Distance(transform.position, playerObj.transform.position);

        if(distance > viewRadius) return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction.normalized, distance, wallsMask);
        Debug.DrawRay(transform.position, direction.normalized * distance, Color.red);

        return !hit.collider;
    }

    private void MoveTo(Vector2 target)
    {
        Vector2 direction = target - rb.position; 
        rb.linearVelocity = direction.normalized * speed;
    }

    private Waypoint GetClosestWaypoint()
    {
        Waypoint closestPoint = null;
        float closestDistance = float.PositiveInfinity;
        foreach(Waypoint point in waypoints)
        {
            if(!IsPathClear(transform, point.transform)) continue;
            float distance = Vector2.Distance(transform.position, point.transform.position);
            if(distance < closestDistance)
            {
                closestDistance = distance;
                closestPoint = point;
            }
        }
        return closestPoint;
    }

    private bool IsPathClear(Transform from, Transform to)
    {
        Vector2 direction = to.transform.position - from.transform.position;
        float distance = Vector2.Distance(from.transform.position, to.transform.position);

        Vector2 size  = collider.size;
        Vector2 offset = collider.offset;
        Vector3 origin = from.transform.position + new Vector3(offset.x, offset.y, 0);
        RaycastHit2D hit = Physics2D.BoxCast(origin, size, 0, direction.normalized, distance, wallsMask);

        return !hit.collider;
    }

    private void GenerateRandomPath()
    {
        Waypoint startPoint = GetClosestWaypoint();
        if(startPoint == null) return;
        Waypoint targetPoint = null;
        do targetPoint = waypoints[Random.Range(0, waypoints.Length)]; while(targetPoint == startPoint);
        currentPath = pathfinder.FindPath(startPoint, targetPoint);
        if(currentPath != null)
        {
            currentPath.Insert(0, startPoint);
            currentPathIndex = 0;
        } 
    }

    private void Patrol()
    {
        if(currentPath == null || currentPathIndex >= currentPath.Count) GenerateRandomPath();
        if(currentPath == null || currentPathIndex >= currentPath.Count)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        MoveTo(currentPath[currentPathIndex].transform.position);
        if(Vector2.Distance(transform.position, currentPath[currentPathIndex].transform.position) <= 0.15f) currentPathIndex++;
    }

    public void Sleep()
    {
        gameManager.EnemySleep(gameObject);
    }
}
