using System.Collections.Generic;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    public List<Waypoint> neighbors = new List<Waypoint>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        neighbors.Clear();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
