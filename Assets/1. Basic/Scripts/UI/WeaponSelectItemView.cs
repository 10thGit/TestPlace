using System;
using UnityEngine;
using UnityEngine.UI;

public class WeaponSelectItemView : MonoBehaviour
{
    [SerializeField] private Text weaponNameText;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;

    public void Bind(string weaponID, Action<string> onClick)
    {
        if(weaponNameText != null)
            weaponNameText.text = weaponID;
        if(button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(()=>onClick?.Invoke(weaponID));
        }
    }
}
