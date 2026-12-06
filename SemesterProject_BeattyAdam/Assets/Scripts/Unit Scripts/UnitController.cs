using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System;
using TMPro;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UnitController : MonoBehaviour
{
    public bool skipAutoGeneration;
    public SaveData loadedData;

    [SerializeField] float movementSpeed;
    [SerializeField] Material allyMat;
    [SerializeField] Material selectedAllyMat;
    [SerializeField] Transform endText;

    [SerializeField] GameObject enemyTemplate;

    public UnitTemplate basicEnemy;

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
    RetrievalUI retrieval;
    EquipUI equipUI;



    void Awake()
    {
        /*
        enemyAI = FindAnyObjectByType<EnemyAI>();
        turnManager = FindAnyObjectByType<TurnManager>();
        mapManager = FindAnyObjectByType<TileContainerScript>();
        pathfinder = FindAnyObjectByType<Pathfinding>();
        canvas = CanvasScript.Instance;
        camera = FindAnyObjectByType<CameraControl>();
        equipUI = FindAnyObjectByType<EquipUI>();
        */

        skipAutoGeneration = false;
        if(GlobalData.Instance.levelGenerationData != null)
        {
            skipAutoGeneration = true;
            loadedData = GlobalData.Instance.levelGenerationData;
            GlobalData.Instance.levelGenerationData = null;
        }
    }

    
    void Start()
    {
        enemyAI = FindAnyObjectByType<EnemyAI>();
        turnManager = FindAnyObjectByType<TurnManager>();
        mapManager = FindAnyObjectByType<TileContainerScript>();
        pathfinder = FindAnyObjectByType<Pathfinding>();
        canvas = CanvasScript.Instance;
        camera = FindAnyObjectByType<CameraControl>();
        equipUI = FindAnyObjectByType<EquipUI>();
        retrieval = FindAnyObjectByType<RetrievalUI>(FindObjectsInactive.Include);



        canvas.ConnectButtons(this,turnManager);
        mapManager.createGrid();

        if(skipAutoGeneration == false)
        {
            int i = 0;

            CanvasScript.Instance.Print(this.name,"Pre-Loop");
            CanvasScript.Instance.Print(this.name,GlobalData.Instance.playerUnits.Count.ToString());
            foreach(Unit unit in GlobalData.Instance.playerUnits)
            {
                if(unit.CompareTag("Unit") && unit.gameObject.activeSelf)
                {
                    unit.transform.position = mapManager.GetWorldPositionFromPos(mapManager.playerSpawns[i].pos);
                    CanvasScript.Instance.Print(this.name, $":: {unit.name} --> {mapManager.GetWorldPositionFromPos(mapManager.playerSpawns[i].pos)}");
                    friendlyUnits.Add(unit);
                    unit.RollInitiative();
                    unit.Restart();
                    i += 1;
                }
                else
                {
                    CanvasScript.Instance.Print(this.name,"Place Failed");
                }
            }
            
            

            foreach(Transform child in transform)
            {
                if(child.CompareTag("Unit") && child.gameObject.activeSelf)
                {
                    //friendlyUnits.Add(child.GetComponent<Unit>());
                    child.GetComponent<Unit>().HideText();
                }
                else if(child.CompareTag("Enemy") && child.gameObject.activeSelf)
                {
                    enemyUnits.Add(child.GetComponent<Unit>());
                }

                child.GetComponent<Unit>().RollInitiative();
            }
            foreach(Tile tile in mapManager.enemySpawns)
            {
                SpawnEnemy(basicEnemy, tile.pos);
            }

        }
        else
        {
            int i = 0;
            foreach(Unit player in GlobalData.Instance.playerUnits)
            {
                player.inBattle = true;
                player.transform.position = mapManager.GetWorldPositionFromPos(loadedData.playerPositions[i]);
                friendlyUnits.Add(player);
                player.initiative = loadedData.playerInitiatives[i];
                player.Restart();
                player.HideText();

                i += 1;
            }
            for(i = 0;i < loadedData.enemyCount; i++)
            {
                SpawnEnemy(basicEnemy, loadedData.enemyPositions[i], loadedData.enemyGear.units[i].items, loadedData.enemyInitiatives[i]);
            }
        }




        turnManager.PopulateTurnOrder(friendlyUnits, enemyUnits);
        /*
        turnManager.BeginCombat();

        if(!skipAutoGeneration)
        {
            StartCoroutine(SaveOnStart());
        }
        */
    }

    private void OnInitiativeBuilt()
    {
        turnManager.BeginCombat();

        if(!skipAutoGeneration)
        {
            StartCoroutine(SaveOnStart());
        }
    }

    private IEnumerator SaveOnStart()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();

        GlobalData.Instance.SaveGame();
    }

    private void OnEnable()
    {
        CameraControl.OnClick += Click;
        CameraControl.OnRClick += RClick;

        Unit.OnDeath += UnitKilled;

        TurnManager.InitiativeBuilt += OnInitiativeBuilt;
    }
    private void OnDisable()
    {
        CameraControl.OnClick -= Click;
        CameraControl.OnRClick -= RClick;

        Unit.OnDeath -= UnitKilled;

        TurnManager.InitiativeBuilt -= OnInitiativeBuilt;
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
                        return;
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
                            return;
                        }
                    }
                }
                if(empty)
                {
                    ClickOnTile(target.parent);
                    return;
                }
            }
            else if(target.CompareTag("Unit"))
            {
                ClickOnUnit(target.parent);
                return;
            }
            else if(target.CompareTag("Enemy"))
            {
                ClickOnEnemy(target.parent);
                return;
            }
        }
    }
    public void RClick()
    {
        if(camera.inspectedUnit != null)
        {
            camera.Reset();
        }
        else if(canvas.finalInventory)
        {
            canvas.CloseAllDisplays(false);
            //canvas.finalInventory = false;
            //retrieval.items = new List<Equip>();
            //retrieval.ClearSlots();
            //GlobalData.Instance.HubSetup();
        }
        else if(camera.target != null)
        {
            Transform target = camera.target;
            targetPos = target.position;

            if(target.CompareTag("Unit") || target.CompareTag("Enemy"))
            {
                camera.DisplayUnit(target.GetComponentInParent<Unit>());
                //equipUI.ShowUnitGear(target.GetComponent<Unit>());
            }
        }
    }



    void ClickOnTile(Transform tile)
    {
    if(state == "move" && pathfinder.GetReachedTiles().ContainsKey(tile.GetComponent<Tile>().pos))
    {
        if(turnManager.activeUnit == null)
        {
            turnManager.beginPlayerTurn();
        }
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
    void ClickOnUnit(Transform unit)
    {
        if(CanMove)
        {
            if(UnitSelected)
            {
                selectedUnit.GetComponentInChildren<SkinnedMeshRenderer>().material = GlobalData.Instance.allyMat;
            }
            mapManager.ResetNodes();
            selectedUnit = unit;
            selectedUnit.GetComponentInChildren<SkinnedMeshRenderer>().material = GlobalData.Instance.selectedMat;
            UnitSelected = true;

            if(unit.GetComponent<Unit>().takenTurn || !turnManager.playerTurn || selectedUnit.GetComponent<Unit>() != turnManager.turnOrder[turnManager.turnIncrement])
            {
                canvas.BlockAllButtons();
                canvas.BlockTurnButton();
            }
            else
            {
                canvas.UnblockAllButtons();
                canvas.UnblockTurnButton();

                if(unit.GetComponent<Unit>().actionsRemaining == 0)
                {
                    canvas.BlockMeleeButton();
                    canvas.BlockShootButton();
                }
                if(unit.GetComponent<Unit>().actionsRemaining == 0 && unit.GetComponent<Unit>().movementRemaining == 0)
                {
                    canvas.BlockMoveButton();
                }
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

            if(CheckLOS(turnManager.activeUnit.position,enemy.transform.position,enemy) && Attack(enemy.GetComponent<Unit>(),turnManager.activeUnit.GetComponent<Unit>().LongAttackRange,turnManager.activeUnit.GetComponent<Unit>().LongAttackDamage, "Ranged"))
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

            if(CheckLOS(turnManager.activeUnit.position,enemy.transform.position,enemy) && Attack(enemy.GetComponent<Unit>(),turnManager.activeUnit.GetComponent<Unit>().ShortAttackRange,turnManager.activeUnit.GetComponent<Unit>().ShortAttackDamage, "Melee"))
            {
                            
            }
            else
            {
                print("cant target enemy");
            }
        }
    }



    public void SpawnEnemy(UnitTemplate template, Vector2Int pos, List<int> gearByID = null, int initiative = -1)
    {

        GameObject newEnemy = Instantiate(enemyTemplate);
        newEnemy.transform.SetParent(transform);
        newEnemy.transform.position = mapManager.GetWorldPositionFromPos(pos);
        Unit enemyScript = newEnemy.GetComponent<Unit>();
        enemyScript.inBattle = true;
        enemyScript.template = template;

        List<Equip> loadout = new List<Equip>();;
        if(gearByID == null)
        {
            loadout = template.loadouts[UnityEngine.Random.Range(0, template.loadouts.Count)].gear;
        }
        else
        {
            //int j = 0;
            foreach(int itemID in gearByID)
            {
                Equip toEquip = null;
                if(itemID != -1)
                {
                    toEquip = GlobalData.Instance.IDtoItem(itemID);
                }

                loadout.Add(toEquip);
                /*
                switch(j)
                {
                    case 0:
                        print("Check Armor");
                        enemyScript.EquipItem(toEquip,"Armor",false);
                        break;
                    case 1:
                        print("Check LHand");
                        enemyScript.EquipItem(toEquip,"LHand",false);
                        break;
                    case 2:
                        print("Check RHand");
                        enemyScript.EquipItem(toEquip,"RHand",false);
                        break;
                    case 3:
                        print("Check Accessory1");
                        enemyScript.EquipItem(toEquip,"Accessory1",false);
                        break;
                    case 4:
                        print("Check Accessory2");
                        enemyScript.EquipItem(toEquip,"Accessory2",false);
                        break;
                    case 5:
                        print("Check Accessory3");
                        enemyScript.EquipItem(toEquip,"Accessory3",false);
                        break;
                }
                j += 1;
                */
            }
            
        }

        int i = 0;
        foreach(Equip item in loadout)
        {
            switch(i)
            {
                case 0:
                    enemyScript.EquipItem(item,"Armor",false);
                    break;
                case 1:
                    enemyScript.EquipItem(item,"LHand",false);
                    break;
                case 2:
                    enemyScript.EquipItem(item,"RHand",false);
                    break;
                case 3:
                    enemyScript.EquipItem(item,"Accessory1",false);
                    break;
                case 4:
                    enemyScript.EquipItem(item,"Accessory2",false);
                    break;
                case 5:
                    enemyScript.EquipItem(item,"Accessory3",false);
                    break;
            }

            i++;
        }
        

        if(initiative == -1)
        {
            enemyScript.RollInitiative();
        }
        else
        {
            enemyScript.initiative = initiative;
        }

        enemyUnits.Add(enemyScript);
        enemyScript.Restart();
    }



    //--------------------------------------------------------------------------------------------
    //    Starts a sequence of code to make a unit walk from its current position 
    //    to an end position.
    //--------------------------------------------------------------------------------------------
    public void RecalculatePath(bool resetPath, Transform unit, int? speed = null)
    {
        moveDone = false;
        unit.GetComponent<Unit>().AssignAnimatorValue("Walking",true);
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
        StartCoroutine(FollowPath(unit, speed));
    }

    IEnumerator FollowPath(Transform unit, int? speed)
    {
        int? movement = path.Count;
        if(speed != null)
        {
            movement = speed;
        }
        if(path.Count < movement)
        {
            movement = path.Count;
        }

        for(int i = 1;i < movement; i++)
        {
            Vector3 startPos = unit.position;
            Vector3 endPos = mapManager.GetWorldPositionFromPos(path[i].pos);
            float travelPercent = 0f;

            unit.LookAt(endPos);

            //immediatly kills movement if unit attempts to step into a blocked tile to prevent overlapping and refunds remaining movement
            if(!mapManager.AllTiles[mapManager.GetPosFromWorldPosition(endPos)].walkable)
            {
                unit.GetComponent<Unit>().movementRemaining += (int)(movement - i - 1);
                break;
            }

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
        unit.GetComponent<Unit>().AssignAnimatorValue("Walking",false);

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
    public bool Attack(Unit target, float range, int damage, string type)
    {
        return Attack(turnManager.activeUnit.GetComponent<Unit>(), target, range, damage, type);
    }
    public bool Attack(Unit attacker,Unit target, float range, int damage, string type)
    {
        if(Vector2Int.Distance(attacker.pos, target.pos) <= range)
        {
            var attack_data = target.Damage(damage);
            if(attack_data.killed)
            {
                //UnitKilled(target);
            }
            attacker.HitAttack(target, attack_data.trueDamage, type);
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

    public void UnitKilled(Unit unit)
    {
        mapManager.AllTiles[unit.pos].walkable = true;
        if(unit.transform.CompareTag("Enemy"))
        {
            GlobalData.Instance.reward += unit.GetComponent<Unit>().template.value;
            foreach(Equip item in unit.GetComponent<Unit>().GetEquipment())
            {
                if(UnityEngine.Random.Range(1,4) == 3)
                {
                    retrieval.items.Add(item);
                }
            }

            enemyUnits.Remove(unit);
            turnManager.RemoveFromOrder(unit);

            if(enemyUnits.Count <= 0)
            {
                if(camera.inspectedUnit != null)
                {
                    camera.Reset();
                }

                selectedUnit = null;
                UnitSelected = false;
                EquipUI.Instance.selectedUnit = null;
                CanvasScript.Instance.EquipDisplayButton.GetComponent<Button>().interactable = false;
                GlobalData.Instance.currency += GlobalData.Instance.reward;
                GlobalData.Instance.reward = 0;
                retrieval.PopulateSlots();
                canvas.OpenRetrievalDisplay();
                canvas.OpenInventoryDisplay();
                canvas.OpenStatsDisplay();
                canvas.OpenCurrencyDisplay();
                InventoryUI.Instance.viewOnly = false;
                camera.controlLock = true;
                camera.freeCam = false;
                canvas.finalInventory = true;
            } 
        }
        else if(unit.transform.CompareTag("Unit"))
        {
            UnitSelected = false;
            selectedUnit = null;

            friendlyUnits.Remove(unit);
            turnManager.RemoveFromOrder(unit);

            if(friendlyUnits.Count <= 0)
            {
                endText.GetComponent<TextMeshProUGUI>().enabled = true;
            } 
        }
    }



    //--------------------------------------------------------------------------------------------
    //    The followng functions are triggered by UI command buttons being pressed
    //    and execute the appropriate code to give them functionality.
    //--------------------------------------------------------------------------------------------
    public void Turn_Pressed()
    {
        if(turnManager.playerTurn && UnitSelected && turnManager.activeUnit == null)
        {
            turnManager.beginPlayerTurn();
        }
        //else if(CanMove && turnManager.activeUnit != null)
        //{
            turnManager.endTurn();
        //}
    }

    public void Move_Pressed()
    {
        mapManager.ResetNodes();
        if(CanMove && turnManager.activeUnit != null)
        {
            Unit unit = turnManager.activeUnit.GetComponent<Unit>();
            
            if(unit.actionsRemaining > 0 && unit.movementRemaining == 0)
            {
                unit.actionsRemaining -= 1;
                unit.movementRemaining = unit.speed;
            }
            if(unit.movementRemaining > 0)
            {
                state = "move";
                pathfinder.BFS(unit.pos,unit.movementRemaining,true);
            }
        }
        else if(CanMove && UnitSelected && !selectedUnit.GetComponent<Unit>().takenTurn)
        {
            Unit unit = selectedUnit.GetComponent<Unit>();

            if(unit.actionsRemaining > 0 && unit.movementRemaining == 0)
            {
                unit.actionsRemaining -= 1;
                unit.movementRemaining = unit.speed;
            }
            if(unit.movementRemaining > 0)
            {
                state = "move";
                pathfinder.BFS(unit.pos,unit.movementRemaining,true);
            }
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

    public void EditUnitPressed()
    {
        if(CanMove && turnManager.activeUnit != null)
        {
            Unit activeUnit = turnManager.activeUnit.GetComponent<Unit>();

            if(!activeUnit.canEdit && activeUnit.actionsRemaining > 0)
            {
                activeUnit.actionsRemaining -= 1;
                activeUnit.canEdit = true;
            }
            
            if(camera.inspectedUnit == null)
            {
                camera.DisplayUnit(activeUnit);
            }
        }
        else if(CanMove && UnitSelected && !selectedUnit.GetComponent<Unit>().takenTurn)
        {
            Unit activeUnit = selectedUnit.GetComponent<Unit>();

            if(!activeUnit.canEdit && activeUnit.actionsRemaining > 0)
            {
                activeUnit.actionsRemaining -= 1;
                activeUnit.canEdit = true;
            }
            
            if(camera.inspectedUnit == null)
            {
                camera.DisplayUnit(activeUnit);
            }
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