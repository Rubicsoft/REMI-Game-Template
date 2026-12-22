using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static PlayerController Instance { get; private set; }
    public static Vector3 PlayerPosition { get; private set; }

    [SerializeField] private CharacterController playerController;
    [SerializeField] private float movementSpeed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {

    }

    private void OnDisable()
    {
        Instance = null;
    }

    private void Start()
    {
        Debug.Log("Hello World");

        if (playerController == null)
        {
            Debug.LogWarning("Player doesn\'t have CharacterController");
            enabled = false;
        }
    }

    private void Update()
    {
        if (playerController == null) return;

        PlayerPosition = playerController.transform.position;
    }

    private void MovementHandling()
    {

    }
}
