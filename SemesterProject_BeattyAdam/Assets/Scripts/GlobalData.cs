using UnityEngine;
using System.Collections.Generic;

public class GlobalData : MonoBehaviour
{
    public static GlobalData Instance { get; private set;}

    public List<Unit> playerUnits;
    public List<Equip> Inventory;
    public int currency;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
