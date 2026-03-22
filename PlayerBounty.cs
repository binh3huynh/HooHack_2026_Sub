using Unity.Netcode;
using UnityEngine;

public class PlayerBounty : NetworkBehaviour
{
    public NetworkVariable<int> Bounty = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            Bounty.OnValueChanged += OnBountyChanged;
        }
    }

    private void OnBountyChanged(int oldValue, int newValue)
    {
        if (IsOwner)
        {
            // Update your UI here
            Debug.Log($"My bounty: {newValue}");
            BountyUI.Instance.SetBounty(newValue);
        }
    }

    // --- SERVER ONLY API ---

    public void AddBounty(int amount)
    {
        if (!IsServer) return;

        Bounty.Value += amount;
    }

    public void RemoveBounty(int amount)
    {
        if (!IsServer) return;

        Bounty.Value = Bounty.Value - amount;
    }

    public int GetBountyLossOnDeath()
    {
        if (Bounty.Value < 0)
            return 1000;
        return Mathf.Max(Bounty.Value / 2, 1000);
    }

    public int GetBounty(bool resetValueAfter = false)
    {
        if (resetValueAfter)
        {
            int copy = Bounty.Value;
            Bounty.Value = 0;
            return copy;
        }
        else
        {
            return Bounty.Value;
        }
    }
}