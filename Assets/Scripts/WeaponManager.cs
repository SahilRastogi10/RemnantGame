
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponManager : MonoBehaviour
{
    [Header("Weapon GameObjects")]
    public GameObject[] weapons; // 0: Bat, 1: Sword, 2: Pistol, 3: AK

    [Header("Purchase Data")]
    // This array stores the ItemID for each weapon (Match the ShopManager IDs!)
    public int[] weaponIDs = new int[4];

    void Start()
    {
        // Start with the Bat equipped (Index 0)
        // Ensure all non-default weapons are hidden initially, in case the scene loads with them active
        for (int i = 1; i < weapons.Length; i++)
        {
            if (weapons[i] != null) weapons[i].SetActive(false);
        }
        SelectWeapon(0);
    }

    void Update()
    {
        // 1. Check switching keys
        if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectWeapon(0); // Bat (Default/Always Allowed)
        if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectWeapon(1); // Sword
        if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectWeapon(2); // Pistol
        if (Keyboard.current.digit4Key.wasPressedThisFrame) SelectWeapon(3); // AK
    }

    void SelectWeapon(int index)
    {
        // 1. Check if player is allowed to switch to this weapon
        if (!IsWeaponPurchased(index))
        {
            Debug.LogWarning($"Cannot equip: Item ID {weaponIDs[index]} not owned.");
            return; // Block the switch entirely
        }

        // 2. Perform the switch
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
            {
                weapons[i].SetActive(i == index);
            }
        }
    }

    bool IsWeaponPurchased(int index)
    {
        // Rule: Bat (Index 0) is always available
        if (index == 0) return true;

        if (PlayerDataManager.Instance == null)
        {
            Debug.LogError("PlayerDataManager not found! Cannot check inventory.");
            return false;
        }

        // Safety check for array size
        if (index >= weaponIDs.Length || weaponIDs[index] == 0)
        {
            Debug.LogWarning($"Weapon ID not set for index {index}. Cannot equip.");
            return false;
        }

        int targetID = weaponIDs[index];

        // Check PlayerDataManager's inventory list for the itemID
        return PlayerDataManager.Instance.inventory.Exists(item => item.itemID == targetID);
    }
}