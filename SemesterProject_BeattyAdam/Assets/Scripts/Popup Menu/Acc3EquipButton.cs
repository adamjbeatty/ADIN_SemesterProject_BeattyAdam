using UnityEngine;

public class Acc3EquipButton : MenuButtonScript
{
    public override void OnClick()
    {
        Equip returnItem = globaldata.EquipToUnit(menu.selectedSlot.item,"Accessory3",EquipUI.Instance.selectedUnit);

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
