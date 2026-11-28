using System.Collections.Generic;
using UnityEngine;

namespace MyFreshMushroom
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    public sealed class ForestAreaPanelLayer : MonoBehaviour
    {
        [SerializeField] private ForestGridView forest;
        [SerializeField] private GameManager session;
        [SerializeField] private WorldInteractionController worldInput;
        [SerializeField] private Camera worldCamera;
        [SerializeField] private ForestAreaPanel panelPrefab;
        [SerializeField, Min(0.01f)] private float referenceOrthographicSize = 8f;
        [SerializeField, Min(0.01f)] private float baseScale = 1f;
        [SerializeField, Min(0.01f)] private float minimumScale = 0.72f;
        [SerializeField, Min(0.01f)] private float maximumScale = 1.24f;

        private readonly List<(ForestAreaState Area, ForestAreaPanel Panel, RectTransform Rect, Vector2 Anchor)> panels
            = new List<(ForestAreaState, ForestAreaPanel, RectTransform, Vector2)>();
        private readonly KoreanUiFont font = new KoreanUiFont();
        private RectTransform layerRect;
        private CanvasGroup group;
        private ExplorationService exploration;

        private void OnEnable()
        {
            if (forest == null || session == null || worldInput == null || worldCamera == null || panelPrefab == null)
            {
                Debug.LogError("Forest area panels require a forest, session, world input, camera and panel prefab.", this);
                return;
            }
            if (!session.Initialize()) return;
            layerRect = (RectTransform)transform;
            group = GetComponent<CanvasGroup>();
            if (panels.Count == 0)
            {
                foreach (var area in session.ForestAreas.Values)
                {
                    if (!forest.TryGetPanelAnchor(area.Definition, out var anchor)) continue;
                    var panel = Instantiate(panelPrefab, layerRect);
                    panel.Initialize(area, font, worldInput);
                    panels.Add((area, panel, (RectTransform)panel.transform, anchor));
                }
            }
            exploration = session.Exploration;
            exploration.Changed += Refresh;
            exploration.CooldownChanged += Refresh;
            forest.RestorationPresentationChanged += Refresh;
            worldInput.AreaSelectionChanged += RefreshSelection;
            Refresh();
            RefreshSelection();
            PositionPanels();
        }

        private void OnDisable()
        {
            if (exploration == null) return;
            exploration.Changed -= Refresh;
            exploration.CooldownChanged -= Refresh;
            forest.RestorationPresentationChanged -= Refresh;
            worldInput.AreaSelectionChanged -= RefreshSelection;
            exploration = null;
        }

        private void OnDestroy() => font.Dispose();

        private void RefreshSelection()
        {
            var selectedArea = worldInput.SelectedArea;
            foreach (var item in panels) item.Panel.SetSelected(item.Area == selectedArea);
        }

        private void Refresh()
        {
            bool show = !exploration.IsExploring;
            group.alpha = show ? 1f : 0f;
            group.blocksRaycasts = show && worldInput.CanSelectForestArea;
            group.interactable = group.blocksRaycasts;
            if (!show) return;
            foreach (var item in panels) item.Panel.Refresh(item.Area);
        }

        private void LateUpdate()
        {
            if (exploration == null || exploration.IsExploring) return;
            bool interactable = worldInput.CanSelectForestArea;
            if (group.interactable != interactable)
            {
                group.interactable = interactable;
                group.blocksRaycasts = interactable;
            }
            PositionPanels();
        }

        private void PositionPanels()
        {
            float scale = Mathf.Clamp(baseScale * referenceOrthographicSize / worldCamera.orthographicSize,
                minimumScale, Mathf.Max(minimumScale, maximumScale));
            foreach (var item in panels)
            {
                Vector3 point = worldCamera.WorldToScreenPoint(forest.transform.TransformPoint(item.Anchor));
                bool projected = RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    layerRect, point, null, out var localPoint);
                bool visible = projected && point.z > 0 && worldCamera.pixelRect.Contains(point);
                if (item.Panel.gameObject.activeSelf != visible) item.Panel.gameObject.SetActive(visible);
                if (!visible) continue;
                if (item.Rect.anchoredPosition != localPoint) item.Rect.anchoredPosition = localPoint;
                if (item.Rect.localScale.x != scale) item.Rect.localScale = Vector3.one * scale;
            }
        }
    }
}
