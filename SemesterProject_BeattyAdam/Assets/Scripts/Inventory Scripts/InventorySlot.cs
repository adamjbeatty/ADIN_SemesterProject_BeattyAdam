using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Unity.Mathematics;
using TMPro;
using UnityEngine.SceneManagement;

public class InventorySlot : MonoBehaviour, IDragHandler, IEndDragHandler, IBeginDragHandler
{
    public Image icon;
    public Equip item;
    public Unit unit;
    public Slot slot;
    public Type type;

    public float valueMultiplier;

    public GameObject draggable;
    public TextMeshProUGUI priceTag;
    private Image draggableSprite;
    private Vector2 offset;
    private bool succesfulDrag;

    public Equip testItem;
    

    public MenuScript menu;
    public StatsUI stats;

    void Start()
    {
        menu = FindAnyObjectByType<MenuScript>(FindObjectsInactive.Include);
        stats = FindAnyObjectByType<StatsUI>(FindObjectsInactive.Include);
    }

    public void OnBeginDrag(PointerEventData pointerEvent)
    {
        if((unit != null || item != null) && (slot != Slot.Shop || GlobalData.Instance.currency >= GetValue()) && (slot != Slot.Display) && (EquipUI.Instance.selectedUnit.canEdit || SceneManager.GetActiveScene() == SceneManager.GetSceneByName("Hub") || CanvasScript.Instance.finalInventory))
        {
            succesfulDrag = true;

            stats.DisplayData(item);
            icon.enabled = false;
            initializeDragObject();
            offset = new Vector2(icon.rectTransform.position.x, icon.rectTransform.position.y) - Mouse.current.position.ReadValue();
            menu.CloseMenu();
        }
        else
        {
            succesfulDrag = false;
        }
    }
    public void OnDrag(PointerEventData pointerEvent)
    {
        if(succesfulDrag)
        {
            draggableSprite.rectTransform.position = Mouse.current.position.ReadValue() + offset;
        }
    }
    public void OnEndDrag(PointerEventData pointerEvent)
    {
        if(succesfulDrag)
        {
            icon.enabled = true;
            menu.CloseMenu();

            Vector2 point = RectTransformUtility.WorldToScreenPoint(Camera.current, draggableSprite.gameObject.GetComponent<RectTransform>().TransformPoint(draggableSprite.gameObject.GetComponent<RectTransform>().rect.center));
            Destroy(draggableSprite.gameObject);
            foreach(InventorySlot iSlot in FindObjectsByType<InventorySlot>())
            {
                if(RectTransformUtility.RectangleContainsScreenPoint(iSlot.gameObject.GetComponent<RectTransform>(), point, Camera.current))
                {
                    if((slot == Slot.Shop || slot == Slot.Retrieval) && slot == iSlot.slot)
                    {
                        return;
                    }
                    else if((slot == Slot.RHand && iSlot.slot == Slot.LHand) || (slot == Slot.LHand && iSlot.slot == Slot.RHand))
                    {
                        Equip tempItem = item;
                        float tempMult = valueMultiplier;
                        AddItem(iSlot.item, iSlot.valueMultiplier);
                        iSlot.AddItem(tempItem, tempMult);
                        return;
                    }

                    (Equip, bool) returnData;

                    if(EquipUI.Instance.selectedUnit != null)
                    {
                        returnData = GlobalData.Instance.EquipToSlot(item, iSlot, valueMultiplier, EquipUI.Instance.selectedUnit);
                    }
                    else
                    {
                        returnData = GlobalData.Instance.EquipToSlot(item, iSlot, valueMultiplier);
                    }
                    
                    if(returnData.Item2)
                    {
                        switch(slot)
                        {
                            case Slot.Inventory:
                                GlobalData.Instance.Inventory.Remove(item);
                                if(returnData.Item1 != null)
                                {
                                    GlobalData.Instance.Inventory.Add(returnData.Item1);
                                }
                                AddItem(returnData.Item1, 0.25f);
                                break;
                            case Slot.Shop:
                                ShopUI.Instance.items.Remove(item);
                                GlobalData.Instance.currency -= GetValue();
                                if(returnData.Item1 != null)
                                {
                                    GlobalData.Instance.Inventory.Add(returnData.Item1);
                                    InventoryUI.Instance.FirstOpenSlot().AddItem(returnData.Item1);
                                }
                                ClearSlot();
                                break;
                            case Slot.Armor:
                                if(returnData.Item1 != null)
                                {
                                    if(returnData.Item1.slot == Equip.Slot.Armor)
                                    {
                                        EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "Armor", true);
                                        AddItem(returnData.Item1,.25f);
                                    }
                                    else
                                    {
                                        GlobalData.Instance.Inventory.Add(returnData.Item1);
                                        InventoryUI.Instance.FirstOpenSlot().AddItem(returnData.Item1);
                                    }
                                }
                                else
                                {
                                    EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "Armor", true);
                                    AddItem(returnData.Item1,.25f);
                                }
                                break;
                            case Slot.LHand:
                                if(returnData.Item1 != null)
                                {
                                    if(returnData.Item1.slot == Equip.Slot.Held)
                                    {
                                        EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "LHand", true);
                                        AddItem(returnData.Item1,.25f);
                                    }
                                    else
                                    {
                                        GlobalData.Instance.Inventory.Add(returnData.Item1);
                                        InventoryUI.Instance.FirstOpenSlot().AddItem(returnData.Item1);
                                    }
                                }
                                else
                                {
                                    EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "LHand", true);
                                    AddItem(returnData.Item1,.25f);
                                }
                                break;
                            case Slot.RHand:
                                if(returnData.Item1 != null)
                                {
                                    if(returnData.Item1.slot == Equip.Slot.Held)
                                    {
                                        EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "RHand", true);
                                        AddItem(returnData.Item1,.25f);
                                    }
                                    else
                                    {
                                        GlobalData.Instance.Inventory.Add(returnData.Item1);
                                        InventoryUI.Instance.FirstOpenSlot().AddItem(returnData.Item1);
                                    }
                                }
                                else
                                {
                                    EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "RHand", true);
                                    AddItem(returnData.Item1,.25f);
                                }
                                break;
                            case Slot.Accessory1:
                                if(returnData.Item1 != null)
                                {
                                    if(returnData.Item1.slot == Equip.Slot.Accessory)
                                    {
                                        EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "Accessory1", true);
                                        AddItem(returnData.Item1,.25f);
                                    }
                                    else
                                    {
                                        GlobalData.Instance.Inventory.Add(returnData.Item1);
                                        InventoryUI.Instance.FirstOpenSlot().AddItem(returnData.Item1);
                                    }
                                }
                                else
                                {
                                    EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "Accessory1", true);
                                    AddItem(returnData.Item1,.25f);
                                }
                                break;
                            case Slot.Accessory2:
                                if(returnData.Item1 != null)
                                {
                                    if(returnData.Item1.slot == Equip.Slot.Accessory)
                                    {
                                        EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "Accessory2", true);
                                        AddItem(returnData.Item1,.25f);
                                    }
                                    else
                                    {
                                        GlobalData.Instance.Inventory.Add(returnData.Item1);
                                        InventoryUI.Instance.FirstOpenSlot().AddItem(returnData.Item1);
                                    }
                                }
                                else
                                {
                                    EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "Accessory2", true);
                                    AddItem(returnData.Item1,.25f);
                                }
                                break;
                            case Slot.Accessory3:
                                if(returnData.Item1 != null)
                                {
                                    if(returnData.Item1.slot == Equip.Slot.Accessory)
                                    {
                                        EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "Accessory3", true);
                                        AddItem(returnData.Item1,.25f);
                                    }
                                    else
                                    {
                                        GlobalData.Instance.Inventory.Add(returnData.Item1);
                                        InventoryUI.Instance.FirstOpenSlot().AddItem(returnData.Item1);
                                    }
                                }
                                else
                                {
                                    EquipUI.Instance.selectedUnit.EquipItem(returnData.Item1, "Accessory3", true);
                                        AddItem(returnData.Item1,.25f);
                                }
                                break;
                            case Slot.Retrieval:
                                RetrievalUI.Instance.items.Remove(item);
                                if(returnData.Item1 != null)
                                {
                                    GlobalData.Instance.Inventory.Add(returnData.Item1);
                                    InventoryUI.Instance.FirstOpenSlot().AddItem(returnData.Item1);
                                }
                                ClearSlot();
                                break;
                        }
                        InventoryUI.Instance.UpdateSize();
                        break;
                    }
                    return;
                }
            }
        }
    }

    private void initializeDragObject()
    {
        GameObject newObject = Instantiate(draggable, icon.transform.position, quaternion.identity);
        draggableSprite = newObject.GetComponent<Image>();
        draggableSprite.sprite = item.sprite;
        draggableSprite.transform.SetParent(CanvasScript.Instance.transform,false);
    }

    public void AddItem(Equip newItem, float valueMult = 1)
    {
        valueMultiplier = valueMult;


        if(newItem != null)
        {
            item = newItem;

            icon.sprite = item.sprite;
            icon.enabled = true;

            if(slot == Slot.Shop)
            {
                priceTag.gameObject.SetActive(true);
                priceTag.text = GetValue().ToString();
            }
            else if(CanvasScript.Instance.hubCamTarget == "Shop" && slot == Slot.Inventory)
            {
                DisplayValue();
            }
            else
            {
                HideValue();
            }
        }
        else
        {
            ClearSlot();
        }
    }

    public void ClearSlot()
    {
        item = null;

        icon.sprite = null;
        icon.enabled = false;

        HideValue();
    }

    public void DisplayValue()
    {
        if(item != null)
        {
            priceTag.gameObject.SetActive(true);
            priceTag.text = (item.cost * valueMultiplier).ToString();
        }
        else
        {
            HideValue();
        }
    }
    public void HideValue()
    {
        priceTag.text = "";
        priceTag.gameObject.SetActive(false);
    }

    public int GetValue()
    {
        if(item != null)
        {
            return (int)(item.cost * valueMultiplier);
        }
        else return -1;
    }

    public void OnClick()
    {
        if(unit != null || item != null && !InventoryUI.Instance.viewOnly && slot != Slot.Display)
        {
            menu.CreateMenu(unit, item, this);
        }
        if(item != null)
        {
            stats.DisplayData(item);

            if(slot == Slot.Shop)
            {
                ShopUI.Instance.SetText(item);
            }
        }
    }


    public enum Slot {Inventory, Armor, LHand, RHand, Accessory1, Accessory2, Accessory3, Retrieval, Shop, Display};
    public enum Type {Item, Unit};
}
