using UnityEngine;

namespace LeftLeftLeft.Vehicle
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class RallyVehicleController : MonoBehaviour
    {
        [Header("Power")]
        [SerializeField, Min(0f)] private float motorTorque = 1850f;
        [SerializeField, Min(0f)] private float brakeForce = 3200f;
        [SerializeField, Min(0f)] private float handbrakeForce = 4200f;
        [SerializeField, Min(1f)] private float maxSpeedKph = 155f;

        [Header("Steering")]
        [SerializeField, Range(5f, 55f)] private float maxSteerAngle = 30f;
        [SerializeField, Range(0.1f, 4f)] private float steeringSensitivity = 1f;
        [SerializeField, Min(0f)] private float steeringResponse = 5f;

        [Header("Grip / Drift")]
        [SerializeField, Range(0.1f, 3f)] private float lateralGrip = 1.15f;
        [SerializeField, Range(0f, 1f)] private float driftGripMultiplier = 0.48f;
        [SerializeField, Min(0f)] private float downforce = 35f;

        [Header("Wheel Colliders (optional)")]
        [SerializeField] private WheelCollider[] driveWheels;
        [SerializeField] private WheelCollider[] frontWheels;
        [SerializeField] private WheelCollider[] allWheels;

        private Rigidbody body;
        private float steer, throttle, brake;
        private bool handbrake;
        private float currentSteer;

        public float SpeedKph => body == null ? 0f : body.linearVelocity.magnitude * 3.6f;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.centerOfMass = new Vector3(0f, -0.35f, 0.05f);
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        public void SetInput(float steering, float acceleration, float braking, bool handbrakeActive)
        {
            steer = Mathf.Clamp(steering, -1f, 1f);
            throttle = Mathf.Clamp01(acceleration);
            brake = Mathf.Clamp01(braking);
            handbrake = handbrakeActive;
        }

        public void SetSteeringSensitivity(float value) => steeringSensitivity = Mathf.Clamp(value, 0.1f, 4f);

        private void FixedUpdate()
        {
            float speedFactor = Mathf.Lerp(1f, 0.55f, Mathf.Clamp01(SpeedKph / maxSpeedKph));
            float targetSteer = steer * steeringSensitivity * maxSteerAngle * speedFactor;
            currentSteer = Mathf.MoveTowards(currentSteer, targetSteer, steeringResponse * maxSteerAngle * Time.fixedDeltaTime);

            if (frontWheels != null && frontWheels.Length > 0)
            {
                foreach (var wheel in frontWheels)
                    if (wheel != null) wheel.steerAngle = currentSteer;
            }
            else if (Mathf.Abs(steer) > 0.01f)
            {
                // Arcade yaw steering for the generated prototype until wheel colliders are installed.
                body.AddTorque(Vector3.up * steer * steeringSensitivity * 950f * speedFactor, ForceMode.Force);
            }

            if (driveWheels != null)
                foreach (var wheel in driveWheels)
                    if (wheel != null)
                    {
                        wheel.motorTorque = SpeedKph < maxSpeedKph ? throttle * motorTorque / Mathf.Max(1, driveWheels.Length) : 0f;
                        wheel.brakeTorque = brake * brakeForce;
                    }

            if (allWheels != null)
                foreach (var wheel in allWheels)
                {
                    if (wheel == null) continue;
                    if (handbrake && (driveWheels == null || System.Array.IndexOf(driveWheels, wheel) < 0))
                        wheel.brakeTorque = Mathf.Max(wheel.brakeTorque, handbrakeForce);
                    var sideways = wheel.sidewaysFriction;
                    sideways.stiffness = lateralGrip * (handbrake ? driftGripMultiplier : 1f);
                    wheel.sidewaysFriction = sideways;
                }

            // Fallback propulsion keeps the prototype drivable before WheelColliders are authored.
            if (driveWheels == null || driveWheels.Length == 0)
                body.AddForce(transform.forward * throttle * motorTorque * 4.5f, ForceMode.Force);

            if (brake > 0f && (allWheels == null || allWheels.Length == 0))
                body.AddForce(-transform.forward * brake * 18f, ForceMode.Acceleration);

            body.AddForce(-transform.up * downforce * body.linearVelocity.magnitude, ForceMode.Force);
        }
    }
}
