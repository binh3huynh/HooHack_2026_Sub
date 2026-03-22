using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;

public class SpawnPlayerPrefabs : NetworkBehaviour
{
    public static SpawnPlayerPrefabs Instance;
    public GameObject playerPrefab;
    public List<Transform> spawnPoints = new List<Transform>();
    public float distanceToInvalidateSpawn = 5f;

    private void Start()
    {
        if (!IsServer)
            return;

        Instance = this;
        List<Transform> initialSpawns = spawnPoints.ToArray().ToList();

        foreach (var id in NetworkManager.Singleton.ConnectedClientsIds)
        {
            Transform spawn = initialSpawns[Random.Range(0, initialSpawns.Count)];

            GameObject playerInstance = Instantiate(
                playerPrefab,
                spawn.position,
                spawn.rotation
            );

            initialSpawns.Remove(spawn);
            playerInstance.GetComponent<NetworkObject>().SpawnWithOwnership(id, true);
        }
    }

    public Transform GetBestPossibleSpawn()
    {
        List<Transform> allAlivePlayers = PlayerHealth.GetAllAlivePlayers();

        Transform bestValidSpawn = null;

        // Step 1: Find any spawn with NO players nearby
        List<Transform> spawnsToCheck = spawnPoints.ToArray().ToList();

        while(spawnsToCheck.Count > 0) 
        {
            Transform spawn = spawnsToCheck[Random.Range(0, spawnsToCheck.Count)];
            bool isValid = true;

            foreach (var player in allAlivePlayers)
            {
                float dist = Vector3.Distance(spawn.position, player.position);

                if (dist < distanceToInvalidateSpawn)
                {
                    isValid = false;
                    break;
                }
            }

            if (isValid)
            {
                return spawn; // immediately use a safe spawn
            }
            else
            {
                spawnsToCheck.Remove(spawn);
            }
        }

        // Step 2: If none are safe, pick the one FARTEST from players
        float bestDistanceScore = float.MinValue;

        foreach (var spawn in spawnPoints)
        {
            float closestPlayerDist = float.MaxValue;

            foreach (var player in allAlivePlayers)
            {
                float dist = Vector3.Distance(spawn.position, player.position);
                if (dist < closestPlayerDist)
                    closestPlayerDist = dist;
            }

            // If no players exist, just return first spawn
            if (allAlivePlayers.Count == 0)
                return spawn;

            if (closestPlayerDist > bestDistanceScore)
            {
                bestDistanceScore = closestPlayerDist;
                bestValidSpawn = spawn;
            }
        }

        return bestValidSpawn != null ? bestValidSpawn : spawnPoints[0];
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;

        foreach (var t in spawnPoints)
        {
            if (t != null)
                Gizmos.DrawWireSphere(t.position, distanceToInvalidateSpawn);
        }
    }
}