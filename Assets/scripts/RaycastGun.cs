using UnityEngine;

// Attach this to the player (or player camera). Left-click shoots a ray; if it hits a green enemy, the enemy is destroyed.
public class RaycastGun : MonoBehaviour
{
    public float range = 100f;
    public Camera cameraToUse;
    public LayerMask hitMask = ~0; // default: everything
    [Header("Proximity kill settings")]
    [Tooltip("If true, clicking while near an enemy will attempt to destroy nearby enemies (uses EnemyAI.TryDestroyByPlayer())")]
    public bool allowProximityKill = true;
    [Tooltip("Radius (in world units) around the player to search for enemies when clicking")]
    public float proximityRange = 2f;
    [Tooltip("Layer mask used to find nearby enemies via OverlapSphere")]
    public LayerMask enemyLayer = ~0;

    void Start()
    {
        if (cameraToUse == null)
            cameraToUse = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
            if (allowProximityKill)
                ProximityShoot();
        }
    }

    void Shoot()
    {
        if (cameraToUse == null) return;
        Ray ray = cameraToUse.ScreenPointToRay(new Vector3(Screen.width / 2f, Screen.height / 2f, 0f));
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, range, hitMask))
        {
            var enemy = hit.collider.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                bool destroyed = enemy.TryDestroyByPlayer();
                if (destroyed)
                {
                    Debug.Log("Enemy destroyed by raygun!");
                }
                else
                {
                    Debug.Log("Hit enemy but it's not green.");
                }
            }
            else
            {
                Debug.Log("Hit: " + hit.collider.name);
            }
        }
    }

    // When the player clicks and is near enemies, try destroying them (only effective if enemy is in green state).
    void ProximityShoot()
    {
        // Use the player's position (script should be attached to player)
        Vector3 origin = transform.position;
        Collider[] hits = Physics.OverlapSphere(origin, proximityRange, enemyLayer);
        if (hits == null || hits.Length == 0) return;

        foreach (var c in hits)
        {
            if (c == null) continue;
            var enemy = c.GetComponent<EnemyAI>();
            if (enemy != null)
            {
                bool destroyed = enemy.TryDestroyByPlayer();
                if (destroyed)
                {
                    Debug.Log("Proximity: destroyed enemy " + enemy.name);
                    // optionally break to destroy only one; continue to destroy all nearby
                    // break;
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!allowProximityKill) return;
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, proximityRange);
    }
}
