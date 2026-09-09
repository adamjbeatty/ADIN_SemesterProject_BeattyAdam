using UnityEngine;
using UnityEngine.InputSystem;

public class UnitController : MonoBehaviour
{
    [SerializeField] float movementSpeed = 1f;

    Transform selectedUnit;
    bool unitSelected = false;

    TileContainerScript mapManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mapManager = FindAnyObjectByType<TileContainerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            bool hasHit = Physics.Raycast(ray, out hit);

            Transform obj = hit.transform.parent;

            if(hasHit)
            {
                //Debug.Log(hit.transform.tag);
                if(obj.tag == "Tile")
                {
                    Debug.Log(obj.GetComponent<NameManager>().pos);
                    if(unitSelected)
                    {
                        Vector2Int targetPos = obj.GetComponent<NameManager>().pos;
                        //Vector2Int startPos = new Vector2Int((int) selectedUnit.position.x,(int) selectedUnit.position.y);

                        selectedUnit.transform.position = new Vector3(targetPos.x, selectedUnit.position.y, targetPos.y);
                    }
                }
                if(hit.transform.tag == "Unit")
                {
                    Debug.Log("Unit was clicked");
                    selectedUnit = obj;
                    unitSelected = true;
                }
            }
        }
    }
}
