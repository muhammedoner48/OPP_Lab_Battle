using UnityEngine;

namespace OopLab
{
    /// <summary>Swings the right-wall leaf inward around its top hinge at scene start.</summary>
    public sealed class EntranceDoor : MonoBehaviour
    {
        [SerializeField, Range(0, 100)] private float openAngle = 85f;
        [SerializeField, Min(1)] private float degreesPerSecond = 70f;
        private float angle;
        private void Update()
        {
            angle = Mathf.MoveTowards(angle, -openAngle, degreesPerSecond * Time.deltaTime);
            transform.localRotation = Quaternion.Euler(0, 0, angle);
        }
    }
}
