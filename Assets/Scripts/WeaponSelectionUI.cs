using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WeaponSelectionUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private Button weapon01Button;
    [SerializeField] private Button weapon02Button;
    [SerializeField] private WeaponManager weaponManager;

    [SerializeField] private GameObject weapon01Prefab;
    [SerializeField] private GameObject weapon02Prefab;

    private void Start()
    {
        Time.timeScale = 0f;
        panel.SetActive(true);

        weapon01Button.onClick.AddListener(() => SelectWeapon(weapon01Prefab));
        weapon02Button.onClick.AddListener(() => SelectWeapon(weapon02Prefab));
    }

    private void SelectWeapon(GameObject weaponPrefab)
    {
        SoundManager.Instance.PlayClick();
        weaponManager.EquipWeapon(weaponPrefab);
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}