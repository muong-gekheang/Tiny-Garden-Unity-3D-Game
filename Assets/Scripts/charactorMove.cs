using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;      // Speed of movement
    public Rigidbody rb;              // Reference to Rigidbody

    // Store the calculated movement vector for FixedUpdate
    private Vector3 movementVector;

    void Update()
    {
        // Get player input (WASD or Arrow Keys)
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        // Calculate the direction vector for use in FixedUpdate
        // We calculate this in Update() because it uses non-physics input
        movementVector = new Vector3(horizontalInput, 0f, verticalInput).normalized;
    }

    void FixedUpdate()
    {
        // --- 🔑 The Correction: Setting Velocity ---

        // Calculate the desired velocity, keeping the current Y (vertical) velocity 
        // for gravity/jumping/falling to work correctly.
        Vector3 desiredVelocity = movementVector * moveSpeed;

        // The rb.velocity line is the key change. We set the X and Z velocity (movement)
        // but preserve the Rigidbody's current Y velocity (gravity/falling).
        rb.velocity = new Vector3(desiredVelocity.x, rb.velocity.y, desiredVelocity.z);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("farm_soil"))
        {
            Debug.Log("You are hitting the farm");
        }
        
    }
}