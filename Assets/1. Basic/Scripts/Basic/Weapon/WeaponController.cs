using System.Collections.Generic;
using TMPro;
using UnityEngine;


public enum WeaponType
{
    Normal = 0,
    Piercing = 1,
    Homing = 2,
    Explosion = 3
}
public enum FirePatternType
{
    Normal = 0,
    Burst = 1,
    Spread = 2,
    Omnidirectional = 3
}

public class RuntimeWeapon
{
    public ProjectilePool projectilePool;
    public WeaponDefinition definition;
    public IFirePattern firePattern;

    public RuntimeWeapon(IFirePattern pFirePattern, ProjectilePool pProjectilePool, WeaponDefinition pDefinition)
    {
        this.projectilePool = pProjectilePool;
        this.definition = pDefinition;
        this.firePattern = pFirePattern;
    }
}

public class WeaponController : MonoBehaviour
{
    [Header("Settings")]
    public WeaponLibrary weaponLibList = null;
    readonly Dictionary<string, RuntimeWeapon> weapons = new();

    public int currentWeaponIndex = 0;
    public ProjectilePool ProjectilePoolPrefab = null;
    public List<string> weaponIDList = new();


    private void Awake()
    {
        if (weaponLibList == null || weaponLibList.count == 0)
        {
            Debug.LogError("WeaponController" + "weaponList is empty");
            return;
        }

        if (ProjectilePoolPrefab == null)
        {
            Debug.LogError("WeaponController" + "MissilePoolPrefab is null");
        }
        BuildWeapons();
        currentWeaponIndex = 0;
    }

    void BuildWeapons()
    {
        foreach (var w in weaponLibList.weaponLib)
        {
            if (!weapons.ContainsKey(w.weaponID))
            {
                ProjectilePool pool = Instantiate(ProjectilePoolPrefab, transform);

                pool.name = "MissilePool_" + w.weaponType;
                pool.Build(w, 50);

                IFirePattern firePattern = FirePatternFactory.CreateFirePattern(w.firePatternType);

                RuntimeWeapon runtimeWeapon = new RuntimeWeapon(firePattern, pool, w);
                weapons.Add(w.weaponID, runtimeWeapon);
                weaponIDList.Add(w.weaponID);
            }
        }
    }

    RuntimeWeapon GetWeapon(string pID)
    {
        weapons.TryGetValue(pID, out RuntimeWeapon runtimeWeapon);
        return runtimeWeapon;
    }

    public void Fire(Transform pStartPos, Vector3 pDirection)
    {
        var weapon = GetWeapon(weaponIDList[currentWeaponIndex]);

        if (weapon == null) return;

        var weaponFirePattern = weapon.firePattern;
        var projectilePool = weapon.projectilePool;

        StartCoroutine(weaponFirePattern.Fire(projectilePool, pStartPos, pDirection, weapon.definition.burstCount));
    }

    public void SwitchWeapon()
    {
        currentWeaponIndex++;
        if (currentWeaponIndex >= weapons.Count) currentWeaponIndex = 0;
    }

    public void SelectWeapon(string ID)
    {
        int index = weaponIDList.IndexOf(ID);
        if (index < 0) return;

        currentWeaponIndex = index;
    }
}