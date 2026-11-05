using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.Intrinsics;
using Unity.VisualScripting;
//using UnityEditor.UI;
using UnityEngine;

public class Unit : MonoBehaviour
{
    public UnitTemplate template;
    public Vector2Int pos;
    public int health;
    public int startingHealth;
    public int speed;
    public int actions;
    private float damageReduction;
    private int armor;
    public bool inBattle;
    [SerializeField] Transform healthBar;
    [SerializeField] Transform arrow;
    [SerializeField] Transform infoText;
    [SerializeField] Transform orthoDisplayPoint;
    public Transform OrthoDisplayPoint { get { return orthoDisplayPoint;}}
    [SerializeField] Transform perspDisplayPoint;
    public Transform PerspDisplayPoint { get { return perspDisplayPoint;}}
    public int movementRemaining;
    public int actionsRemaining = 2;
    public bool takenTurn;
    public bool canEdit;
    public bool alive = true;
    public int initiative;
    public Transform initiativeBlock;
    TileContainerScript mapManager;


    public Equip Armor;
    public Equip LHand;
    public Equip RHand;
    public Equip Accessory1;
    public Equip Accessory2;
    public Equip Accessory3;

    public bool twoHanding;


    [SerializeField] float longAttackRange;
    public float LongAttackRange { get { return longAttackRange;}}
    [SerializeField] float shortAttackRange;
    public float ShortAttackRange { get { return shortAttackRange;}}
    [SerializeField] int longAttackDamage;
    public int LongAttackDamage { get { return longAttackDamage;}}
    [SerializeField] int shortAttackDamage;
    public int ShortAttackDamage { get { return shortAttackDamage;}}

    public static Action<Unit> OnDeath;

    public Animator animator;

    public void Restart()
    {
        StartCoroutine(Init());
    }
    void Start()
    {
        StartCoroutine(Init());
        animator = GetComponentInChildren<Animator>();
    }

    private IEnumerator Init()
    {
        UpdateStats();
        if(transform.CompareTag("Enemy"))
        {
            ResetTurn();
        }

        SetHealth(startingHealth);

        if(inBattle)
        {
            /*
            if(transform.CompareTag("Unit"))
            {
                healthBar.gameObject.SetActive(true);
                arrow.gameObject.SetActive(true);
                infoText.gameObject.SetActive(true);
                DeactivateArrow();
                HideText();
            }
            */

            yield return new WaitForEndOfFrame();

            mapManager = FindAnyObjectByType<TileContainerScript>();
            int x = (int)transform.position.x;
            int z = (int)transform.position.z;


            pos = new Vector2Int(x / mapManager.UnityGridSize, z / mapManager.UnityGridSize);

            mapManager.BlockNode(pos);

            healthBar.GetComponentInChildren<TextMeshPro>().text = health.ToString();
        }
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

    public void AssignAnimatorValue(string name, bool value)
    {
        GetComponentInChildren<Animator>().SetBool(name, value);
    }

  

    //--------------------------------------------------------------------------------------------
    //    The following functions handle the activation, deactivation, and editing of
    //    descriptive obects attatched to the Unit. Only player Units use these.
    //--------------------------------------------------------------------------------------------
    public void ActivateArrow()
    {
        //arrow.GetComponent<MeshRenderer>().enabled = true;
        arrow.gameObject.SetActive(true);
    }
    public void DeactivateArrow()
    {
        //arrow.GetComponent<MeshRenderer>().enabled = false;
        arrow.gameObject.SetActive(false);
    }

    public void ShowText()
    {
        //infoText.GetComponentInChildren<TextMeshPro>().enabled = true;
        infoText.gameObject.SetActive(true);
    }
    public void HideText()
    {
        //infoText.GetComponentInChildren<TextMeshPro>().enabled = false;
        infoText.gameObject.SetActive(false);
    }

    public void ShowHealth()
    {
        if(healthBar != null)
        {
            healthBar.gameObject.SetActive(true);
        }
    }
    public void HideHealth()
    {
        if(healthBar != null)
        {
            healthBar.gameObject.SetActive(false);
        }
    }



    //--------------------------------------------------------------------------------------------
    //    The following functions handle enemy damage and health display, if an enemy's hp
    //    would be reduced to or below 0 the function returns true, oterwise false.
    //--------------------------------------------------------------------------------------------
    public (bool killed, int trueDamage) Damage(int value, bool trueDamage = false)
    {
        int endDamage = value;

        if(!trueDamage)
        {
            endDamage -= armor;
            endDamage = (int)(endDamage * (1 - damageReduction));
        }
        
        if((health - endDamage) > 0)
        {
            SetHealth(health - endDamage);
            return (false, endDamage);
        }
        else
        {
            if(alive)
            {
                alive = false;
                UnitDeath(this);
                gameObject.SetActive(false);
                return (true, endDamage);
            }
            else
            {
                return (false, 0);
            }
        }
    }

    public static void UnitDeath(Unit unit)
    {
        OnDeath?.Invoke(unit); 
    }

    public void Heal(int value)
    {
        print("Healing");
        if((health + value) < startingHealth)
        {
            SetHealth(health + value);
        }
        else
        {
            SetHealth(startingHealth);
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

    public void ResetTurn()
    {
        actionsRemaining = actions;
        movementRemaining = speed;
        canEdit = false;
    }

    //Calling EquipItem(null,"Slot name") functions as removing an item and returning what was removed.
    public Equip EquipItem(Equip item, String slot, bool updateDisplay)
    {   
        Equip returnVal = null;
        switch(slot)
        {
            case "Armor":
                returnVal = Armor;
                Armor = item;
                break;
            case "LHand":
                returnVal = LHand;
                LHand = item;
                if(item != null)
                {
                    if(twoHanding && RHand != null)
                    {
                        GlobalData.Instance.Inventory.Add(RHand);
                        InventoryUI.Instance.FirstOpenSlot().AddItem(RHand);
                        RHand = null;
                    }
                    else if(item.handCount == 2 && RHand != null)
                    {
                        GlobalData.Instance.Inventory.Add(RHand);
                        InventoryUI.Instance.FirstOpenSlot().AddItem(RHand);
                        RHand = null;
                    }
                    if(item.handCount == 2)
                    {
                        twoHanding = true;
                    }
                    else
                    {
                        twoHanding = false;
                    }
                    if(item.type == Equip.Type.Gun)
                    {
                        AssignAnimatorValue("LGun", true);
                        AssignAnimatorValue("LShield", false);
                    }
                    else if(item.type == Equip.Type.Shield)
                    {
                        AssignAnimatorValue("LGun", false);
                        AssignAnimatorValue("LShield", true);
                    }
                    else
                    {
                        AssignAnimatorValue("LGun", false);
                        AssignAnimatorValue("LShield", false);
                    }
                }
                break;
            case "RHand":
                returnVal = RHand;
                RHand = item;
                if(item != null)
                {
                    if(twoHanding && LHand != null)
                    {
                        GlobalData.Instance.Inventory.Add(LHand);
                        InventoryUI.Instance.FirstOpenSlot().AddItem(LHand);
                        LHand = null;
                    }
                    else if(item.handCount == 2 && LHand != null)
                    {
                        GlobalData.Instance.Inventory.Add(LHand);
                        InventoryUI.Instance.FirstOpenSlot().AddItem(LHand);
                        LHand = null;
                    }
                    if(item.handCount == 2)
                    {
                        twoHanding = true;
                    }
                    else
                    {
                        twoHanding = false;
                    }
                    if(item.type == Equip.Type.Gun)
                    {
                        AssignAnimatorValue("RGun", true);
                        AssignAnimatorValue("RShield", false);
                    }
                    else if(item.type == Equip.Type.Shield)
                    {
                        AssignAnimatorValue("RGun", false);
                        AssignAnimatorValue("RShield", true);
                    }
                    else
                    {
                        AssignAnimatorValue("RGun", false);
                        AssignAnimatorValue("RShield", false);
                    }
                }
                break;
            case "Accessory1":
                returnVal = Accessory1;
                Accessory1 = item;
                break;
            case "Accessory2":
                returnVal = Accessory2;
                Accessory2 = item;
                break;
            case "Accessory3":
                returnVal = Accessory3;
                Accessory3 = item;
                break;
        }

        if(updateDisplay)
        {
            EquipUI.Instance.ShowUnitGear(this);
        }
        
        return returnVal;
        
    }

    public void UpdateStats()
    {
        startingHealth = template.health;
        speed = template.speed;
        armor = template.damageReduction;
        damageReduction = template.defense;
        actions = template.actions;
        longAttackRange = 0;
        longAttackDamage = 0;
        shortAttackDamage = 0;
        shortAttackRange = 0;

        List<Equip> items = GetEquipment();

        int meleeCount = 0;
        int rangedCount = 0;
        foreach(Equip item in items)
        {
            startingHealth += item.healthMod;
            speed += item.speedMod;
            damageReduction += (1 - armor) * item.damageReduction;
            armor += item.armor;
            actions += item.actionMod;
            longAttackDamage += item.longDamage;
            shortAttackDamage += item.meleeDamage;

            if(item.longRange > 0)
            {
                rangedCount += 1;

                longAttackRange += item.longRange;
            }
            if(item.meleeRange > 0)
            {
                meleeCount += 1;

                shortAttackRange += item.meleeRange;
            }
        }

        if(meleeCount > 0)
        {
            shortAttackRange /= meleeCount;
        }
        else
        {
            shortAttackRange = template.meleeRange;
            shortAttackDamage += template.meleeDamage;
        }
        if(rangedCount > 0)
        {
            longAttackRange /= rangedCount;
        }
        else
        {
            longAttackRange = template.LongRange;
            longAttackDamage += template.longDamage;
        }
    }

    
    public void HitAttack(Unit target, int damage, string type)
    {
        foreach(Equip item in GetEquipment())
        {
            if(item.effects.Count != 0)
            {
                foreach(Effect effect in item.effects)
                {
                    if(effect != null)
                    {
                        effect.HitAttack(this, target, damage, type);
                    }
                }
            }
        }
    }

    public void GotHit(Unit target, int damage)
    {
        foreach(Equip item in GetEquipment())
        {
            foreach(Effect effect in item.effects)
            {
                effect.GotHit(this, target, damage);
            }
        }
    }


    public List<Equip> GetEquipment()
    {
        List<Equip> equipment = new List<Equip>();

        if(Armor != null)
        {
            equipment.Add(Armor);
        }
        if(LHand != null)
        {
            equipment.Add(LHand);
        }
        if(RHand != null)
        {
            equipment.Add(RHand);
        }
        if(Accessory1 != null)
        {
            equipment.Add(Accessory1);
        }
        if(Accessory2 != null)
        {
            equipment.Add(Accessory2);
        }
        if(Accessory3 != null)
        {
            equipment.Add(Accessory3);
        }

        return equipment;
    }


    public int RollInitiative()
    {
        initiative = UnityEngine.Random.Range(1,100);
        return initiative;
    }
}
