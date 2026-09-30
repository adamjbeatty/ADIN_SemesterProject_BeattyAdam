using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{

    private Transform unit;
    private Unit unitData;
    private TileContainerScript mapManager;
    private UnitController unitController;
    private TurnManager turnManager;

    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
        unitController = FindAnyObjectByType<UnitController>();
        turnManager = FindAnyObjectByType<TurnManager>();
    }


    //This function works by finding multiple important values to use in a chance based decision making algorithm to determine what an enemy will do with it's turn

    //The following are the different turn actions an enemy can take:
    /*
        - Charge             | Enemy spends entire turn and actions on approaching a position where it can attack a unit: Used enemy wants to perform an attack but is out of range of any units for this turn
        - Flee               | Enemy spends entire turn running to the safest spot it can find : Rarely used when an enemy is very low hp
        - Retreat and shoot  | Enemy moves to a safer spot within range of a unit and fires at them : Used when ranged weight is high enough and enemy dislikes it's current position
        - Shoot              | Enemy stays in spot or reajusts to see a target and fires at units : Used when ranged weight is high enough and enemy likes it's current position
        - Retreat and melee  | Enemy attacks a close by unit and then backs away : Used when melee weight is high enough and enemy dislikes it's current position
        - Melee              | Enemy attacks a unit within range : Used when melee weight is high enough and enemy likes it's current position
    */
    public void TakeTurn(Transform chosenUnit)
    {
        unit = chosenUnit;
        unitData = unit.GetComponent<Unit>();

        //Determines the enemy unit's priority for each target
        Dictionary<Unit, int> targetPrioDict = new Dictionary<Unit, int>();

        foreach(Unit friendly in unitController.friendlyUnits)
        {
            float tempDist = Vector2Int.Distance(friendly.pos, unitData.pos);
            
            targetPrioDict.Add(friendly, (int)(200 - (friendly.Health + (tempDist * 30))));
        }

        //The enemies chosen target
        Unit target = null;

        while(target == null)
        {
            
        }
    }
}
