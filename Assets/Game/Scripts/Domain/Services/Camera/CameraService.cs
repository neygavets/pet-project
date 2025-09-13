using UnityEngine;

namespace Game.Domain.Services
{
    public class CameraService : MonoBehaviour, ICameraService
    {
        public Camera Camera => _camera;

        [SerializeField] private Camera _camera;
        [SerializeField] private BoxCollider _levelBoundsCollider;

        private Bounds _cameraBounds;

        private void Start ()
        {
            var h = _camera.orthographicSize;
            var w = _camera.aspect * h;

            var levelBounds = _levelBoundsCollider.bounds;

            var minX = levelBounds.min.x + w;
            var maxX = levelBounds.extents.x - w;

            var minZ = levelBounds.min.z + h;
            var maxZ = levelBounds.extents.z - h;

            _cameraBounds = new Bounds ();
            _cameraBounds.SetMinMax (
                new Vector3 (minX, 0f, minZ),
                new Vector3 (maxX, 0f, maxZ));
        }

        public Vector3 GetCameraPositionTo ( Vector3 target )
        {
            return new Vector3 (
                Mathf.Clamp (target.x, _cameraBounds.min.x, _cameraBounds.max.x),
                transform.position.y,
                Mathf.Clamp (target.z, _cameraBounds.min.z, _cameraBounds.max.z)
            );
        }

        public void SetCameraPositionTo ( Vector3 target )
        {
            transform.position = GetCameraPositionTo (target);
        }
    }
}
