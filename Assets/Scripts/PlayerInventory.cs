using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class PlayerInventory
{
    private static readonly HashSet<string> items = new HashSet<string>();

    public static void Add(string itemId)
    {
        if (string.IsNullOrEmpty(itemId)) return;
        items.Add(itemId);
        Debug.Log($"Picked up: {itemId}");
    }

    public static bool Has(string itemId) => items.Contains(itemId);

    public static void Remove(string itemId) => items.Remove(itemId);

    public static void Reset() => items.Clear();
}
