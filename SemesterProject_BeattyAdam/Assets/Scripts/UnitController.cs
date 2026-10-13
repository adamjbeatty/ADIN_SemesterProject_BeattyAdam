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
    Vector3 targetPos;

    List<TileObj> path = new List<TileObj>();
    public List<Unit> friendlyUnits = new List<Unit>();
    public List<Unit> enemyUnits = new List<Unit>();

    TileContainerScript mapManager;
    Pathfinding pathfinder;
    TurnManager turnManager;
    EnemyAI enemyAI;
    CanvasScript canvas;
    CameraControl camera;
    EquipUI equipUI;

    void Awake()
    {
        enemyAI = FindAnyObjectByType<EnemyAI>();
        turnManager = FindAnyObjectByType<TurnManager>();
        mapManager = FindAnyObjectByType<TileContainerScript>();
        pathfinder = FindAnyObjectByType<Pathfinding>();
        canvas = FindAnyObjectByType<CanvasScript>();
        camera = FindAnyObjectByType<CameraControl>();
        equipUI = FindAnyObjectByType<EquipUI>();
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

    private void OnEnable()
    {
        CameraControl.OnClick += Click;
    }
    private void OnDisable()
    {
        CameraControl.OnClick -= Click;
    }

    
    //--------------------------------------------------------------------------------------------
    //    The update function is exclusivly used to handle player click inputs on different 
    //    objects. 
    //    The ClickOnX() functions below update are called by update to perform their
    //    respective actions.
    //--------------------------------------------------------------------------------------------
    public void Click()
    {
        if(camera.target != null)
        {

            Transform target = camera.target;

            targetPos = target.position;

            if(target.CompareTag("Tile") && CanMove)
            {
                bool empty = true;

                foreach(Unit friendly in friendlyUnits)
                {
                    if(friendly.pos == target.GetComponentInParent<Tile>().pos)
                    {
                        ClickOnUnit(friendly.transform);
                        empty = false;
                    }
                }
                if(empty)
                {
                    foreach(Unit enemy in enemyUnits)
                    {
                        if(enemy.pos == target.GetComponentInParent<Tile>().pos)
                        {
                            ClickOnEnemy(enemy.transform);
                            empty = false;
                        }
                    }
                }
                if(empty)
                {
                    ClickOnTile(target);
                }
            }
            else if(target.CompareTag("Unit"))
            {
                ClickOnUnit(target);
            }
            else if(target.CompareTag("Enemy"))
            {
                ClickOnEnemy(target);
            }
        }
    }
    public void RClick()
    {
        
    }
    void Update()
    {
        //Clicking on gameobjects
        /*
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
                    bool empty = true;

                    foreach(Unit friendly in friendlyUnits)
                    {
                        if(friendly.pos == obj.GetComponent<Tile>().pos)
                        {
                            ClickOnUnit(friendly.transform);
                            empty = false;
                        }
                    }
                    if(empty)
                    {
                        foreach(Unit enemy in enemyUnits)
                        {
                            if(enemy.pos == obj.GetComponent<Tile>().pos)
                            {
                                ClickOnEnemy(enemy.transform);
                                empty = false;
                            }
                        }
                    }
                    if(empty)
                    {
                        ClickOnTile(obj);
                    }
                }
                else if(obj.CompareTag("Unit"))
                {
                    ClickOnUnit(obj);
                }
                else if(obj.CompareTag("Enemy"))
                {
                    ClickOnEnemy(obj);
                }
            }
        }
        
        if(Mouse.current.rightButton.wasPressedThisFrame)
        {
            
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            bool hasHit = Physics.Raycast(ray, out hit);

            if(hasHit)
            {
                Transform obj = hit.transform.parent;
                objPos = obj.transform.position;

                if(obj.CompareTag("Unit"))
                {
                    camera.DisplayUnit(obj.GetComponent<Unit>());
                    equipUI.ShowUnitGear(obj.GetComponent<Unit>());
                }
            }
        }
        */
    }



    void ClickOnTile(Transform tile)
    {
        if(state == "move")
        {
            if(turnManager.activeUnit == null)
            {
                turnManager.beginPlayerTurn();
            }

            if(pathfinder.GetReachedTiles().ContainsKey(tile.GetComponent<Tile>().pos))
            {
                canvas.BlockAllButtons();
                canvas.BlockTurnButton();
                state = "moving";
                CanMove = false;
                Vector2Int targetPos = tile.GetComponent<Tile>().pos;
                Vector2Int startPos = new Vector2Int((int) turnManager.activeUnit.position.x,(int) turnManager.activeUnit.position.z);
                mapManager.UnblockNode(startPos);
                pathfinder.SetNewDestination(startPos, targetPos);
                RecalculatePath(true, turnManager.activeUnit);
            }
        }
    }
    void ClickOnUnit(Transform unit)
    {
        if(CanMove)
        {
            if(UnitSelected)
            {
                selectedUnit.GetComponentInChildren<MeshRenderer>().material = allyMat;
            }
            mapManager.ResetNodes();
            selectedUnit = unit;
            selectedUnit.GetComponentInChildren<MeshRenderer>().material = selectedAllyMat;
            UnitSelected = true;
                         
            if(unit.GetComponent<Unit>().takenTurn || !turnManager.playerTurn)
            {
                canvas.BlockAllButtons();
            }
            else
            {
                canvas.UnblockAllButtons();
            }
                            
        }
    }
    void ClickOnEnemy(Transform enemy)
    {
        if(UnitSelected && state == "shoot")
        {

            if(turnManager.activeUnit == null)
            {
                turnManager.beginPlayerTurn();
            }

            if(CheckLOS(turnManager.activeUnit.position,enemy.transform.position,enemy) && Attack(enemy.GetComponent<Unit>(),turnManager.activeUnit.GetComponent<Unit>().LongAttackRange,turnManager.activeUnit.GetComponent<Unit>().LongAttackDamage))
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

            if(CheckLOS(turnManager.activeUnit.position,enemy.transform.position,enemy) && Attack(enemy.GetComponent<Unit>(),turnManager.activeUnit.GetComponent<Unit>().ShortAttackRange,turnManager.activeUnit.GetComponent<Unit>().ShortAttackDamage))
            {
                            
            }
            else
            {
                print("cant target enemy");
            }
        }
    }



    //--------------------------------------------------------------------------------------------
    //    Starts a sequence of code to make a unit walk from its current position 
    //    to an end position.
    //--------------------------------------------------------------------------------------------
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
            canvas.UnblockAllButtons();
            canvas.UnblockTurnButton();
            turnManager.CheckPotential(turnManager.activeData);
        }
    }




    //--------------------------------------------------------------------------------------------
    //    The followng functions check if there is a clear lin of sight between two points
    //    and can choose to include or ignore units in it's check.
    //--------------------------------------------------------------------------------------------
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
  
  


    //--------------------------------------------------------------------------------------------
    //    The following functions have a unit attempt an attack on another unit.
    //    They return true if the attack is succsesful and false if it's not
    //    in such cases as lack of range or lack of LOS.
    //--------------------------------------------------------------------------------------------
    public bool Attack(Unit target, float range, int damage)
    {
        return Attack(turnManager.activeUnit.GetComponent<Unit>(), target, range, damage);
    }
    public bool Attack(Unit attacker,Unit target, float range, int damage)
    {
        if(Vector2Int.Distance(attacker.pos, target.pos) <= range)
        {
            var attack_data = target.Damage(damage);
            if(attack_data.killed)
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
                    UnitSelected = false;
                    selectedUnit = null;

                    friendlyUnits.Remove(target);
                    turnManager.RemoveFromOrder(target);

                    if(friendlyUnits.Count <= 0)
                    {
                        endText.GetComponent<TextMeshProUGUI>().enabled = true;
                    } 
                }
                
            }
            attacker.HitAttack(target, attack_data.trueDamage);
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



    //--------------------------------------------------------------------------------------------
    //    The followng functions are triggered by UI command buttons being pressed
    //    and execute the appropriate code to give them functionality.
    //--------------------------------------------------------------------------------------------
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
            Unit activeUnit = turnManager.activeUnit.GetComponent<Unit>();
            if(activeUnit.actionsRemaining > 0)
            {
                mapManager.MarkTilesInRange(activeUnit.pos,activeUnit.LongAttackRange);
                state = "shoot";
            }
        }
        else if(CanMove && UnitSelected && !selectedUnit.GetComponent<Unit>().takenTurn)
        {
            mapManager.MarkTilesInRange(selectedUnit.GetComponent<Unit>().pos,selectedUnit.GetComponent<Unit>().LongAttackRange);
            state = "shoot";
        }
    }

    public void melee_Pressed()
    {
        mapManager.ResetNodes();
        if(CanMove && turnManager.activeUnit != null)
        {
            Unit activeUnit = turnManager.activeUnit.GetComponent<Unit>();
            if(activeUnit.actionsRemaining > 0)
            {
                mapManager.MarkTilesInRange(activeUnit.pos,activeUnit.ShortAttackRange);
                state = "melee";
            }
        }
        else if(CanMove && UnitSelected && !selectedUnit.GetComponent<Unit>().takenTurn)
        {
            mapManager.MarkTilesInRange(selectedUnit.GetComponent<Unit>().pos,selectedUnit.GetComponent<Unit>().ShortAttackRange);
            state = "melee";
        }
    }
}