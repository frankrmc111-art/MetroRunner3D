using System.Collections.Generic;
using UnityEngine;

public class TileSpawner : MonoBehaviour
{
    [Header("Pooling")]
    [SerializeField] private TrackTile[] tilePrefabs;
    [SerializeField] private int copiesPerPrefab = 3;
    [SerializeField] private int activeTilesOnScreen = 6;
    [SerializeField] private int safeStartTiles = 2;

    [Header("References")]
    [SerializeField] private Transform playerTransform;

    private readonly List<Queue<TrackTile>> pools = new List<Queue<TrackTile>>();
    private readonly List<TrackTile> activeTiles = new List<TrackTile>();
    private float nextSpawnZ;

    private void Start()
    {
        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.Find("Player");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        if (tilePrefabs == null || tilePrefabs.Length == 0 || tilePrefabs[0] == null)
        {
            tilePrefabs = Resources.LoadAll<TrackTile>("Tiles");
            System.Array.Sort(tilePrefabs, (a, b) => string.Compare(a.name, b.name, System.StringComparison.Ordinal));
        }

        if (tilePrefabs == null || tilePrefabs.Length == 0 || playerTransform == null)
            return;

        InitializePools();

        for (int i = 0; i < activeTilesOnScreen; i++)
        {
            int prefabIndex = (i < safeStartTiles || tilePrefabs.Length == 1)
                ? 0
                : Random.Range(1, tilePrefabs.Length);

            SpawnTile(prefabIndex);
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            return;

        if (activeTiles.Count == 0) return;

        TrackTile oldestTile = activeTiles[0];
        if (playerTransform.position.z - 15f > oldestTile.transform.position.z + oldestTile.TileLength)
        {
            RecycleOldestTile();
            int nextIndex = tilePrefabs.Length > 1 ? Random.Range(1, tilePrefabs.Length) : 0;
            SpawnTile(nextIndex);
        }
    }

    private void InitializePools()
    {
        pools.Clear();
        for (int i = 0; i < tilePrefabs.Length; i++)
        {
            Queue<TrackTile> queue = new Queue<TrackTile>();
            for (int j = 0; j < copiesPerPrefab; j++)
            {
                TrackTile tile = Instantiate(tilePrefabs[i], transform);
                tile.PrefabIndex = i;
                tile.gameObject.SetActive(false);
                queue.Enqueue(tile);
            }
            pools.Add(queue);
        }
    }

    private void SpawnTile(int prefabIndex)
    {
        TrackTile tile;
        if (pools[prefabIndex].Count > 0)
        {
            tile = pools[prefabIndex].Dequeue();
        }
        else
        {
            tile = Instantiate(tilePrefabs[prefabIndex], transform);
            tile.PrefabIndex = prefabIndex;
        }

        tile.transform.position = new Vector3(0f, 0f, nextSpawnZ);
        tile.transform.rotation = Quaternion.identity;
        tile.ResetTile();
        tile.gameObject.SetActive(true);

        activeTiles.Add(tile);
        nextSpawnZ += tile.TileLength;
    }

    private void RecycleOldestTile()
    {
        TrackTile oldest = activeTiles[0];
        activeTiles.RemoveAt(0);
        oldest.gameObject.SetActive(false);
        pools[oldest.PrefabIndex].Enqueue(oldest);
    }
}
