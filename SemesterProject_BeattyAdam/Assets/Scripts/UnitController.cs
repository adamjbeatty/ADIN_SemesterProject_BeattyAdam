using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
//using UnityEditor.Experimental.GraphView;
using System;

public class UnitController : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    [SerializeField] Material allyMat;
    [SerializeField] Material selectedAllyMat;

    public Transform selectedUnit;
    public bool UnitSelected = false;
    public bool CanMove = true;
    string state = "idle";
    Vector3 selectedUnitPos;
    Vector3 objPos;

    List<TileObj> path = new List<TileObj>();
    public List<Transform> friendlyUnits = new List<Transform>();
    public List<Transform> enemyUnits = new List<Transform>();

    TileContainerScript mapManager;
    Pathfinding pathfinder;
    TurnManager turnManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        turnManager = FindAnyObjectByType<TurnManager>();
        mapManager = FindAnyObjectByType<TileContainerScript>();
        pathfinder = FindAnyObjectByType<Pathfinding>();

        foreach(Transform child in transform)
        {
            if(child.CompareTag("Unit"))
            {
                friendlyUnits.Add(child);
            }
            else if(child.CompareTag("Enemy"))
            {
                enemyUnits.Add(child);
            }
        }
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
                objPos = obj.transform.position;
                if(obj.CompareTag("Tile") && UnitSelected && CanMove)
                {
                    if(pathfinder.GetReachedTiles().ContainsKey(obj.GetComponent<Tile>().pos))
                    {
                        state = "moving";
                        CanMove = false;
                        Vector2Int targetPos = obj.GetComponent<Tile>().pos;
                        Vector2Int startPos = new Vector2Int((int) selectedUnitPos.x,(int) selectedUnitPos.z);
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
                            selectedUnitPos = objPos;
                            UnitSelected = true;
                        }
                    }
                }
                else if(obj.CompareTag("Enemy"))
                {
                    if(UnitSelected && state == "shoot")
                    {
                        if(CheckLOS(selectedUnitPos,objPos,obj) && Attack(obj.GetComponent<Enemy>(),6f,15))
                        {
                            
                        }
                        else
                        {
                            print("cant target enemy");
                        }
                    }
                    else if(UnitSelected && state == "melee")
                    {
                        if(CheckLOS(selectedUnitPos,objPos,obj) && Attack(obj.GetComponent<Enemy>(),1.5f,30))
                        {
                            
                        }
                        else
                        {
                            print("cant target enemy");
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
            selectedUnitPos = mapManager.GetWorldPositionFromPos(path[i].pos);
        }
        selectedUnit.GetComponent<Unit>().movementRemaining -= (path.Count - 1);
        turnManager.CheckPotential();
        mapManager.BlockNode(selectedUnit.GetComponent<Unit>().pos);
        mapManager.ResetNodes();
        CanMove = true;
        state = "idle";
    }


    public bool CheckLOS(Vector3 start, Vector3 end, Transform target)
    {
        RaycastHit hit;
        if(Physics.Linecast(selectedUnitPos,objPos, out hit))
        {
            Transform obj2 = hit.transform.parent;
            if(obj2 == target)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }
    }

    public bool Attack(Enemy target, float range, int damage)
    {
        if(Vector2Int.Distance(turnManager.activeUnit.GetComponent<Unit>().pos, target.pos) <= range)
        {
            if(target.Damage(damage))
            {
                mapManager.AllTiles[target.pos].walkable = true;
                enemyUnits.Remove(target.transform);
                print("removed enemy");
            }
            turnManager.activeUnit.GetComponent<Unit>().actionsRemaining -= 1;

            if(turnManager.activeUnit.GetComponent<Unit>().actionsRemaining <= 0)
            {
                mapManager.ResetNodes();
                state = "idle";
                turnManager.CheckPotential();
            }

            return true;
        }
        else
        {
            return false;
        }
    }

    public void Move_Pressed()
    {
        mapManager.ResetNodes();
        if((selectedUnit == turnManager.activeUnit) && CanMove)
        {
            if(selectedUnit.GetComponent<Unit>().movementRemaining > 0)
            {
                state = "move";
                pathfinder.BFS(selectedUnit.GetComponent<Unit>().pos,selectedUnit.GetComponent<Unit>().movementRemaining);
            }
        }
    }

    public void Shoot_Pressed()
    {
        mapManager.ResetNodes();
        if((selectedUnit == turnManager.activeUnit) && CanMove)
        {
            if(selectedUnit.GetComponent<Unit>().actionsRemaining > 0)
            {
                mapManager.MarkTilesInRange(selectedUnit.GetComponent<Unit>().pos,6f);
                state = "shoot";
            }
        }
    }

    public void melee_Pressed()
    {
        mapManager.ResetNodes();
        if((selectedUnit == turnManager.activeUnit) && CanMove)
        {
            if(selectedUnit.GetComponent<Unit>().actionsRemaining > 0)
            {
                mapManager.MarkTilesInRange(selectedUnit.GetComponent<Unit>().pos,1.5f);
                state = "melee";
            }
        }
    }
}