using System;
using UnityEngine;

[Serializable]

public class PathfindingNode
{
    //A* Data structure
    //Parent - previous node of the road
    //G cost - How much road budget did it use to get to the current position
    //F cost - The total road budget cost to get to end location using this coordinate
    //H cost - Estimate distance from current position to the end position

    public Vector2Int currentGridPos;
    public PathfindingNode parentNode;
    public int gCost;
    public int hCost;
    public int fCost;
}
