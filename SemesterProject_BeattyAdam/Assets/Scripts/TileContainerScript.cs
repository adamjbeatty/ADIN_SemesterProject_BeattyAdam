using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine;

public class TileContainerScript : MonoBehaviour
{
    [SerializeField] Vector2Int gridSize;
    [SerializeField] int unitGridSize;
    public int UnitGridSize {get { return unitGridSize;}}
    Dictionary<Vector2Int, Tile> allTiles = new Dictionary<Vector2Int, Tile>();
    Dictionary<Vector2Int, Tile> AllTiles { get { return allTiles;}}


    public Dictionary<Vector2Int, Tile> GetTiles()
    {
        return allTiles;
    }

    void Awake()
    {
        createGrid();
    }

    private void createGrid()
    {
        for(int x = 0; x < gridSize.x; x++)
        {
            for(int y = 0; x < gridSize.y; y++)
            {
                Vector2Int pos = new Vector2Int(x,y);
                allTiles.Add(pos, new Tile(pos, true));
            }
        }
    }

    public Tile GetTile(Vector2Int pos)
    {
        if(allTiles.ContainsKey(pos))
        {
            return allTiles[pos];
        }
        return null;
    }

    public void BlockNode(Vector2Int pos)
    {
        if(allTiles.ContainsKey(pos))
        {
            allTiles[pos].walkable = false;
        }
    }

    public void ResetNodes()
    {
        foreach(KeyValuePair<Vector2Int,Tile> entry in allTiles)
        {
            entry.Value.priorTile = null;
            entry.Value.explored = false;
            entry.Value.path = false;
        }
    }

    public Vector2Int GetPosFromWorldPosition(Vector3 position)
    {
        Vector2Int pos = new Vector2Int();

        pos.x = Mathf.RoundToInt(position.x / unitGridSize);
        pos.y = Mathf.RoundToInt(position.z / unitGridSize);

        return pos;
    }

    public Vector3 GetWorldPositionFromPos(Vector2Int pos)
    {
        Vector3 position = new Vector3();

        position.x = (pos.x * unitGridSize);
        position.y = (pos.y * unitGridSize);

        return position;
    }



    public Camera mainCamera;
    public Transform target; //last or currently hovered tile depending on context


    // Update is called once per frame
    void Update()
    {
        UnityEngine.Vector3 mousePosition = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
        Ray castRay = mainCamera.ScreenPointToRay(mousePosition);

        //detects if and what the mouse is hovering
        RaycastHit collision;
        if(Physics.Raycast(castRay, out collision))
        {
            if(collision.transform.tag == "Tile")
            {
                //detects if hovered tile is diferent than last hovered tile
                if(target != collision.transform && target != null)
                {
                    //lowers no longer hovered tiles
                    target.position = new UnityEngine.Vector3(target.position.x, 0f, target.position.z);
                }

                //sets target to current tile
                target = collision.transform;
                target.position = new UnityEngine.Vector3(target.position.x, .25f, target.position.z);
            }
        }
        else
        {
            if(target != null)
            {
                //raises hovered tile
                target.position = new UnityEngine.Vector3(target.position.x, 0f, target.position.z);
                target = null;
            }
        }
    }
}
