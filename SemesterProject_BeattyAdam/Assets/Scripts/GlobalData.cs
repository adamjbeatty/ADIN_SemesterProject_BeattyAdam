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

    [SerializeField] Material allyMat;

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


    public void HubSetup()
    {
        int i = 0;
        foreach(Unit unit in GetComponentsInChildren<Unit>())
        {
            CanvasScript.Instance.HubSetup();
            unit.inBattle = false;
            unit.canEdit = true;
            unit.Restart();
            unit.HideText();
            unit.DeactivateArrow();
            
            unit.transform.GetComponentInChildren<MeshRenderer>().material = allyMat;
            unit.transform.position = UnitAnchorInstance.Instance.transform.GetChild(i).position;
            unit.transform.eulerAngles = new Vector3(0, 180, 0);

            i += 1;
        }
    }

    public void CombatSetup()
    {
        CanvasScript.Instance.CombatSetup();
        foreach(Unit unit in GetComponentsInChildren<Unit>())
        {
            unit.inBattle = true;
            unit.HideHealth();
        }
    }
}
