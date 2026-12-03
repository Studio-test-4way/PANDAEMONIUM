using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpPower = 7f;
    public float gravity = 20f;
    public float lookSpeed = 2f;
    public float lookXLimit = 90f;
    public float defaultHeight = 2f;
    public float crouchHeight = 1f;
    public float crouchSpeed = 3f;
    public float crouchTransitionSpeed = 15f;
    public float maxStamina = 5f;
    public float staminaDrain = 1.5f;
    public float jumpStaminaDrain = 0.5f;
    public float staminaRegen = 0.5f;
    private float currentStamina;

    public float normalFOV = 60f;
    public float sprintFOV = 90;
    public float fovTransitionSpeed = 5f;

    public Slider staminaBar;

    [Header("Head Bob")]
    public float walkBobSpeed = 12f;
    public float walkBobAmount = 0.075f;

    public float sprintBobSpeed = 16f;
    public float sprintBobAmount = 0.10f;

    public float jumpBobSpeed = 10f;
    public float jumpBobAmount = 0.3f;
    public float impactDuration = 0.3f;
    public float impactAmount = 0.25f;

    private float bobTimer = 0f;
    private Vector3 originalCameraPosition;

    private Vector3 moveDirection = Vector3.zero;
    private float rotationX = 0;
    private CharacterController characterController;

    private bool canMove = true;
    private bool isCurrentlyRunning = false;
    private bool canSprint = true;
    private float targetHeight;

    private bool wasUsingStamina;
    private bool wasGrounded;
    private float impactTimer;
    private bool isImpacting;

    void Start()
    {
        playerCamera = GetComponentInChildren<Camera>();
        staminaBar = FindAnyObjectByType<Slider>();

        originalCameraPosition = playerCamera.transform.localPosition;

        playerCamera.fieldOfView = normalFOV;
        currentStamina = maxStamina;

        staminaBar.maxValue = maxStamina;
        staminaBar.minValue = 0;
        staminaBar.value = currentStamina;

        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        targetHeight = defaultHeight;
    }


    void Update()
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

       
        bool isGrounded = characterController.isGrounded;

        
        if (Input.GetKey(KeyCode.LeftControl) && canMove)
        {
            targetHeight = crouchHeight;
        }
        else
        {
            targetHeight = defaultHeight;
        }

        
        characterController.height = Mathf.Lerp(characterController.height, targetHeight, crouchTransitionSpeed * Time.deltaTime);

       
        bool isCrouching = Mathf.Abs(characterController.height - crouchHeight) < 0.1f;
        if (isCrouching)
        {
            isCurrentlyRunning = false; 
        }

        if (currentStamina <= 0f)
        {
            canSprint = false;
        }

  
        if (!Input.GetKey(KeyCode.LeftShift) && currentStamina >= maxStamina / 3)
        {
            canSprint = true;
        }


        if (Input.GetKey(KeyCode.LeftShift) && !isCrouching && currentStamina > 0 && canSprint)
        {
            isCurrentlyRunning = true;
        }
        else
        {
            isCurrentlyRunning = false;
        }


        if (isCurrentlyRunning)
        {
            currentStamina -= staminaDrain * Time.deltaTime;
        }
        else
        {
            currentStamina += staminaRegen * Time.deltaTime;
        }

        
        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);

        float targetFOV = isCurrentlyRunning ? sprintFOV : normalFOV;

        playerCamera.fieldOfView = Mathf.Lerp(
            playerCamera.fieldOfView,
            targetFOV,
            fovTransitionSpeed * Time.deltaTime
        );


        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);

        staminaBar.value = currentStamina;

        float currentSpeed = isCrouching ? crouchSpeed : (isCurrentlyRunning ? runSpeed : walkSpeed);
        float curSpeedX = canMove ? currentSpeed * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? currentSpeed * Input.GetAxis("Horizontal") : 0;

        
        float movementDirectionY = moveDirection.y;

        if (isGrounded)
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
        
        if (Input.GetButton("Jump") && canMove && isGrounded && currentStamina >= jumpStaminaDrain)
        {
            currentStamina -= jumpStaminaDrain;
            moveDirection.y = jumpPower;
        }
        
        if (!isGrounded)
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }



        characterController.Move(moveDirection * Time.deltaTime);

        bool groundedAfterMove = characterController.isGrounded;

        if (groundedAfterMove && !wasGrounded)
        {
            impactTimer = impactDuration;
            isImpacting = true;
        }

        wasGrounded = groundedAfterMove;

        if (canMove)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }

        HeadBob();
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