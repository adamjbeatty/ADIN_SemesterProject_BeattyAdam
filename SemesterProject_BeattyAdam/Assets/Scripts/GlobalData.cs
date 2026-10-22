using UnityEngine;
using System.Collections.Generic;
using System;

public class GlobalData : MonoBehaviour
{
    public static GlobalData Instance { get; private set;}

    public List<Unit> playerUnits;
    public List<Equip> Inventory;
    public int currency;

    public InventoryUI invUI;
    public EquipUI equipUI;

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



    public Equip EquipToUnit(Equip item, String slot, Unit unit)
    {
        Equip replacement = unit.EquipItem(item, slot);
        if(replacement != null)
        {
            Inventory.Add(replacement);
        }
        Inventory.Remove(item);

        updateInv?.Invoke();
        return replacement;
    }
}
