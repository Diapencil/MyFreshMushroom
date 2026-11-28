using UnityEngine;
using UnityEngine.UI;

namespace MyFreshMushroom
{
    [AddComponentMenu("UI/Popup Label")]
    public sealed class PopupLabel : Text
    {
        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            base.OnPopulateMesh(mesh);
            if (mesh.currentVertCount == 0) return;

            var vertex = new UIVertex();
            mesh.PopulateUIVertex(ref vertex, 0);
            Vector2 origin = vertex.position;
            Vector2 position = origin;
            if (GetTextAnchorPivot(alignment).y == 0.5f && cachedTextGenerator.lineCount == 1)
            {
                // OS fonts have different line metrics. Align the visible glyphs inside a single-line label.
                float bottom = float.PositiveInfinity;
                float top = float.NegativeInfinity;
                for (int i = 0; i + 3 < mesh.currentVertCount; i += 4)
                {
                    mesh.PopulateUIVertex(ref vertex, i);
                    float upper = vertex.position.y;
                    mesh.PopulateUIVertex(ref vertex, i + 2);
                    float lower = vertex.position.y;
                    if (upper <= lower) continue;
                    bottom = Mathf.Min(bottom, lower);
                    top = Mathf.Max(top, upper);
                }
                if (top > bottom) position.y += rectTransform.rect.center.y - (bottom + top) * 0.5f;
            }

            if (canvas != null && canvas.rootCanvas.renderMode != RenderMode.WorldSpace)
                position = RectTransformUtility.PixelAdjustPoint(position, rectTransform, canvas.rootCanvas);

            Vector2 offset = position - origin;
            if (offset == Vector2.zero) return;
            for (int i = 0; i < mesh.currentVertCount; i++)
            {
                mesh.PopulateUIVertex(ref vertex, i);
                vertex.position += (Vector3)offset;
                mesh.SetUIVertex(vertex, i);
            }
        }
    }
}
