using UnityEngine;

public class MelvinSki : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float turnSpeed = 25f;
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Vertical");
        float turnInput = Input.GetAxis("Horizontal");

        Vector3 move = transform.forward * moveInput * moveSpeed;

        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);

        transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.deltaTime);
    }
}
