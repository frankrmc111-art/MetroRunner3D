using System.Collections.Generic;
using UnityEngine;

public class TrackTile : MonoBehaviour
{
    [SerializeField] private float tileLength = 30f;

    private readonly List<GameObject> coins = new List<GameObject>();

    public float TileLength => tileLength;
    public int PrefabIndex { get; set; }

    private void Awake()
    {
        CacheCoins(transform);
    }

    private void CacheCoins(Transform parent)
    {
        foreach (Transform child in parent)
        {
            if (child.CompareTag("Coin"))
                coins.Add(child.gameObject);

            if (child.childCount > 0)
                CacheCoins(child);
        }
    }

    public void ResetTile()
    {
        for (int i = 0; i < coins.Count; i++)
        {
            if (coins[i] != null)
                coins[i].SetActive(true);
        }
    }
}
