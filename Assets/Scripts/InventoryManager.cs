using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("UI References")]
    public GameObject inventoryPanel;
    public Transform itemContainer;
    public GameObject itemSlotPrefab;
    public TextMeshProUGUI currencyText;

    [Header("Quick Use Settings")]
    public int healthPackItemID = 2;
    public int healthPackHealAmount = 20;
    public KeyCode useHealthKey = KeyCode.P;

    private bool isOpen = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);

        UpdateInventoryUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
            ToggleInventory();

        // Quick-use health pack
        if (Input.GetKeyDown(useHealthKey))
        {
            if (PlayerDataManager.Instance != null)
            {
                bool used = PlayerDataManager.Instance.TryUseHealthPack(healthPackItemID, healthPackHealAmount);
                if (used && isOpen)
                    UpdateInventoryUI();
            }
        }
    }

    public void ToggleInventory()
    {
        isOpen = !isOpen;

        if (inventoryPanel != null)
            inventoryPanel.SetActive(isOpen);

        if (isOpen)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UpdateInventoryUI();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void UpdateInventoryUI()
    {
        if (PlayerDataManager.Instance == null || itemContainer == null) return;

        foreach (Transform t in itemContainer)
            Destroy(t.gameObject);

        if (currencyText != null)
            currencyText.text = "Gold: " + PlayerDataManager.Instance.playerCurrency;

        List<PlayerDataManager.InventoryItem> items = PlayerDataManager.Instance.inventory;

        foreach (var item in items)
        {
            GameObject slot = Instantiate(itemSlotPrefab, itemContainer);

            var nameTxt = slot.transform.Find("ItemName")?.GetComponent<TextMeshProUGUI>();
            var qtyTxt = slot.transform.Find("Quantity")?.GetComponent<TextMeshProUGUI>();
            var iconImg = slot.transform.Find("Icon")?.GetComponent<UnityEngine.UI.Image>();

            if (nameTxt) nameTxt.text = item.itemName;
            if (qtyTxt) qtyTxt.text = "x" + item.quantity;
            if (iconImg) iconImg.sprite = GetItemIcon(item.itemID);
        }
    }

    private Sprite GetItemIcon(int itemID)
    {
        return ItemDatabase.Instance != null ? ItemDatabase.Instance.GetIcon(itemID) : null;
    }
}
