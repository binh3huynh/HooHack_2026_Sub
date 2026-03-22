using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class MeshRandomizer : NetworkBehaviour
{
    public List<GameObject> choices;
    public NetworkVariable<int> meshIndex = new NetworkVariable<int>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> enableBool = new NetworkVariable<bool>(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            RandomizeMesh();

        EnableOne();

        meshIndex.OnValueChanged += (oldVal, newVal) => EnableOne();
        enableBool.OnValueChanged += (oldVal, newVal) => EnableOne();
    }

    public void RandomizeMesh()
    {
        if (choices == null || choices.Count == 0)
            return;

        meshIndex.Value = Random.Range(0, choices.Count);
    }

    public void EnableOne()
    {
        if (choices == null || choices.Count == 0)
            return;

        for (int i = 0; i < choices.Count; i++)
        {
            if (choices[i] == null) continue;

            bool shouldBeActive =  !IsOwner && enableBool.Value && (i == meshIndex.Value); 
            choices[i].SetActive(shouldBeActive);
        }
    }
}