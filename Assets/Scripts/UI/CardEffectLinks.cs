using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CardGame.UI
{
    // Stretches over a card's Text. Only the underlined spans intercept the card button.
    [ExecuteAlways]
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class CardEffectLinks : MaskableGraphic, IPointerDownHandler, IPointerClickHandler
    {
        private readonly List<(Rect rect, CardEffectPopup.Term term)> _links = new();
        private Text _label;
        private CardEffectPopup _popup;
        public int FirstEffectIndex { private get; set; }

        protected override void OnEnable()
        {
            base.OnEnable();
            _label = transform.parent ? transform.parent.GetComponent<Text>() : null;
            if (_label) _label.RegisterDirtyVerticesCallback(SetVerticesDirty);
        }

        protected override void OnDisable()
        {
            if (_label) _label.UnregisterDirtyVerticesCallback(SetVerticesDirty);
            _links.Clear();
            base.OnDisable();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            _links.Clear();
            if (!_label || !_label.font || string.IsNullOrEmpty(_label.text)) return;
            _popup = GetComponentInParent<CardEffectPopup>();
            if (!_popup || _popup.Terms == null) return;

            // Character indices include rich-text markup. Rendered quads skip spaces and tags.
            var text = _label.text;
            var layout = _label.cachedTextGenerator;
            layout.Populate(text, _label.GetGenerationSettings(_label.rectTransform.rect.size));
            var chars = layout.characters;
            int count = Mathf.Min(text.Length, Mathf.Min(layout.characterCountVisible, chars.Count));
            if (count == 0 || layout.lines.Count == 0) return;
            float scale = 1f / _label.pixelsPerUnit;
            float height = layout.lines[0].height * scale;
            for (int i = FirstEffectIndex; i < count; i++)
            {
                if (chars[i].charWidth <= 0) continue;
                var term = _popup.Match(text, i);
                if (term == null) continue;
                int end = Mathf.Min(count, i + term.keyword.Length);
                int first = i;
                for (int next = i + 1; next <= end; next++)
                {
                    if (next < end && chars[next].cursorPos.y == chars[first].cursorPos.y) continue;
                    var start = chars[first].cursorPos * scale;
                    var last = chars[next - 1];
                    float right = (last.cursorPos.x + last.charWidth) * scale;
                    var box = Rect.MinMaxRect(start.x, start.y - height, right, start.y);
                    if (box.width > 0) AddLink(mesh, box, term);
                    first = next;
                }
                i = end - 1;
            }
        }

        private void AddLink(VertexHelper mesh, Rect box, CardEffectPopup.Term term)
        {
            float thickness = Mathf.Max(1f, 1f / _label.pixelsPerUnit);
            float y = box.yMin;
            Color32 ink = _label.color * color;
            int v = mesh.currentVertCount;
            mesh.AddVert(new Vector2(box.xMin, y - thickness), ink, Vector2.zero);
            mesh.AddVert(new Vector2(box.xMin, y), ink, Vector2.zero);
            mesh.AddVert(new Vector2(box.xMax, y), ink, Vector2.zero);
            mesh.AddVert(new Vector2(box.xMax, y - thickness), ink, Vector2.zero);
            mesh.AddTriangle(v, v + 1, v + 2);
            mesh.AddTriangle(v + 2, v + 3, v);
            box.yMin -= thickness + 1f;
            box.xMin -= 1f;
            box.xMax += 1f;
            _links.Add((box, term));
        }

        private CardEffectPopup.Term At(Vector2 screen, Camera cam)
        {
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screen, cam, out var point))
                foreach (var link in _links)
                    if (link.rect.Contains(point)) return link.term;
            return null;
        }

        public override bool Raycast(Vector2 screen, Camera cam) =>
            At(screen, cam) != null && base.Raycast(screen, cam);

        // Take the press as well as the click so a parent Button never receives the gesture.
        public void OnPointerDown(PointerEventData data) { }

        public void OnPointerClick(PointerEventData data)
        {
            if (data.button != PointerEventData.InputButton.Left || !_popup) return;
            var term = At(data.position, data.pressEventCamera);
            if (term != null) _popup.Show(term, (RectTransform)_label.transform.parent);
        }
    }
}
