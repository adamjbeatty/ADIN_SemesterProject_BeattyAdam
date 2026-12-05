using UnityEngine;

public class BuyButton : MenuButtonScript
{
    public override void OnClick()
    {
        if(globaldata.currency >= menu.selectedSlot.GetValue())
        {
            globaldata.currency -= menu.selectedSlot.GetValue();
            globaldata.Inventory.Add(menu.selectedSlot.item);
            InventoryUI.Instance.FirstOpenSlot().AddItem(menu.selectedSlot.item, 1f);

            menu.selectedSlot.ClearSlot();
            ShopUI.Instance.items.Remove(menu.selectedSlot.item);

            menu.CloseMenu();
        }
    }
}
