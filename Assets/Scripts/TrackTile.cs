using System.Collections.Generic;
using UnityEngine;

public class TrackTile : MonoBehaviour
{
    [SerializeField] private float tileLength = 30f;

    private readonly List<CoinSpin> coins = new List<CoinSpin>();
    private readonly List<PowerUp> powerUps = new List<PowerUp>();
    private readonly List<GameObject> obstacles = new List<GameObject>();

    public float TileLength => tileLength;
    public int PrefabIndex { get; set; }

    private void Awake()
    {
        CacheItems(transform);
    }

    private void CacheItems(Transform parent)
    {
        foreach (Transform child in parent)
        {
            CoinSpin coin = child.GetComponent<CoinSpin>();
            if (coin != null)
                coins.Add(coin);

            PowerUp pu = child.GetComponent<PowerUp>();
            if (pu != null)
                powerUps.Add(pu);

            if (child.CompareTag("Obstacle"))
                obstacles.Add(child.gameObject);

            if (child.childCount > 0)
                CacheItems(child);
        }
    }

    public void ResetTile()
    {
        for (int i = 0; i < coins.Count; i++)
        {
            if (coins[i] != null)
                coins[i].ResetCoin();
        }

        for (int i = 0; i < powerUps.Count; i++)
        {
            if (powerUps[i] != null)
                powerUps[i].ResetPowerUp();
        }

        for (int i = 0; i < obstacles.Count; i++)
        {
            if (obstacles[i] != null)
                obstacles[i].SetActive(true);
        }
    }
}
