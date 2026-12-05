using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Collections;
using Unity.VisualScripting;
//using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{

    public Transform activeUnit = null;
    public Unit activeData = null;
    //determines if player has active control
    public bool playerTurn = true;
    //Determines if any friendly unit is currently taking their turn
    public bool turnActive = false;
    public List<Unit> turnOrder = new List<Unit>();
    public int turnIncrement = 0;

    [SerializeField] GameObject initiativeBlock;

    UnitController unitController;
    TileContainerScript mapManager;
    CanvasScript canvas;
    EnemyAI enemyAI;

    public static event System.Action InitiativeBuilt;

    void Awake()
    {
        Random.InitState((int)System.DateTime.Now.Ticks);

        unitController = FindAnyObjectByType<UnitController>();
        mapManager = FindAnyObjectByType<TileContainerScript>();
        canvas = CanvasScript.Instance;
        enemyAI = FindAnyObjectByType<EnemyAI>();
    }
    void Start()
    {
        
    }

   
    public void PopulateTurnOrder(List<Unit> list1, List<Unit> list2)
    {
        turnOrder.AddRange(new List<Unit>(list1));
        turnOrder.AddRange(new List<Unit>(list2));

        turnOrder.Sort((u1, u2) => u1.initiative.CompareTo(u2.initiative));

        CanvasScript.Instance.ClearInitiative();

        StartCoroutine(AddInitiatives());
    }

    private IEnumerator AddInitiatives()
    {
        yield return new WaitForEndOfFrame();
        foreach(Unit unit in turnOrder)
        {
            AddInitiativeBlock(unit.transform);
        }
        InitiativeBuilt?.Invoke();
    }

    public void BeginCombat()
    {
        resetTurns();
        turnIncrement = 0;
        if(turnOrder[0].transform.CompareTag("Unit"))
        {
            playerTurn = true;
            canvas.SetTurnText("Player Turn");
            canvas.SetDirectionText("Perform an action with a unit to begin it's turn");
            canvas.BlockTurnButton();
            turnOrder[0].ActivateArrow();
        }
        else
        {
            playerTurn = false;
            canvas.BlockAllButtons();
            canvas.BlockTurnButton();
            StartCoroutine(BeginEnemyTurn(turnOrder[turnIncrement]));
        }
        turnOrder[0].initiativeBlock.GetComponent<InitiativeBlock>().Color(new Color32(224,144,46,255));
    }

    void resetTurns()
    {
        foreach(Unit unit in unitController.friendlyUnits)
        {
            unit.ResetTurn();
            unit.takenTurn = false;
        }
        foreach(Unit enemy in unitController.enemyUnits)
        {
            enemy.ResetTurn();
            enemy.takenTurn = false;
        }
    }

    void CheckEndOfRound()
    {
        if(turnIncrement > turnOrder.Count - 1)
        {
            turnIncrement = 0;
            resetTurns();
        }

    }

    public void beginPlayerTurn()
    {
        canvas.SetDirectionText("Use all actions or click 'end turn'");
        //canvas.UnblockTurnButton();

        if(unitController.UnitSelected && playerTurn)
        {
            Transform unit = unitController.selectedUnit;
            Unit unitData = unit.GetComponent<Unit>();

            if(!unitData.takenTurn)
            {
                turnActive = true;
                activeUnit = unit;
                activeData = unitData;
                activeData.ActivateArrow();
            }
            else
            {
            }
        }
    }

    public IEnumerator BeginEnemyTurn(Unit enemy)
    {
        canvas.BlockAllButtons();
        canvas.SetTurnText("Enemy Turn");
        canvas.SetDirectionText("Wait for enemy turn to finish");

        yield return new WaitForSeconds(1.5f);
        enemyAI.TakeTurn(enemy.transform);
    }

    public void endTurn()
    {
        canvas.BlockAllButtons();
        turnIncrement += 1;


        if(playerTurn)
        {
            activeData.takenTurn = true;
            activeData.movementRemaining = 0;
            activeData.actionsRemaining = 0;
            activeData.DeactivateArrow();
            activeUnit = null;
            activeData = null;
            turnActive = false;
        }

        mapManager.ResetNodes();
        CheckEndOfRound();

        if(turnOrder[turnIncrement].transform.CompareTag("Unit"))
        {
            bool turnRemaining = false;
            foreach(Unit friendly in unitController.friendlyUnits)
            {
                if(!friendly.takenTurn)
                {
                    turnRemaining = true;
                }
            }

            turnOrder[turnIncrement].ActivateArrow();
            if(turnRemaining)
            {
                playerTurn = true;
                canvas.SetTurnText("Player Turn");
                canvas.SetDirectionText("Perform an action with a unit to begin it's turn");

                /*
                if(unitController.selectedUnit != null)
                {
                    if(!unitController.selectedUnit.GetComponent<Unit>().takenTurn)
                    {
                        canvas.UnblockAllButtons();
                    }
                }
                */
            }
            else
            {
                endTurn();
            }
        }
        else
        {
            playerTurn = false;
            StartCoroutine(BeginEnemyTurn(turnOrder[turnIncrement]));
        }

        foreach(Unit unit in turnOrder)
        {
            unit.initiativeBlock.GetComponent<InitiativeBlock>().Color(new Color32(124,219,241,255));
        }
        turnOrder[turnIncrement].initiativeBlock.GetComponent<InitiativeBlock>().Color(new Color32(224,144,46,255));

    }

    public void CheckPotential(Unit checkedUnit)
    {
        if(checkedUnit.movementRemaining <= 0 && checkedUnit.actionsRemaining <= 0)
        {
            endTurn();
        }
    }

    public bool IsThisUnitsTurn(Transform unit)
    {
        if(turnOrder[turnIncrement] == unit.GetComponent<Unit>())
        {
            return true;
        }
        return false;
    }

    public void RemoveFromOrder(Unit deletedUnit)
    {
        if(turnOrder.IndexOf(deletedUnit) >= 0)
        {
            if(turnIncrement >= turnOrder.IndexOf(deletedUnit))
            {
                turnIncrement -= 1;
            }
            turnOrder.Remove(deletedUnit);
            RemoveInitiativeBlock(deletedUnit);
        }
    }

    public void AddToOrder(Unit newUnit)
    {

    }

    public void AddInitiativeBlock(Transform unit)
    {

        GameObject newBlock = Instantiate(initiativeBlock, Vector3.zero, Quaternion.identity);
        InitiativeBlock blockScript = newBlock.GetComponent<InitiativeBlock>();

        blockScript.Init(unit,unit.tag);
        unit.GetComponent<Unit>().initiativeBlock = newBlock.transform;

    }

    public void RemoveInitiativeBlock(Unit unit)
    {
        unit.initiativeBlock.GetComponent<InitiativeBlock>().deconstruct();
    }
}
