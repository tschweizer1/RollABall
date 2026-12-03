using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Randomly spawns clouds inside a spawn area, drifts them across the level,
/// and recycles them once they leave the despawn area.
/// Attach to an empty GameObject. Select it in the Scene view to see the
/// spawn (green) and despawn (red) areas and drag the values in the Inspector.
/// </summary>
public class CloudSpawner : MonoBehaviour
{
    [Header("Cloud Prefabs")]
    [Tooltip("Prefabs with a SpriteRenderer. One is picked at random per spawn.")]
    [SerializeField] private GameObject[] cloudPrefabs;

    [Header("Spawn Area (offset from this object)")]
    [SerializeField] private Vector2 spawnAreaCenter = new Vector2(-15f, 3f);
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(2f, 4f);

    [Header("Despawn Area (offset from this object)")]
    [Tooltip("Clouds are recycled once their position leaves this area. Keep the spawn area inside it.")]
    [SerializeField] private Vector2 despawnAreaCenter = new Vector2(0f, 3f);
    [SerializeField] private Vector2 despawnAreaSize = new Vector2(40f, 10f);

    [Header("Movement")]
    [Tooltip("Direction clouds drift in. (1, 0) = left to right.")]
    [SerializeField] private Vector2 moveDirection = Vector2.right;
    [Tooltip("Random speed (units/second) picked per cloud.")]
    [SerializeField] private Vector2 speedRange = new Vector2(0.3f, 1.0f);
    [Tooltip("Global multiplier for all cloud speeds. Change at runtime with SetSpeedMultiplier.")]
    [SerializeField] private float speedMultiplier = 1f;

    [Header("Spawning")]
    [SerializeField] private Vector2 spawnIntervalRange = new Vector2(2f, 6f);
    [SerializeField] private int maxClouds = 12;
    [Tooltip("Clouds scattered across the despawn area at Start so the sky isn't empty.")]
    [SerializeField] private int initialClouds = 6;

    [Header("Cloud Variation")]
    [SerializeField] private Vector2 scaleRange = new Vector2(0.8f, 1.6f);
    [SerializeField] private Vector2 alphaRange = new Vector2(0.6f, 1f);
    [SerializeField] private bool randomFlipX = true;
    [SerializeField] private string sortingLayerName = "Default";
    [SerializeField] private int sortingOrder = -10;

    private class Cloud
    {
        public Transform transform;
        public float speed;
    }

    private readonly List<Cloud> activeClouds = new List<Cloud>();
    private readonly Stack<GameObject> pool = new Stack<GameObject>();
    private float spawnTimer;

    private void Start()
    {
        if (cloudPrefabs == null || cloudPrefabs.Length == 0)
        {
            Debug.LogWarning("CloudSpawner: no cloud prefabs assigned.", this);
            enabled = false;
            return;
        }

        for (int i = 0; i < initialClouds && activeClouds.Count < maxClouds; i++)
        {
            SpawnCloud(RandomPointInArea(despawnAreaCenter, despawnAreaSize));
        }

        ResetSpawnTimer();
    }

    private void Update()
    {
        // Spawn
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            if (activeClouds.Count < maxClouds)
            {
                SpawnCloud(RandomPointInArea(spawnAreaCenter, spawnAreaSize));
            }
            ResetSpawnTimer();
        }

        // Move + despawn
        Vector2 dir = moveDirection.normalized;
        for (int i = activeClouds.Count - 1; i >= 0; i--)
        {
            Cloud cloud = activeClouds[i];
            cloud.transform.position += (Vector3)(dir * cloud.speed * speedMultiplier * Time.deltaTime);

            if (!IsInsideArea(cloud.transform.position, despawnAreaCenter, despawnAreaSize))
            {
                Despawn(i);
            }
        }
    }

    // ---------- Public API ----------

    /// <summary>Scales every cloud's speed (1 = normal, 0 = frozen).</summary>
    public void SetSpeedMultiplier(float multiplier) => speedMultiplier = multiplier;

    public void SetSpeedRange(float min, float max) => speedRange = new Vector2(min, max);

    public void SetSpawnArea(Vector2 center, Vector2 size)
    {
        spawnAreaCenter = center;
        spawnAreaSize = size;
    }

    public void SetDespawnArea(Vector2 center, Vector2 size)
    {
        despawnAreaCenter = center;
        despawnAreaSize = size;
    }

    // ---------- Internals ----------

    private void SpawnCloud(Vector2 localPos)
    {
        GameObject go = GetFromPool();
        go.transform.SetParent(transform, false);
        go.transform.position = new Vector3(
            transform.position.x + localPos.x,
            transform.position.y + localPos.y,
            go.transform.position.z);

        float scale = Random.Range(scaleRange.x, scaleRange.y);
        float flip = randomFlipX && Random.value > 0.5f ? -1f : 1f;
        go.transform.localScale = new Vector3(scale * flip, scale, 1f);

        SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color c = sr.color;
            c.a = Random.Range(alphaRange.x, alphaRange.y);
            sr.color = c;
            sr.sortingLayerName = sortingLayerName;
            sr.sortingOrder = sortingOrder;
        }

        go.SetActive(true);
        activeClouds.Add(new Cloud
        {
            transform = go.transform,
            speed = Random.Range(speedRange.x, speedRange.y)
        });
    }

    private GameObject GetFromPool()
    {
        if (pool.Count > 0)
        {
            return pool.Pop();
        }
        GameObject prefab = cloudPrefabs[Random.Range(0, cloudPrefabs.Length)];
        return Instantiate(prefab, transform);
    }

    private void Despawn(int index)
    {
        GameObject go = activeClouds[index].transform.gameObject;
        activeClouds.RemoveAt(index);
        go.SetActive(false);
        pool.Push(go);
    }

    private void ResetSpawnTimer()
    {
        spawnTimer = Random.Range(spawnIntervalRange.x, spawnIntervalRange.y);
    }

    private Vector2 RandomPointInArea(Vector2 center, Vector2 size)
    {
        return new Vector2(
            center.x + Random.Range(-size.x * 0.5f, size.x * 0.5f),
            center.y + Random.Range(-size.y * 0.5f, size.y * 0.5f));
    }

    private bool IsInsideArea(Vector3 worldPos, Vector2 center, Vector2 size)
    {
        Vector2 local = (Vector2)(worldPos - transform.position) - center;
        return Mathf.Abs(local.x) <= size.x * 0.5f && Mathf.Abs(local.y) <= size.y * 0.5f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position + (Vector3)spawnAreaCenter, spawnAreaSize);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position + (Vector3)despawnAreaCenter, despawnAreaSize);
    }
}