using UnityEngine;
using UnityEngine.AI;

public class NPCInteractionDetector : MonoBehaviour
{
    private NavMeshAgent agent;

    [Header("Interaction")]
    public LayerMask npcLayer;
    public float detectionRadius = 0.7f;
    public float exitRadiusMultiplier = 2.5f;

    private GameObject currentMenu;
    private NPCData currentNPC;

    public bool interactionLocked = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        CheckNPCInteraction();
        CheckExitDistance();
    }

    void CheckNPCInteraction()
    {
        if (currentNPC != null || interactionLocked)
            return;

        bool playerStopped =
            !agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance + 0.2f;

        if (!playerStopped)
            return;

        Collider2D npcCollider = Physics2D.OverlapCircle(
            transform.position,
            detectionRadius,
            npcLayer
        );

        if (npcCollider == null)
            return;

        NPCData npc = npcCollider.GetComponent<NPCData>();

        if (npc == null)
            return;

        OpenMenu(npc);
    }

    void CheckExitDistance()
    {
        if (currentNPC == null)
            return;

        float dist = Vector2.Distance(
            transform.position,
            currentNPC.transform.position
        );

        float exitDistance = detectionRadius * exitRadiusMultiplier;

        if (dist > exitDistance)
        {
            CloseCurrentMenu();

            interactionLocked = false;
        }
    }

    void OpenMenu(NPCData npc)
    {
        CloseCurrentMenu();

        currentNPC = npc;
        currentMenu = npc.menuUI;

        interactionLocked = true;

        // Marca la primera visita, suma el punto
        // y desactiva el highlight.
        npc.MarkAsVisited();

        npc.OnPlayerEnter();

        if (currentMenu != null)
        {
            currentMenu.SetActive(true);
        }
    }

    public void CloseCurrentMenu()
    {
        if (currentMenu != null)
        {
            ShowPopup popup = currentMenu.GetComponent<ShowPopup>();

            if (popup != null)
            {
                popup.Close();
            }

            currentMenu.SetActive(false);
        }

        if (currentNPC != null)
        {
            currentNPC.OnPlayerExit();
        }

        currentMenu = null;
        currentNPC = null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position,
            detectionRadius * exitRadiusMultiplier
        );
    }
}
