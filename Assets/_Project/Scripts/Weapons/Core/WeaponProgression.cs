using System;
using System.Collections.Generic;
using UnityEngine;

public class WeaponProgression : MonoBehaviour
{
    [Header("Player Level")]
    [SerializeField] private int maxWeaponLevel = 3;

    public int MaxWeaponLevel => maxWeaponLevel;

    public event Action<WeaponType, int> OnWeaponLevelChanged;

    private Dictionary<WeaponType, int> weaponLevels = new Dictionary<WeaponType, int>();
    private Dictionary<WeaponType, bool> acquiredWeapons = new Dictionary<WeaponType, bool>();

    public int GetWeaponLevel(WeaponType weaponType)
    {
        return weaponLevels[weaponType];
    }

    public bool IsAcquired(WeaponType weaponType)
    {
        return acquiredWeapons[weaponType];
    }

    public void SetAcquired(WeaponType weaponType)
    {
        acquiredWeapons[weaponType] = true;
    }

    public void LevelUP(WeaponType weaponType)
    {
        if (weaponLevels[weaponType] >= maxWeaponLevel)
            return;

        weaponLevels[weaponType]++;

        OnWeaponLevelChanged?.Invoke(weaponType, weaponLevels[weaponType]);
    }

    private void Awake()
    {
        CreateDictionary();
    }

    private void CreateDictionary()
    {
        foreach(WeaponType type in Enum.GetValues(typeof(WeaponType)))
        {
            weaponLevels.Add(type, 1);
            acquiredWeapons.Add(type, false);
        }
    }

}
