using UnityEngine;


[CreateAssetMenu(fileName = "WeaponDefinition", menuName = "TestPlace/WeaponDefinition")]
public class WeaponDefinition : ScriptableObject
{
    public string weaponID = "ID_";
    public WeaponType weaponType;
    public FirePatternType firePatternType;
    public Sprite sprite;
    public int burstCount = 1;
    public float Damage;
    public float Speed;
    public float Range;
    public float cooldown;
    public bool isPiercing;
    public Color color;

    public ProjectileController missilePrefab;
}