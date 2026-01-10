using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float runSpeed = 10f;
    [Range(0, 1)][SerializeField] private float gravity = 0.03f;
    [SerializeField] private float jump = 2f;

    [SerializeField] private float rotationSpeed = 1.0f;

    [Space]
    [SerializeField] private Transform cameraTarget;
    [Tooltip("ограничение угла")][SerializeField] private float topClamp = 90.0f;
    [SerializeField] private float bottomClamp = -90.0f;

    [Header("Настройки прыжка")]
    [SerializeField] private float groundedOffset = 0.76f;
    [SerializeField] private float groundedRadius = 0.28f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Звуки")]
    [SerializeField] private AudioClip walkSound;
    [SerializeField] private AudioClip jumpSound;
    

    private bool isGrounded;

    private float mouseX;
    private float mouseY;

    private float cinemachineTargetPitch;
    private float rotationVelocity;

    private CharacterController controller;
    private PlayerAnimations anims;

    private Vector3 inputDir;
    private float curSpeed = 5f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        controller = GetComponent<CharacterController>();
        anims = GetComponentInChildren<PlayerAnimations>();
        curSpeed = speed;
    }

    private void FixedUpdate()
    {
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - groundedOffset, transform.position.z);
        isGrounded = Physics.CheckSphere(spherePosition, groundedRadius, groundLayer, QueryTriggerInteraction.Ignore);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - groundedOffset, transform.position.z);
        Gizmos.DrawSphere(spherePosition, groundedRadius);
    }

    void Update()
    {
        GetInput();
        DoRotation();
        CheckForJump();
        DoMovement();
        DoAnimations();
        DoSounds();
    }


    private void GetInput()
    {
        float hor = Input.GetAxis("Horizontal");
        float ver = Input.GetAxis("Vertical");

        inputDir = new Vector3(hor, inputDir.y, ver);

        mouseX = Input.GetAxis("Mouse X");
        mouseY = Input.GetAxis("Mouse Y");

        if (Input.GetKey(KeyCode.LeftShift))
        {
            curSpeed = runSpeed;
        }
        else
        {
            curSpeed = speed;
        }
    }

    private void DoRotation()
    {
        if (DialogDisplayer.Instance.IsInDialog || MerchantDisplayer.Instance.IsWithMerchant || Pause.Instance.IsPaused)
            return;

        if (mouseX == 0f && mouseY == 0f)
            return;

        cinemachineTargetPitch += mouseY * rotationSpeed * -1;
        rotationVelocity = mouseX * rotationSpeed;

        cinemachineTargetPitch = ClampAngel(cinemachineTargetPitch, bottomClamp, topClamp);

        cameraTarget.localRotation = Quaternion.Euler(cinemachineTargetPitch, 0.0f, 0.0f);

        transform.Rotate(Vector3.up * rotationVelocity);

    }
    private float ClampAngel(float lfAngle, float lfMin, float lfMax)
    {
        if (lfAngle < -360f) lfAngle += 360f;
        if (lfAngle > 360f) lfAngle -= 360f;
        return Mathf.Clamp(lfAngle, lfMin, lfMax);
    }

    private void CheckForJump()
    {
        if (isGrounded)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                inputDir.y = jump;
                AudioManager.Instance.PlaySound(jumpSound, false);
            }
            else
            {
                inputDir.y = 0f;
            }
        }
        else
        {
            inputDir.y -= gravity;
        }
    }

    private void DoMovement()
    {
        Vector3 moveDirection = transform.TransformDirection(inputDir) * curSpeed;
        moveDirection.y = inputDir.y;

        controller.Move(moveDirection * Time.deltaTime);
    }

    private void DoAnimations()
    {
        anims.SetMotionSpeed(inputDir.normalized.magnitude * curSpeed);

        if(Input .GetKeyDown(KeyCode.Space))
        {
            anims.SetJumpAnim();
        }

        if(isGrounded)
        {
            anims.SetFallAnim(false);
        }
        else
        {
            anims.SetFallAnim(true);
        }
    }

    private void DoSounds()
    {
        if (inputDir.x != 0 || inputDir.z != 0)
            AudioManager.Instance.PlaySound(walkSound, false);
        else
            AudioManager.Instance.PauseSound(walkSound);
    }
}
