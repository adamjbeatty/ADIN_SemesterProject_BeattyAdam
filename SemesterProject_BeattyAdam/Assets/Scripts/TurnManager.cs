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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        unitController = FindAnyObjectByType<UnitController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void resetTurns()
    {
        foreach(Transform unit in unitController.friendlyUnits)
        {
            Unit unitData = unit.GetComponent<Unit>();
            unitData.movementRemaining = unitData.Speed;
            unitData.takenTurn = false;
        }
        foreach(Transform enemy in unitController.enemyUnits)
        {
            Enemy unitData = enemy.GetComponent<Enemy>();
            unitData.movementRemaining = unitData.Speed;
            unitData.takenTurn = false;
        }
    }

    public void beginTurn()
    {
        print("step 1");
        if(unitController.UnitSelected && playerTurn)
        {
            print("step 2");
            Transform unit = unitController.selectedUnit;
            Unit unitData = unit.GetComponent<Unit>();

            if(!unitData.takenTurn)
            {
                print("Starting turn for selected unit");
                turnActive = true;
                activeUnit = unit;
                activeData = unitData;
            }
        }
    }

    void endTurn()
    {
        

        activeUnit = null;
        activeData = null;
        //playerTurn = false;
    }

    void CheckPotential(Transform unit)
    {
        Unit unitData = unit.GetComponent<Unit>();

        if(unitData.movementRemaining <= 0 && unitData.actionsRemaining <= 0)
        {
            endTurn();
        }
    }
}
