using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Pcontroller : MonoBehaviour
{
    [Header("References")]
    public Transform playerCamera;
    Transform originalCamTransform;
    Camera cam;
    public Transform BasketBall;

    [Header("Mouse Look")]
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 85f;

    [Header("Movement")]
    public float walkSpeed = 7f;
    public float acceleration = 18f;
    public float dashAccel = 30f;
    public float deceleration = 22f;
    public float airControl = 0.45f;

    [Header("Jump")]
    public float jumpHeight = 1.4f;
    public float gravity = -24f;

    [Header("Dash")]
    public float dashSpeed = 18f;
    public float extraFOV = 5f;
    public float lowerHeight = 0.5f;
    public float dashDuration = 0.18f;
    public float dashCooldown = 0.8f;
    public KeyCode dashKey = KeyCode.LeftShift;

    private CharacterController controller;

    public Vector3 horizontalVelocity;
    public Vector3 verticalVelocity;

    private float cameraPitch;
    private float dashTimer;
    private float dashCooldownTimer;
    private Vector3 dashDirection;

    public bool isDashing;

    public Transform groundRay;
    public float rayDistance;

    float initialFieldOfView;

    public static Pcontroller PlayerCrt;
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        cam = playerCamera.gameObject.GetComponent<Camera>();
        initialFieldOfView= cam.fieldOfView;

        originalCamTransform = new GameObject("OriginalCamTransform").transform;
        originalCamTransform.parent = transform;
        originalCamTransform.position = playerCamera.position;
        originalCamTransform.rotation = playerCamera.rotation;

        PlayerCrt = this;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMouseLook();
        HandleInputs();
        HandleDash();
        IsGrounded();
        HandleMovements();
    }
    Vector3 InputDirection;
    private void FixedUpdate()
    {
      
    }

    void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxLookAngle, maxLookAngle);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
        }
    }

    void HandleInputs()
    {

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        InputDirection = transform.right * x + transform.forward * z;
        InputDirection = Vector3.ClampMagnitude(InputDirection, 1f);

        if (grounded == false)
        {
            verticalVelocity.y += gravity * Time.deltaTime;
        }
         

        if (Input.GetButtonDown("Jump") && grounded)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }


    }
    void HandleMovements()
    {
        Vector3 moySpeed = horizontalVelocity;
        float lerpAlpha = (moySpeed.magnitude - walkSpeed) / (dashSpeed - walkSpeed);
        if (isDashing)
        {
            float accel = dashAccel;
            if(Vector3.Dot(dashDirection,horizontalVelocity)<0)
                accel = 2f* dashAccel;


            horizontalVelocity += Vector3.ClampMagnitude(dashDirection * dashSpeed - horizontalVelocity, accel * Time.deltaTime);
            moySpeed = (horizontalVelocity + moySpeed) * 0.5f;

           
            cam.fieldOfView = Mathf.Lerp(initialFieldOfView, (initialFieldOfView + extraFOV), lerpAlpha);

            playerCamera.transform.position = Vector3.Lerp(originalCamTransform.position, originalCamTransform.position - Vector3.up * lowerHeight, lerpAlpha);

            controller.Move(moySpeed * Time.deltaTime);
            return;
        }
        float controlMultiplier = grounded ? 1f : airControl;

        Vector3 targetVelocity = InputDirection * walkSpeed;

        if (InputDirection.magnitude > 0.1 || horizontalVelocity.sqrMagnitude > walkSpeed * walkSpeed)
        {        
            horizontalVelocity += Vector3.ClampMagnitude(targetVelocity - horizontalVelocity, acceleration * controlMultiplier * Time.deltaTime);       
        }
        else
        {
            horizontalVelocity += Vector3.ClampMagnitude(targetVelocity - horizontalVelocity, deceleration * controlMultiplier * Time.deltaTime);
        }
        moySpeed = (horizontalVelocity + moySpeed) * 0.5f;

        cam.fieldOfView = Mathf.Lerp(initialFieldOfView, (initialFieldOfView + extraFOV), (moySpeed.magnitude - walkSpeed) / (dashSpeed - walkSpeed));
        playerCamera.transform.position = Vector3.Lerp(originalCamTransform.position, originalCamTransform.position - Vector3.up * lowerHeight, lerpAlpha);

        controller.Move((moySpeed + verticalVelocity) * Time.deltaTime);
    }


    bool grounded;
    void IsGrounded()
    {
        if (Physics.Raycast(groundRay.position, Vector3.down, rayDistance))
        {
            if(!grounded)
                verticalVelocity = Vector3.zero;

            grounded = true;
        }
        else
            grounded = false;
    }

    void HandleDash()
    {
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }

        if (isDashing)
        {
            dashTimer -= Time.deltaTime;

            if (dashTimer <= 0f)
            {
                isDashing = false;
              
                dashCooldownTimer = dashCooldown;
            }

            return;
        }

        if (Input.GetKeyDown(dashKey) && dashCooldownTimer <= 0f)
        {
            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");

            Vector3 inputDirection = transform.right * x + transform.forward * z;

            if (inputDirection.magnitude < 0.1f)
            {
                inputDirection = transform.forward;
            }

            dashDirection = inputDirection.normalized;
            isDashing = true;
            dashTimer = dashDuration;
        }
    }
}