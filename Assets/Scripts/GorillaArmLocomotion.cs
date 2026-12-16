using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GorillaArmLocomotion : MonoBehaviour
{
    [Header("Tracked hands")]
    [SerializeField] private Transform leftHand;
    [SerializeField] private Transform rightHand;

    [Header("Movement")]
    [SerializeField] private float pushForce = 2.6f;
    [SerializeField] private float maxSpeed = 7f;
    [SerializeField] private float handRadius = 0.12f;
    [SerializeField] private LayerMask locomotionLayers = ~0;

    private Rigidbody body;
    private Vector3 previousLeft;
    private Vector3 previousRight;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.useGravity = true;
        body.freezeRotation = true;
        body.interpolation = RigidbodyInterpolation.Interpolate;
    }

    private void Start()
    {
        if (leftHand != null) previousLeft = leftHand.position;
        if (rightHand != null) previousRight = rightHand.position;
    }

    private void FixedUpdate()
    {
        PushFromHand(leftHand, ref previousLeft);
        PushFromHand(rightHand, ref previousRight);

        body.velocity = Vector3.ClampMagnitude(body.velocity, maxSpeed);
    }

    private void PushFromHand(Transform hand, ref Vector3 previousPosition)
    {
        if (hand == null) return;

        Vector3 currentPosition = hand.position;
        Vector3 handDelta = currentPosition - previousPosition;

        bool touching = Physics.CheckSphere(
            currentPosition,
            handRadius,
            locomotionLayers,
            QueryTriggerInteraction.Ignore
        );

        if (touching && handDelta.sqrMagnitude > 0.000001f)
        {
            body.AddForce(-handDelta * pushForce, ForceMode.VelocityChange);
        }

        previousPosition = currentPosition;
    }

    public void SetHands(Transform left, Transform right)
    {
        leftHand = left;
        rightHand = right;

        if (leftHand != null) previousLeft = leftHand.position;
        if (rightHand != null) previousRight = rightHand.position;
    }
}
