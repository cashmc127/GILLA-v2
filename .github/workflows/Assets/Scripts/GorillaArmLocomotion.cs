
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GorillaArmLocomotion : MonoBehaviour
{
    public Transform leftHand;
    public Transform rightHand;

    public float pushForce = 2.6f;
    public float maxSpeed = 7f;
    public LayerMask groundMask;

    private Rigidbody rb;
    private Vector3 lastLeft;
    private Vector3 lastRight;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void Start()
    {
        if (leftHand) lastLeft = leftHand.position;
        if (rightHand) lastRight = rightHand.position;
    }

    void FixedUpdate()
    {
        if (!leftHand || !rightHand) return;

        PushFromHand(leftHand, ref lastLeft);
        PushFromHand(rightHand, ref lastRight);

        lastLeft = leftHand.position;
        lastRight = rightHand.position;

        rb.linearVelocity = Vector3.ClampMagnitude(
            rb.linearVelocity, maxSpeed
        );
    }

    void PushFromHand(Transform hand, ref Vector3 lastPosition)
    {
        Vector3 movement = hand.position - lastPosition;

        if (Physics.Raycast(hand.position, -movement.normalized,
            0.15f, groundMask))
        {
            rb.AddForce(-movement * pushForce,
                ForceMode.VelocityChange);
        }
    }
}
