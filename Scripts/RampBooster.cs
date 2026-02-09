using UnityEngine;

public class RampBooster : MonoBehaviour
{
    public float boostForce = 15f;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 boostDirection = (other.transform.forward + Vector3.up * 0.2f).normalized;
                rb.AddForce(boostDirection * boostForce, ForceMode.VelocityChange);
            }
        }
    }
}
