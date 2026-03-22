using UnityEngine;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(NavMeshAgent))]
public class NPCNavMeshController : MonoBehaviour
{
    [Header("Rotation Mode Settings")]
    public float fastRotMin = 120f;
    public float fastRotMax = 200f;
    public float slowRotMin = 20f;
    public float slowRotMax = 60f;
    [Range(0f, 1f)] public float chanceFastRotation = 0.5f;
    public float rotModeTimeoutMin = 2f;
    public float rotModeTimeoutMax = 6f;

    [Header("Speed Mode Settings")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 7f;
    [Range(0f, 1f)] public float chanceWalk = 0.7f;
    public float speedModeTimeoutMin = 2f;
    public float speedModeTimeoutMax = 8f;

    [Header("Destination Distance Settings")]
    public float destDistanceMin = 5f;
    public float destDistanceMax = 20f;

    [Header("Destination Rate Mode Settings")]
    [Range(0f, 1f)] public float chanceRapidDestination = 0.4f;
    public float destModeTimeoutMin = 5f;
    public float destModeTimeoutMax = 15f;

    [Header("Rapid Destination Change Timings")]
    public float rapidDestTimeoutMin = 1f;
    public float rapidDestTimeoutMax = 4f;

    [Header("Little Destination Change Timings")]
    public float littleDestTimeoutMin = 8f;
    public float littleDestTimeoutMax = 20f;

    [Header("Destination Bounds (optional)")]
    [Tooltip("If assigned, destinations will only be sampled within this BoxCollider's bounds.")]
    public BoxCollider destinationBounds;

    [Header("Panic Settings")]
    public float panicThresholdMin = 10f;
    public float panicThresholdMax = 30f;
    public float panicReactionDelayMin = 0.1f;
    public float panicReactionDelayMax = 0.5f;
    public float panicDurationMin = 5f;
    public float panicDurationMax = 12f;
    public float panicFleeDistance = 30f;

    // Private state
    private NavMeshAgent agent;
    private float currentRotationSpeed;
    private bool isInFastRotMode;
    private bool isWalking;
    private bool isRapidDestMode;
    private bool isPanicking = false;

    // Coroutine handles
    private Coroutine rotationModeCoroutine;
    private Coroutine speedModeCoroutine;
    private Coroutine destModeCoroutine;
    private Coroutine destChangeCoroutine;
    private Coroutine panicCoroutine;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;

        rotationModeCoroutine = StartCoroutine(RotationModeLoop());
        speedModeCoroutine = StartCoroutine(SpeedModeLoop());
        destModeCoroutine = StartCoroutine(DestinationModeLoop());

        SetNewDestination();
    }

    void Update()
    {
        HandleManualRotation();
        EnforceForwardOnlyMovement();
        //HandleMousePanic(); // comment out this line in full game, its for testing panic
    }

    //void HandleMousePanic() // comment out this function in full game, its for testing panic
    //{
    //    if (Input.GetMouseButtonDown(0)) // left click
    //    {
    //        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

    //        if (Physics.Raycast(ray, out RaycastHit hit))
    //        {
    //            Panic(hit.point);
    //        }
    //    }
    //}

    // ─────────────────────────────────────────────
    //  ROTATION
    // ─────────────────────────────────────────────
    void HandleManualRotation()
    {
        Vector3 toDestination = agent.steeringTarget - transform.position;
        toDestination.y = 0f;

        if (toDestination.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(toDestination);

        float minR = isInFastRotMode ? fastRotMin : slowRotMin;
        float maxR = isInFastRotMode ? fastRotMax : slowRotMax;
        currentRotationSpeed = Mathf.Lerp(currentRotationSpeed,
            Random.Range(minR, maxR), Time.deltaTime * 2f);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, targetRotation,
            currentRotationSpeed * Time.deltaTime);
    }

    // ─────────────────────────────────────────────
    //  FORWARD-ONLY MOVEMENT
    //  Instead of zeroing velocity (which confuses the agent's
    //  internal speed tracking), we rotate the NPC to face its
    //  actual movement direction so it always appears to walk
    //  straight forward. Velocity magnitude is never touched.
    // ─────────────────────────────────────────────
    void EnforceForwardOnlyMovement()
    {
        if (!isWalking || isPanicking) return;
        if (agent.velocity.sqrMagnitude < 0.001f) return;

        // Snap facing to actual travel direction each frame so the
        // character body never slides sideways or walks backward.
        Vector3 flatVel = agent.velocity;
        flatVel.y = 0f;
        if (flatVel.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.LookRotation(flatVel),
                currentRotationSpeed * Time.deltaTime);
    }

    // ─────────────────────────────────────────────
    //  DESTINATION HELPER
    // ─────────────────────────────────────────────
    public void SetNewDestination()
    {
        if (isPanicking) return;

        Vector3 candidateOrigin;

        if (destinationBounds != null)
        {
            Bounds b = destinationBounds.bounds;
            candidateOrigin = new Vector3(
                Random.Range(b.min.x, b.max.x),
                b.center.y,
                Random.Range(b.min.z, b.max.z));
        }
        else
        {
            // Pick a random direction, then a random distance within the min/max range
            Vector2 randomCircle = Random.insideUnitCircle.normalized;
            float distance = Random.Range(destDistanceMin, destDistanceMax);
            candidateOrigin = transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y) * distance;
        }

        if (NavMesh.SamplePosition(candidateOrigin, out NavMeshHit hit, destDistanceMax, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    // ─────────────────────────────────────────────
    //  SPEED MODE LOOP  — fix: restore speed cleanly
    // ─────────────────────────────────────────────
    IEnumerator SpeedModeLoop()
    {
        while (true)
        {
            if (!isPanicking)
            {
                isWalking = Random.value < chanceWalk;

                if (isWalking)
                {
                    // Fully re-enable the agent before setting speed
                    agent.isStopped = false;
                    agent.speed = walkSpeed;
                }
                else
                {
                    // Stop locomotion but keep steering active so rotation works
                    agent.speed = 0f;
                    agent.isStopped = false; // do NOT call isStopped=true; that freezes rotation too
                }
            }
            float timeout = Random.Range(speedModeTimeoutMin, speedModeTimeoutMax);
            yield return new WaitForSeconds(timeout);
        }
    }

    // ─────────────────────────────────────────────
    //  ROTATION MODE LOOP
    // ─────────────────────────────────────────────
    IEnumerator RotationModeLoop()
    {
        while (true)
        {
            isInFastRotMode = Random.value < chanceFastRotation;
            float timeout = Random.Range(rotModeTimeoutMin, rotModeTimeoutMax);
            yield return new WaitForSeconds(timeout);
        }
    }

    // ─────────────────────────────────────────────
    //  DESTINATION MODE LOOP
    // ─────────────────────────────────────────────
    IEnumerator DestinationModeLoop()
    {
        while (true)
        {
            isRapidDestMode = Random.value < chanceRapidDestination;

            if (destChangeCoroutine != null) StopCoroutine(destChangeCoroutine);
            destChangeCoroutine = StartCoroutine(DestinationChangeLoop());

            float timeout = Random.Range(destModeTimeoutMin, destModeTimeoutMax);
            yield return new WaitForSeconds(timeout);
        }
    }

    IEnumerator DestinationChangeLoop()
    {
        while (true)
        {
            SetNewDestination();
            float timeout = isRapidDestMode
                ? Random.Range(rapidDestTimeoutMin, rapidDestTimeoutMax)
                : Random.Range(littleDestTimeoutMin, littleDestTimeoutMax);
            yield return new WaitForSeconds(timeout);
        }
    }

    // ─────────────────────────────────────────────
    //  PANIC
    // ─────────────────────────────────────────────
    public void Panic(Vector3 soundPosition)
    {
        float distance = Vector3.Distance(transform.position, soundPosition);
        float threshold = Random.Range(panicThresholdMin, panicThresholdMax);
        if (distance > threshold) return;

        if (panicCoroutine != null) StopCoroutine(panicCoroutine);
        panicCoroutine = StartCoroutine(PanicRoutine(soundPosition));
    }

    IEnumerator PanicRoutine(Vector3 soundPosition)
    {
        yield return new WaitForSeconds(Random.Range(panicReactionDelayMin, panicReactionDelayMax));

        isPanicking = true;
        agent.isStopped = false;
        agent.speed = runSpeed;

        Vector3 awayDir = (transform.position - soundPosition);
        awayDir.y = 0f;
        awayDir.Normalize();

        float angle = Random.Range(-90f, 90f);
        Vector3 fleeDir = Quaternion.Euler(0f, angle, 0f) * awayDir;
        Vector3 fleeTarget = transform.position + fleeDir * panicFleeDistance;

        if (NavMesh.SamplePosition(fleeTarget, out NavMeshHit hit, panicFleeDistance, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
        else
            agent.SetDestination(transform.position + fleeDir * (panicFleeDistance * 0.5f));

        yield return new WaitForSeconds(Random.Range(panicDurationMin, panicDurationMax));

        isPanicking = false;
        agent.speed = isWalking ? walkSpeed : 0f;
        SetNewDestination();
    }
}