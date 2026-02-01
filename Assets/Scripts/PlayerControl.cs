using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    [SerializeField] int moveSpeed = 10;
    [SerializeField] float clampDistX = 10f;
    [SerializeField] float clampDistZ = 10f;
    Vector2 movement;
    Rigidbody rb;

    private void Start()
    {
        rb= GetComponent<Rigidbody>();
    }
    private void FixedUpdate()
    {
        
        HandleMovement();
    }
    public void Move(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
        
    }

    public void HandleMovement()
    {
        Vector3 current = rb.position;
        Vector3 moveDir = new Vector3(movement.x, 0, movement.y);
        Vector3 newPos = current + (moveDir * moveSpeed * Time.fixedDeltaTime);

        newPos.x = Mathf.Clamp(newPos.x, -clampDistX, clampDistX);
        newPos.z = Mathf.Clamp(newPos.z, 0, clampDistZ);

        rb.MovePosition(newPos);

    }
}
