using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnitController : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    [SerializeField] Material allyMat;
    [SerializeField] Material selectedAllyMat;

    Transform selectedUnit;
    bool UnitSelected = false;
    bool CanMove = true;
    string state = "idle";

    List<TileObj> path = new List<TileObj>();

    TileContainerScript mapManager;
    Pathfinding pathfinder;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
        pathfinder = FindAnyObjectByType<Pathfinding>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            bool hasHit = Physics.Raycast(ray, out hit);

            

            if(hasHit)
            {
                Transform obj = hit.transform.parent;
                if(obj.CompareTag("Tile") && UnitSelected && CanMove)
                {
                    if(pathfinder.GetReachedTiles().ContainsKey(obj.GetComponent<Tile>().pos))
                    {
                        state = "moving";
                        CanMove = false;
                        Vector2Int targetPos = obj.GetComponent<Tile>().pos;
                        Vector2Int startPos = new Vector2Int((int) selectedUnit.transform.position.x,(int) selectedUnit.transform.position.z);
                        mapManager.UnblockNode(startPos);
                        pathfinder.SetNewDestination(startPos, targetPos);
                        RecalculatePath(true);
                    }
                }
                else if(obj.CompareTag("Unit"))
                {
                    if(!UnitSelected || selectedUnit != obj)
                    {
                        if(CanMove)
                        {
                            if(UnitSelected)
                            {
                                selectedUnit.GetComponentInChildren<MeshRenderer>().material = allyMat;
                            }
                            mapManager.ResetNodes();
                            selectedUnit = obj;
                            selectedUnit.GetComponentInChildren<MeshRenderer>().material = selectedAllyMat;
                            UnitSelected = true;
                        }
                    }
                }
            }
        }
    }

    void RecalculatePath(bool resetPath)
    {
        Vector2Int pos = new Vector2Int();

        if(resetPath)
        {
            pos = pathfinder.StartPos;
        }
        else
        {
            mapManager.GetPosFromWorldPosition(transform.position);
        }
        StopAllCoroutines();
        path.Clear();
        path = pathfinder.GetNewPath();
        StartCoroutine(FollowPath());
    }

    IEnumerator FollowPath()
    {
        for(int i = 1;i < path.Count; i++)
        {
            Vector3 startPos = selectedUnit.position;
            Vector3 endPos = mapManager.GetWorldPositionFromPos(path[i].pos);
            float travelPercent = 0f;

            selectedUnit.LookAt(endPos);

            while(travelPercent < 1f)
            {
                travelPercent += (Time.deltaTime * movementSpeed);
                selectedUnit.position = Vector3.Lerp(startPos, endPos, travelPercent);
                yield return new WaitForEndOfFrame();
            }
            selectedUnit.GetComponent<Unit>().pos = path[i].pos;
        }
        mapManager.BlockNode(selectedUnit.GetComponent<Unit>().pos);
        mapManager.ResetNodes();
        CanMove = true;
        state = "idle";
    }




    public void move_pressed()
    {
        if(UnitSelected && CanMove)
        {
            state = "move?";
            pathfinder.BFS(selectedUnit.GetComponent<Unit>().pos,5);
        }
    }
}