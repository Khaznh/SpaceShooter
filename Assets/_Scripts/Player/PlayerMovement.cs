using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private PlayerController playerController;
    private PlayerInput playerInput;
    private Vector2 moveInput;

    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float border = 8f;

    private void Awake()
    {
        playerInput = new PlayerInput();
        playerController = transform.parent.GetComponent<PlayerController>();
    }

    private void OnEnable()
    {
        playerInput.Enable();
    }

    private void OnDisable()
    {
        playerInput.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetMoveVector();
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void GetMoveVector()
    {
        moveInput = playerInput.Movement.Move.ReadValue<Vector2>();
    }

    private void MovePlayer()
    {
        playerController.Rb.MovePosition(playerController.Rb.position + moveInput * Time.fixedDeltaTime * moveSpeed);
    }
}
