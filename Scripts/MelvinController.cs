using UnityEngine;

public class MelvinController : MonoBehaviour
{
    public float maxSpeed = 10f;
    public float accel = 10f;
    public float decel = 10f;
    public float rotSpeed = 60f;
    public LayerMask groundMask;          
    public float groundCheckHeight = 0.5f;
    public float groundCheckDist = 2f;
    Rigidbody rb;
    float currentSpeed;
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.isKinematic = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }
    void FixedUpdate()
    {
        float forwardInput = Input.GetAxisRaw("Vertical");
        float horizInput = Input.GetAxis("Horizontal");
        if (Mathf.Approximately(forwardInput, 0f))
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, decel * Time.fixedDeltaTime);
        else
            currentSpeed = Mathf.MoveTowards(currentSpeed, forwardInput * maxSpeed, accel * Time.fixedDeltaTime);

        Vector3 moveDir = transform.forward;
        if (Physics.Raycast(transform.position + Vector3.up * groundCheckHeight,
        Vector3.down, out RaycastHit hit, groundCheckDist, groundMask))
        {
            moveDir = Vector3.ProjectOnPlane(transform.forward, hit.normal).normalized;

            Quaternion align = Quaternion.FromToRotation(transform.up, hit.normal) * rb.rotation;
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, align, 10f * Time.fixedDeltaTime));
        }
        Quaternion yaw = Quaternion.Euler(0f, horizInput * rotSpeed * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * yaw);

        Vector3 targetVel = moveDir * currentSpeed;
        rb.linearVelocity = new Vector3(targetVel.x, rb.linearVelocity.y, targetVel.z);
    }

}
