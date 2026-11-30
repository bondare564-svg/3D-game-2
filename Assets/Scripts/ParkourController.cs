using UnityEngine;

namespace ParkourGame
{
    [RequireComponent(typeof(CharacterController))]
    public class ParkourController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] float walkSpeed = 6f;
        [SerializeField] float sprintSpeed = 10f;
        [SerializeField] float acceleration = 12f;
        [SerializeField] float gravity = 28f;

        [Header("Jump")]
        [SerializeField] float jumpHeight = 2f;
        [SerializeField] float coyoteTime = 0.12f;
        [SerializeField] float jumpBufferTime = 0.15f;

        [Header("Camera")]
        [SerializeField] Transform cameraRoot;
        [SerializeField] float mouseSensitivity = 2f;
        [SerializeField] float verticalLimit = 85f;

        CharacterController controller;
        Vector3 velocity;
        Vector3 moveVelocity;
        float cameraPitch;
        float coyoteCounter;
        float jumpBufferCounter;

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (!cameraRoot)
                cameraRoot = Camera.main?.transform;
        }

        void Update()
        {
            HandleCamera();
            HandleMovement();

            if (Input.GetKeyDown(KeyCode.R))
                Respawn();

            if (Input.GetKeyDown(KeyCode.Escape))
                ToggleCursor();
        }

        void HandleCamera()
        {
            if (!cameraRoot || Cursor.lockState != CursorLockMode.Locked) return;

            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            transform.Rotate(Vector3.up * mouseX);
            cameraPitch = Mathf.Clamp(cameraPitch - mouseY, -verticalLimit, verticalLimit);
            cameraRoot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }

        void HandleMovement()
        {
            bool grounded = controller.isGrounded;

            if (grounded)
                coyoteCounter = coyoteTime;
            else
                coyoteCounter -= Time.deltaTime;

            if (Input.GetButtonDown("Jump"))
                jumpBufferCounter = jumpBufferTime;
            else
                jumpBufferCounter -= Time.deltaTime;

            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            Vector3 desiredDirection = (transform.right * input.x + transform.forward * input.y).normalized;
            float targetSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
            Vector3 targetVelocity = desiredDirection * targetSpeed;

            moveVelocity = Vector3.MoveTowards(moveVelocity, targetVelocity, acceleration * Time.deltaTime);

            if (jumpBufferCounter > 0f && coyoteCounter > 0f)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * 2f * gravity);
                jumpBufferCounter = 0f;
                coyoteCounter = 0f;
            }

            if (grounded && velocity.y < 0f)
                velocity.y = -2f;

            velocity.y -= gravity * Time.deltaTime;
            controller.Move((moveVelocity + Vector3.up * velocity.y) * Time.deltaTime);
        }

        void ToggleCursor()
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        public void Respawn()
        {
            Vector3 spawn = Vector3.up;
            if (Checkpoint.CurrentCheckpoint != null)
                spawn = Checkpoint.CurrentCheckpoint.position;

            controller.enabled = false;
            transform.position = spawn;
            velocity = Vector3.zero;
            moveVelocity = Vector3.zero;
            controller.enabled = true;
        }
    }
}
