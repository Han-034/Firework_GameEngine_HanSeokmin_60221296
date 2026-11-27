using UnityEngine;

namespace FireworksAssignment
{
    [ExecuteAlways]
    public sealed class BackdropCover : MonoBehaviour
    {
        public Camera sceneCamera;
        public SpriteRenderer artwork;

        void LateUpdate()
        {
            if (!sceneCamera || !artwork || !artwork.sprite) return;
            var size = artwork.sprite.bounds.size;
            float height = 2 * sceneCamera.orthographicSize;
            float scale = Mathf.Max(height / size.y, height * sceneCamera.aspect / size.x);
            transform.localScale = new Vector3(scale, scale, 1);
        }
    }
}
