using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;

public class BountyUI : MonoBehaviour
{
    public static BountyUI Instance;

    [SerializeField] private TMP_Text bountyText;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        bountyText.text = "";
    }

    public void SetBounty(int value)
    {
        if (value >= 0)
            bountyText.text = "Bounty: $" + value.ToString();
        else
            bountyText.text = "Bounty: -$" + Mathf.Abs(value).ToString();
    }
}