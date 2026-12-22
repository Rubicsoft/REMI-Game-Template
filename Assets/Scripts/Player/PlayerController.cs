using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }
    public static Vector3 PlayerPosition { get; private set; }

    [SerializeField] private CharacterController playerController;
    [SerializeField] private float movementSpeed = 5f;

    private InputAction moveInput;
    private InputAction jumpInput;

    private Vector3 bodyVelocity;
    private Vector3 _bodyVelocity;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        moveInput = InputSystem.actions?.FindAction("Move");
        jumpInput = InputSystem.actions?.FindAction("Jump");

        if (playerController == null)
        {
            Debug.LogWarning("Player doesn\'t have CharacterController");
            enabled = false;
        }
    }

    private void OnEnable()
    {
        // jumpInput.performed += _ => Debug.Log("JUMPED");
    }

    private void OnDisable()
    {
        // jumpInput.performed -= _ => Debug.Log("JUMPED");

        Instance = null;
    }

    private void Update()
    {
        if (playerController == null) return;

        PlayerPosition = playerController.transform.position;
        MovementHandling();
    }

    private void MovementHandling()
    {
        Vector2 moveDirection = moveInput.ReadValue<Vector2>();
        _bodyVelocity = new Vector3(moveDirection.x, 0f, moveDirection.y) * movementSpeed * Time.deltaTime;
        bodyVelocity = Vector3.Lerp(bodyVelocity, _bodyVelocity, Time.deltaTime * 8f);

        playerController?.Move(bodyVelocity);
    }
}
