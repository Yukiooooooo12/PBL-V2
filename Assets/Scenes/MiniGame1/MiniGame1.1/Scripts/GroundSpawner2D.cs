using System.Collections.Generic;
using UnityEngine;

public class GroundSpawner2D : MonoBehaviour
{
    [Header("Ground Settings")]
    public GameObject[] groundPrefabs;
    public float tileLength = 20f;
    public int numberOfTiles = 4;
    public float safeZone = 25f;

    [Header("References")]
    public Transform playerTransform;

    private float spawnX = 0f;
    private List<GameObject> activeTiles = new List<GameObject>();

    private void Start()
    {
        if (playerTransform == null)
        {
            var player = FindFirstObjectByType<PlayerController2D>();
            if (player != null) playerTransform = player.transform;
        }

        for (int i = 0; i < numberOfTiles; i++)
        {
            if (groundPrefabs != null && groundPrefabs.Length > 0)
                SpawnTile(i == 0 ? 0 : Random.Range(0, groundPrefabs.Length));
            else
                SpawnFallbackTile();
        }
    }

    private void Update()
    {
        if (playerTransform == null) return;

        if (playerTransform.position.x - safeZone > spawnX - (numberOfTiles * tileLength))
        {
            if (groundPrefabs != null && groundPrefabs.Length > 0)
                SpawnTile(Random.Range(0, groundPrefabs.Length));
            else
                SpawnFallbackTile();

            DeleteOldestTile();
        }
    }

    private void SpawnTile(int tileIndex)
    {
        GameObject go = Instantiate(groundPrefabs[tileIndex], new Vector3(spawnX, 0f, 0f), Quaternion.identity);
        activeTiles.Add(go);
        spawnX += tileLength;
    }

    private void SpawnFallbackTile()
    {
        GameObject go = new GameObject("GroundTile");
        go.transform.position = new Vector3(spawnX + (tileLength * 0.5f), -2f, 0f);
        go.transform.localScale = new Vector3(tileLength, 1f, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        Texture2D tex = Texture2D.whiteTexture;
        sr.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), tex.width);
        sr.color = Color.gray;

        go.AddComponent<BoxCollider2D>();
        activeTiles.Add(go);
        spawnX += tileLength;
    }

    private void DeleteOldestTile()
    {
        Destroy(activeTiles[0]);
        activeTiles.RemoveAt(0);
    }
}