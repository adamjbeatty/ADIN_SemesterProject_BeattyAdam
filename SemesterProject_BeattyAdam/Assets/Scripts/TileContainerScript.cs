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
        createGrid();
        unitController = FindAnyObjectByType<UnitController>();
    }

    private void createGrid()
    {
        foreach(Transform child in TileParent)
        {
            if(child.gameObject.tag == "Tile")
            {
                Vector2Int pos = GetPosFromWorldPosition(child.position);
                if(!allTiles.ContainsKey(pos))
                {
                    allTiles.Add(pos, new TileObj(pos, true));
                }
            }
        }
    }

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
                    unitTarget.HideText();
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
}
