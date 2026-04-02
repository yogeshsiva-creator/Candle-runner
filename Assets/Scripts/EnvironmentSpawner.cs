using UnityEngine;
using System.Collections.Generic;

public class EnvironmentSpawner : MonoBehaviour
{
    public GameObject[] environmentPrefabs;
    public Transform player;

    public float pieceLength = 30f;
    public int piecesOnScreen = 5;

    // Height step you control in Inspector
    public float heightStep = 2f;

    float spawnZ = 0;
    float currentHeight = 0;

    List<GameObject> activePieces = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < piecesOnScreen; i++)
        {
            SpawnPiece();
        }
    }

    void Update()
    {
        if (player.position.z > spawnZ - (piecesOnScreen * pieceLength))
        {
            SpawnPiece();
            DeletePiece();
        }
    }

    void SpawnPiece()
    {
        int prefabIndex = Random.Range(0, environmentPrefabs.Length);

        Vector3 spawnPosition = new Vector3(
            environmentPrefabs[prefabIndex].transform.position.x,
            currentHeight,
            spawnZ
        );

        GameObject piece = Instantiate(environmentPrefabs[prefabIndex], spawnPosition, Quaternion.identity);

        activePieces.Add(piece);

        spawnZ += pieceLength;

        // Increase height for next tile
        currentHeight += heightStep;
    }

    void DeletePiece()
    {
        //Destroy(activePieces[0]);
        //activePieces.RemoveAt(0);
    }
}