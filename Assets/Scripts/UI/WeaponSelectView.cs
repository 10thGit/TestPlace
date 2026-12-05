using UnityEngine;

public class WeaponSelectView : MonoBehaviour
{
    [SerializeField] private WeaponController weaponController;
    [SerializeField] Transform content;
    [SerializeField] WeaponSelectItemView itemTemplate;

    private void Start()
    {
        if(weaponController == null)
        {
            Debug.Log("WEAPON CONTROLLER IS NULL");
        }
        if(content == null)
        {
            Debug.Log("CONTENT IS NULL");
        }
        if(itemTemplate == null)
        {
            Debug.Log("ITEM TEMPLATE IS NULL");
        }

        BuildWeaponList();
    }

    private void BuildWeaponList()
    {
        foreach(string weaponID in weaponController.weaponIDList)
        {
            WeaponSelectItemView item = Instantiate(itemTemplate, content);
            item.gameObject.SetActive(true);
            item.Bind(weaponID, weaponController.SelectWeapon);
        }
    }
}
