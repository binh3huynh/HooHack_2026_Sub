using System.Collections;
using TMPro;
using UnityEngine;

public class LobbyInstructionText : MonoBehaviour
{
    [SerializeField] private TMP_Text lobbyText;

    [Header("Timing")]
    [SerializeField] private float introDelay = 0.5f;
    [SerializeField] private float typewriterSpeed = 0.025f;
    [SerializeField] private float sectionDelay = 0.4f;

    private void Start()
    {
        lobbyText.text = "";
        StartCoroutine(AnimateLobbyText());
    }

    private IEnumerator AnimateLobbyText()
    {
        yield return new WaitForSeconds(introDelay);

        // Title
        yield return StartCoroutine(TypewriterAppend(
            "<color=#FFD700><size=130%>══════════════════</size></color>\n" +
            "<color=#FFD700><b><size=150%>   ★  DEAD NOT ALIVE  ★   </size></b></color>\n" +
            "<color=#FFD700><size=130%>══════════════════</size></color>\n\n"
        ));
        yield return new WaitForSeconds(sectionDelay);

        // Objective
        yield return StartCoroutine(TypewriterAppend(
            "<color=#FF6B6B><b>◆ OBJECTIVE</b></color>\n" +
            "<color=#DDDDDD>  Earn the highest bounty before time runs out.\n" +
            "  Kill players to steal their bounty.\n" +
            "  Kill NPCs to earn or lose bounty.\n" +
            "  Don't die — you'll lose a cut of your own.\n\n</color>"
        ));
        yield return new WaitForSeconds(sectionDelay);

        // Timer
        yield return StartCoroutine(TypewriterAppend(
            "<color=#FF6B6B><b>◆ ROUND TIME</b></color>\n" +
            "<color=#DDDDDD>  5 minutes. The clock waits for no one.\n\n</color>"
        ));
        yield return new WaitForSeconds(sectionDelay);

        // Controls
        yield return StartCoroutine(TypewriterAppend(
            "<color=#FF6B6B><b>◆ CONTROLS</b></color>\n"
        ));
        yield return new WaitForSeconds(sectionDelay * 0.5f);

        string[,] controls = new string[,]
        {
            { "W A S D",      "Move"                    },
            { "Space",        "Jump"                    },
            { "Right Click",  "Draw / Holster gun"      },
            { "Left Click",   "Fire"                    },
            { "B",            "Open / Close Bounty Board"},
        };

        for (int i = 0; i < controls.GetLength(0); i++)
        {
            string key = controls[i, 0].PadRight(16);
            string desc = controls[i, 1];
            yield return StartCoroutine(TypewriterAppend(
                $"  <color=#FFD700><mspace=0.6em>{key}</mspace></color>" +
                $"<color=#AAAAAA>{desc}</color>\n"
            ));
        }

        yield return new WaitForSeconds(sectionDelay);

        // Tips
        yield return StartCoroutine(TypewriterAppend(
            "\n<color=#FF6B6B><b>◆ TIPS</b></color>\n"
        ));
        yield return new WaitForSeconds(sectionDelay * 0.5f);

        string[] tips =
        {
            "High bounties make you a bigger target.",
            "Check the Bounty Board to find rich prey.",
            "Some NPCs aren't worth killing — choose wisely.",
        };

        foreach (string tip in tips)
        {
            yield return StartCoroutine(TypewriterAppend(
                $"  <color=#888888>▸</color> <color=#CCCCCC>{tip}</color>\n"
            ));
            yield return new WaitForSeconds(sectionDelay * 0.4f);
        }

        yield return new WaitForSeconds(sectionDelay);

        // Footer
        yield return StartCoroutine(TypewriterAppend(
            "\n<color=#555555>──────────────────────────</color>\n" +
            "<color=#FFD700><i>        Good luck. You'll need it.</i></color>\n" +
            "<color=#555555>──────────────────────────</color>\n"
        ));
    }

    private IEnumerator TypewriterAppend(string text)
    {
        string current = lobbyText.text;
        bool insideTag = false;

        foreach (char c in text)
        {
            if (c == '<') insideTag = true;

            if (!insideTag)
            {
                current += c;
                lobbyText.text = current;
                yield return new WaitForSeconds(typewriterSpeed);
            }
            else
            {
                current += c;
                lobbyText.text = current;
            }

            if (c == '>') insideTag = false;
        }
    }
}