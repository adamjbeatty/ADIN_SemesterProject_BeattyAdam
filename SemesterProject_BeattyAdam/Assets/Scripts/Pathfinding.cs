using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Pathfinding : MonoBehaviour
{

    [SerializeField] Vector2Int startPos;
    public Vector2Int StartPos { get { return startPos;}}
    [SerializeField] Vector2Int targetPos;
    public Vector2Int TargetPos { get { return targetPos;}}

    Tile startTile;
    Tile endTile;
    Tile currentTile;

    Queue<Tile> frontier = new Queue<Tile>();
    Dictionary<Vector2Int, Tile> reached = new Dictionary<Vector2Int, Tile>();
    TileContainerScript mapManager;
    Dictionary<Vector2Int, Tile> allTiles = new Dictionary<Vector2Int, Tile>();
    Vector2Int[] order = {Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};

    void Awake()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
        if(mapManager != null)
        {
            allTiles = mapManager.GetTiles();
        }
    }

    public List<Tile> GetNewPath(Vector2Int pos)
    {
        mapManager.ResetNodes();

        BFS(pos);
        return BuildPath();
    }

    void BFS(Vector2Int pos)
    {
        startTile.walkable = true;
        endTile.walkable = true;

        frontier.Clear();
        reached.Clear();

        bool isRunning = true;

        frontier.Enqueue(allTiles[pos]);
        reached.Add(pos, allTiles[pos]);

        while(frontier.Count > 0 && isRunning == true)
        {
            currentTile = frontier.Dequeue();
            currentTile.explored = true;
            ExploreNeighbors();
            if(currentTile.pos == targetPos)
            {
                isRunning = false;
            }
        }
    }

    void ExploreNeighbors()
    {
        List<Tile> neighbors = new List<Tile>();

        foreach(Vector2Int directrion in order)
        {
            Vector2Int neighborpos = currentTile.pos + directrion;

            if(allTiles.ContainsKey(neighborpos))
            {
                neighbors.Add(allTiles[neighborpos]);
            }
        }

        foreach(Tile neighbor in neighbors)
        {
            if(!reached.ContainsKey(neighbor.pos) && neighbor.walkable)
            {
                neighbor.priorTile = currentTile;
                reached.Add(neighbor.pos, neighbor);
                frontier.Enqueue(neighbor);
            }
        }
    }

    List<Tile> BuildPath()
    {
        List<Tile> path = new List<Tile>();
        Tile currentTile = endTile;

        path.Add(currentTile);
        currentTile.path = true;

        while(currentTile.priorTile != null)
        {
            currentTile = currentTile.priorTile;
            path.Add(currentTile);
            currentTile.path = true;
        }

        path.Reverse();
        return path;
    }
}
