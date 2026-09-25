using System.Collections;
using TMPro;
using UnityEngine;

public class Unit : MonoBehaviour
{
    
    public Vector2Int pos;
    [SerializeField] int health;
    [SerializeField] int speed;
    public int Speed {get {return speed;}}
    [SerializeField] Transform healthBar;
     [SerializeField] Transform arrow;
    public int movementRemaining;
    public int actionsRemaining = 2;
    public bool takenTurn;
    TileContainerScript mapManager;

    IEnumerator Start()
    {
        movementRemaining = speed;

        yield return new WaitForEndOfFrame();

        mapManager = FindAnyObjectByType<TileContainerScript>();
        int x = (int)transform.position.x;
        int z = (int)transform.position.z;

        pos = new Vector2Int(x / mapManager.UnityGridSize, z / mapManager.UnityGridSize);

        mapManager.BlockNode(pos);

        healthBar.GetComponentInChildren<TextMeshPro>().text = health.ToString();
    }

    public void ActivateArrow()
    {
        arrow.GetComponent<ArrowAnimation>().Activate();
    }
    public void DeactivateArrow()
    {
        arrow.GetComponent<ArrowAnimation>().Deactivate();
    }
}
