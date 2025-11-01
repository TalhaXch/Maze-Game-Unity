using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float colorCycleInterval = 3f;
    public float killRadius = 1.2f;     // when red and player within this distance -> kill
    public float effectRadius = 3.0f;   // when orange and player within this distance -> funny
    public float detectionRadius = 8.0f; // only start chasing when player is within this distance
    public float fallbackMoveSpeed = 3.0f; // used when no NavMeshAgent

    private NavMeshAgent agent;
    private Renderer rend;

    private enum EColor { Red, Green, Orange }
    private EColor current = EColor.Red;

    // internal tracking for orange effect
    bool wasInOrangeRange = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rend = GetComponent<Renderer>();
        if (player == null)
        {
            var p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        // register player controller with manager if available
        var pc = player != null ? player.GetComponent<PlayerController>() : null;
        if (pc != null)
            OrangeEffectManager.SetPlayerController(pc);

        // ensure this object is tagged (optional)
        try { gameObject.tag = "Enemy"; } catch { }

        StartCoroutine(CycleColors());
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);

        // Only pursue the player if within detection radius
        bool shouldChase = dist <= detectionRadius;

        if (shouldChase)
        {
            // Prefer NavMeshAgent pathfinding when available and on the NavMesh
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = false;
                agent.SetDestination(player.position);
            }
            else
            {
                // fallback: direct movement towards player (no pathfinding)
                Vector3 dir = player.position - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.01f)
                {
                    transform.position += dir.normalized * fallbackMoveSpeed * Time.deltaTime;
                    Quaternion target = Quaternion.LookRotation(dir.normalized, Vector3.up);
                    transform.rotation = Quaternion.Slerp(transform.rotation, target, 8f * Time.deltaTime);
                }
            }
        }
        else
        {
            // not chasing: stop agent if present
            if (agent != null && agent.isOnNavMesh)
                agent.isStopped = true;
        }

        // red behavior: kill player if close (independent of detection)
        if (current == EColor.Red && dist <= killRadius)
        {
            var pc = player.GetComponent<PlayerController>();
            if (pc != null)
            {
                pc.Die();
            }
        }

        // orange behavior: notify manager when player in range
        if (current == EColor.Orange)
        {
            bool inRange = dist <= effectRadius;
            if (inRange && !wasInOrangeRange)
            {
                OrangeEffectManager.AddOrangeSource(this);
                wasInOrangeRange = true;
            }
            else if (!inRange && wasInOrangeRange)
            {
                OrangeEffectManager.RemoveOrangeSource(this);
                wasInOrangeRange = false;
            }
        }
        else
        {
            if (wasInOrangeRange)
            {
                OrangeEffectManager.RemoveOrangeSource(this);
                wasInOrangeRange = false;
            }
        }
    }

    IEnumerator CycleColors()
    {
        while (true)
        {
            yield return new WaitForSeconds(colorCycleInterval);
            // cycle in order: Red -> Green -> Orange -> Red ...
            switch (current)
            {
                case EColor.Red: SetColor(EColor.Green); break;
                case EColor.Green: SetColor(EColor.Orange); break;
                case EColor.Orange: SetColor(EColor.Red); break;
            }
        }
    }

    void SetColor(EColor c)
    {
        current = c;
        if (rend != null)
        {
            switch (c)
            {
                case EColor.Red: rend.material.color = Color.red; break;
                case EColor.Green: rend.material.color = Color.green; break;
                case EColor.Orange: rend.material.color = new Color(1f, 0.5f, 0f); break; // orange
            }
        }
    }

    // called by player raycast gun
    public bool TryDestroyByPlayer()
    {
        if (current == EColor.Green)
        {
            // remove any orange effect if necessary
            if (wasInOrangeRange)
            {
                OrangeEffectManager.RemoveOrangeSource(this);
                wasInOrangeRange = false;
            }
            Destroy(gameObject);
            return true;
        }
        return false;
    }

    void OnDestroy()
    {
        // cleanup
        if (wasInOrangeRange)
            OrangeEffectManager.RemoveOrangeSource(this);
    }
}
