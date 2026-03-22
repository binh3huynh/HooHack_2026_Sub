using Unity.Netcode;

public interface IHealth
{
    [ServerRpc(RequireOwnership = false)]
    void TakeDamageServerRpc(ulong damagerId);
    void Die(ulong killerId);
    bool IsAlive { get; }
}