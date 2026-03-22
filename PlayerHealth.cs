using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : NetworkBehaviour, IHealth
{
    private static List<PlayerHealth> playerHealths = new List<PlayerHealth>();

    public bool IsAlive { get; private set; } = true;

    [SerializeField] private float respawnTime = 10f;
    [SerializeField] private Image blackout;

    private CharacterController controller;
    private PlayerMovement movement;

    private void Awake()
    {
        playerHealths.Add(this);

        controller = GetComponent<CharacterController>();
        movement = GetComponent<PlayerMovement>();
    }

    [ServerRpc(RequireOwnership = false)]
    public void TakeDamageServerRpc(ulong damagerId)
    {
        if (!IsAlive)
            return;

        TakeDamage(damagerId);
    }

    public void TakeDamage(ulong damagerId)
    {
        if (!IsServer || !IsAlive)
            return;

        Die(damagerId);
    }

    public void Die(ulong killerId)
    {
        if (!IsServer || !IsAlive)
            return;

        IsAlive = false;

        int loss = 0;

        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(OwnerClientId, out var victimClient))
        {
            if (victimClient.PlayerObject != null)
            {
                PlayerBounty victimBounty = victimClient.PlayerObject.GetComponent<PlayerBounty>();
                loss = victimBounty.GetBountyLossOnDeath();
                victimBounty.RemoveBounty(loss);
            }
        }

        // Reward killer
        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(killerId, out var killerClient))
        {
            if (killerClient.PlayerObject != null)
            {
                PlayerBounty killerBounty = killerClient.PlayerObject.GetComponent<PlayerBounty>();
                killerBounty.AddBounty(loss);
            }
        }

        // Disable player
        SetPlayerEnabledClientRpc(false);

        // Disable mesh randomizer
        GetComponentInChildren<MeshRandomizer>().enableBool.Value = false;
        GetComponentInChildren<MeshRandomizer>().RandomizeMesh();

        // Start respawn
        StartCoroutine(RespawnCoroutine());
    }

    private IEnumerator RespawnCoroutine()
    {
        float timer = respawnTime + Random.Range(-2f, 2f);

        // Tell client to start UI countdown
        StartRespawnUICountdownClientRpc(timer);

        int decoyCount = 3;
        for(int i = 0; i < decoyCount; i++)
        {
            NpcSpawner.Instance.SpawnRandomNpc(respawnTime + Random.Range(-2f, 2f));
        }

        bool teleported = false;
        Transform spawn = null;

        while (timer > 0f)
        {
            timer -= Time.deltaTime;
            if (timer < 1f && !teleported)
            {
                spawn = SpawnPlayerPrefabs.Instance.GetBestPossibleSpawn();
                GetComponent<PlayerMovement>().TeleportClientRpc(spawn.position);
                teleported = true;
            }
            yield return null;
        }

        if (!teleported)
        {
            spawn = SpawnPlayerPrefabs.Instance.GetBestPossibleSpawn();
            GetComponent<PlayerMovement>().TeleportClientRpc(spawn.position);
        }

        Respawn(spawn.position);
    }

    private void Respawn(Vector3 spawnLocation)
    {      
        IsAlive = true;

        // Re-enable player
        SetPlayerEnabledClientRpc(true);
    }

    public static List<Transform> GetAllAlivePlayers()
    {
        List<Transform> retList = new List<Transform>();
        foreach (var health in playerHealths)
        {
            if(health.IsAlive)
                retList.Add(health.transform);  
        }

        return retList;
    }

    [ClientRpc]
    private void SetPlayerEnabledClientRpc(bool enabled)
    {
        if (controller != null)
            controller.enabled = enabled;

        if (movement != null)
            movement.enabled = enabled;

        GetComponentInChildren<MeshRandomizer>().enableBool.Value = true;

        if (IsOwner)
        {
            GetComponentInChildren<AudioListener>().enabled = enabled;  

            Color _color = blackout.color;
            if (enabled)
                _color.a = 0f;
            else
                _color.a = 1f;

            blackout.color = _color;    
        }
    }

    private void SetMeshRenderersTo(bool _enabled)
    {
        MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer renderer in renderers)
        {
            renderer.enabled = _enabled;
        }
    }

    [ClientRpc]
    private void StartRespawnUICountdownClientRpc(float time)
    {
        if (!IsOwner)
            return;

        RespawnUI.Instance.StartCountdown(time);
    }

    void OnDestroy()
    {
        playerHealths.Remove(this);
    }
}