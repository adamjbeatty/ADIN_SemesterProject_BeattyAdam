using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class ShopUI : MonoBehaviour
{


    public static ShopUI Instance;

    private GlobalData globalData;
    private CanvasScript canvas;
    private List<InventorySlot> slots = new List<InventorySlot>();
    public List<Equip> items = new List<Equip>();

    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI priceText;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        print("Instanced");

    }
    void Start()
    {
        globalData = GlobalData.Instance;
        canvas = CanvasScript.Instance;

        foreach(InventorySlot slot in GetComponentsInChildren<InventorySlot>())
        {
            slots.Add(slot);
        }

        canvas.CloseShopDisplay();
        PopulateSlots(GlobalData.Instance.ShopPool(10));
    }

    public void PopulateSlots(List<Equip> shopList)
    {
        print("Check");
        items = shopList;
        ClearSlots();
        PopulateSlots();
    }

    public void PopulateSlots()
    {
        ClearSlots();
        if(items != null && items.Count != 0)
        {
            int i = 0;
            foreach(Equip item in items)
            {
                if(slots.Count > i)
                {
                    slots[i].AddItem(item);
                }
                i += 1;
            }
        }
    }

    public void AddSoldItem(Equip item, float valueMult)
    {
        InventorySlot slotToFill = null;
        foreach(InventorySlot slot in GetComponentsInChildren<InventorySlot>())
        {
            if(slot.item == null)
            {
                slotToFill = slot;
                break;
            }
        }

        if(slotToFill != null)
        {
            slotToFill.AddItem(item, valueMult);
        }
    }

    public void ClearSlots()
    {
        foreach(InventorySlot slot in slots)
        {
            slot.ClearSlot();
        }
    }

    public void SetText(Equip item)
    {
        nameText.text = item.name;
        priceText.text = item.cost.ToString();
    }
}
