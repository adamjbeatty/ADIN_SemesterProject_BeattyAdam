using UnityEngine;

public class LeftEquipButton : MenuButtonScript
{
    public override void OnClick()
    {
        Equip item = menu.selectedSlot.item;
        (Equip, bool) returnData = globaldata.EquipToSlot(item,menu.LHand , menu.selectedSlot.valueMultiplier, EquipUI.Instance.selectedUnit);

        if(returnData.Item2)
        {
            globaldata.Inventory.Remove(menu.selectedSlot.item);
            print($"Removing: {menu.selectedSlot.item}");

            if(returnData.Item1 != null)
            {
                menu.selectedSlot.AddItem(returnData.Item1);
                globaldata.Inventory.Add(returnData.Item1);
                print($"Adding: {returnData.Item1}");
            }
            else
            {
                menu.selectedSlot.ClearSlot();
            }
        }

/*
        if(item.handCount == 2)
        {
            returnItem = globaldata.EquipToUnit(null,"RHand",EquipUI.Instance.selectedUnit);

            if(returnItem != null)
            {
                menu.selectedSlot.AddItem(returnItem);
            }
            else
            {
                menu.selectedSlot.ClearSlot();
            }

            
        }*/

        menu.CloseMenu();
    }
}
