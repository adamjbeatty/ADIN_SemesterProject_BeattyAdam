using System;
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
    [SerializeField] Transform displayPoint;
    public Transform DisplayPoint { get { return displayPoint;}}
    public int movementRemaining;
    public int actionsRemaining = 2;
    public bool takenTurn;
    public int initiative;
    public Transform initiativeBlock;
    TileContainerScript mapManager;


    public Equip Armor;
    public Equip LHand;
    public Equip RHand;
    public Equip Accessory1;
    public Equip Accessory2;
    public Equip Accessory3;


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
        initiative = UnityEngine.Random.Range(1,100);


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
    //    descriptive obects attatched to the Unit. Only player Units use these.
    //--------------------------------------------------------------------------------------------
    public void ActivateArrow()
    {
        arrow.GetComponent<MeshRenderer>().enabled = true;
    }
    public void DeactivateArrow()
    {
        arrow.GetComponent<MeshRenderer>().enabled = false;
    }

    public void ShowText()
    {
        infoText.GetComponentInChildren<TextMeshPro>().enabled = true;
    }
    public void HideText()
    {
        infoText.GetComponentInChildren<TextMeshPro>().enabled = false;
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


    public void EquipItem(Equip item, String slot)
    {
        switch(slot)
        {
            case "Armor":
                Armor = item;
                break;
            case "LHand":
                LHand = item;
                break;
            case "RHand":
                RHand = item;
                break;
            case "Accessory1":
                Accessory1 = item;
                break;
            case "Accessory2":
                Accessory2 = item;
                break;
            case "Accessory3":
                Accessory3 = item;
                break;
        }

        
    }
}
