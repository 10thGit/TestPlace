using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "WeaponLibrary", menuName = "TestPlace/WeaponLibrary")]
public class WeaponLibrary : ScriptableObject
{
    public List<WeaponDefinition> weaponLib;
    public int count => weaponLib.Count;
}