using UnityEngine;
using UnityEngine.EventSystems;
namespace LeftLeftLeft.Vehicle
{
    public sealed class HoldDriveButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public enum DriveAction { Left, Right, Throttle, Brake, Handbrake }
        [SerializeField] private MobileDriveInput input;
        [SerializeField] private DriveAction action;
        public void Configure(MobileDriveInput target, DriveAction driveAction) { input = target; action = driveAction; }
        public void OnPointerDown(PointerEventData eventData) => Apply(true);
        public void OnPointerUp(PointerEventData eventData) => Apply(false);
        public void OnPointerExit(PointerEventData eventData) => Apply(false);
        private void Apply(bool pressed)
        {
            if (input == null) return;
            switch (action)
            {
                case DriveAction.Left: input.SetSteering(pressed ? -1f : 0f); break;
                case DriveAction.Right: input.SetSteering(pressed ? 1f : 0f); break;
                case DriveAction.Throttle: if (pressed) input.PressThrottle(); else input.ReleaseThrottle(); break;
                case DriveAction.Brake: if (pressed) input.PressBrake(); else input.ReleaseBrake(); break;
                case DriveAction.Handbrake: if (pressed) input.PressHandbrake(); else input.ReleaseHandbrake(); break;
            }
        }
    }
}