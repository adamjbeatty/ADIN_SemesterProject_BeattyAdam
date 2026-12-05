using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;

public class GlobalData : MonoBehaviour
{
    public static GlobalData Instance { get; private set;}

    //Important boolean to tell scripts to allow the load function to handle initialization instead of auto generating objects.
    //EX: levels automatically generate enemy units and their loadouts but we dont want that to happen when loading a gamestate.
    public bool loading;
    public SaveData levelGenerationData;

    public List<Unit> playerUnits;
    public List<Equip> Inventory;
    public int currency;
    public int reward;

    public Camera currentCam;

    public InventoryUI invUI;
    public EquipUI equipUI;

    public Material allyMat;
    public Material selectedMat;
    public Material enemyMat;

    public List<Equip> shop;
    [SerializeField] List<Equip> allItems;
    [SerializeField] List<Equip> ShopItemPool;
    private Dictionary<int, Equip> itemIDDict;

    public static event Action updateInv;

    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        invUI = FindAnyObjectByType<InventoryUI>(FindObjectsInactive.Include);
        equipUI = FindAnyObjectByType<EquipUI>(FindObjectsInactive.Include);
    }

    void Start()
    {
        itemIDDict = new Dictionary<int, Equip>();

        foreach(Equip item in allItems)
        {
            itemIDDict.Add(item.itemID,item);
        }

        levelGenerationData = null;

        if(PlayerPrefs.HasKey("saveData"))
        {
            LoadGame();
        }
    }

    void Update()
    {
        if(UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(FindAnyObjectByType<CameraControl>().freeCam)
            {
                if(Time.timeScale != 0)
                {
                    CanvasScript.Instance.OpenPauseMenu();
                }
                else
                {
                    CanvasScript.Instance.ClosePauseMenu();
                }
            }
        }
    }


    public void ResetGame()
    {
        CanvasScript.Instance.ClosePauseMenu();
        foreach(GameObject obj in FindObjectsByType<GameObject>(FindObjectsInactive.Include))
        {
            Destroy(obj);
        }
        //PlayerPrefs.DeleteAll();
        //PlayerPrefs.Save();
        LoadingScreenScript.Instance.LoadScene("MainMenu");
    }

    public void SaveGame()
    {
        SaveData newSave = new SaveData();

        List<int> inventoryIDs = new List<int>();

        foreach(Equip item in Inventory)
        {
            inventoryIDs.Add(item.itemID);
        }

        newSave.inventory = inventoryIDs;
        newSave.scene = SceneManager.GetActiveScene().name;
        newSave.money = currency;
        //vvv Unused Currently vvv
        newSave.currentStage = 0;

        newSave.enemyCount = 0;
        newSave.enemyGear = new OuterGearWrapper();
        newSave.enemyGear.units = new List<InnerGearWrapper>();
        newSave.enemyPositions = new List<Vector2Int>();
        newSave.enemyTemplates = new List<int>();
        newSave.enemyInitiatives = new List<int>();

        newSave.playerCount = 0;
        newSave.playerGear = new OuterGearWrapper();
        newSave.playerGear.units = new List<InnerGearWrapper>();
        newSave.playerPositions = new List<Vector2Int>();
        newSave.playerTemplates = new List<int>();
        newSave.playerInitiatives = new List<int>();

        //Check if game is currently in a combat scene
        if(newSave.scene != "Hub")
        {
            foreach(Unit enemy in FindAnyObjectByType<UnitController>().enemyUnits)
            {
                newSave.enemyCount += 1;

                InnerGearWrapper savedGear = new InnerGearWrapper();
                savedGear.items = new List<int>() {-1,-1,-1,-1,-1,-1};

                if(enemy.Armor != null)
                {
                    savedGear.items[0] = enemy.Armor.itemID;
                }
                if(enemy.LHand != null)
                {
                    savedGear.items[1] = enemy.LHand.itemID;
                }
                if(enemy.RHand != null)
                {
                    savedGear.items[2] = enemy.RHand.itemID;
                }
                if(enemy.Accessory1 != null)
                {
                    savedGear.items[3] = enemy.Accessory1.itemID;
                }
                if(enemy.Accessory2 != null)
                {
                    savedGear.items[4] = enemy.Accessory2.itemID;
                }
                if(enemy.Accessory3 != null)
                {
                    savedGear.items[5] = enemy.Accessory3.itemID;
                }

                newSave.enemyGear.units.Add(savedGear);
                newSave.enemyPositions.Add(enemy.pos);
                newSave.enemyTemplates.Add(enemy.template.templateID);
                newSave.enemyInitiatives.Add(enemy.initiative);
            }
        }

        foreach(Unit player in playerUnits)
        {
            newSave.playerCount += 1;

            InnerGearWrapper savedGear = new InnerGearWrapper();
            savedGear.items = new List<int>() {-1,-1,-1,-1,-1,-1};

            if(player.Armor != null)
            {
                savedGear.items[0] = player.Armor.itemID;
            }
            if(player.LHand != null)
            {
                savedGear.items[1] = player.LHand.itemID;
            }
            if(player.RHand != null)
            {
                savedGear.items[2] = player.RHand.itemID;
            }
            if(player.Accessory1 != null)
            {
                savedGear.items[3] = player.Accessory1.itemID;
            }
            if(player.Accessory2 != null)
            {
                savedGear.items[4] = player.Accessory2.itemID;
            }
            if(player.Accessory3 != null)
            {
                savedGear.items[5] = player.Accessory3.itemID;
            }

            newSave.playerGear.units.Add(savedGear);
            newSave.playerPositions.Add(player.pos);
            newSave.playerTemplates.Add(player.template.templateID);
            newSave.playerInitiatives.Add(player.initiative);
        }


        string json = JsonUtility.ToJson(newSave);
        PlayerPrefs.SetString("saveData", json);
        PlayerPrefs.Save();

        string value = PlayerPrefs.GetString("saveData");
    }

    public void LoadGame()
    {
        CanvasScript.Instance.CloseAllDisplays(false);
        

        SaveData loadedData;

        if(PlayerPrefs.HasKey("saveData"))
        {
            loadedData = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString("saveData"));
            loading = true;
        }
        else
        {
            return;
        }

        //print(PlayerPrefs.GetString("saveData"));

        LoadingScreenScript.Instance.LoadScene("Hub");

        for (int i = 0; i < 4; i++)
        {
            //print(i);
            Unit curUnit = playerUnits[i];
            curUnit.gameObject.SetActive(false);

            if(loadedData.playerCount > i)
            {
                curUnit.gameObject.SetActive(true);
                curUnit.GetComponentInChildren<SkinnedMeshRenderer>().material = allyMat;

                int j = 0;
                //print(loadedData.playerGear.units[i].items);
                foreach(int itemID in loadedData.playerGear.units[i].items)
                {
                    Equip toEquip = null;
                    if(itemID != -1)
                    {
                        toEquip = IDtoItem(itemID);
                    }

                    switch(j)
                    {
                        case 0:
                            //print("Check Armor");
                            curUnit.EquipItem(toEquip,"Armor",false);
                            break;
                        case 1:
                            //print("Check LHand");
                            curUnit.EquipItem(toEquip,"LHand",false);
                            break;
                        case 2:
                            //print("Check RHand");
                            curUnit.EquipItem(toEquip,"RHand",false);
                            break;
                        case 3:
                            //print("Check Accessory1");
                            curUnit.EquipItem(toEquip,"Accessory1",false);
                            break;
                        case 4:
                            //print("Check Accessory2");
                            curUnit.EquipItem(toEquip,"Accessory2",false);
                            break;
                        case 5:
                            //print("Check Accessory3");
                            curUnit.EquipItem(toEquip,"Accessory3",false);
                            break;
                    }

                    j += 1;
                }
            }
        }

        List<Equip> newInv = new List<Equip>();

        foreach(int itemID in loadedData.inventory)
        {
            newInv.Add(IDtoItem(itemID));
        }
        Inventory = newInv;

        currency = loadedData.money;


        if(loadedData.scene != "Hub")
        {
            CanvasScript.Instance.CombatSetup();
            levelGenerationData = loadedData;
            LoadingScreenScript.Instance.LoadScene(loadedData.scene);
            /*
            UnitController unitController = FindAnyObjectByType<UnitController>();
            TurnManager turnManager = FindAnyObjectByType<TurnManager>();
            TileContainerScript mapManager = FindAnyObjectByType<TileContainerScript>();

            unitController.skipAutoGeneration = true;
            mapManager.createGrid();

            int i = 0;
            foreach(Unit player in playerUnits)
            {
                player.transform.position = mapManager.GetWorldPositionFromPos(loadedData.playerPositions[i]);
                unitController.friendlyUnits.Add(player);
                player.initiative = loadedData.playerInitiatives[i];
                player.Restart();
                player.HideText();

                i += 1;
            }
            for(i = 0;i < loadedData.enemyCount; i++)
            {
                unitController.SpawnEnemy(unitController.basicEnemy, loadedData.enemyPositions[i], loadedData.enemyGear.units[i].items, loadedData.enemyInitiatives[i]);
            }

            
            turnManager.PopulateTurnOrder(unitController.friendlyUnits,unitController.enemyUnits);
            turnManager.BeginCombat();
            */
        }


        
        loading = false;
    }

    public void CloseGame()
    {
        if(SceneManager.GetActiveScene().name == "Hub")
        {
            SaveGame();
        }

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }



    public Equip IDtoItem(int ID)
    {
        //print(itemIDDict);
        if(itemIDDict.ContainsKey(ID))
        {
            //print(itemIDDict[ID]);
            return itemIDDict[ID];    
        }
        print("failed to return");
        return null;
    }


    public Equip EquipToUnit(Equip item, String slot, Unit unit)
    {
        Equip replacement = unit.EquipItem(item, slot, true);
        if(replacement != null)
        {
            //Inventory.Add(replacement);
        }
        //Inventory.Remove(item);
        //print($"removing: {item}");

        updateInv?.Invoke();
        InventoryUI.Instance.UpdateSize();
        return replacement;
    }

    public (Equip replacement, bool succesful) EquipToSlot(Equip item, InventorySlot slot, float valueMult, Unit unit = null)
    {
        Equip replacement = null;
        bool succesful = false;

        switch (slot.slot)
        {
            case InventorySlot.Slot.Inventory:
                Inventory.Add(item);
                InventoryUI.Instance.UpdateSize();
                replacement = slot.item;
                if(slot.item != null)
                {
                    Inventory.Remove(replacement);
                    print($"removing: {replacement}");
                }
                slot.AddItem(item, valueMult);
                succesful = true;
                break;
            case InventorySlot.Slot.Shop:
                ShopUI.Instance.AddSoldItem(item, valueMult);
                GlobalData.Instance.currency += (int)(item.cost * valueMult);
                succesful = true;
                break;
            case InventorySlot.Slot.Armor:
                if(item.slot == Equip.Slot.Armor)
                {
                    replacement = EquipToUnit(item, "Armor", unit);
                    succesful = true;
                }
                break;
            case InventorySlot.Slot.LHand:
            case InventorySlot.Slot.RHand:
                if(item.slot == Equip.Slot.Held)
                {
                    if(slot.slot == InventorySlot.Slot.LHand)
                    {
                        replacement = EquipToUnit(item, "LHand", unit);
                    }
                    else
                    {
                        replacement = EquipToUnit(item, "RHand", unit);
                    }
                    succesful = true;
                }
                break;
            case InventorySlot.Slot.Accessory1:
            case InventorySlot.Slot.Accessory2:
            case InventorySlot.Slot.Accessory3:
                if(item.slot == Equip.Slot.Accessory)
                {
                    if(slot.slot == InventorySlot.Slot.Accessory1)
                    {
                        replacement = EquipToUnit(item, "Accessory1", unit);
                    }
                    else if(slot.slot == InventorySlot.Slot.Accessory2)
                    {
                        replacement = EquipToUnit(item, "Accessory2", unit);
                    }
                    else
                    {
                        replacement = EquipToUnit(item, "Accessory3", unit);
                    }
                    succesful = true;
                }
                break;
        }

        return (replacement,succesful);
    }


    public void HubSetup()
    {
        LoadingScreenScript.Instance.LoadScene("Hub");
        CanvasScript.Instance.CloseAllDisplays(false);

        List<Vector3> anchors = new List<Vector3>()
        {
          new Vector3(-2f, 1.5f, -1.5f),  
          new Vector3(-.75f,1.5f,-2f),
          new Vector3(.75f,1.5f,-2),
          new Vector3(2f,1.5f,-1.5f)
        };
        int i = 0;
        foreach(Unit unit in GetComponentsInChildren<Unit>(includeInactive: true))
        {
            if(!unit.gameObject.activeSelf)
            {
                unit.gameObject.SetActive(true);
                unit.EquipItem(null,"LHand",false);
                unit.EquipItem(null,"RHand",false);
                unit.EquipItem(null,"Armor",false);
                unit.EquipItem(null,"Accessory1",false);
                unit.EquipItem(null,"Accessory1",false);
                unit.EquipItem(null,"Accessory1",false);
            }
            unit.inBattle = false;
            unit.canEdit = true;
            unit.Restart();
            unit.HideText();
            unit.DeactivateArrow();
            
            unit.transform.GetComponentInChildren<SkinnedMeshRenderer>().material = allyMat;
            unit.transform.position = anchors[i];
            unit.transform.eulerAngles = new Vector3(0, 180, 0);

            i += 1;
        }

        CanvasScript.Instance.HubSetup();
        ShopUI.Instance.items = ShopPool(10);
    }

    public void CombatSetup(string sceneName)
    {
        CanvasScript.Instance.CombatSetup();
        foreach(Unit unit in GetComponentsInChildren<Unit>())
        {
            unit.inBattle = true;
            unit.HideHealth();
        }

        LoadingScreenScript.Instance.LoadScene(sceneName);
    }

    public List<Equip> ShopPool(int size)
    {
        List<Equip> returnList = new List<Equip>();

        int totalWeight = 0;

        foreach(Equip item in ShopItemPool)
        {
            totalWeight += item.shopWeight;
        }

        print($"Total Weight: {totalWeight}");

        for(int i = 0; i < size; i++)
        {
            int rand = UnityEngine.Random.Range(1,totalWeight + 1);

            print($"Random Weight: {rand}");

            foreach(Equip item in ShopItemPool)
            {
                print(rand);
                if (rand <= item.shopWeight)
                {
                    returnList.Add(item);
                    print(item.name);
                    break;
                }
                rand -= item.shopWeight;
            }
        }

        /*
        for(int i = 0; i < size; i++)
        {
            returnList.Add(ShopItemPool[UnityEngine.Random.Range(0,ShopItemPool.Count)]);
        }
        */

        return returnList;
    }
}
