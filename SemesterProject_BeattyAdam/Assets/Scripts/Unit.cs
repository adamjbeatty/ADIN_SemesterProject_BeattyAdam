using System.Collections;
using TMPro;
using UnityEngine;

public class Unit : MonoBehaviour
{
    
    public Vector2Int pos;
    [SerializeField] int health;
    public int Health {get {return health;}}
    public int startingHealth;
    [SerializeField] int speed;
    public int Speed {get {return speed;}}
    [SerializeField] Transform healthBar;
    [SerializeField] Transform arrow;
    [SerializeField] Transform infoText;
    public int movementRemaining;
    public int actionsRemaining = 2;
    public bool takenTurn;
    public int initiative;
    TileContainerScript mapManager;


    [SerializeField] float longAttackRange;
    public float LongAttackRange { get { return longAttackRange;}}
    [SerializeField] float shortAttackRange;
    public float ShortAttackRange { get { return shortAttackRange;}}
    [SerializeField] int longAttackDamage;
    public int LongAttackDamage { get { return longAttackDamage;}}
    [SerializeField] int shortAttackDamage;
    public int ShortAttackDamage { get { return shortAttackDamage;}}

    IEnumerator Start()
    {
        movementRemaining = speed;
        startingHealth = health;
        initiative = Random.Range(1,100);


        yield return new WaitForEndOfFrame();

        mapManager = FindAnyObjectByType<TileContainerScript>();
        int x = (int)transform.position.x;
        int z = (int)transform.position.z;


        pos = new Vector2Int(x / mapManager.UnityGridSize, z / mapManager.UnityGridSize);

        mapManager.BlockNode(pos);

        healthBar.GetComponentInChildren<TextMeshPro>().text = health.ToString();
    }
    void Update()
    {
        if(transform.CompareTag("Unit"))
        {
            if(!takenTurn)
            {
                infoText.GetComponentInChildren<TextMeshPro>().text = $"Movement: {movementRemaining}\n\nActions: {actionsRemaining}";
            }
            else
            {
                infoText.GetComponentInChildren<TextMeshPro>().text = "Has taken turn this round.";
            }
        }
    }


    //--------------------------------------------------------------------------------------------
    //    The following functions handle the activation, deactivation, and editing of
    //    descrptive obects attatched to the Unit
    //--------------------------------------------------------------------------------------------
    public void ActivateArrow()
    {
        arrow.gameObject.SetActive(true);
    }
    public void DeactivateArrow()
    {
        arrow.gameObject.SetActive(false);
    }

    public void ShowText()
    {
        infoText.GetComponentInChildren<TextMeshPro>().enabled = true;
    }
    public void HideText()
    {
        infoText.GetComponentInChildren<TextMeshPro>().enabled = false;
    }

    public void UpdateText()
    {
        //infoText.GetComponentInChildren<TextMeshPro>().text = "Movement: {movementRemaining}\n\nActions: {actionsRemaining}";
    }



    //--------------------------------------------------------------------------------------------
    //    The following functions handle enemy damage and health display, if an enemy's hp
    //    would be reduced to or below 0 the function returns true, oterwise false.
    //--------------------------------------------------------------------------------------------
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
