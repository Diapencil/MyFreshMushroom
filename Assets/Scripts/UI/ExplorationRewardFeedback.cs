using UnityEngine;
using UnityEngine.UI;

namespace MyFreshMushroom
{
    public sealed class ExplorationRewardFeedback : MonoBehaviour
    {
        [SerializeField] private Text amount;
        [SerializeField] private Image icon;
        [SerializeField] private CanvasGroup group;
        [SerializeField, Min(0.01f)] private float duration = 0.9f;
        [SerializeField, Min(0f)] private float riseDistance = 48f;
        [SerializeField, Range(0f, 0.99f)] private float fadeStart = 0.45f;

        private Canvas canvas;
        private Camera worldCamera;
        private Vector3 worldPosition;
        private float startedAt;

        internal void Play(Canvas targetCanvas, Camera camera, Vector3 position, int quantity, Sprite sprite)
        {
            canvas = targetCanvas;
            worldCamera = camera;
            worldPosition = position;
            startedAt = Time.unscaledTime;
            amount.text = quantity.ToString();
            icon.sprite = sprite;
            group.alpha = 1f;
            UpdatePosition(0f);
        }

        private void LateUpdate()
        {
            if (canvas == null || worldCamera == null) return;
            float progress = (Time.unscaledTime - startedAt) / duration;
            if (progress >= 1f)
            {
                Destroy(gameObject);
                return;
            }

            UpdatePosition(progress);
            float fade = Mathf.InverseLerp(fadeStart, 1f, progress);
            group.alpha = 1f - Mathf.SmoothStep(0f, 1f, fade);
        }

        private void UpdatePosition(float progress)
        {
            float remaining = 1f - progress;
            float rise = riseDistance * (1f - remaining * remaining * remaining);
            var screenPoint = worldCamera.WorldToScreenPoint(worldPosition);
            var uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform,
                screenPoint, uiCamera, out var localPosition))
                transform.localPosition = localPosition + Vector2.up * rise;
        }
    }
}
