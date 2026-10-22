using UnityEngine;

public class LeftEquipButton : MenuButtonScript
{
    public override void OnClick()
    {
        Equip item = menu.selectedSlot.item;
        Equip returnItem = globaldata.EquipToUnit(item,"LHand",EquipUI.Instance.selectedUnit);

        if(returnItem != null)
        {
            menu.selectedSlot.AddItem(returnItem);
        }
        else
        {
            menu.selectedSlot.ClearSlot();
        }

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

            
        }

        menu.CloseMenu();
    }
}
