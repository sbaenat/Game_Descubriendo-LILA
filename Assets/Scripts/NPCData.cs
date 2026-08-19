using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NPCData : MonoBehaviour
{
    [Header("UI")]
    public GameObject menuUI;

    [Header("Highlight")]
    public GameObject highlightObject;

    [Header("Score")]
    public bool givesPoints = true;

    [Header("Special Animation")]
    public bool hasSpecialAnimation = false;

    [Header("Walker")]
    public bool canWalk = false;

    [SerializeField] float waitTimeOnWayPoint = 1f;
    [SerializeField] NPCPath path;

    [Header("Player Detection")]
    [SerializeField] Transform player;
    [SerializeField] float stopDistance = 2f;
    [SerializeField] float highlightDistance = 10f;

    private NavMeshAgent agent;
    private Animator animator;

    private float time = 0f;

    private bool playerNearby = false;
    private bool isAngry = false;

    private bool hasBeenVisited = false;

    private Coroutine returnRoutine;
    private Coroutine angryRoutine;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        if (canWalk)
        {
            agent = GetComponent<NavMeshAgent>();

            agent.updateRotation = false;
            agent.updateUpAxis = false;
        }
    }

    private void Start()
    {
        if (menuUI != null)
            menuUI.SetActive(false);

        if (highlightObject != null)
            highlightObject.SetActive(false);

        if (canWalk && path != null)
        {
            agent.destination = path.GetCurrentWayPoint();
        }
    }

    private void Update()
    {
        if (isAngry)
            return;

        if (canWalk)
        {
            HandleWalker();
        }
        else
        {
            CheckPlayerDistance();
        }
    }

    void HandleWalker()
    {
        CheckPlayerDistance();

        bool menuOpen = menuUI != null && menuUI.activeSelf;

        // BLOQUEO TOTAL: jugador cerca o menú abierto
        if (playerNearby || menuOpen)
        {
            agent.isStopped = true;
            time = 0f; // evita que termine el "wait" y arranque solo
            animator.SetBool("IsMoving", false);
            return;
        }

        agent.isStopped = false;

        if (agent.remainingDistance <= 0.1f)
        {
            time += Time.deltaTime;

            if (time >= waitTimeOnWayPoint)
            {
                time = 0f;
                agent.destination = path.GetNextWaypoint();
            }
        }

        Vector3 velocity = agent.velocity;

        animator.SetFloat("MoveX", velocity.x);

        bool isMoving = velocity.magnitude > 0.1f;
        animator.SetBool("IsMoving", isMoving);
    }

    void CheckPlayerDistance()
    {
        if (player == null)
            return;

        float distance = Vector2.Distance(transform.position, player.position);

        playerNearby = distance <= stopDistance;

        bool highlightNearby = distance <= highlightDistance;

        // Highlight
        if (highlightObject != null)
        {
            highlightObject.SetActive(highlightNearby && !hasBeenVisited);
        }
    }

    public void MarkAsVisited()
    {
        if (hasBeenVisited)
            return;

        hasBeenVisited = true;

        if (givesPoints && GameProgress.Instance != null)
        {
            GameProgress.Instance.AddPoint();
        }

        if (highlightObject != null)
        {
            highlightObject.SetActive(false);
        }
    }

    public void OnPlayerEnter()
    {
        if (!hasSpecialAnimation || isAngry)
            return;

        if (returnRoutine != null)
            StopCoroutine(returnRoutine);

        animator.SetBool("PlayerNear", true);
    }

    public void OnPlayerExit()
    {
        if (!hasSpecialAnimation || isAngry)
            return;

        if (returnRoutine != null)
            StopCoroutine(returnRoutine);

        returnRoutine = StartCoroutine(ReturnToIdle());
    }

    IEnumerator ReturnToIdle()
    {
        yield return new WaitForSeconds(1f);

        if (isAngry)
            yield break;

        animator.SetBool("PlayerNear", false);
    }

    public void TriggerAngry()
    {
        if (!hasSpecialAnimation)
            return;

        if (angryRoutine != null)
            StopCoroutine(angryRoutine);

        angryRoutine = StartCoroutine(AngryState());
    }

    IEnumerator AngryState()
    {
        isAngry = true;

        if (canWalk && agent != null)
        {
            agent.isStopped = true;
        }

        if (returnRoutine != null)
        {
            StopCoroutine(returnRoutine);
            returnRoutine = null;
        }

        if (menuUI != null)
            menuUI.SetActive(false);

        animator.SetBool("PlayerNear", false);
        animator.SetBool("IsMoving", false);

        animator.SetBool("IsAngry", true);
        animator.Play("Angry", 0, 0f);

        yield return new WaitForSeconds(1f);

        animator.SetBool("IsAngry", false);

        isAngry = false;

        if (canWalk && agent != null)
        {
            agent.isStopped = false;
        }
    }
}