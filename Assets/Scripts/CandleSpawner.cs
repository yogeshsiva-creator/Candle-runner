using System.Collections.Generic;
using UnityEngine;

public class CandleSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject candlePrefab;
    public Transform player;

    [Header("Spawn Settings")]
    public int candlesOnScreen = 5;
    public float distanceBetween = 25f;

    [Header("Environment Settings")]
    public float pieceLength = 106f;
    public float heightStep = 4.5f;

    private float[] lanes = { -2f, 0f, 2f };
    private int lastLane = -1;

    private float spawnZ;

    private List<GameObject> activeCandles = new List<GameObject>();

    void Start()
    {
        spawnZ = player.position.z;

        for (int i = 0; i < candlesOnScreen; i++)
        {
            SpawnCandle();
        }
    }

    void Update()
    {
        if (activeCandles.Count == 0) return;

        if (activeCandles[0] == null)
        {
            activeCandles.RemoveAt(0);
            return;
        }

        if (player.position.z + (candlesOnScreen * distanceBetween) > spawnZ)
        {
            SpawnCandle();

            DeleteCandle(); // always check instead of count-based delete
        }
    }

    void SpawnCandle()
    {
        int randomLane;

        do
        {
            randomLane = Random.Range(0, lanes.Length);
        }
        while (randomLane == lastLane);

        lastLane = randomLane;

        // Start spawn position high above the platform
        Vector3 spawnPos = new Vector3(
         lanes[randomLane],
         200f,
          spawnZ + (distanceBetween / 2f) // ✅ shift between obstacles
          );

        // Raycast downward to detect platform height
        RaycastHit hit;

        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 1000f))
        {
            spawnPos.y = hit.point.y;
        }

        GameObject newCandle = Instantiate(candlePrefab, spawnPos, Quaternion.identity);

        activeCandles.Add(newCandle);

        spawnZ += distanceBetween;
    }

    void DeleteCandle()
    {
        if (activeCandles.Count == 0) return;

        GameObject first = activeCandles[0];

        // ✅ Only delete if it is BEHIND the player
        if (first != null && first.transform.position.z < player.position.z - 10f)
        {
            Destroy(first);
            activeCandles.RemoveAt(0);
        }
    }

    public void ResetSpawner()
    {
        foreach (GameObject candle in activeCandles)
        {
            if (candle != null)
                Destroy(candle);
        }

        activeCandles.Clear();
        lastLane = -1;

        spawnZ = player.position.z;

        for (int i = 0; i < candlesOnScreen; i++)
        {
            SpawnCandle();
        }
    }
}