// © 2019 Flying Saci Game Studio
// written by Sylker Teles
// Modified: proximity opening + proximity-with-key + robust player lookup + +40 currency reward
//           + combined mode (Proximity OR Collision)

using System;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// The Loot class.
/// </summary>
[Serializable]
public class Loot
{
    /// <summary>The loot GameObject prefab.</summary>
    public GameObject loot;

    /// <summary>The loot drop chance. 0 to 1 (i.e., 0–100%).</summary>
    [Range(0, 1)] public float dropChance;
}

/// <summary>
/// How the box can be opened.
/// </summary>
public enum OpeningMethods
{
    OpenOnCollision,
    OpenOnKeyPress,
    OpenOnTouch,
    OpenOnProximity,            // auto opens when within openDistance
    OpenOnProximityKeyPress,    // requires key press when within openDistance
    OpenOnProximityOrCollision  // NEW: opens on proximity OR collision
}

/// <summary>
/// Loot Box class.
/// </summary>
public class LootBox : MonoBehaviour
{
    public OpeningMethods openingMethod;

    public string playerTag = "Player";

    public KeyCode keyCode = KeyCode.Space;

    public bool bouncingBox = true;

    public bool closeOnExit;

    [Min(0f)] public float openDistance = 5f;

    public List<Loot> boxContents = new List<Loot>();

    private bool isPlayerAround;

    public bool isOpen { get; set; }

    Animator animator;

    public Transform playerTransform;

    public event Action<GameObject[]> OnBoxOpen;

    void Start()
    {
        animator = GetComponent<Animator>();

        if (playerTransform == null)
        {
            var playerObj = GameObject.FindGameObjectWithTag(playerTag);
            if (playerObj) playerTransform = playerObj.transform;
        }

        BounceBox(bouncingBox);
    }

    void Update()
    {
        if (playerTransform == null)
        {
            var p = GameObject.FindGameObjectWithTag(playerTag);
            if (p) playerTransform = p.transform;
        }

        // 1) OpenOnKeyPress (collision based)
        if (openingMethod == OpeningMethods.OpenOnKeyPress && isPlayerAround)
        {
            if (Input.GetKeyDown(keyCode)) Open();
        }

        bool modeUsesProximity =
            openingMethod == OpeningMethods.OpenOnProximity ||
            openingMethod == OpeningMethods.OpenOnProximityKeyPress ||
            openingMethod == OpeningMethods.OpenOnProximityOrCollision;

        if (modeUsesProximity && playerTransform != null)
        {
            bool within = IsWithinProximity();

            if (within)
            {
                if (openingMethod == OpeningMethods.OpenOnProximity)
                {
                    Open();
                }
                else if (openingMethod == OpeningMethods.OpenOnProximityKeyPress)
                {
                    if (Input.GetKeyDown(keyCode)) Open();
                }
                else if (openingMethod == OpeningMethods.OpenOnProximityOrCollision)
                {
                    Open();
                }
            }
            else if (closeOnExit && isOpen)
            {
                Close();
            }
        }
    }

    private bool IsWithinProximity()
    {
        Vector3 delta = playerTransform.position - transform.position;
        return delta.sqrMagnitude <= (openDistance * openDistance);
    }

    public void BounceBox(bool bounceIt)
    {
        if (animator) animator.SetBool("bounce", bounceIt);
    }

    public void Open()
    {
        if (isOpen) return;
        isOpen = true;

        if (animator) animator.Play("Open");

        List<GameObject> loots = new List<GameObject>();

        foreach (Loot loot in boxContents)
        {
            float chance = UnityEngine.Random.Range(0.0f, 1.0f);
            if (loot.dropChance >= chance)
            {
                loots.Add(loot.loot);
            }
        }

        boxContents.Clear();

        OnBoxOpen?.Invoke(loots.ToArray());

        // Reward currency
        if (PlayerDataManager.Instance != null)
        {
            PlayerDataManager.Instance.playerCurrency += 40;
            UnityEngine.Debug.Log("Treasure opened! +40 currency added.");
        }
    }

    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;

        if (animator) animator.Play("Close");
    }

    private void OnMouseDown()
    {
        if (openingMethod != OpeningMethods.OpenOnTouch) return;
        Open();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (openingMethod == OpeningMethods.OpenOnTouch) return;

        if (openingMethod == OpeningMethods.OpenOnKeyPress)
        {
            if (collision.gameObject.CompareTag(playerTag))
                isPlayerAround = true;
            return;
        }

        if (collision.gameObject.CompareTag(playerTag))
        {
            if (openingMethod == OpeningMethods.OpenOnCollision ||
                openingMethod == OpeningMethods.OpenOnProximityOrCollision)
            {
                Open();
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (!collision.gameObject.CompareTag(playerTag)) return;

        if (openingMethod == OpeningMethods.OpenOnKeyPress)
        {
            isPlayerAround = false;
        }

        if (closeOnExit)
        {
            if (openingMethod == OpeningMethods.OpenOnCollision)
            {
                Close();
            }
            else if (openingMethod == OpeningMethods.OpenOnProximityOrCollision)
            {
                bool within = playerTransform != null && IsWithinProximity();
                if (!within) Close();
            }
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (openingMethod == OpeningMethods.OpenOnProximity ||
            openingMethod == OpeningMethods.OpenOnProximityKeyPress ||
            openingMethod == OpeningMethods.OpenOnProximityOrCollision)
        {
            Gizmos.matrix = Matrix4x4.identity;
            Gizmos.DrawWireSphere(transform.position, openDistance);
        }
    }
#endif
}
