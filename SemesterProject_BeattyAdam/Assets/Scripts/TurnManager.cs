using UnityEngine;

public class TurnManager : MonoBehaviour
{

    public Transform activeUnit = null;
    public Unit activeData = null;
    //determines if player has active control
    public bool playerTurn = true;
    //Determines if any friendly unit is currently taking their turn
    public bool turnActive = false;

    UnitController unitController;
    TileContainerScript mapManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        unitController = FindAnyObjectByType<UnitController>();
        mapManager = FindAnyObjectByType<TileContainerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        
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
        bool remainingUnits = false;
        foreach(Unit unit in unitController.friendlyUnits)
        {
            if(!unit.takenTurn)
            {
                remainingUnits = true;
            }
        }

        if(!remainingUnits)
        {
            resetTurns();
            print("Unit turns have been reset");
        }
    }

    public void beginTurn()
    {
        if(turnActive && unitController.CanMove)
        {
            endTurn();
        }
        else if(unitController.UnitSelected && playerTurn)
        {
            Transform unit = unitController.selectedUnit;
            Unit unitData = unit.GetComponent<Unit>();

            if(!unitData.takenTurn)
            {
                print("Starting turn for selected unit");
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
        else
        {
            print("Select a unit to start turn");
        }
    }

    void endTurn()
    {
        print("This units turn is now over");
        activeData.takenTurn = true;
        activeData.DeactivateArrow();
        activeUnit = null;
        activeData = null;
        turnActive = false;
        //playerTurn = false;
        mapManager.ResetNodes();
        CheckEndOfRound();

    }

    public void CheckPotential()
    {
        if(activeData.movementRemaining <= 0 && activeData.actionsRemaining <= 0)
        {
            endTurn();
        }
    }
}
