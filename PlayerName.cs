using Unity.Netcode;
using Unity.Collections;
using UnityEngine;

public class PlayerName : NetworkBehaviour
{
    private NetworkVariable<FixedString32Bytes> playerName =
        new NetworkVariable<FixedString32Bytes>(
            "Player",
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            PlayerNameInput.SubmitName();
        }
    }

    public string GetPlayerName()
    {
        return playerName.Value.ToString();
    }

    public void SetName(string newName)
    {
        if (IsOwner)
        {
            SetNameServerRpc(newName);
        }
    }

    [ServerRpc]
    private void SetNameServerRpc(string newName)
    {
        Debug.Log("Setting name to " + newName);
        playerName.Value = newName;
    }
}