using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;
using System.Collections;

public class MenuScript : MonoBehaviour
{
    public InventorySlot selectedSlot;
    public Unit selectedUnit;
    public string confirmType;

    public InventorySlot LHand;
    public InventorySlot RHand;
    public InventorySlot Armor;
    public InventorySlot Accessory1;
    public InventorySlot Accessory2;
    public InventorySlot Accessory3;

    public GameObject armorEquip;
    public GameObject handButtons;
    public GameObject accButtons;
    public GameObject unequip;
    public GameObject collect;
    public GameObject destroyButton;
    public GameObject relieveButton;
    public GameObject ConfirmButton;
    public GameObject sellButton;
    public GameObject purchaseButton;

    //public TextMeshProUGUI nameTXT;
    //public TextMeshProUGUI descTXT;






    public void CreateMenu(Unit unit, Equip item, InventorySlot slot)
    {
        DisableAll();
        selectedSlot = slot;

        Vector3[] corners = new Vector3[4];
        slot.GetComponent<RectTransform>().GetWorldCorners(corners);

        if(item == null)
        {
            relieveButton.SetActive(true);
        }
        else
        {
            
            destroyButton.SetActive(true);

            //nameTXT.text = "     " + item.itemName;
            //descTXT.text = item.itemDescription;
        }

        gameObject.SetActive(true);
        transform.position = corners[1];

        if(slot.slot == InventorySlot.Slot.Inventory)
        {
            if(EquipUI.Instance.selectedUnit != null && CanvasScript.Instance.hubCamTarget != "Shop" && CanvasScript.Instance.hubCamTarget != "Main")
            {
                switch(item.slot)
                {
                    case Equip.Slot.Armor:
                        armorEquip.SetActive(true);
                        break;
                    case Equip.Slot.Held:
                        handButtons.SetActive(true);
                        break;
                    case Equip.Slot.Accessory:
                        accButtons.SetActive(true);
                        break;
                }
            }

            if(CanvasScript.Instance.hubCamTarget == "Shop")
            {
                sellButton.SetActive(true);
            }
        }
        else if(slot.slot == InventorySlot.Slot.Retrieval)
        {
            //destroyButton.SetActive(true);
            collect.SetActive(true);
        }
        else if(slot.slot == InventorySlot.Slot.Shop)
        {
            purchaseButton.SetActive(true);
            destroyButton.SetActive(false);
        }
        else
        {
            //destroyButton.SetActive(true);
            unequip.SetActive(true);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
    }

    public void CloseMenu()
    {
        DisableAll();
        gameObject.SetActive(false);
    }


    public void BeginConfirmation(string type)
    {
        confirmType = type;
        StartCoroutine(ConfirmationRoutine());
    }
    public IEnumerator ConfirmationRoutine()
    {
        ConfirmButton.SetActive(true);
        ConfirmButton.GetComponent<Button>().interactable = false;

        yield return new WaitForSeconds(1.5f);

        ConfirmButton.GetComponent<Button>().interactable = true;
    }


    public void DisableAll()
    {
        armorEquip.SetActive(false);
        handButtons.SetActive(false);
        accButtons.SetActive(false);
        unequip.SetActive(false);
        collect.SetActive(false);
        destroyButton.SetActive(false);
        relieveButton.SetActive(false);
        ConfirmButton.SetActive(false);
        sellButton.SetActive(false);
        purchaseButton.SetActive(false);
    }
}
