
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public Slider StaminaBar;

    [Header("Movement")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float crouchSpeed = 3f;
    public float jumpPower = 7f;
    public float gravity = 20f;

    [Header("Mouse Look")]
    public float lookSpeed = 2f;
    public float lookXLimit = 90f;

    [Header("Crouching")]
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchTransitionSpeed = 15f;

    [Header("Stamina")]
    public float maxStamina = 5f;
    public float staminaDrain = 1.5f;
    public float jumpStaminaDrain = 0.5f;
    public float staminaRegen = 0.5f;

    public float staminaRegenDelay = 3f;
    private float staminaRegenTimer;

    [Header("Stamina Colors")]
    public Color highStaminaColor = Color.green;
    public Color mediumStaminaColor = Color.yellow;
    public Color lowStaminaColor = Color.red;

    [Header("Field of View")]
    public float normalFOV = 60f;
    public float sprintFOV = 90f;
    public float fovTransitionSpeed = 5f;

    [Header("Head Bob")]
    public float walkBobSpeed = 12f;
    public float walkBobAmount = 0.075f;
    public float sprintBobSpeed = 16f;
    public float sprintBobAmount = 0.10f;
    public float jumpBobSpeed = 10f;
    public float jumpBobAmount = 0.3f;
    public float impactDuration = 0.3f;
    public float impactAmount = 0.25f;

    private CharacterController characterController;

    private Vector3 moveDirection = Vector3.zero;
    private Vector3 originalCameraPosition;

    private float rotationX = 0f;
    private float currentStamina;
    private float targetHeight;
    private float bobTimer = 0f;
    private float impactTimer;

    private bool canMove = true;
    private bool isCurrentlyRunning = false;
    private bool canSprint = true;
    private bool wasGrounded;
    private bool isImpacting;

    void Start()
    {
        InitializePlayer();
    }

    void Update()
    {
        HandleCrouch();
        HandleSprint();
        HandleStamina();
        HandleFOV();
        HandleMovement();
        HandleJump();
        HandleGravity();
        HandleMouseLook();
        HandleImpact();
        HeadBob();
    }

    void InitializePlayer()
    {
        playerCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();

        originalCameraPosition = playerCamera.transform.localPosition;

        playerCamera.fieldOfView = normalFOV;

        currentStamina = maxStamina;
        StaminaBar.maxValue = maxStamina;
        StaminaBar.minValue = 0;
        StaminaBar.value = currentStamina;

        targetHeight = defaultHeight;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    //za pausemenu camera lock ovo//
    public void SetCanMove(bool state)
    {
        canMove = state;
    }

    void HandleCrouch()
    {
        if (Input.GetKey(KeyCode.LeftControl) && canMove)
        {
            targetHeight = crouchHeight;
        }
        else
        {
            targetHeight = defaultHeight;
        }

        characterController.height = Mathf.Lerp(
            characterController.height,
            targetHeight,
            crouchTransitionSpeed * Time.deltaTime
        );

        if (IsCrouching())
        {
            isCurrentlyRunning = false;
        }
    }

    bool IsCrouching()
    {
        return Mathf.Abs(characterController.height - crouchHeight) < 0.1f;
    }

    void HandleSprint()
    {
        if (currentStamina <= 0f)
        {
            canSprint = false;
        }

        if (!Input.GetKey(KeyCode.LeftShift) && currentStamina >= 1.25f)
        {
            canSprint = true;
        }

        isCurrentlyRunning =
            Input.GetKey(KeyCode.LeftShift) &&
            !IsCrouching() &&
            currentStamina > 0 &&
            canSprint;
    }

    void HandleStamina()
    {
        if (isCurrentlyRunning)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
            staminaRegenTimer = staminaRegenDelay;
        }
        else
        {
            if (currentStamina <= 0f)
            {
                if (staminaRegenTimer > 0f)
                {
                    staminaRegenTimer -= Time.deltaTime;
                }
                else
                {
                    currentStamina += staminaRegen * Time.deltaTime;
                }
            }
            else
            {
                currentStamina += staminaRegen * Time.deltaTime;
            }
        }

        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
        StaminaBar.value = currentStamina;
        UpdateStaminaColor();
    }

    void UpdateStaminaColor()
    {
        Image fillImage = StaminaBar.fillRect.GetComponent<Image>();

        float staminaPercentage = currentStamina / maxStamina;

        if (staminaPercentage > 0.5f)
        {
            fillImage.color = highStaminaColor;
        }
        else if (staminaPercentage > 0.25f)
        {
            fillImage.color = mediumStaminaColor;
        }
        else
        {
            fillImage.color = lowStaminaColor;
        }
    }


    //Ovo se ne zove u ovoj skripti, nego u HealthBar skripti kada umres da ti reseta sprint na max//
    public void ResetStamina()
    {
        currentStamina = maxStamina;
        StaminaBar.value = currentStamina;
        staminaRegenTimer = 0f;
        canSprint = true;
        isCurrentlyRunning = false;
    }

    void HandleFOV()
    {
        float targetFOV = isCurrentlyRunning ? sprintFOV : normalFOV;

        playerCamera.fieldOfView = Mathf.Lerp(
            playerCamera.fieldOfView,
            targetFOV,
            fovTransitionSpeed * Time.deltaTime
        );
    }

    void HandleMovement()
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float currentSpeed = IsCrouching()
            ? crouchSpeed
            : (isCurrentlyRunning ? runSpeed : walkSpeed);

        float curSpeedX = canMove ? currentSpeed * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? currentSpeed * Input.GetAxis("Horizontal") : 0;

        float movementDirectionY = moveDirection.y;

        if (characterController.isGrounded)
        {
            moveDirection = (forward * curSpeedX) + (right * curSpeedY);
        }
        else
        {
            Vector3 horizontalVelocity = new Vector3(moveDirection.x, 0, moveDirection.z);
            Vector3 inputVelocity = (forward * curSpeedX) + (right * curSpeedY);

            if (inputVelocity != Vector3.zero)
            {
                horizontalVelocity = inputVelocity;
            }

            moveDirection = horizontalVelocity;
        }

        moveDirection.y = movementDirectionY;
    }

    void HandleJump()
    {
        if (Input.GetButton("Jump") &&
            canMove &&
            characterController.isGrounded &&
            currentStamina >= jumpStaminaDrain)
        {
            currentStamina -= jumpStaminaDrain;
            moveDirection.y = jumpPower;
        }
    }

    void HandleGravity()
    {
        if (!characterController.isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        characterController.Move(moveDirection * Time.deltaTime);
    }
    void HandleMouseLook()
    {
        if (!canMove)
            return;

        rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

        transform.rotation *= Quaternion.Euler(
            0,
            Input.GetAxis("Mouse X") * lookSpeed,
            0
        );
    }

    void HandleImpact()
    {
        bool groundedAfterMove = characterController.isGrounded;

        if (groundedAfterMove && !wasGrounded)
        {
            impactTimer = impactDuration;
            isImpacting = true;
        }

        wasGrounded = groundedAfterMove;
    }

   

    void HeadBob(bool isJump = false)
    {
        if (isImpacting)
        {
            impactTimer -= Time.deltaTime;

            float t = Mathf.Clamp01(impactTimer / impactDuration);
            float offset = -impactAmount * Mathf.Sin(t * Mathf.PI);

            playerCamera.transform.localPosition =
                originalCameraPosition + Vector3.up * offset;

            if (impactTimer <= 0f)
            {
                isImpacting = false;
            }

            return;
        }

        if (!characterController.isGrounded || !canMove)
        {
            playerCamera.transform.localPosition = Vector3.Lerp(
                playerCamera.transform.localPosition,
                originalCameraPosition,
                isJump ? 25f * Time.deltaTime : 10f * Time.deltaTime
            );

            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        bool isMoving = Mathf.Abs(horizontal) > 0.1f ||
                        Mathf.Abs(vertical) > 0.1f;

        if (isMoving)
        {
            float bobSpeed = isCurrentlyRunning ? sprintBobSpeed : walkBobSpeed;
            float bobAmount = isCurrentlyRunning ? sprintBobAmount : walkBobAmount;

            bobTimer += Time.deltaTime * bobSpeed;

            float bobY = Mathf.Sin(bobTimer) * bobAmount;

            playerCamera.transform.localPosition = new Vector3(
                originalCameraPosition.x,
                originalCameraPosition.y + bobY,
                originalCameraPosition.z
            );
        }
        else
        {
            bobTimer = 0f;

            playerCamera.transform.localPosition = Vector3.Lerp(
                playerCamera.transform.localPosition,
                originalCameraPosition,
                10f * Time.deltaTime
            );
        }
    }
}
