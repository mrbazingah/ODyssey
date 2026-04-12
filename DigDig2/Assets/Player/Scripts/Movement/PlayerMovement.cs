using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement instance { get; private set; }

    #region Variables
    [Header("Movement")]
    [SerializeField] float walkSpeed;
    [SerializeField] float runSpeed;
    [SerializeField] bool isRunning;
    [SerializeField] float walkFootstepDelay;
    [SerializeField] float runFootstepDelay;
    [Header("Jump")]
    [SerializeField] float jumpPower;
    [SerializeField] float gravity;
    [SerializeField] bool isGrounded;
    [Header("Crouch")]
    [SerializeField] float crouchHeight;
    [SerializeField] float defaultHeight;
    [SerializeField] float crouchSpeed;
    [Header("Look")]
    [SerializeField] float lookSpeed;
    [SerializeField] float lookXLimit;
    [Header("Camera Shake")]
    [SerializeField] float shakeAmplitude = 0.05f;
    [SerializeField] float walkShakeFrequency = 8f;
    [SerializeField] float runShakeFrequency;
    [SerializeField] bool enableShake = true;

    float currentWalkSpeed;
    float currentRunSpeed;
    float savedRunSpeed;
    bool isPlayingFootstep;

    float rotationX; // Pitch (vertical)
    float rotationY; // Yaw (horizontal)
    Camera cam;
    Vector3 camOriginalPosition;

    Vector3 moveDirection;
    Vector2 movementInput;

    bool canMove;

    Rigidbody myRigidbody;
    CapsuleCollider myBodyCollider;
    GroundCheck groundCheck;
    [SerializeField] PlayerShooting shooting;
    AudioManager audioManager;
    #endregion

    void Awake()
    {
        SetCanMove(true);
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    void Start()
    {
        myRigidbody = GetComponent<Rigidbody>();
        myBodyCollider = GetComponent<CapsuleCollider>();
        groundCheck = FindFirstObjectByType<GroundCheck>();
        audioManager = FindFirstObjectByType<AudioManager>();

        SetCanMove(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentWalkSpeed = walkSpeed;
        currentRunSpeed = runSpeed;

        // Get the main camera.
        cam = Camera.main;
        camOriginalPosition = cam.transform.localPosition;

        // Initialize yaw based on current rotation.
        rotationY = transform.rotation.eulerAngles.y;

        canMove = true;
    }

    void Update()
    {
        if (!canMove)
            return;

        transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, rotationY, transform.rotation.eulerAngles.z);

        Movement();
        ApplyGravity();
        CameraShake();
        ChangeValuesOnChange();

        isGrounded = groundCheck.GetIsGrounded();
    }

    void ChangeValuesOnChange()
    {
        if (savedRunSpeed != runSpeed)
        {
            savedRunSpeed = runSpeed;
            currentRunSpeed = runSpeed;
        }
    }

    #region Movement
    public void OnMove(InputAction.CallbackContext context)
    {
        if (!canMove)
            return;

        movementInput = context.ReadValue<Vector2>();
    }

    void Movement()
    {
        // Since transform.rotation has already been updated,
        // transform.forward/right reflect the correct updated yaw.
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        Vector2 curSpeed = (isRunning ? currentRunSpeed : currentWalkSpeed) * movementInput;
        moveDirection = (forward * curSpeed.y) + (right * curSpeed.x);
        myRigidbody.linearVelocity = new Vector3(moveDirection.x, myRigidbody.linearVelocity.y, moveDirection.z);

        if (shooting != null && !shooting.GetCanRun())
        {
            isRunning = false;
        }

        if (!isPlayingFootstep && movementInput != Vector2.zero && isGrounded)
        {
            StartCoroutine(FootstepDelay());
        }
    }

    IEnumerator FootstepDelay()
    {
        isPlayingFootstep = true;

        int footstepIndex = Random.Range(0, audioManager.footsteps.Length);
        AudioClip footstepClip = audioManager.footsteps[footstepIndex];
        audioManager.PlayAudioClip(footstepClip, transform);

        float delay = isRunning ? runFootstepDelay : walkFootstepDelay;
        yield return new WaitForSeconds(delay);

        isPlayingFootstep = false;
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (!shooting.GetCanRun() || !canMove)
        {
            isRunning = false;
            return;
        }

        isRunning = context.performed;
    }

    public bool GetIsRunning()
    {
        return isRunning;
    }
    #endregion

    #region Jump
    public void OnJump(InputAction.CallbackContext context)
    {
        if (!canMove)
            return;

        if (context.started && isGrounded)
        {
            Jump();
        }
    }

    void Jump()
    {
        int gruntIndex = Random.Range(0, audioManager.maleGrunts.Length);
        AudioClip gruntClip = audioManager.maleGrunts[gruntIndex];
        audioManager.PlayAudioClip(gruntClip, transform);

        myRigidbody.linearVelocity = new Vector3(myRigidbody.linearVelocity.x, 0, myRigidbody.linearVelocity.z);
        myRigidbody.linearVelocity += new Vector3(0, jumpPower, 0);
        isGrounded = false;
    }

    void ApplyGravity()
    {
        float velocity = myRigidbody.linearVelocity.y;
        if (isGrounded && (velocity < 0 || velocity > 0))
        {
            velocity = 0f;
        }
        else
        {
            velocity = gravity * Time.unscaledDeltaTime;
        }

        myRigidbody.linearVelocity -= new Vector3(0, velocity, 0);
    }
    #endregion

    #region Camera Shake
    void CameraShake()
    {
        if (!enableShake || movementInput == Vector2.zero)
            return;

        float shakeFrequency = isRunning ? runShakeFrequency : walkShakeFrequency;
        float shakeOffsetY = Mathf.Sin(Time.time * shakeFrequency) * shakeAmplitude;
        Vector3 shakePosition = camOriginalPosition + new Vector3(0, shakeOffsetY, 0);
        cam.transform.localPosition = shakePosition;
    }
    #endregion

    #region Other
    public void OnCrouch(InputAction.CallbackContext context)
    {
        if (!canMove)
            return;

        if (context.performed)
        {
            myBodyCollider.height = crouchHeight;
            currentWalkSpeed = crouchSpeed;
            currentRunSpeed = crouchSpeed;
        }
        else if (context.canceled)
        {
            myBodyCollider.height = defaultHeight;
            currentWalkSpeed = walkSpeed;
            currentRunSpeed = runSpeed;
        }
    }

    public bool GetIsCrouching()
    {
        return myBodyCollider.height == crouchHeight;
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        if (!canMove)
            return;

        rotationX -= context.ReadValue<Vector2>().y * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
        cam.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        rotationY += (context.ReadValue<Vector2>().x * lookSpeed);
    }

    public void SetCanMove(bool b)
    {
        canMove = b;
    }
    #endregion
}
