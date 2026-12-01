using System;
using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;

public class TileContainerScript : MonoBehaviour
{
    [SerializeField] Vector2Int gridSize;
    [SerializeField] int unityGridSize;
    public int UnityGridSize {get { return unityGridSize;}}

    public List<Tile> playerSpawns = new List<Tile>();
    public List<Tile> enemySpawns = new List<Tile>();
    
    [SerializeField] Transform TileParent;
    [SerializeField] Material blankMat;
    public Material BlankMat {get {return blankMat;}}
    [SerializeField] Material selectableMat;
    public Material SelectableMat {get {return selectableMat;}}
    [SerializeField] Material blockedMat;
    public Material BlockedMat {get {return blockedMat;}}
    Dictionary<Vector2Int, TileObj> allTiles = new Dictionary<Vector2Int, TileObj>();
    public Dictionary<Vector2Int, TileObj> AllTiles { get { return allTiles;}}

    UnitController unitController;


    public Dictionary<Vector2Int, TileObj> GetTiles()
    {
        return allTiles;
    }

    void Awake()
    {
        //createGrid();
        unitController = FindAnyObjectByType<UnitController>();
    }


    //--------------------------------------------------------------------------------------------
    //    Automatically populates the allTiles list based off the world positions of tile objects.
    //--------------------------------------------------------------------------------------------
    public void createGrid()
    {
        foreach(Transform child in TileParent)
        {
            if(child.gameObject.tag == "Tile")
            {
                Vector2Int pos = GetPosFromWorldPosition(child.position);
                if(!allTiles.ContainsKey(pos))
                {
                    allTiles.Add(pos, new TileObj(pos, true));

                    if(child.GetComponent<Tile>().playerStart)
                    {
                        playerSpawns.Add(child.GetComponent<Tile>());
                    }
                    else if(child.GetComponent<Tile>().enemyStart)
                    {
                        enemySpawns.Add(child.GetComponent<Tile>());
                    }
                }
            }
        }
    }



    //--------------------------------------------------------------------------------------------
    //    The following two funtions either return the data script of transform for 
    //    the given coordinates. Both are needed since neiter is attached to thesame object.
    //--------------------------------------------------------------------------------------------
    public TileObj GetTile(Vector2Int pos)
    {
        if(allTiles.ContainsKey(pos))
        {
            return allTiles[pos];
        }
        return null;
    }

    public Transform GetRealTile(Vector2Int pos)
    {
        foreach(Transform child in TileParent)
        {
            if(child.CompareTag("Tile"))
            {
                if(child.GetComponent<Tile>().pos == pos)
                {
                    return child;
                }
            }
        }
        return null;
    }


    //--------------------------------------------------------------------------------------------
    //    Enables or disables tiles to  walkable by units.
    //--------------------------------------------------------------------------------------------
    public void BlockNode(Vector2Int pos)
    {
        if(allTiles.ContainsKey(pos))
        {
            allTiles[pos].walkable = false;
            GetRealTile(pos).GetComponentInChildren<MeshRenderer>().material = blockedMat;
        }
    }

    public void UnblockNode(Vector2Int pos)
    {
        if(allTiles.ContainsKey(pos))
        {
            allTiles[pos].walkable = true;
            GetRealTile(pos).GetComponentInChildren<MeshRenderer>().material = blankMat;
        }
    }


    //--------------------------------------------------------------------------------------------
    //    Resets the appearence and athfinding data in all nodes. Should be called very often
    //    to keep the grid clean.
    //--------------------------------------------------------------------------------------------
    public void ResetNodes()
    {
                
        
        foreach(KeyValuePair<Vector2Int,TileObj> entry in allTiles)
        {
            entry.Value.priorTile = null;
            entry.Value.explored = false;
            entry.Value.path = false;

            

            if(entry.Value.walkable)
            {
                GetRealTile(entry.Key).GetComponentInChildren<MeshRenderer>().material = blankMat;
            }
            else
            {
                GetRealTile(entry.Key).GetComponentInChildren<MeshRenderer>().material = blockedMat;
            }
        }
    }



    //--------------------------------------------------------------------------------------------
    //    Following two functions perform operations to display a circular range forthe player
    //    and calculate if two coords are within a specific distance of one another.
    //--------------------------------------------------------------------------------------------
    public void MarkTilesInRange(Vector2Int pos, float range)
    {
        foreach(Transform child in TileParent)
        {
            if(child.CompareTag("Tile"))
            {
                Tile childData = child.GetComponent<Tile>();
                if(Vector2Int.Distance(pos,childData.pos) <= range && pos != childData.pos)
                {
                    child.GetComponentInChildren<MeshRenderer>().material = selectableMat;
                }
            }
        }
    }
    public bool CheckInRange(Vector2Int pos, Vector2Int targetPos, float range)
    {
        if(Vector2Int.Distance(pos,targetPos) <= range)
        {
            return true;
        }
        else
        {
            return false;
        }
    }



    //--------------------------------------------------------------------------------------------
    //    Convert Vector3 to Vector2Int and vice versa.
    //--------------------------------------------------------------------------------------------
    public Vector2Int GetPosFromWorldPosition(Vector3 position)
    {
        Vector2Int pos = new Vector2Int();

        pos.x = Mathf.RoundToInt(position.x / unityGridSize);
        pos.y = Mathf.RoundToInt(position.z / unityGridSize);

        return pos;
    }

    public Vector3 GetWorldPositionFromPos(Vector2Int pos)
    {
        Vector3 position = new Vector3();

        position.x = (pos.x * unityGridSize);
        position.z = (pos.y * unityGridSize);
        position.y = 1f;

        return position;
    }


    public String whatsOnNode(Vector2Int pos)
    {
        if(!allTiles[pos].walkable)
        {
            foreach(Unit unit in unitController.friendlyUnits)
            {
                if(unit.pos == pos)
                {
                    return "Unit";
                }
            }
            foreach(Unit unit in unitController.enemyUnits)
            {
                if(unit.pos == pos)
                {
                    return "Enemy";
                }
            }
            return "Obstacle";
        }
        else
        {
            return "Nothing";
        }
    }


    //--------------------------------------------------------------------------------------------
    //    Update handles detecting ambient mouse position for raising and lowering tiles 
    //    and giving info on hovered units.
    //--------------------------------------------------------------------------------------------
    /*
    public Camera mainCamera;
    public Transform tileTarget; //last or currently hovered tile depending on context
    public Unit unitTarget;


    // Update is called once per frame
    void Update()
    {
        if(!EventSystem.current.IsPointerOverGameObject())
        {
            UnityEngine.Vector3 mousePosition = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
            Ray castRay = mainCamera.ScreenPointToRay(mousePosition);

            //detects if and what the mouse is hovering
            RaycastHit collision;
            if(Physics.Raycast(castRay, out collision))
            {
                if(collision.transform.CompareTag("Tile"))
                {
                    //detects if hovered tile is diferent than last hovered tile
                    if(tileTarget != collision.transform && tileTarget != null)
                    {
                        //lowers no longer hovered tiles
                        tileTarget.position = new UnityEngine.Vector3(tileTarget.position.x, 0f, tileTarget.position.z);
                    }

                    //sets target to current tile
                    tileTarget = collision.transform;
                    tileTarget.position = new UnityEngine.Vector3(tileTarget.position.x, .25f, tileTarget.position.z);
                }
                else if(tileTarget != null)
                {
                    //lowers last tile
                    tileTarget.position = new UnityEngine.Vector3(tileTarget.position.x, 0f, tileTarget.position.z);
                    tileTarget = null;
                }
                if(collision.transform.CompareTag("Unit"))
                {
                    unitTarget = collision.transform.GetComponentInParent<Unit>();
                    unitTarget.ShowText();
                }
                else if(unitTarget != null)
                {
                    unitTarget.HideText();
                }
            }
            //if nothing is hit
            else
            {
                if(tileTarget != null)
                {
                    //lowers last tile
                    tileTarget.position = new UnityEngine.Vector3(tileTarget.position.x, 0f, tileTarget.position.z);
                    tileTarget = null;
                }
                if(unitTarget != null)
                {
                    if(unitTarget.CompareTag("Unit"))
                    {
                        unitTarget.HideText();
                    }
                }
            }
        }
        else
        {
            if(tileTarget != null)
            {
                //lowers last tile
                tileTarget.position = new UnityEngine.Vector3(tileTarget.position.x, 0f, tileTarget.position.z);
                tileTarget = null;
            }
            if(unitTarget != null)
            {
                unitTarget.HideText();
            }
        }
    }
    */
}
