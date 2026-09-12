using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class UnitController : MonoBehaviour
{
    [SerializeField] float movementSpeed = 10f;

    Transform selectedUnit;
    bool UnitSelected = false;
    bool CanMove = true;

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
                if(obj.tag == "Tile" && UnitSelected && CanMove)
                if(obj.CompareTag("Tile") && UnitSelected && CanMove)
                {
<<<<<<< Updated upstream
                    CanMove = false;
                    Vector2Int targetPos = obj.GetComponent<Tile>().pos;
                    Debug.Log(targetPos);
                    Vector2Int startPos = new Vector2Int((int) selectedUnit.transform.position.x,(int) selectedUnit.transform.position.z);
                    Debug.Log(startPos);
                    pathfinder.SetNewDestination(startPos, targetPos);
                    RecalculatePath(true);
                }
                if(hit.transform.tag == "Unit")
=======
                    if(pathfinder.GetReachedTiles().ContainsKey(obj.GetComponent<Tile>().pos))
                    {
                        CanMove = false;
                        Vector2Int targetPos = obj.GetComponent<Tile>().pos;
                        Vector2Int startPos = new Vector2Int((int) selectedUnit.transform.position.x,(int) selectedUnit.transform.position.z);
                        mapManager.UnblockNode(startPos);
                        pathfinder.SetNewDestination(startPos, targetPos);
                        RecalculatePath(true);
                        obj = null;
                        UnitSelected = false;
                    }
                }
                if(obj.CompareTag("Unit"))
>>>>>>> Stashed changes
                {
                    if(CanMove)
                    if(!UnitSelected || selectedUnit != obj)
                    {
<<<<<<< Updated upstream
                        selectedUnit = obj;
                        UnitSelected = true;
=======
                        if(CanMove)
                        {
                            mapManager.ResetNodes();
                            selectedUnit = obj;
                            UnitSelected = true;
                            pathfinder.BFS(obj.GetComponent<Unit>().pos,5);
                        }
>>>>>>> Stashed changes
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
                travelPercent += Time.deltaTime * movementSpeed;
                selectedUnit.position = Vector3.Lerp(startPos, endPos, travelPercent);
                yield return new WaitForEndOfFrame();
            }
        }
        CanMove = true;
    }
}
