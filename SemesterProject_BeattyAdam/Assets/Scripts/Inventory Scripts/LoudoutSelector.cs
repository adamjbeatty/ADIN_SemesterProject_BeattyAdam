using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class LoadoutSelector : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI nameText;

    [SerializeField] Transform slotContainer;
    [SerializeField] List<StartingLoudout> loadoutsField;
    public static List<StartingLoudout> loadouts;
    public List<Equip> items;
    public StartingLoudout loadout;
    private List<InventorySlot> slots = new List<InventorySlot>();

    [SerializeField] GameObject slotObject;

    void Awake()
    {
        loadouts = loadoutsField;
    }
    void Start()
    {
        
    }

    public void SetLoadout()
    {
        loadout = loadouts[Random.Range(0,loadouts.Count)];
        loadouts.Remove(loadout);
        items = loadout.items;

        foreach(Equip item in items)
        {
            InventorySlot slot = Instantiate(slotObject).GetComponent<InventorySlot>();
            slot.transform.SetParent(slotContainer, false);
            slot.AddItem(item, 0.25f);
            slot.slot = InventorySlot.Slot.Display;
        }

        nameText.text = loadout.name;
    }

    public void OnClick()
    {
        foreach(Equip item in items)
        {
            GlobalData.Instance.Inventory.Add(item);
        }
        CanvasScript.Instance.EndLoadoatSelection();
    }
}
