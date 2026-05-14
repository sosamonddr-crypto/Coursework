using UnityEngine;

public class WeaponSwitching : MonoBehaviour
{
    public int selectedWeapon = 0;

    private GunSystem gunSystem;

    private static readonly WeaponType?[] WeaponMap = new WeaponType?[]
    {
        null,              // slot 0 — empty hand
        WeaponType.SMG,
        WeaponType.AR,
        WeaponType.Sniper,
    };

    void Start()
    {
        gunSystem = FindFirstObjectByType<GunSystem>();
        SelectWeapon();
    }

    void Update()
    {
        int previousSelectedWeapon = selectedWeapon;

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
            selectedWeapon = (selectedWeapon >= transform.childCount - 1) ? 0 : selectedWeapon + 1;

        if (Input.GetAxis("Mouse ScrollWheel") < 0f)
            selectedWeapon = (selectedWeapon <= 0) ? transform.childCount - 1 : selectedWeapon - 1;

        if (Input.GetKeyDown(KeyCode.Alpha1)) selectedWeapon = 0;
        if (Input.GetKeyDown(KeyCode.Alpha2) && transform.childCount >= 2) selectedWeapon = 1;
        if (Input.GetKeyDown(KeyCode.Alpha3) && transform.childCount >= 3) selectedWeapon = 2;
        if (Input.GetKeyDown(KeyCode.Alpha4) && transform.childCount >= 4) selectedWeapon = 3;

        if (previousSelectedWeapon != selectedWeapon)
            SelectWeapon();
    }

    public void SelectWeapon()
    {
        // Disable all guns first
        GunSystem[] allGuns = FindObjectsByType<GunSystem>(FindObjectsSortMode.None);
        foreach (GunSystem g in allGuns)
            g.isActiveWeapon = false;

        int i = 0;
        foreach (Transform weapon in transform)
        {
            weapon.gameObject.SetActive(i == selectedWeapon);
            i++;
        }

        // If empty hand slot, no gun to activate
        if (WeaponMap[selectedWeapon] == null) return;

        // Find the active gun and mark it
        GunSystem activeGun = transform.GetChild(selectedWeapon).GetComponentInChildren<GunSystem>();
        if (activeGun != null)
        {
            activeGun.isActiveWeapon = true;
            activeGun.SetWeapon(WeaponMap[selectedWeapon].Value);
        }
    }
}