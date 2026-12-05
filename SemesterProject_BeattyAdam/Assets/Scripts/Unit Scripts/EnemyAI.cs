using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;
using System.Collections;
using System.IO;

public class EnemyAI : MonoBehaviour
{

    private Transform unit;
    private Unit unitData;
    private TileContainerScript mapManager;
    private UnitController unitController;
    private TurnManager turnManager;
    private Pathfinding pathFinder;
    

    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
        unitController = FindAnyObjectByType<UnitController>();
        turnManager = FindAnyObjectByType<TurnManager>();
        pathFinder = FindAnyObjectByType<Pathfinding>();
    }


    //This function works by finding multiple important values to use in a chance based decision making algorithm to determine what an enemy will do with it's turn

    //The following are the different turn actions an enemy can take:
  
    public void TakeTurn(Transform chosenUnit)
    {
        StartCoroutine(TakeTurnCo(chosenUnit));
    }
    public IEnumerator TakeTurnCo(Transform chosenUnit)
    {
        unit = chosenUnit;
        unitData = unit.GetComponent<Unit>();

        unitData.movementRemaining = unitData.speed;

        //Determine whether the unit prefers melee or ranged combat
        int meleeWeight = (int)(unitData.ShortAttackRange * 5) + unitData.ShortAttackDamage;
        int rangeWeight = (int)(unitData.LongAttackRange) + unitData.ShortAttackDamage;
        bool preferMelee = false;

        if(rangeWeight < meleeWeight)
        {
            preferMelee = true;
        }


        pathFinder.BFS(unitData.pos,unitData.movementRemaining,false);

        int highestTileValue = -10;
        bool willMelee = false;
        Vector2Int highestValueTile = unitData.pos;

        //Iterates through each tile the unit can move to to find which one is the best to move to

        print(pathFinder.GetReachedTiles().Keys.Count);
        foreach (Vector2Int pos in pathFinder.GetReachedTiles().Keys)
        {
            print(mapManager.AllTiles[pos].walkable);
            if(mapManager.AllTiles[pos].walkable)
            {
                int tempTileValue = 0;
                int highestAttackValue = 0;
                
                foreach (Unit friendly in unitController.friendlyUnits)
                {
                    print(friendly);

                    //Iterates through all posible attacks from tile to determine which is the best for the unit to make.

                    int tempMAttackValue = 0;
                    int tempRAttackValue = 0;
                    if(unitController.CheckLOS(pos, friendly.pos))
                    {
                        tempTileValue -= 1;
                        float distance = Vector2Int.Distance(pos, friendly.pos);

                        if(distance <= unitData.ShortAttackRange)
                        {
                            tempMAttackValue = unitData.ShortAttackDamage + (int)distance;
                            if(preferMelee)
                            {
                                tempMAttackValue *= 2;
                            }
                            if(friendly.health <= (friendly.startingHealth / 2))
                            {
                                tempMAttackValue += 5;
                            }

                            if(tempMAttackValue > highestAttackValue)
                            {
                                highestAttackValue = tempMAttackValue;
                            }
                            if(tempMAttackValue + tempTileValue > highestTileValue)
                            {
                                willMelee = true;
                            }

                        }
                        if (distance <= unitData.LongAttackRange)
                        {
                            tempRAttackValue = unitData.LongAttackDamage + (int)distance;
                            if(!preferMelee)
                            {
                                tempRAttackValue *= 2;
                            }
                            if(friendly.health <= (friendly.startingHealth / 2))
                            {
                                tempRAttackValue += 5;
                            }

                            if(tempRAttackValue > highestAttackValue)
                            {
                                highestAttackValue = tempRAttackValue;
                            }
                            if(tempRAttackValue + tempTileValue > highestTileValue)
                            {
                                willMelee = false;
                            }
                        }
                        print($"Can see target, attack value is {highestAttackValue}");
                    }
                }

                if(highestTileValue < (tempTileValue + highestAttackValue))
                {
                    highestTileValue = tempTileValue + highestAttackValue;
                    highestValueTile = pos;
                }
            }
        }
        print(highestTileValue);

        //Move unit to new position
        if(highestTileValue > 0)
        {
            unitController.moveDone = false;

            Vector2Int targetPos = highestValueTile;
            Vector2Int startPos = unitData.pos;
            if(startPos != targetPos)
            {
                mapManager.UnblockNode(startPos);
                pathFinder.SetNewDestination(startPos, targetPos);
                unitController.RecalculatePath(true, unit);

                yield return new WaitUntil(() => unitController.moveDone);
            }
        }

        
        //Can only be true if enemy can attack a unit on it's turn, if false will move towards units (or just do nothing for now)
        //If true it will choose a target withing range based on possible damage and distance, plus a bit of a random modifier
        if(highestTileValue > 0)
        {
            Unit bestTarget = null;
            int mostValuableTarget = 0;
            foreach(Unit friendly in unitController.friendlyUnits)
            {
                int targetValue = 0;
                float distance = Vector2Int.Distance(unitData.pos, friendly.pos);

                if(willMelee)
                {
                    if(distance <= unitData.ShortAttackRange && unitController.CheckLOS(unitData.pos, friendly.pos))
                    {
                        targetValue = unitData.ShortAttackDamage + (int)distance + Random.Range(0,5);
                        if(friendly.health <= (friendly.startingHealth / 2))
                        {
                            targetValue += 3;
                        }
                    }
                }
                else
                {
                    if(distance <= unitData.LongAttackRange && unitController.CheckLOS(unitData.pos, friendly.pos))
                    {
                        targetValue = unitData.LongAttackDamage + (int)distance + Random.Range(0,5);
                        if(friendly.health <= (friendly.startingHealth / 2))
                        {
                            targetValue += 3;
                        }
                    }
                }

                if(targetValue > mostValuableTarget)
                {
                    bestTarget = friendly;
                    mostValuableTarget = targetValue;
                }
            }
            print(bestTarget);
            if(willMelee)
            {
                unitController.Attack(unitData, bestTarget, unitData.ShortAttackRange, unitData.ShortAttackDamage,"Melee");
            }
            else
            {
                unitController.Attack(unitData, bestTarget, unitData.LongAttackRange, unitData.LongAttackDamage,"Ranged");
            }
        }
        else
        {
            print("No targets within range");
            pathFinder.BFS(unitData.pos,50,false,"Unit");
            List<Vector2Int> reached = pathFinder.GetReachedTiles().Keys.ToList();

            if(mapManager.whatsOnNode(reached[reached.Count - 1]) == "Unit")
            {
                unitController.moveDone = false;

                Vector2Int targetPos = reached[reached.Count - 1];
                Vector2Int startPos = unitData.pos;
                if(startPos != targetPos)
                {
                    mapManager.UnblockNode(startPos);
                    pathFinder.SetNewDestination(startPos, targetPos);
                    unitController.RecalculatePath(true, unit, unitData.speed);

                    yield return new WaitUntil(() => unitController.moveDone);
                }
            }
        }
        turnManager.endTurn();
    }
}