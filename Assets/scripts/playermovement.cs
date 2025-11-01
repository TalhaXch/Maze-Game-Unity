// Assets/Scripts/PlayerController.cs
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float rotationSpeed = 10f;
    public float jumpForce = 6f;
    public Transform groundCheck;
    public float groundDistance = 0.55f;
    public LayerMask groundMask;
    public bool isInFunnyMode = false; // toggled externally (orange)

    [Tooltip("Optional: camera transform used to compute movement directions. If left empty, Camera.main will be used.")]
    public Transform cameraTransform;

    private Rigidbody rb;
    private Vector3 moveInput;
    private bool wantJump;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // Read input relative to camera (GTA-style)
        float h = Input.GetAxis("Horizontal"); // A/D
        float v = Input.GetAxis("Vertical");   // W/S

        Vector3 camForward = Vector3.zero;
        Vector3 camRight = Vector3.zero;
        if (cameraTransform != null)
        {
            camForward = cameraTransform.forward;
            camRight = cameraTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();
        }
        else
        {
            camForward = transform.forward;
            camRight = transform.right;
        }

        moveInput = (camRight * h + camForward * v);

        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded())
            wantJump = true;
    }

    void FixedUpdate()
    {
        Vector3 vel = rb.velocity;

        Vector3 moveDir = moveInput;
        if (moveDir.sqrMagnitude > 0.001f)
        {
            moveDir = moveDir.normalized;
            // Apply movement relative to camera
            Vector3 targetVel = moveDir * moveSpeed;
            rb.velocity = new Vector3(targetVel.x, vel.y, targetVel.z);

            // Smoothly rotate player to face movement direction
            Quaternion targetRot = Quaternion.LookRotation(moveDir, Vector3.up);
            Quaternion smoothed = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
            rb.MoveRotation(smoothed);
        }
        else
        {
            // No horizontal input: stop horizontal movement but preserve vertical velocity
            rb.velocity = new Vector3(0f, vel.y, 0f);
        }

        if (wantJump)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
            wantJump = false;
        }
    }

    bool IsGrounded()
    {
        if (groundCheck == null) return false;
        return Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
    }

    // Called by enemy when player dies
    public void Die()
    {
        Debug.Log("Player KILLED");
        // respawn position required: x=20, z=1 (keep y at 2)
        transform.position = new Vector3(20f, 2f, 1f);
        rb.velocity = Vector3.zero;
    }
}
