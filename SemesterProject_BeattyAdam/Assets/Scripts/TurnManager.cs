using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Collections;

public class TurnManager : MonoBehaviour
{

    public Transform activeUnit = null;
    public Unit activeData = null;
    //determines if player has active control
    public bool playerTurn = true;
    //Determines if any friendly unit is currently taking their turn
    public bool turnActive = false;
    public List<Unit> turnOrder = new List<Unit>();
    private int turnIncrement = 0;

    UnitController unitController;
    TileContainerScript mapManager;
    CanvasScript canvas;
    EnemyAI enemyAI;

    void Awake()
    {
        unitController = FindAnyObjectByType<UnitController>();
        mapManager = FindAnyObjectByType<TileContainerScript>();
        canvas = FindAnyObjectByType<CanvasScript>();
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

        foreach(Unit unit in turnOrder)
        {
            print(unit.transform.tag);
        }
    }

    public void BeginCombat()
    {
        turnIncrement = 0;
        if(turnOrder[0].transform.CompareTag("Unit"))
        {
            playerTurn = true;
            canvas.SetTurnText("Player Turn");
            canvas.SetDirectionText("Perform an action with a unit to begin it's turn");
            canvas.BlockTurnButton();
        }
        else
        {
            playerTurn = false;
            canvas.BlockAllButtons();
            canvas.BlockTurnButton();
            StartCoroutine(BeginEnemyTurn(turnOrder[turnIncrement]));
        }
    }

    void resetTurns()
    {
        foreach(Unit unit in unitController.friendlyUnits)
        {
            unit.movementRemaining = unit.Speed;
            unit.actionsRemaining = 2;
            unit.takenTurn = false;
        }
        foreach(Unit enemy in unitController.enemyUnits)
        {
            enemy.movementRemaining = enemy.Speed;
            enemy.actionsRemaining = 2;
            enemy.takenTurn = false;
        }
    }

    void CheckEndOfRound()
    {
        if(turnIncrement > turnOrder.Count - 1)
        {
            turnIncrement = 0;
            resetTurns();
            print("Top of Initiative!");
        }
    }

    public void beginPlayerTurn()
    {
        canvas.SetDirectionText("Use all actions or click 'end turn'");
        canvas.UnblockTurnButton();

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
                print("This unit has already taken it's turn");
            }
        }
    }

    public IEnumerator BeginEnemyTurn(Unit enemy)
    {
        canvas.BlockAllButtons();
        canvas.SetTurnText("Enemy Turn");
        canvas.SetDirectionText("Wait for enemy turn to finish");

        yield return new WaitForSeconds(3);
        enemyAI.TakeTurn(enemy.transform);
    }

    public void endTurn()
    {
        canvas.BlockAllButtons();
        canvas.BlockTurnButton();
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
            mapManager.ResetNodes();
            CheckEndOfRound();

            /*
            if(turnOrder[turnIncrement].transform.CompareTag("Enemy"))
            {
                playerTurn = false;
                StartCoroutine(BeginEnemyTurn(turnOrder[turnIncrement]));
            }
            else
            {
                canvas.SetDirectionText("Perform an action with a unit to begin it's turn");
            }
            */
        }
        else
        {
            mapManager.ResetNodes();
            CheckEndOfRound();

            /*
            if(turnOrder[turnIncrement].transform.CompareTag("Unit"))
            {
                playerTurn = true;
                canvas.SetTurnText("Player Turn");
                canvas.SetDirectionText("Perform an action with a unit to begin it's turn");
            }
            else
            {
                StartCoroutine(BeginEnemyTurn(turnOrder[turnIncrement]));
            }
            */
        }

        if(turnOrder[turnIncrement].transform.CompareTag("Unit"))
        {
            playerTurn = true;
            canvas.SetTurnText("Player Turn");
            canvas.SetDirectionText("Perform an action with a unit to begin it's turn");

            if(unitController.selectedUnit != null)
            {
                if(!unitController.selectedUnit.GetComponent<Unit>().takenTurn)
                {
                    canvas.UnblockAllButtons();
                }
            }
        }
        else
        {
            playerTurn = false;
            StartCoroutine(BeginEnemyTurn(turnOrder[turnIncrement]));
        }
    }

    public void CheckPotential(Unit checkedUnit)
    {
        if(checkedUnit.movementRemaining <= 0 && checkedUnit.actionsRemaining <= 0)
        {
            endTurn();
        }
    }

    public void RemoveFromOrder(Unit deletedUnit)
    {
        if(turnIncrement >= turnOrder.IndexOf(deletedUnit))
        {
            turnIncrement -= 1;
        }
        turnOrder.Remove(deletedUnit);
    }
}
