using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public String scene;
    
    public int playerCount;
    public List<int> playerTemplates;
    public OuterGearWrapper playerGear;
    public List<Vector2Int> playerPositions;
    public List<int> playerInitiatives;

    public int enemyCount;
    public List<int> enemyTemplates;
    public OuterGearWrapper enemyGear;
    public List<Vector2Int> enemyPositions;
    public List<int> enemyInitiatives;

    public List<int> inventory;
    public int money;
    public int currentStage;
}



[Serializable]
public class InnerGearWrapper
{
    public List<int> items;
}
[Serializable]
public class OuterGearWrapper
{
    public List<InnerGearWrapper> units;
}