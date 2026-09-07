using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] private Transform weaponSlot;
    [SerializeField] private Transform player;
    [SerializeField] private PlayerStats playerStats;


    private GameObject currentWeaponObj;
    private WeaponBase currentWeapon;

    private void LateUpdate()
    {
        if (weaponSlot != null && player != null)
        {
            weaponSlot.position = player.position;
        }
    }

    public void EquipWeapon(GameObject weaponPrefab)
    {
        if (currentWeaponObj != null)
        {
            Destroy(currentWeaponObj);
        }

        currentWeaponObj = Instantiate(weaponPrefab, weaponSlot.position, Quaternion.identity, weaponSlot);
        currentWeapon = currentWeaponObj.GetComponent<WeaponBase>();
        currentWeapon.SetPlayerStats(playerStats);
        currentWeapon.InitializeStats();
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
