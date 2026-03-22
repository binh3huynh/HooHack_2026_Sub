using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class NpcHealth : NetworkBehaviour, IHealth
{
    public bool IsAlive { get; private set; } = true;

    [Tooltip("Bounty awarded to the killing player. Can be negative to penalize.")]
    [SerializeField] private int bounty = 100;

    [ServerRpc(RequireOwnership = false)]
    public void TakeDamageServerRpc(ulong damagerId)
    {
        if (!IsAlive)
            return;

        Die(damagerId);
    }

    public void Die(ulong killerId)
    {
        if (!IsServer || !IsAlive)
            return;

        IsAlive = false;

        // Modify the killer's bounty by this NPC's bounty value (can be negative)
        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(killerId, out var killerClient))
        {
            if (killerClient.PlayerObject != null)
            {
                PlayerBounty killerBounty = killerClient.PlayerObject.GetComponent<PlayerBounty>();
                if (killerBounty != null)
                {
                    if (bounty >= 0)
                        killerBounty.AddBounty(bounty);
                    else
                        killerBounty.RemoveBounty(-bounty);
                }
            }
        }

        DespawnClientRpc();
    }

    [ClientRpc]
    private void DespawnClientRpc()
    {
        // Optionally play a death effect or animation here before despawning
        if (IsServer)
            GetComponent<NetworkObject>().Despawn();
    }
}