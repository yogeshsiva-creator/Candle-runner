using UnityEngine;

public class MasterSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public GameObject obstaclePrefab;
    public GameObject swordPrefab;

    // ✅ ADD THIS
    public GameObject degradationPrefab;

    [Header("Spawn Settings")]
    public float firstSpawnDistance = 15f;
    public float spawnDistance = 40f;
    public float distanceBetweenRows = 25f;

    // ✅ ADD THIS
    public float degradationInterval = 100f;
    private float nextDegradationZ;

    [Header("Environment Settings")]
    public float pieceLength = 106f;
    public float heightStep = 4.5f;

    private float[] lanes = { -2f, 0f, 2f };
    private float nextSpawnZ;
    private int lastLane = -1;

    void Start()
    {
        nextSpawnZ = player.position.z + firstSpawnDistance;

        // ✅ INIT degradation spawn
        nextDegradationZ = player.position.z + degradationInterval;

        // Spawn first rows
        for (int i = 0; i < 3; i++)
        {
            SpawnRow();
            nextSpawnZ += distanceBetweenRows;
        }
    }

    void Update()
    {
        // Obstacles (already correct)
        if (player.position.z > nextSpawnZ - spawnDistance)
        {
            SpawnRow();
            nextSpawnZ += distanceBetweenRows;
        }

        // ✅ FIXED: Spawn degradation ahead of player
        if (player.position.z > nextDegradationZ - spawnDistance)
        {
            SpawnDegradation();
            nextDegradationZ += degradationInterval;
        }
    }

    void SpawnRow()
    {
        int laneIndex;

        do
        {
            laneIndex = Random.Range(0, lanes.Length);
        }
        while (laneIndex == lastLane);

        lastLane = laneIndex;

        Vector3 spawnPos = new Vector3(
            lanes[laneIndex],
            200f,
            nextSpawnZ
        );

        RaycastHit hit;

        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 1000f))
        {
            spawnPos.y = hit.point.y + 0.5f;
        }

        int type = Random.Range(0, 2);

        if (type == 0)
        {
            Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
        }
        else
        {
            Quaternion swordRotation = Quaternion.Euler(0f, 0f, 90f);
            Instantiate(swordPrefab, spawnPos, swordRotation);
        }
    }

    // ✅ NEW FUNCTION
    void SpawnDegradation()
    {
        // ✅ Always center lane (no random)
        float centerLane = 0f;

        Vector3 spawnPos = new Vector3(
            centerLane,
            200f,
            nextDegradationZ
        );

        RaycastHit hit;

        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 1000f))
        {
            spawnPos.y = hit.point.y + 0.5f;
        }

        Instantiate(degradationPrefab, spawnPos, Quaternion.identity);
    }
}