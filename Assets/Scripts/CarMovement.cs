using UnityEngine;

public class CarMovement : MonoBehaviour
{
    [SerializeField]
    private WheelCollider frontRight;
    [SerializeField]
    private WheelCollider frontLeft;
    [SerializeField]
    private WheelCollider backRight;
    [SerializeField]
    private WheelCollider backLeft;

    [SerializeField]
    private Transform frontRightTransform;
    [SerializeField]
    private Transform frontLeftTransform;
    [SerializeField]
    private Transform backRightTransform;
    [SerializeField]
    private Transform backLeftTransform;
    public float acceleration = 500f;
    public float breakingForce = 100f;
    public float maxTurnAngle = 15f;

    private Rigidbody rb;
    private float currentAccelration = 0f;
    private float currentBreakForce = 0f;
    private float currentTurnAngle = 0f;

    [SerializeField] private float maxSpeed = 20f;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void FixedUpdate()
    {

        if (Input.GetKey(KeyCode.Space))
        {
            currentBreakForce = breakingForce;
            currentAccelration = 0f;
        }
        else
        {
            currentBreakForce = 0f;
            currentAccelration = Input.GetAxis("Vertical") * acceleration;
        }
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
        frontRight.motorTorque = currentAccelration;
        frontLeft.motorTorque = currentAccelration;
        // backLeft.motorTorque = currentAccelration;
        // backRight.motorTorque = currentAccelration;

        frontRight.brakeTorque = currentBreakForce;
        frontLeft.brakeTorque = currentBreakForce;
        backRight.brakeTorque = currentBreakForce;
        backLeft.brakeTorque = currentBreakForce;

        float speedFactor = rb.linearVelocity.magnitude / maxSpeed;
        float steeringMultiplier = 1f - (speedFactor * speedFactor);
        steeringMultiplier = Mathf.Clamp(steeringMultiplier, 0.25f, 1f);
        currentTurnAngle = Input.GetAxis("Horizontal") * maxTurnAngle * steeringMultiplier;

        frontRight.steerAngle = currentTurnAngle;
        frontLeft.steerAngle = currentTurnAngle;

        UpdateWheel(frontLeft, frontLeftTransform);
        UpdateWheel(frontRight, frontRightTransform);
        UpdateWheel(backLeft, backLeftTransform);
        UpdateWheel(backRight, backRightTransform);
    }
    void UpdateWheel(WheelCollider col, Transform trans)
    {
        Vector3 position;
        Quaternion rotation;
        col.GetWorldPose(out position, out rotation);

        trans.position = position;
        trans.rotation = rotation;
    }
}