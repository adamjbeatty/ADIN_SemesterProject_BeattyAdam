using UnityEngine;

public class Acc2EquipButton : MenuButtonScript
{
    public override void OnClick()
    {
        Equip returnItem = globaldata.EquipToUnit(menu.selectedSlot.item,"Accessory2",EquipUI.Instance.selectedUnit);

        if(returnItem != null)
        {
            menu.selectedSlot.AddItem(returnItem);
        }
        else
        {
            menu.selectedSlot.ClearSlot();
        }
        menu.CloseMenu();
    }
}
