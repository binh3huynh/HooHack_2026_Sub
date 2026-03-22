using System.Text;
using TMPro;
using Unity.Netcode;
using UnityEngine;

public class LobbyTextManager : MonoBehaviour
{
    public TMP_Text textBox;

    private void Update()
    {
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsListening)
            return;

        UpdateLobbyText();
    }

    private void UpdateLobbyText()
    {
        StringBuilder sb = new StringBuilder();

        sb.AppendLine("=== LOBBY ===");
        sb.AppendLine("Join Code: " + GetJoinCode());
        sb.AppendLine();

        foreach (var netObj in NetworkManager.Singleton.SpawnManager.SpawnedObjectsList)
        {
            PlayerName playerName = netObj.GetComponent<PlayerName>();

            if (playerName == null)
                continue;

            string name = playerName.GetPlayerName();
            ulong id = netObj.OwnerClientId;

            sb.AppendLine("- " + name + $" (ID: {id})");
        }

        textBox.text = sb.ToString();
    }

    private string GetJoinCode()
    {
        return TestRelay.GetJoinCode(); // placeholder
    }
}