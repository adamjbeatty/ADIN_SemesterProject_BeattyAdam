using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Burst.Intrinsics;
using Unity.VisualScripting;
//using UnityEditor.UI;
using UnityEngine;
using UnityEngine.UI;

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
    [SerializeField] Transform healthBarLayoutGroup;
    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] GameObject healthSegment;
    [SerializeField] Transform arrow;
    [SerializeField] Transform infoText;
    [SerializeField] Transform orthoDisplayPoint;
    [SerializeField] Transform LHandAnchor;
    [SerializeField] Transform RHandAnchor;
    [SerializeField] Transform LForearmAnchor;
    [SerializeField] Transform RForearmAnchor;
    [SerializeField] Transform LUpperArmAnchor;
    [SerializeField] Transform RUpperArmAnchor;
    [SerializeField] Transform LFootAnchor;
    [SerializeField] Transform RFootAnchor;
    [SerializeField] Transform LShinAnchor;
    [SerializeField] Transform RShinAnchor;
    [SerializeField] Transform LThighAnchor;
    [SerializeField] Transform RThighAnchor;
    [SerializeField] Transform StomachAnchor;
    [SerializeField] Transform ChestAnchor;
    [SerializeField] Transform HeadAnchor;
    [SerializeField] GameObject Armature;
    [SerializeField] Material itemMat;

    [SerializeField] GameObject damageNumber;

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
        HideHealth();
        HideText();
        StartCoroutine(Init());
        animator = GetComponentInChildren<Animator>();
    }

    private IEnumerator Init()
    {
        UpdateStats();
        buildHealthBar();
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

            //yield return new WaitForEndOfFrame();

            mapManager = FindAnyObjectByType<TileContainerScript>();
            int x = (int)transform.position.x;
            int z = (int)transform.position.z;


            pos = new Vector2Int(x / mapManager.UnityGridSize, z / mapManager.UnityGridSize);

            mapManager.BlockNode(pos);

            healthText.text = health.ToString();
            yield return new WaitForEndOfFrame();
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
                infoText.GetComponentInChildren<TextMeshPro>().text = "This unit has already taken it's turn";
            }
        }
        else
        {
            if(!takenTurn)
            {
                infoText.GetComponentInChildren<TextMeshPro>().text = $"Movement: {movementRemaining}";
            }
            else
            {
                infoText.GetComponentInChildren<TextMeshPro>().text = "This unit has already taken it's turn";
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

        Vector3 offset = UnityEngine.Random.insideUnitSphere * 0.5f;

        GameObject damageDisplay = Instantiate(damageNumber);
        damageDisplay.transform.position = HeadAnchor.transform.position + offset;
        damageDisplay.GetComponent<TMP_Text>().text = endDamage.ToString();
        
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

        if(health > startingHealth)
        {
            health = startingHealth;
            buildHealthBar();
        }

        healthText.text = health.ToString();
        //SpriteRenderer[] rendererArray = healthBar.GetComponentsInChildren<SpriteRenderer>();
        int i = 0;
        foreach(Transform segment in healthBarLayoutGroup)
        {
            if (i > 0)
            {
                segment.GetComponent<Image>().color = new Color32(0,0,0,255);
            }
            i += 1;
        }
        for(i = 0; i < (((health - 1) / 25) + 1); i++)
        {
            healthBarLayoutGroup.GetChild(i + 1).GetComponent<Image>().color = new Color32(224,41,41,255);
        }
    }

    public void buildHealthBar()
    {
        List<GameObject> deletedObjects = new List<GameObject>();
        foreach(Transform child in healthBarLayoutGroup)
        {
            if(child.CompareTag("HealthSegment"))
            {
                deletedObjects.Add(child.gameObject);
                Destroy(child.gameObject);
            }
        }
        foreach(GameObject obj in deletedObjects)
        {
            obj.transform.SetParent(null);
        }

        int maxHP = 0;

        if(startingHealth > health)
        {
            maxHP = startingHealth;
        }
        else
        {
            maxHP = health;
        }

        for(int i = 0; i < (((maxHP - 1) / 25) + 1); i++)
        {
            GameObject newSegment = Instantiate(healthSegment);
            newSegment.transform.SetParent(healthBarLayoutGroup,false);
        }

        healthText.text = template.health.ToString();
    }

    public void ResetTurn()
    {
        actionsRemaining = actions;
        movementRemaining = 0;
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
                    if(twoHanding && RHand != null || item.handCount == 2 && RHand != null)
                    {
                        if(item != RHand)
                        {
                            Equip RHandItem = EquipItem(null,"RHand",true);
                            GlobalData.Instance.Inventory.Add(RHandItem);
                            InventoryUI.Instance.FirstOpenSlot().AddItem(RHandItem);
                            RHand = null;
                        }
                    }/*
                    else if(item.handCount == 2 && RHand != null)
                    {
                        GlobalData.Instance.Inventory.Add(RHand);
                        InventoryUI.Instance.FirstOpenSlot().AddItem(RHand);
                        RHand = null;
                    }*/
                    if(item.handCount == 2)
                    {
                        twoHanding = true;

                        /*for (int i = RHandAnchor.childCount - 1; i >= 0; i--)
                        {
                            Destroy(RHandAnchor.GetChild(i).gameObject);
                        }
                        for (int i = RShieldAnchor.childCount - 1; i >= 0; i--)
                        {
                            Destroy(RShieldAnchor.GetChild(i).gameObject);
                        }*/

                        //AssignAnimatorValue("RGun", false);
                        //AssignAnimatorValue("RShield", false);

                    }
                    else
                    {
                        twoHanding = false;
                    }

                    //Clear any current models
                    /*for (int i = LHandAnchor.childCount - 1; i >= 0; i--)
                    {
                        Destroy(LHandAnchor.GetChild(i).gameObject);
                    }
                    for (int i = LShieldAnchor.childCount - 1; i >= 0; i--)
                    {
                        Destroy(LShieldAnchor.GetChild(i).gameObject);
                    }*/

                    //Assign animator properties and new model if there is one
                    if(item.type == Equip.Type.Gun)
                    {
                        //AssignAnimatorValue("LGun", true);
                        //AssignAnimatorValue("LShield", false);
                    }
                    else if(item.type == Equip.Type.Shield)
                    {
                        //AssignAnimatorValue("LGun", false);
                        //AssignAnimatorValue("LShield", true);

                    }
                    else
                    {
                        //AssignAnimatorValue("LGun", false);
                        //AssignAnimatorValue("LShield", false);
                    }
                    /*if(item.model != null)
                    {
                        GameObject model = null;
                        if(item.type == Equip.Type.Gun || item.type == Equip.Type.Melee)
                        {
                            model = Instantiate(item.model, LHandAnchor);
                            model.transform.position = LHandAnchor.position;
                            model.transform.rotation = LHandAnchor.rotation;
                            foreach(MeshRenderer child in model.GetComponentsInChildren<MeshRenderer>())
                            {
                                child.material = itemMat;
                            }
                        }
                        else if (item.type == Equip.Type.Shield)
                        {
                            model = Instantiate(item.model, LShieldAnchor);
                            model.transform.position = LShieldAnchor.position;
                            model.transform.rotation = LShieldAnchor.rotation;
                            foreach(MeshRenderer child in model.GetComponentsInChildren<MeshRenderer>())
                            {
                                child.material = itemMat;
                            }
                        }
                    }*/
                }
                else
                {
                    //AssignAnimatorValue("RGun", false);
                    //AssignAnimatorValue("RShield", false);

                    /*for (int i = RHandAnchor.childCount - 1; i >= 0; i--)
                    {
                        Destroy(RHandAnchor.GetChild(i).gameObject);
                    }
                    for (int i = RShieldAnchor.childCount - 1; i >= 0; i--)
                    {
                        Destroy(RShieldAnchor.GetChild(i).gameObject);
                    }*/
                }

                break;
            case "RHand":
                returnVal = RHand;
                RHand = item;
                if(item != null)
                {
                    if(twoHanding && LHand != null || item.handCount == 2 && LHand != null)
                    {
                        if(item != LHand)
                        {
                        Equip LHandItem = EquipItem(null,"LHand",true);
                        GlobalData.Instance.Inventory.Add(LHandItem);
                        InventoryUI.Instance.FirstOpenSlot().AddItem(LHandItem);
                        LHand = null;
                        }
                    }
                    if(item.handCount == 2)
                    {
                        twoHanding = true;
                        /*
                        for (int i = LHandAnchor.childCount - 1; i >= 0; i--)
                        {
                            Destroy(LHandAnchor.GetChild(i).gameObject);
                        }
                        for (int i = LShieldAnchor.childCount - 1; i >= 0; i--)
                        {
                            Destroy(LShieldAnchor.GetChild(i).gameObject);
                        }
                        */
                        //AssignAnimatorValue("LGun", false);
                        //AssignAnimatorValue("LShield", false);
                    }
                    else
                    {
                        twoHanding = false;
                    }


                    //Clear any current models
                    /*
                    for (int i = RHandAnchor.childCount - 1; i >= 0; i--)
                    {
                        Destroy(RHandAnchor.GetChild(i).gameObject);
                    }
                    for (int i = RShieldAnchor.childCount - 1; i >= 0; i--)
                    {
                        Destroy(RShieldAnchor.GetChild(i).gameObject);
                    }*/


                    if(item.type == Equip.Type.Gun)
                    {
                        //AssignAnimatorValue("RGun", true);
                        //AssignAnimatorValue("RShield", false);
                    }
                    else if(item.type == Equip.Type.Shield)
                    {
                        //AssignAnimatorValue("RGun", false);
                        //AssignAnimatorValue("RShield", true);
                    }
                    else
                    {
                        //AssignAnimatorValue("RGun", false);
                        //AssignAnimatorValue("RShield", false);
                    }
                    /*
                    if(item.model != null)
                    {
                        GameObject model = null;
                        if(item.type == Equip.Type.Gun || item.type == Equip.Type.Melee)
                        {
                            model = Instantiate(item.model, RHandAnchor);
                            model.transform.position = RHandAnchor.position;
                            model.transform.rotation = RHandAnchor.rotation;
                            foreach(MeshRenderer child in model.GetComponentsInChildren<MeshRenderer>())
                            {
                                child.material = itemMat;
                            }
                        }
                        else if (item.type == Equip.Type.Shield)
                        {
                            model = Instantiate(item.model, RShieldAnchor);
                            model.transform.position = RShieldAnchor.position;
                            model.transform.rotation = RShieldAnchor.rotation;
                            foreach(MeshRenderer child in model.GetComponentsInChildren<MeshRenderer>())
                            {
                                child.material = itemMat;
                            }
                        }
                    }
                    */
                }
                else
                {
                    //AssignAnimatorValue("RGun", false);
                    //AssignAnimatorValue("RShield", false);

                    /*
                    for (int i = RHandAnchor.childCount - 1; i >= 0; i--)
                    {
                        Destroy(RHandAnchor.GetChild(i).gameObject);
                    }
                    for (int i = RShieldAnchor.childCount - 1; i >= 0; i--)
                    {
                        Destroy(RShieldAnchor.GetChild(i).gameObject);
                    }
                    */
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
        
        ResetModels();
        UpdateStats();
        return returnVal;
        
    }

    public void ResetModels()
    {
        foreach(Transform Object in Armature.GetComponentsInChildren<Transform>())
        {
            if(!Object.CompareTag("Bone"))
            {
                Destroy(Object.gameObject);
            }
        }
        if(LHand != null)
        {
            AttachModel(LHand.models, "Left");
        }
        if(RHand != null)
        {
            AttachModel(RHand.models, "Right");
        }
        if(Armor != null)
        {
            AttachModel(Armor.models);
        }
        if(Accessory1 != null)
        {
            AttachModel(Accessory1.models);
        }
        if(Accessory2 != null)
        {
            AttachModel(Accessory2.models);
        }
        if(Accessory3 != null)
        {
            AttachModel(Accessory3.models);
        }

        if(LHand != null)
        {
            if(LHand.type == Equip.Type.Gun)
            {
                AssignAnimatorValue("LGun", true);
                AssignAnimatorValue("LShield", false);
            }
            else if(LHand.type == Equip.Type.Melee)
            {
                AssignAnimatorValue("LGun", false);
                AssignAnimatorValue("LShield", false);
            }
            else if(LHand.type == Equip.Type.Shield)
            {
                AssignAnimatorValue("LGun", false);
                AssignAnimatorValue("LShield", true);
            }
        }
        else
        {
            AssignAnimatorValue("LGun", false);
            AssignAnimatorValue("LShield", false);
        }

        if(RHand != null)
        {
            if(RHand.type == Equip.Type.Gun)
            {
                AssignAnimatorValue("RGun", true);
                AssignAnimatorValue("RShield", false);
            }
            else if(RHand.type == Equip.Type.Melee)
            {
                AssignAnimatorValue("RGun", false);
                AssignAnimatorValue("RShield", false);
            }
            else if(RHand.type == Equip.Type.Shield)
            {
                AssignAnimatorValue("RGun", false);
                AssignAnimatorValue("RShield", true);
            }
        }
        else
        {
            AssignAnimatorValue("RGun", false);
            AssignAnimatorValue("RShield", false);
        }
    }

    public void AttachModel(List<GameObject> models, string bearing = null)
    {
        foreach(GameObject model in models)
        {
            EquipModelData.AttachPoint anchor = model.GetComponent<EquipModelData>().snapPoint;

            bool invert = false;

            if(anchor == EquipModelData.AttachPoint.Hand || anchor == EquipModelData.AttachPoint.Forearm || anchor ==  EquipModelData.AttachPoint.UpperArm)
            {
                switch(anchor)
                {
                    case EquipModelData.AttachPoint.Hand:
                        if(bearing == "Left")
                        {
                            anchor = EquipModelData.AttachPoint.LHand;
                        }
                        else if(bearing == "Right")
                        {
                            invert = true;
                            anchor = EquipModelData.AttachPoint.RHand;
                        }
                        else
                        {
                            anchor = EquipModelData.AttachPoint.LUpperArm;
                        }
                        break;
                    
                    case EquipModelData.AttachPoint.Forearm:
                        if(bearing == "Left")
                        {
                            anchor = EquipModelData.AttachPoint.LForearm;
                        }
                        else if(bearing == "Right")
                        {
                            invert = true;
                            anchor = EquipModelData.AttachPoint.RForearm;
                        }
                        else
                        {
                            anchor = EquipModelData.AttachPoint.LUpperArm;
                        }
                        break;
                    
                    case EquipModelData.AttachPoint.UpperArm:
                        if(bearing == "Left")
                        {
                            anchor = EquipModelData.AttachPoint.LUpperArm;
                        }
                        else if(bearing == "Right")
                        {
                            invert = true;
                            anchor = EquipModelData.AttachPoint.RUpperArm;
                        }
                        else
                        {
                            anchor = EquipModelData.AttachPoint.LUpperArm;
                        }
                        break;
                }
            }

    

            Transform transAnchor = null;
            switch(anchor)
            {
                case EquipModelData.AttachPoint.Chest:
                    transAnchor = ChestAnchor;
                    break;
                case EquipModelData.AttachPoint.Stomach:
                    transAnchor = StomachAnchor;
                    break;
                case EquipModelData.AttachPoint.Head:
                    transAnchor = HeadAnchor;
                    break;
                case EquipModelData.AttachPoint.LFoot:
                    transAnchor = LFootAnchor;
                    break;
                case EquipModelData.AttachPoint.LShin:
                    transAnchor = LShinAnchor;
                    break;
                case EquipModelData.AttachPoint.LThigh:
                    transAnchor = LThighAnchor;
                    break;
                case EquipModelData.AttachPoint.LHand:
                    transAnchor = LHandAnchor;
                    break;
                case EquipModelData.AttachPoint.LForearm:
                    transAnchor = LForearmAnchor;
                    break;
                case EquipModelData.AttachPoint.LUpperArm:
                    transAnchor = LUpperArmAnchor;
                    break;
                case EquipModelData.AttachPoint.RFoot:
                    transAnchor = RFootAnchor;
                    break;
                case EquipModelData.AttachPoint.RShin:
                    transAnchor = RShinAnchor;
                    break;
                case EquipModelData.AttachPoint.RThigh:
                    transAnchor = RThighAnchor;
                    break;
                case EquipModelData.AttachPoint.RHand:
                    transAnchor = RHandAnchor;
                    break;
                case EquipModelData.AttachPoint.RForearm:
                    transAnchor = RForearmAnchor;
                    break;
                case EquipModelData.AttachPoint.RUpperArm:
                    transAnchor = RUpperArmAnchor;
                    break;
            }

            GameObject newModel = Instantiate(model, transAnchor);
            newModel.transform.SetPositionAndRotation(transAnchor.position, transAnchor.rotation);
            if(invert)
            {
                Vector3 invertedScale = newModel.transform.localScale;
                invertedScale.x *= -1;
                newModel.transform.localScale = invertedScale;
            }
            foreach(MeshRenderer child in newModel.GetComponentsInChildren<MeshRenderer>())
            {
                child.material = itemMat;
            }
        }

        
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

        if(health > startingHealth)
        {
            SetHealth(health);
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
