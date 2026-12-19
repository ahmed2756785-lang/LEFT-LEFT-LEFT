using UnityEngine;

namespace LeftLeftLeft.CameraSystem
{
    public sealed class RallyCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 localOffset = new Vector3(0f, 3.2f, -7.5f);
        [SerializeField, Min(0.1f)] private float positionSmooth = 5f;
        [SerializeField, Min(0.1f)] private float rotationSmooth = 7f;
        [SerializeField, Range(0f, 5f)] private float speedFov = 1.2f;
        [SerializeField] private float baseFov = 62f;
        [SerializeField] private float maxFov = 76f;
        private Camera cam;

        private void Awake() => cam = GetComponent<Camera>();
        public void SetTarget(Transform value) => target = value;

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.TransformPoint(localOffset);
            transform.position = Vector3.Lerp(transform.position, desired, positionSmooth * Time.deltaTime);
            Quaternion rotation = Quaternion.LookRotation(target.position + target.forward * 5f - transform.position, target.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, rotationSmooth * Time.deltaTime);
            if (cam != null)
            {
                float speed = target.TryGetComponent<Rigidbody>(out var rb) ? rb.linearVelocity.magnitude : 0f;
                cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Mathf.Clamp(baseFov + speed * speedFov, baseFov, maxFov), Time.deltaTime * 2f);
            }
        }
    }
}
