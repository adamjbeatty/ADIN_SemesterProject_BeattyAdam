using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using TMPro;
using UnityEngine.Rendering;

public class UnitController : MonoBehaviour
{
    [SerializeField] float movementSpeed;
    [SerializeField] Material allyMat;
    [SerializeField] Material selectedAllyMat;
    [SerializeField] Transform endText;

    public Transform selectedUnit;
    public bool UnitSelected = false;
    public bool CanMove = true;
    public bool moveDone;
    string state = "idle";
    Vector3 objPos;

    List<TileObj> path = new List<TileObj>();
    public List<Unit> friendlyUnits = new List<Unit>();
    public List<Unit> enemyUnits = new List<Unit>();

    TileContainerScript mapManager;
    Pathfinding pathfinder;
    TurnManager turnManager;
    EnemyAI enemyAI;
    CanvasScript canvas;

    void Awake()
    {
        enemyAI = FindAnyObjectByType<EnemyAI>();
        turnManager = FindAnyObjectByType<TurnManager>();
        mapManager = FindAnyObjectByType<TileContainerScript>();
        pathfinder = FindAnyObjectByType<Pathfinding>();
        canvas = FindAnyObjectByType<CanvasScript>();
    }
    void Start()
    {
        

        foreach(Transform child in transform)
        {
            if(child.CompareTag("Unit"))
            {
                friendlyUnits.Add(child.GetComponent<Unit>());
                child.GetComponent<Unit>().HideText();
            }
            else if(child.CompareTag("Enemy"))
            {
                enemyUnits.Add(child.GetComponent<Unit>());
            }
        }

        turnManager.PopulateTurnOrder(friendlyUnits, enemyUnits);
        turnManager.BeginCombat();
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
                if(obj.CompareTag("Tile") && CanMove)
                {
                    if(state == "move")
                    {
                        if(turnManager.activeUnit == null)
                        {
                            turnManager.beginPlayerTurn();
                        }

                        if(pathfinder.GetReachedTiles().ContainsKey(obj.GetComponent<Tile>().pos))
                        {
                            state = "moving";
                            CanMove = false;
                            Vector2Int targetPos = obj.GetComponent<Tile>().pos;
                            Vector2Int startPos = new Vector2Int((int) turnManager.activeUnit.position.x,(int) turnManager.activeUnit.position.z);
                            mapManager.UnblockNode(startPos);
                            pathfinder.SetNewDestination(startPos, targetPos);
                            RecalculatePath(true, turnManager.activeUnit);
                        }
                    }
                    else if(state == "shoot")
                    {
                        foreach(Unit unit in enemyUnits)
                        {
                            if(unit.pos == obj.GetComponent<Tile>().pos)
                            {
                                if(turnManager.activeUnit == null)
                                {
                                    turnManager.beginPlayerTurn();
                                }

                                if(CheckLOS(turnManager.activeUnit.position,mapManager.GetWorldPositionFromPos(unit.pos),unit.transform) && Attack(unit,6f,15))
                                {
                                    
                                }
                                else
                                {
                                    print("cant target enemy");
                                }
                            }
                        }
                    }
                    else if(state == "melee")
                    {
                        foreach(Unit unit in enemyUnits)
                        {
                            if(unit.pos == obj.GetComponent<Tile>().pos)
                            {
                                if(turnManager.activeUnit == null)
                                {
                                    turnManager.beginPlayerTurn();
                                }

                                if(CheckLOS(turnManager.activeUnit.position,mapManager.GetWorldPositionFromPos(unit.pos),unit.transform) && Attack(unit,1.5f,30))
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
                else if(obj.CompareTag("Unit"))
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
                         
                        if(obj.GetComponent<Unit>().takenTurn || !turnManager.playerTurn)
                        {
                            canvas.BlockAllButtons();
                        }
                        else
                        {
                            canvas.UnblockAllButtons();
                        }
                            
                    }
                }
                else if(obj.CompareTag("Enemy"))
                {
                    if(UnitSelected && state == "shoot")
                    {

                        if(turnManager.activeUnit == null)
                        {
                            turnManager.beginPlayerTurn();
                        }

                        if(CheckLOS(turnManager.activeUnit.position,objPos,obj) && Attack(obj.GetComponent<Unit>(),6f,15))
                        {
                            
                        }
                        else
                        {
                            print("cant target enemy");
                        }
                    }
                    else if(UnitSelected && state == "melee")
                    {
                        if(turnManager.activeUnit == null)
                        {
                            turnManager.beginPlayerTurn();
                        }

                        if(CheckLOS(turnManager.activeUnit.position,objPos,obj) && Attack(obj.GetComponent<Unit>(),1.5f,30))
                        {
                            
                        }
                        else
                        {
                            print("cant target enemy");
                        }
                    }
                    else
                    {
                        enemyAI.TakeTurn(obj);
                    }
                }
            }
        }
    }

    public void RecalculatePath(bool resetPath, Transform unit)
    {
        moveDone = false;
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
        StartCoroutine(FollowPath(unit));
    }

    IEnumerator FollowPath(Transform unit)
    {
        for(int i = 1;i < path.Count; i++)
        {
            Vector3 startPos = unit.position;
            Vector3 endPos = mapManager.GetWorldPositionFromPos(path[i].pos);
            float travelPercent = 0f;

            unit.LookAt(endPos);

            while(travelPercent < 1f)
            {
                travelPercent += (Time.deltaTime * movementSpeed);
                unit.position = Vector3.Lerp(startPos, endPos, travelPercent);
                yield return new WaitForEndOfFrame();
            }
            unit.GetComponent<Unit>().pos = path[i].pos;
        }
        unit.GetComponent<Unit>().movementRemaining -= (path.Count - 1);
        mapManager.BlockNode(unit.GetComponent<Unit>().pos);
        mapManager.ResetNodes();
        moveDone = true;

        if(unit.CompareTag("Unit"))
        {
            CanMove = true;
            state = "idle";
            turnManager.CheckPotential(turnManager.activeData);
        }
    }





    public bool CheckLOS(Vector2Int start, Vector2Int end)
    {
        RaycastHit hit;
        Vector3 start3 = mapManager.GetWorldPositionFromPos(start);
        Vector3 end3 = mapManager.GetWorldPositionFromPos(end);

        if(Physics.Linecast(start3,end3, out hit,layerMask:3))
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    public bool CheckLOS(Vector3 start, Transform target)
    {
        return CheckLOS(start, target.position, target);
    }
    public bool CheckLOS(Vector3 start, Vector3 end, Transform target)
    {
        RaycastHit hit;
        if(Physics.Linecast(start,end, out hit))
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
  
  



    public bool Attack(Unit target, float range, int damage)
    {
        return Attack(turnManager.activeUnit.GetComponent<Unit>(), target, range, damage);
    }
    public bool Attack(Unit attacker,Unit target, float range, int damage)
    {
        if(Vector2Int.Distance(attacker.pos, target.pos) <= range)
        {
            if(target.Damage(damage))
            {
                mapManager.AllTiles[target.pos].walkable = true;
                if(target.transform.CompareTag("Enemy"))
                {
                    enemyUnits.Remove(target);
                    turnManager.RemoveFromOrder(target);

                    if(enemyUnits.Count <= 0)
                    {
                        endText.GetComponent<TextMeshProUGUI>().enabled = true;
                    } 
                }
                else if(target.transform.CompareTag("Unit"))
                {
                    friendlyUnits.Remove(target);
                    turnManager.RemoveFromOrder(target);

                    if(friendlyUnits.Count <= 0)
                    {
                        endText.GetComponent<TextMeshProUGUI>().enabled = true;
                    } 
                }
                
            }
            attacker.actionsRemaining -= 1;

            if(attacker.actionsRemaining <= 0 && attacker.transform.CompareTag("Unit"))
            {
                mapManager.ResetNodes();
                state = "idle";
                turnManager.CheckPotential(turnManager.activeData);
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
        if(CanMove && turnManager.activeUnit != null)
        {
            if(turnManager.activeUnit.GetComponent<Unit>().movementRemaining > 0)
            {
                state = "move";
                pathfinder.BFS(turnManager.activeUnit.GetComponent<Unit>().pos,turnManager.activeUnit.GetComponent<Unit>().movementRemaining,true);
            }
        }
        else if(CanMove && UnitSelected && !selectedUnit.GetComponent<Unit>().takenTurn)
        {
            state = "move";
            pathfinder.BFS(selectedUnit.GetComponent<Unit>().pos,selectedUnit.GetComponent<Unit>().movementRemaining,true);
        }
    }

    public void Shoot_Pressed()
    {
        mapManager.ResetNodes();
        if(CanMove && turnManager.activeUnit != null)
        {
            if(turnManager.activeUnit.GetComponent<Unit>().actionsRemaining > 0)
            {
                mapManager.MarkTilesInRange(turnManager.activeUnit.GetComponent<Unit>().pos,6f);
                state = "shoot";
            }
        }
        else if(CanMove && UnitSelected && !selectedUnit.GetComponent<Unit>().takenTurn)
        {
            mapManager.MarkTilesInRange(selectedUnit.GetComponent<Unit>().pos,6f);
            state = "shoot";
        }
    }

    public void melee_Pressed()
    {
        mapManager.ResetNodes();
        if(CanMove && turnManager.activeUnit != null)
        {
            if(turnManager.activeUnit.GetComponent<Unit>().actionsRemaining > 0)
            {
                mapManager.MarkTilesInRange(turnManager.activeUnit.GetComponent<Unit>().pos,1.5f);
                state = "melee";
            }
        }
        else if(CanMove && UnitSelected && !selectedUnit.GetComponent<Unit>().takenTurn)
        {
            mapManager.MarkTilesInRange(selectedUnit.GetComponent<Unit>().pos,1.5f);
            state = "melee";
        }
    }
}