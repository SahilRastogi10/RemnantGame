using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance;

    [Header("Player Data")]
    public int playerCurrency = 100;

    [Header("Inventory")]
    public List<InventoryItem> inventory = new List<InventoryItem>();

    [Header("Scene Tracking")]
    public string LastSceneName;

    [Header("Player Spawn Data")]
    public Vector3 lastPlayerPosition;
    public bool hasSavedPosition = false;

    private PlayerHealth playerHealth;

    [Serializable]
    public class InventoryItem
    {
        public int itemID;
        public string itemName;
        public int quantity;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
        if (playerHealth == null)
            UnityEngine.Debug.LogWarning("PlayerHealth not found at start. Will try again later.");
    }

    // ----------------- Currency -----------------

    public bool CanAfford(int cost) => playerCurrency >= cost;

    public void SpendCurrency(int cost)
    {
        playerCurrency -= cost;
        if (playerCurrency < 0) playerCurrency = 0;
    }

    // ----------------- Inventory -----------------

    public void AddItem(string itemName, int itemID = -1)
    {
        var existingItem = inventory.Find(i => i.itemID == itemID && i.itemName == itemName);

        if (existingItem != null)
        {
            existingItem.quantity++;
        }
        else
        {
            inventory.Add(new InventoryItem
            {
                itemID = itemID,
                itemName = itemName,
                quantity = 1
            });
        }

        UnityEngine.Debug.Log($"Added item: {itemName} (ID: {itemID})");
    }

    public bool HasItem(int itemID, int amount = 1)
    {
        var item = inventory.Find(i => i.itemID == itemID);
        return item != null && item.quantity >= amount;
    }

    public bool ConsumeItem(int itemID, int amount = 1)
    {
        var item = inventory.Find(i => i.itemID == itemID);
        if (item == null || item.quantity < amount)
            return false;

        item.quantity -= amount;

        if (item.quantity <= 0)
            inventory.Remove(item);

        return true;
    }

    // ----------------- Health Pack Use -----------------

    public bool TryUseHealthPack(int itemID, int healAmount = 20)
    {
        if (!HasItem(itemID, 1))
        {
            UnityEngine.Debug.Log("No health pack available to use.");
            return false;
        }

        if (playerHealth == null)
            playerHealth = FindObjectOfType<PlayerHealth>();

        if (playerHealth == null)
        {
            UnityEngine.Debug.LogWarning("PlayerHealth not found. Cannot use health pack.");
            return false;
        }

        if (playerHealth.currentHealth >= playerHealth.maxHealth)
        {
            UnityEngine.Debug.Log("Health already full. Health pack not consumed.");
            return false;
        }

        int before = playerHealth.currentHealth;

        playerHealth.Heal(Mathf.Abs(healAmount));

        if (playerHealth.currentHealth > before)
        {
            ConsumeItem(itemID, 1);
            UnityEngine.Debug.Log($"Used health pack (ID {itemID}). {before} -> {playerHealth.currentHealth}");
            return true;
        }

        return false;
    }

    // ----------------- Scene / Position Data -----------------

    public void SaveLastScene()
    {
        LastSceneName = SceneManager.GetActiveScene().name;
    }

    public void SavePlayerPosition(Vector3 pos)
    {
        lastPlayerPosition = pos;
        hasSavedPosition = true;
    }

    public void RestorePlayerPosition(GameObject player)
    {
        if (hasSavedPosition)
        {
            player.transform.position = lastPlayerPosition;
            hasSavedPosition = false;
        }
    }
}
