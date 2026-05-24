using Cinemachine;    
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement")] 
    [SerializeField] private float movementSpeed;
    [SerializeField] private float jumpHeight;
    [SerializeField] private float gravityScale;

    [Header("Ground Detection")]
    [SerializeField] private Transform feet;
    [SerializeField] private float detectionRadius;
    [SerializeField] private LayerMask whatIsGround;

    [SerializeField] Animator animator;

    private CharacterController controller;
    private Camera cam;

    private bool isGrounded;
    private Vector2 inputVector;
    private Vector3 verticalMovement;

    public PlayerInput PlayerInput { get; private set; }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        PlayerInput = GetComponent<PlayerInput>();
        cam = Camera.main;
        
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnEnable()
    {
        PlayerInput.actions["Move"].canceled += UpdateMovement;
        PlayerInput.actions["Move"].performed += UpdateMovement;
        PlayerInput.actions["Jump"].started += Jump;
    }

    private void UpdateMovement(InputAction.CallbackContext ctx)
    {
        inputVector = ctx.ReadValue<Vector2>();
    }
    
    private void Jump(InputAction.CallbackContext ctx)
    {
        if (isGrounded)
        {
            verticalMovement.y = Mathf.Sqrt(-2 * gravityScale * jumpHeight);
        }
    }

    void Update()
    {
        GroundCheck();
        ApplyGravity();
        MoveAndRotate();

        if (animator != null)
        {
            animator.SetFloat("Speed", inputVector.magnitude);
        }
    }

    private void MoveAndRotate()
    {
        // Rotar el cuerpo con la cámara
        transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0);
        
        // Calcular movimiento
        Vector3 movement = Vector3.zero;
        
        if (inputVector.magnitude > 0)
        {
            // Calcular ángulo basado en input y cámara
            float angle = Mathf.Atan2(inputVector.x, inputVector.y) * Mathf.Rad2Deg + cam.transform.eulerAngles.y;
            
            // Calcular velocidad (respeta magnitud del joystick)
            float speed = movementSpeed * inputVector.magnitude;
            
            // Rotar Vector3.forward al ángulo calculado
            Vector3 direction = Quaternion.Euler(0, angle, 0) * Vector3.forward;
            
            movement = direction * speed;
        }
        
        // Aplicar movimiento
        controller.Move((movement + verticalMovement) * Time.deltaTime);
    }

    private void ApplyGravity()
    {
        if (isGrounded && verticalMovement.y < 0)
        {
            verticalMovement.y = -2f;
        }
        else
        {
            verticalMovement.y += gravityScale * Time.deltaTime;
        }
    }

    private void GroundCheck()
    {
        isGrounded = Physics.CheckSphere(feet.position, detectionRadius, whatIsGround);
    }

    private void OnDrawGizmos()
    {
        if (feet != null)
        {
            Gizmos.DrawSphere(feet.position, detectionRadius);
        }
    }
}
