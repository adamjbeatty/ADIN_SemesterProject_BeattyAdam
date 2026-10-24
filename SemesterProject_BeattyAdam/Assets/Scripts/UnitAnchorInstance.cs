using UnityEngine;

public class UnitAnchorInstance : MonoBehaviour
{
    public static UnitAnchorInstance Instance;
    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }
}
