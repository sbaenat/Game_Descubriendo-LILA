using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.AI;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(AudioSource))]
public class ClickToMoveAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private LineRenderer line;
    private Animator animator;
    private AudioSource audioSource;

    private Vector2 lastDir = Vector2.down;
    private Vector2 currentCardinalDirection = Vector2.zero;
    private Vector3 lastDestination;

    // Click marker actual
    private GameObject currentClickEffect;

    // Bloqueo de input durante retroceso
    private bool isRetreating = false;

    // Última posición segura
    private Vector3 lastSafePosition;

    [Header("Blocked Zone")]
    public AudioClip blockedSound;

    [Header("NPC Reaction")]
    public NPCData reactionNPC;

    [Header("Animation")]
    public bool usePathSegmentAnimation = true;

    [Header("Click Effect")]
    public GameObject clickEffectPrefab;

    [Header("Cabin System")]
    public SpriteRenderer playerRenderer;

    [Header("Background Music")]
    public AudioSource backgroundMusic;

    [Range(0f, 1f)]
    public float loweredMusicVolume = 0.2f;

    private float originalMusicVolume;

    private CabinAudio currentCabin;
    private CabinAudio activeConversationCabin;

    private bool isInConversation = false;
    private bool canStartConversation = true;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;

        line = GetComponent<LineRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        line.startWidth = 0.1f;
        line.endWidth = 0.1f;

        lastSafePosition = transform.position;

        if (backgroundMusic != null)
        {
            originalMusicVolume = backgroundMusic.volume;
        }
    }

    void Update()
    {
        HandleClickMovement();
        UpdateAnimation();
        DrawPath();
        SaveSafePosition();

        CheckCabinConversation();
    }

    void SaveSafePosition()
    {
        if (!agent.pathPending && agent.isOnNavMesh)
        {
            lastSafePosition = transform.position;
        }
    }

    void HandleClickMovement()
    {
        if (isRetreating) return;

        // Ignore clicks on UI
        if (EventSystem.current.IsPointerOverGameObject())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            // Stop current conversation if moving again
            StopConversation();

            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;

            // Find nearest valid NavMesh point
            NavMeshHit hit;

            if (NavMesh.SamplePosition(mousePos, out hit, 5f, NavMesh.AllAreas))
            {
                Vector3 validPosition = hit.position;
                validPosition.z = 0;

                // Spawn click marker
                SpawnClickEffect(validPosition);

                // Calculate direction BEFORE resetting movement
                Vector2 dir = (validPosition - transform.position).normalized;

                Vector2 newCardinalDirection = GetCardinalDirection(dir);

                // Only stop velocity if direction changed
                if (newCardinalDirection != currentCardinalDirection)
                {
                    agent.isStopped = true;
                    agent.ResetPath();
                    agent.velocity = Vector3.zero;

                    animator.SetBool("IsMoving", false);
                }

                currentCardinalDirection = newCardinalDirection;

                agent.SetDestination(validPosition);
                lastDestination = validPosition;

                agent.isStopped = false;

                ForceDirectionUpdate(validPosition);
            }
        }
    }

    void CheckCabinConversation()
    {
        if (currentCabin == null) return;

        // Must leave collider before talking again
        if (!canStartConversation) return;

        // Already talking
        if (isInConversation) return;

        bool hasStopped =
            agent != null &&
            agent.isActiveAndEnabled &&
            agent.isOnNavMesh &&
            !agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance &&
            !agent.hasPath;

        if (hasStopped)
        {
            StartConversation();
        }
    }

    void StartConversation()
    {
        if (currentCabin == null) return;
        if (currentCabin.conversationClip == null) return;

        isInConversation = true;

        // Prevent retrigger until exiting collider
        canStartConversation = false;

        activeConversationCabin = currentCabin;

        // Lower background music
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = loweredMusicVolume;
        }

        // Hide player visually
        if (playerRenderer != null)
        {
            playerRenderer.enabled = false;
        }

        // Show conversation sprite
        if (currentCabin.conversationSprite != null)
        {
            currentCabin.conversationSprite.SetActive(true);
        }

        // Reset audio completely
        currentCabin.audioSource.Stop();
        currentCabin.audioSource.loop = false;
        currentCabin.audioSource.clip = currentCabin.conversationClip;
        currentCabin.audioSource.Play();

        StartCoroutine(WaitConversationEnd());
    }

    IEnumerator WaitConversationEnd()
    {
        if (currentCabin == null) yield break;

        AudioSource source = currentCabin.audioSource;

        while (source != null && source.isPlaying)
        {
            yield return null;
        }

        StopConversation();
    }

    void StopConversation()
    {
        if (!isInConversation) return;

        isInConversation = false;

        if (activeConversationCabin != null)
        {
            // Stop audio
            if (activeConversationCabin.audioSource != null)
            {
                activeConversationCabin.audioSource.Stop();
            }

            // Hide sprite
            if (activeConversationCabin.conversationSprite != null)
            {
                activeConversationCabin.conversationSprite.SetActive(false);
            }
        }

        // Restore background music
        if (backgroundMusic != null)
        {
            backgroundMusic.volume = originalMusicVolume;
        }

        activeConversationCabin = null;

        // Show player again
        if (playerRenderer != null)
        {
            playerRenderer.enabled = true;
        }
    }

    void ForceDirectionUpdate(Vector3 target)
    {
        Vector2 dir = (target - transform.position);
        dir.Normalize();

        animator.SetBool("IsMoving", true);
        SetDirection(dir);

        lastDir = dir;
    }

    void SetDirection(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            animator.SetFloat("MoveX", Mathf.Sign(dir.x));
            animator.SetFloat("MoveY", 0);
        }
        else
        {
            animator.SetFloat("MoveX", 0);
            animator.SetFloat("MoveY", Mathf.Sign(dir.y));
        }
    }

    Vector2 GetCardinalDirection(Vector2 dir)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            return new Vector2(Mathf.Sign(dir.x), 0);
        }
        else
        {
            return new Vector2(0, Mathf.Sign(dir.y));
        }
    }

    void DrawPath()
    {
        if (agent.path == null || agent.path.corners.Length < 2)
        {
            line.positionCount = 0;
            return;
        }

        Vector3[] corners = agent.path.corners;

        line.positionCount = corners.Length;

        for (int i = 0; i < corners.Length; i++)
        {
            line.SetPosition(i, corners[i]);
        }
    }

    void UpdateAnimation()
    {
        bool isMoving =
            !agent.pathPending &&
            agent.hasPath &&
            agent.remainingDistance > agent.stoppingDistance;

        animator.SetBool("IsMoving", isMoving);

        if (isMoving)
        {
            Vector2 dir;

            if (agent.path.corners.Length > 1)
            {
                dir = (agent.path.corners[1] - transform.position).normalized;
            }
            else
            {
                dir = (lastDestination - transform.position).normalized;
            }

            SetDirection(dir);
            lastDir = dir;
        }

        // Destroy click marker when destination is reached
        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance &&
            !agent.hasPath &&
            currentClickEffect != null)
        {
            Destroy(currentClickEffect);
            currentClickEffect = null;
        }
    }

    void SpawnClickEffect(Vector3 worldPosition)
    {
        if (clickEffectPrefab == null) return;

        worldPosition.z = 0;

        // Destroy previous marker
        if (currentClickEffect != null)
        {
            Destroy(currentClickEffect);
        }

        currentClickEffect = Instantiate(
            clickEffectPrefab,
            worldPosition,
            Quaternion.identity
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // CABIN
        if (other.CompareTag("Cabin"))
        {
            currentCabin = other.GetComponent<CabinAudio>();
        }

        // FORBIDDEN ZONE
        if (other.CompareTag("Forbidden") && !isRetreating)
        {
            isRetreating = true;

            agent.isStopped = true;
            agent.ResetPath();
            agent.velocity = Vector3.zero;

            animator.SetBool("IsMoving", false);

            if (blockedSound != null)
            {
                audioSource.PlayOneShot(blockedSound);
            }

            // NPC reacts with angry animation
            if (reactionNPC != null)
            {
                reactionNPC.TriggerAngry();
            }

            Vector3 backDirection;

            if (agent.velocity.magnitude > 0.01f)
            {
                backDirection = -agent.velocity.normalized;
            }
            else
            {
                backDirection = (transform.position - other.transform.position).normalized;
            }

            float pushBackDistance = 2f;

            Vector3 retreatPosition = transform.position + backDirection * pushBackDistance;
            retreatPosition.z = 0;

            agent.ResetPath();
            agent.SetDestination(retreatPosition);

            ForceDirectionUpdate(retreatPosition);

            StartCoroutine(WaitUntilRetreatEnds());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Cabin"))
        {
            StopConversation();

            currentCabin = null;

            // Allow future conversations
            canStartConversation = true;
        }
    }

    private IEnumerator WaitUntilRetreatEnds()
    {
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
        {
            yield return null;
        }

        isRetreating = false;
    }
}