using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class NpcSpawner : NetworkBehaviour
{
    public static NpcSpawner Instance;

    [SerializeField] private List<GameObject> npcPrefabs = new List<GameObject>();

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// Spawns a random NPC from the prefab list after a delay.
    /// Must be called on the server.
    /// </summary>
    public void SpawnRandomNpc(float timeDelayInSeconds)
    {
        if (!IsServer)
            return;

        StartCoroutine(SpawnAfterDelay(timeDelayInSeconds));
    }

    private IEnumerator SpawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (npcPrefabs == null || npcPrefabs.Count == 0)
        {
            Debug.LogWarning("NpcSpawner: No NPC prefabs assigned.");
            yield break;
        }

        if (SpawnPlayerPrefabs.Instance == null)
        {
            Debug.LogWarning("NpcSpawner: SpawnPlayerPrefabs instance not found.");
            yield break;
        }

        GameObject prefab = npcPrefabs[Random.Range(0, npcPrefabs.Count)];
        Transform spawnPoint = SpawnPlayerPrefabs.Instance.GetBestPossibleSpawn();

        GameObject npcInstance = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
        npcInstance.GetComponent<NetworkObject>().Spawn();
    }
}