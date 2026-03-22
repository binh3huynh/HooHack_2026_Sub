using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.Netcode;

/// <summary>
/// Attach this to a networked GameObject in your end-lobby scene.
/// The server collects all player data and broadcasts it to every client.
/// </summary>
public class EndScreenManager : NetworkBehaviour
{
    [Header("UI References")]
    [Tooltip("The TextMeshPro component that shows the results")]
    public TMP_Text displayText;

    [Header("Timing")]
    [Tooltip("Delay before the first line appears (seconds)")]
    public float introDelay = 0.8f;

    [Tooltip("Delay between each player's line appearing (seconds)")]
    public float lineSeparationDelay = 0.6f;

    [Tooltip("How fast each character types out (seconds per character)")]
    public float typewriterSpeed = 0.03f;

    [Tooltip("Pause after the header before listing players")]
    public float postHeaderDelay = 0.4f;

    [Header("Style")]
    [Tooltip("Color used for the #1 ranked player's line (rich text hex, no #)")]
    public string goldColor = "FFD700";

    [Tooltip("Color used for the #2 ranked player")]
    public string silverColor = "C0C0C0";

    [Tooltip("Color used for the #3 ranked player")]
    public string bronzeColor = "CD7F32";

    [Tooltip("Default color for all other players")]
    public string defaultColor = "FFFFFF";

    public override void OnNetworkSpawn()
    {
        // Only the server collects and broadcasts the data
        if (IsServer)
        {
            Debug.Log("Sending results data");
            SendResultsToClientRpc(GatherPlayerData());
        }
    }

    // ---------------------------------------------------------------
    // Server → All Clients
    // ---------------------------------------------------------------

    /// <summary>
    /// Server collects all player data and sends it to every client at once.
    /// </summary>
    [ClientRpc]
    private void SendResultsToClientRpc(PlayerResultData[] results)
    {
        Debug.Log("Received results data");
        StartCoroutine(AnimateResults(results));
    }

    // ---------------------------------------------------------------
    // Data gathering (server only)
    // ---------------------------------------------------------------

    private PlayerResultData[] GatherPlayerData()
    {
        var list = new List<PlayerResultData>();

        foreach (var kvp in NetworkManager.Singleton.ConnectedClients)
        {
            var clientData = kvp.Value;
            if (clientData.PlayerObject == null) continue;

            string name = clientData.PlayerObject.TryGetComponent(out PlayerName nameComp)
                ? nameComp.GetPlayerName()
                : $"Player {kvp.Key}";

            int bounty = clientData.PlayerObject.TryGetComponent(out PlayerBounty bountyComp)
                ? bountyComp.GetBounty()
                : 0;

            list.Add(new PlayerResultData { name = name, bounty = bounty });
        }

        // Sort server-side so clients receive pre-sorted data
        list.Sort((a, b) => b.bounty.CompareTo(a.bounty));

        return list.ToArray();
    }

    // ---------------------------------------------------------------
    // Animation (runs on all clients)
    // ---------------------------------------------------------------

    private IEnumerator AnimateResults(PlayerResultData[] players)
    {
        displayText.text = "";

        yield return new WaitForSeconds(introDelay);

        yield return StartCoroutine(TypewriterAppend(BuildHeader()));
        yield return new WaitForSeconds(postHeaderDelay);

        if (players.Length == 1)
        {
            yield return StartCoroutine(TypewriterAppend("<color=#FFD700>Solo run complete!</color>\n\n"));
        }

        for (int i = 0; i < players.Length; i++)
        {
            string line = BuildPlayerLine(i, players[i].name, players[i].bounty);
            yield return StartCoroutine(TypewriterAppend(line));
            yield return new WaitForSeconds(lineSeparationDelay);
        }

        yield return StartCoroutine(TypewriterAppend(BuildFooter()));
    }

    // ---------------------------------------------------------------
    // String builders
    // ---------------------------------------------------------------

    private string BuildHeader()
    {
        return
            $"<color=#FFD700><size=130%>══════════════════</size></color>\n" +
            $"<color=#FFD700><b><size=140%>  ★  END OF ROUND  ★  </size></b></color>\n" +
            $"<color=#FFD700><size=130%>══════════════════</size></color>\n\n" +
            $"<color=#AAAAAA><i>  PLAYER              BOUNTY</i></color>\n" +
            $"<color=#555555>  ─────────────────────────</color>\n";
    }

    private string BuildPlayerLine(int rank, string playerName, int bounty)
    {
        string color = rank switch
        {
            0 => goldColor,
            1 => silverColor,
            2 => bronzeColor,
            _ => defaultColor
        };

        string medal = rank switch
        {
            0 => "🥇",
            1 => "🥈",
            2 => "🥉",
            _ => $"  {rank + 1}."
        };

        string paddedName = playerName.PadRight(20);
        string formattedBounty = $"${bounty:N0}";

        return $"<color=#{color}><b>{medal}  {paddedName}{formattedBounty}</b></color>\n";
    }

    private string BuildFooter()
    {
        return
            $"\n<color=#555555>  ─────────────────────────</color>\n" +
            $"<color=#888888><i>  Thanks for playing — see you next round!</i></color>\n";
    }

    private IEnumerator TypewriterAppend(string text)
    {
        string current = displayText.text;
        bool insideTag = false;

        foreach (char c in text)
        {
            if (c == '<') insideTag = true;
            if (!insideTag)
            {
                current += c;
                displayText.text = current;
                yield return new WaitForSeconds(typewriterSpeed);
            }
            else
            {
                current += c;
                displayText.text = current;
            }
            if (c == '>') insideTag = false;
        }
    }
}

/// <summary>
/// Serializable struct passed through the ClientRpc.
/// Must be a value type (struct) so NetCode can serialize it.
/// </summary>
public struct PlayerResultData : INetworkSerializable
{
    public string name;
    public int bounty;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref name);
        serializer.SerializeValue(ref bounty);
    }
}