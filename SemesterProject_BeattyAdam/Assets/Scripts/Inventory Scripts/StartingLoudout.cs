using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

[CreateAssetMenu(fileName = "New Loudout", menuName = "Loadout")]
public class StartingLoudout : ScriptableObject
{
    public string LoudoutName;
    public List<Equip> items;
}

