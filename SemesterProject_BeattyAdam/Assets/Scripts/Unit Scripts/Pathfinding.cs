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
    [SerializeField] Material blankMat;
    [SerializeField] Material blockedMat;
    [SerializeField] Material selectableMat;

    TileObj startTile;
    TileObj endTile;
    TileObj currentTile;

    Queue<TileObj> frontier = new Queue<TileObj>();
    Dictionary<Vector2Int, TileObj> reached = new Dictionary<Vector2Int, TileObj>();
    TileContainerScript mapManager;
    Dictionary<Vector2Int, TileObj> allTiles = new Dictionary<Vector2Int, TileObj>();
    Vector2Int[] order = {Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};

    void Awake()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
        if(mapManager != null)
        {
            allTiles = mapManager.GetTiles();
        }
    }

    public Dictionary<Vector2Int, TileObj> GetReachedTiles()
    {
        return reached;
    }

    public List<TileObj> GetNewPath()
    {
        return GetNewPath(startPos);
    }

    public List<TileObj> GetNewPath(Vector2Int pos)
    {

        //BFS(pos, null);
        List<TileObj> path = BuildPath();
        mapManager.ResetNodes();
        return path;
    }

    public void BFS(Vector2Int pos, int? speed, bool markTiles, string searchFor = null)
    {
        startTile = allTiles[pos];

        frontier.Clear();
        reached.Clear();

        frontier.Enqueue(allTiles[pos]);
        reached.Add(pos, allTiles[pos]);

        
        for(int i = 0; i < speed; i++)
        {
            Queue<TileObj> curFrontier = new Queue<TileObj>(frontier);
            while(curFrontier.Count > 0)
            {
                currentTile = curFrontier.Dequeue();
                frontier.Dequeue();
                currentTile.explored = true;
                if(ExploreNeighbors(searchFor))
                {
                    return;
                }
            }
        }
        if(markTiles)
        {
            foreach(Vector2Int tilePos in reached.Keys)
            {
                if(mapManager.AllTiles[tilePos].walkable)
                {
                    mapManager.GetRealTile(tilePos).GetComponentInChildren<MeshRenderer>().material = mapManager.SelectableMat;
                }
            }
        }
    }

    public Vector2Int? BFSClosestTileInRange(int speed, float range)
    {
        

        return null;
    }

    bool ExploreNeighbors(string searchFor = null)
    {
        List<TileObj> neighbors = new List<TileObj>();

        foreach(Vector2Int directrion in order)
        {
            Vector2Int neighborpos = currentTile.pos + directrion;

            if(allTiles.ContainsKey(neighborpos))
            {
                neighbors.Add(allTiles[neighborpos]);
            }
        }

        foreach(TileObj neighbor in neighbors)
        {
            if(!reached.ContainsKey(neighbor.pos) && neighbor.walkable)
            {
                neighbor.priorTile = currentTile;
                reached.Add(neighbor.pos, neighbor);
                frontier.Enqueue(neighbor);
            }
            else if(searchFor != null)
            {
                if(mapManager.whatsOnNode(neighbor.pos) == "Unit")
                {
                    neighbor.priorTile = currentTile;
                    reached.Add(neighbor.pos, neighbor);
                    return true;
                }
            }
        }

        return false;
    }

    List<TileObj> BuildPath()
    {
        List<TileObj> path = new List<TileObj>();
        currentTile = endTile;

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

    public void NotifyReceievers()
    {
        BroadcastMessage("RecalculatePath", false, SendMessageOptions.DontRequireReceiver);
    }

    public void SetNewDestination(Vector2Int startPosition, Vector2Int targetPosition)
    {
        startPos = startPosition;
        targetPos = targetPosition;
        startTile = allTiles[this.startPos];
        endTile = allTiles[this.targetPos];
    }
}
