using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LoudoutSelector : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI nameText;

    [SerializeField] Transform slotContainer;
    [SerializeField] List<StartingLoudout> loadouts;
    public List<Equip> items;
    public StartingLoudout loadout;
    private List<InventorySlot> slots = new List<InventorySlot>();

    void Start()
    {
        loadout = loadouts[Random.Range(0,loadouts.Count)];
        items = loadout.items;

        foreach(InventorySlot slot in slotContainer.GetComponentsInChildren<InventorySlot>())
        {
            slots.Add(slot);
        }

        nameText.text = loadout.name;
    }

    void PopulateSlots()
    {
        int i = 0;
        foreach(Equip item in items)
        {
            slots[i].AddItem(item,0.25f);
        }
    }

    public void OnClick()
    {
        
    }
}
