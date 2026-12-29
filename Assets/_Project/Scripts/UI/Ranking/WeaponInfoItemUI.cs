using TMPro;
using UnityEngine;

public class WeaponInfoItemUI : MonoBehaviour
{
    [SerializeField] private TMP_Text weaponInfoText;

    public void SetData(WeaponType type, int level)
    {
        weaponInfoText.text = $"{type} Lv.{level}";
    }
}
