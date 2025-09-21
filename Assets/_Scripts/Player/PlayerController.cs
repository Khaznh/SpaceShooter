using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public Rigidbody2D Rb { get; private set; }
    public PlayerMovement PlayerMovement { get; private set; }

    private void Awake()
    {
        Rb = transform.GetComponent<Rigidbody2D>();
        PlayerMovement = transform.Find("PlayerMovement").GetComponent<PlayerMovement>();
    }
}
