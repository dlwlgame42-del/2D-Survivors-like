using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] private Transform weaponSlot;
    [SerializeField] private PlayerStats playerStats;

    [Header("테스트용 - 나중에 UI로 대체 예정")]
    [SerializeField] private GameObject testWeaponPrefab;

    private GameObject currentWeaponObj;
    private WeaponBase currentWeapon;

    private void Start()
    {
        if (testWeaponPrefab != null)
        {
            EquipWeapon(testWeaponPrefab);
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
    }

    public void LevelUpCurrentWeapon()
    {
        currentWeapon?.LevelUp();
    }
}
