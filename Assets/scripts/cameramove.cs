// Assets/Scripts/CameraFollow.cs
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0f, 2.2f, -6f);
    public float smoothTime = 0.12f;
    private Vector3 velocity = Vector3.zero;

    public float mouseSensitivity = 4f;
    private float yaw = 0f;
    private float pitch = 10f;
    public float minPitch = -25f;
    public float maxPitch = 70f;

    [Header("Funny mode camera settings")]
    [Tooltip("When player is in funny mode, camera will move opposite to arrow key input. This controls how fast the camera turns in response to keys.")]
    public float funnyCamYawSpeed = 80f;
    [Tooltip("Pitch speed for funny camera movement (degrees per second)")]
    public float funnyCamPitchSpeed = 40f;

    [Tooltip("Optional: assign the PlayerController here so the camera can set its cameraTransform automatically")]
    public PlayerController playerController;

    void Start()
    {
        // initialize yaw/pitch to current rotation so camera doesn't snap
        yaw = transform.eulerAngles.y;
        pitch = transform.eulerAngles.x;

        // If a PlayerController was assigned, give it this camera transform to use for movement-direction
        if (playerController != null && playerController.cameraTransform == null)
            playerController.cameraTransform = transform;

        // auto-find PlayerController on the assigned player if not set in inspector
        if (playerController == null && player != null)
            playerController = player.GetComponent<PlayerController>();
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Read mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        yaw += mouseX;
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // Fancy "funny mode" behavior: when active, camera moves opposite to arrow/wasd keys
        if (playerController != null && playerController.isInFunnyMode)
        {
            // Read arrow/wasd inputs
            float keyH = Input.GetAxis("Horizontal");
            float keyV = Input.GetAxis("Vertical");

            // apply opposite rotation based on key input (frame-rate independent)
            yaw -= keyH * funnyCamYawSpeed * Time.deltaTime;
            pitch += keyV * funnyCamPitchSpeed * Time.deltaTime;

            // also apply a small inverted response to mouse so camera feels more disorienting
            yaw -= mouseX * 0.25f;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredPos = player.position + rot * offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref velocity, smoothTime);
        transform.LookAt(player.position + Vector3.up * 1.2f);
    }
}
