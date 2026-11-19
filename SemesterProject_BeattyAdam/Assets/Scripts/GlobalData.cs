using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;

public class GlobalData : MonoBehaviour
{
    public static GlobalData Instance { get; private set;}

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

    }

    /*
        Ideal Inventory logic:

        First check if item can even go into slot, if yes precede as normal, if not halt action.

        Moving item from inventory slot to inventory slot -> swap the slots data and dont update Inv list
        Moving item from inventory to external slot    ->    Swap the data between both slots, remove the original item and add the returned item to inv list
        Moving item from external slot to inventory    ->    If empty slot, add item to that slot and add item to inv list. If full slot, check if items can go into external slot, if yes
                                                             swap slots, add new item and remove returned item from inv list, if no, add item to first slot and add item to inv list
        Moving item between external slots        ->         Swap slot data, inv list remains unchanged

        After exchanging slot data and updating inventory list, perform any nescesarry funtions such as checking for an empty end loot page or updating unit stats and model.
    */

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

    public (Equip replacement, bool succesful) EquipToSlot(Equip item, InventorySlot slot, Unit unit)
    {
        Equip replacement = null;
        bool succesful = false;

        switch (slot.slot)
        {
            case InventorySlot.Slot.Inventory:
                Inventory.Add(item);
                print($"adding: {item}");
                InventoryUI.Instance.UpdateSize();
                replacement = slot.item;
                if(slot.item != null)
                {
                    Inventory.Remove(replacement);
                    print($"removing: {replacement}");
                }
                slot.AddItem(item);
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
        SceneManager.LoadScene("Hub");
        CanvasScript.Instance.CloseAllDisplays(false);

        List<Vector3> anchors = new List<Vector3>()
        {
          new Vector3(-2f, 1.2f, -1.5f),  
          new Vector3(-.75f,1.2f,-2f),
          new Vector3(.75f,1.2f,-2),
          new Vector3(2f,1.2f,-1.5f)
        };
        int i = 0;
        foreach(Unit unit in GetComponentsInChildren<Unit>())
        {
            CanvasScript.Instance.HubSetup();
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
    }

    public void CombatSetup(string sceneName)
    {
        CanvasScript.Instance.CombatSetup();
        foreach(Unit unit in GetComponentsInChildren<Unit>())
        {
            unit.inBattle = true;
            unit.HideHealth();
        }

        SceneManager.LoadScene(sceneName);
    }
}
