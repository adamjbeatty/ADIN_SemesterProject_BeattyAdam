using UnityEngine;
using UnityEngine.EventSystems;

public class UIHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] string message;
    public void OnPointerEnter(PointerEventData eventData)
    {
        ToolTip.Instance.DisplayTip(message);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ToolTip.Instance.Hide();
    }
}
