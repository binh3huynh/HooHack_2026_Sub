using UnityEngine;
using Unity.Netcode;

public class Crosshair : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerShoot playerShoot;

    [Header("Crosshair Parts")]
    [SerializeField] private GameObject top;
    [SerializeField] private GameObject bottom;
    [SerializeField] private GameObject left;
    [SerializeField] private GameObject right;

    [Header("Settings")]
    private float maxSpreadPixels = 50f;
    [SerializeField] private float smoothSpeed = 10f;

    private float currentSpread;

    private void Update()
    {
        maxSpreadPixels = Screen.width/4f;

        if (playerShoot == null || !playerShoot.IsOwner)
        {
            top.SetActive(false);
            bottom.SetActive(false);
            left.SetActive(false);
            right.SetActive(false);
            return;
        }

        if (!playerShoot.showGun.Value)
        {
            top.SetActive(false);
            bottom.SetActive(false);
            left.SetActive(false);
            right.SetActive(false);
            return;
        }
        else
        {

            top.SetActive(true);
            bottom.SetActive(true);
            left.SetActive(true);
            right.SetActive(true);
        }

        float dispersion = playerShoot.GetCurrentDispersion();

        // Normalize (0–90 → 0–1)
        float normalized = dispersion / 90f;

        float targetSpread = normalized * maxSpreadPixels;

        // Smooth movement
        currentSpread = Mathf.Lerp(currentSpread, targetSpread, Time.deltaTime * smoothSpeed);

        UpdateCrosshair(currentSpread);
    }

    void UpdateCrosshair(float spread)
    {
        top.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, spread);
        bottom.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -spread);
        left.GetComponent<RectTransform>().anchoredPosition = new Vector2(-spread, 0);
        right.GetComponent<RectTransform>().anchoredPosition = new Vector2(spread, 0);
    }
}