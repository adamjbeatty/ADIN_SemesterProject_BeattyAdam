using System.Collections;
using TMPro;
using UnityEngine;

public class Unit : MonoBehaviour
{
    
    public Vector2Int pos;
    [SerializeField] int health;
    public int startingHealth;
    [SerializeField] int speed;
    public int Speed {get {return speed;}}
    [SerializeField] Transform healthBar;
    [SerializeField] Transform arrow;
    public int movementRemaining;
    public int actionsRemaining = 2;
    public bool takenTurn;
    TileContainerScript mapManager;


    [SerializeField] float longAttackRange;
    [SerializeField] float shortAttackRange;
    [SerializeField] float longAttackDamage;
    [SerializeField] float shortAttackDamage;

    IEnumerator Start()
    {
        movementRemaining = speed;
        startingHealth = health;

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


    public bool Damage(int value)
    {
        if((health - value) > 0)
        {
            SetHealth(health - value);
            return false;
        }
        else
        {
            Destroy(gameObject);
            return true;
        }
    }
    public void SetHealth(int value)
    {
        health = value;
        healthBar.GetComponentInChildren<TextMeshPro>().text = value.ToString();
        SpriteRenderer[] rendererArray = healthBar.GetComponentsInChildren<SpriteRenderer>();
        foreach(SpriteRenderer Rend in rendererArray)
        {
            if(Rend.gameObject.CompareTag("ScalableHP"))
            {
                Rend.size = new UnityEngine.Vector2((float)(0.96 * ((float)health / startingHealth)),Rend.size.y);
            }
        }
    }
}
