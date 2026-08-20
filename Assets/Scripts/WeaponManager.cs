using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] private Transform weaponSlot;
    private GameObject currentWeaponObj;
    private WeaponBase currentWeapon;

    public void EquipWeapon(GameObject weaponPrefab)
    {
        if (currentWeaponObj != null)
        {
            Destroy(currentWeaponObj);
        }

        currentWeaponObj = Instantiate(weaponPrefab, weaponSlot.position, Quaternion.identity, weaponSlot);
        currentWeapon = currentWeaponObj.GetComponent<WeaponBase>();
    }

    public void LevelUpCurrentWeapon()
    {
        currentWeapon?.LevelUp();
    }
}
