using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravity = -20f;
    
    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    
    private CharacterController controller;
    private Transform cameraTransform;
    private float verticalVelocity;
    
    // Dash state
    private bool isDashing;
    private float dashTimeLeft;
    private float dashCooldownLeft;
    private Vector3 dashDirection;
    
    // Animation hooks for later
    // private Animator animator;
    
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        
        Camera cam = Camera.main;
        if (cam == null) cam = FindFirstObjectByType<Camera>();
        if (cam != null) cameraTransform = cam.transform;
    }
    
    private void Update()
    {
        // Update cooldown
        if (dashCooldownLeft > 0)
        {
            dashCooldownLeft -= Time.deltaTime;
        }
        
        // Check for dash input (Space or Shift)
        if (Input.GetKeyDown(KeyCode.Space) && dashCooldownLeft <= 0 && !isDashing)
        {
            StartDash();
        }
        
        // Handle dash or normal movement
        if (isDashing)
        {
            HandleDash();
        }
        else
        {
            HandleNormalMovement();
        }
    }
    
    private void HandleNormalMovement()
    {
        // Get input
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        // Calculate direction relative to camera
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        
        Vector3 moveDirection = (forward * vertical + right * horizontal).normalized;
        
        // Apply gravity
        if (controller.isGrounded)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
        
        // Combine horizontal movement + vertical velocity
        Vector3 movement = moveDirection * moveSpeed;
        movement.y = verticalVelocity;
        
        // Move
        controller.Move(movement * Time.deltaTime);
        
        // Rotate to face movement direction
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
        
        // Animation
        // animator.SetFloat("Speed", moveDirection.magnitude * moveSpeed);
    }
    
    private void StartDash()
    {
        // Get current input direction for dash
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        
        dashDirection = (forward * vertical + right * horizontal).normalized;
        
        // If no input, dash forward
        if (dashDirection.magnitude < 0.1f)
        {
            dashDirection = transform.forward;
        }
        
        isDashing = true;
        dashTimeLeft = dashDuration;
        dashCooldownLeft = dashCooldown;
        
        // Animation trigger
        // animator.SetTrigger("Dash");
    }
    
    private void HandleDash()
    {
        dashTimeLeft -= Time.deltaTime;
        
        if (dashTimeLeft <= 0)
        {
            isDashing = false;
            return;
        }
        
        // Dash movement (no gravity during dash)
        Vector3 dashMovement = dashDirection * dashSpeed;
        controller.Move(dashMovement * Time.deltaTime);
        
        // Face dash direction
        transform.rotation = Quaternion.LookRotation(dashDirection);
    }
    
    // Debug display
    private void OnGUI()
    {
        if (dashCooldownLeft > 0)
        {
            GUI.Label(new Rect(10, 10, 200, 20), $"Dash Cooldown: {dashCooldownLeft:F1}s");
        }
    }
}