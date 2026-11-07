using UnityEngine;

public class CollectButton : MenuButtonScript
{
    public override void OnClick()
    {
        globaldata.Inventory.Add(menu.selectedSlot.item);
        InventoryUI.Instance.FirstOpenSlot().AddItem(menu.selectedSlot.item);

        menu.CloseMenu();
    }
}
