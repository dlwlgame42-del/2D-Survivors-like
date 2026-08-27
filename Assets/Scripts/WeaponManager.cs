using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] private Transform weaponSlot;
    [SerializeField] private PlayerStats playerStats;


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
        currentWeapon.SetPlayerStats(playerStats);
    }

    public void LevelUpCurrentWeapon()
    {
        currentWeapon?.LevelUp();
    }

    public int GetCurrentWeaponLevel()
    {
        return currentWeapon != null ? currentWeapon.GetLevel() : 0;
    }
}
