using UnityEngine;
using UnityEngine.UI;

namespace FireworksAssignment
{
    // Keep the lettering legible over the skyline while revealing the artwork on the right.
    public sealed class MenuShade : BaseMeshEffect
    {
        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive()) return;
            var rect = graphic.rectTransform.rect;
            var vertex = new UIVertex();
            for (int i = 0; i < mesh.currentVertCount; ++i)
            {
                mesh.PopulateUIVertex(ref vertex, i);
                var color = vertex.color;
                color.a = (byte)(color.a * (1 - Mathf.InverseLerp(rect.xMin, rect.xMax, vertex.position.x)));
                vertex.color = color;
                mesh.SetUIVertex(vertex, i);
            }
        }
    }
}
