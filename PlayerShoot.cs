using Unity.Netcode;
using UnityEngine;

public class PlayerShoot : NetworkBehaviour
{
    public NetworkVariable<bool> showGun = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    [SerializeField] public GameObject gunGameObject;

    [Header("Shooting")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float shootDistance = 100f;
    [SerializeField] private Transform fireFXSpawnPoint;
    [SerializeField] private GameObject fireFX;
    [SerializeField] private GameObject hitFX;

    [Header("Dispersion")]
    [SerializeField] private float currentDispersion = 90f;
    [SerializeField] private float minDispersion = 0f;
    [SerializeField] private float maxMovingDispersion = 45f;

    [SerializeField] private float dispersionRecoverSpeed = 60f; // how fast it tightens
    [SerializeField] private float dispersionGrowSpeed = 90f;    // how fast it expands

    [SerializeField] private AudioSource gunSound;

    private float shootCooldownTime = 6f;
    private NetworkVariable<float> currentShootCooldown = new NetworkVariable<float>(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private Vector3 lastPosition;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        if (IsOwner)
        {
            if (Input.GetMouseButtonDown(1) && currentShootCooldown.Value <= 0f)
            {
                ToggleGun();
            }

            if (Input.GetMouseButtonDown(0) && showGun.Value)
            {
                Shoot();
            }

            UpdateDispersion();
            if(currentShootCooldown.Value > 0f)
                currentShootCooldown.Value -= Time.deltaTime;
        }

        gunGameObject.SetActive(showGun.Value);
    }

    public Camera GetPlayerCamera()
    {
        return playerCamera;
    }

    void ToggleGun()
    {
        showGun.Value = !showGun.Value;

        if (showGun.Value)
        {
            // Reset to very inaccurate when pulling out
            currentDispersion = 90f;
        }
        else
        {
            // Nothing needed here for now
        }
    }

    void UpdateDispersion()
    {
        bool isMoving = ((transform.position - lastPosition).magnitude != 0f);

        if (isMoving)
        {
            // Increase toward movement max
            currentDispersion = Mathf.MoveTowards(
                currentDispersion,
                maxMovingDispersion,
                dispersionGrowSpeed * Time.deltaTime
            );
        }
        else
        {
            // Decrease toward perfect accuracy
            currentDispersion = Mathf.MoveTowards(
                currentDispersion,
                minDispersion,
                dispersionRecoverSpeed * Time.deltaTime
            );
        }

        lastPosition = transform.position;
    }

    void Shoot()
    {
        // Get base direction
        Vector3 direction = playerCamera.transform.forward;

        // Apply dispersion (random cone)
        direction = ApplyDispersion(direction, currentDispersion);

        Ray ray = new Ray(playerCamera.transform.position, direction);
        RaycastHit hit;

        Vector3 hitPoint;

        if (Physics.Raycast(ray, out hit, shootDistance))
        {
            hitPoint = hit.point;
        }
        else
        {
            hitPoint = ray.origin + ray.direction * shootDistance;
        }

        IHealth hitHealth = hit.transform.GetComponent<IHealth>();
        if (hitHealth != null)
        {
            hitHealth.TakeDamageServerRpc(NetworkManager.Singleton.LocalClientId);
        }

        ShootFXServerRpc(hit.point, hit.normal);

        // Put away gun after shooting
        showGun.Value = false;
        currentShootCooldown.Value = shootCooldownTime;
    }

    Vector3 ApplyDispersion(Vector3 forward, float angle)
    {
        float radius = Mathf.Tan(angle * Mathf.Deg2Rad);

        Vector2 randomCircle = Random.insideUnitCircle * radius;

        Vector3 right = playerCamera.transform.right * randomCircle.x;
        Vector3 up = playerCamera.transform.up * randomCircle.y;

        return (forward + right + up).normalized;
    }

    public float GetCurrentDispersion()
    {
        return currentDispersion;
    }

    [ServerRpc]
    void ShootFXServerRpc(Vector3 hit, Vector3 normal)
    {
        SpawnHitFXClientRpc(hit, normal);
    }

    [ClientRpc]
    void SpawnHitFXClientRpc(Vector3 hit, Vector3 normal)
    {
        Instantiate(fireFX, fireFXSpawnPoint.position, fireFXSpawnPoint.rotation);
        Instantiate(hitFX, hit, Quaternion.LookRotation(normal));
        PlayGunShootClientRpc();
    }

    [ClientRpc]
    void PlayGunShootClientRpc()
    {
        gunSound.PlayOneShot(gunSound.clip);
    }
}