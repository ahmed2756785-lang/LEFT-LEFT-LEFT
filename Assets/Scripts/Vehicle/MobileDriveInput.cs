using UnityEngine;

namespace LeftLeftLeft.Vehicle
{
    public sealed class MobileDriveInput : MonoBehaviour
    {
        [SerializeField] private RallyVehicleController vehicle;
        private float steering;
        private bool accelerating, braking, handbraking;

        public void Configure(RallyVehicleController target) => vehicle = target;
        public void SetSteering(float value) => steering = Mathf.Clamp(value, -1f, 1f);
        public void PressThrottle() => accelerating = true;
        public void ReleaseThrottle() => accelerating = false;
        public void PressBrake() => braking = true;
        public void ReleaseBrake() => braking = false;
        public void PressHandbrake() => handbraking = true;
        public void ReleaseHandbrake() => handbraking = false;

        private void Update()
        {
            if (vehicle != null)
                vehicle.SetInput(steering, accelerating ? 1f : 0f, braking ? 1f : 0f, handbraking);
        }
    }
}
