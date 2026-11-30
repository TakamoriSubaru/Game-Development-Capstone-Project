using System;
using System.Collections.Generic;
using Oddyseus.Core;
using Oddyseus.Game;
using UnityEngine;
using UnityEngine.UI;

namespace Oddyseus.UI
{
    // Draws the islands and the paths between them inside "content".
    // content = an empty RectTransform that covers the area where the map should appear.
    public class MapView : MonoBehaviour
    {
        [SerializeField] RectTransform content;
        [SerializeField] MapNodeButton nodePrefab;
        [Tooltip("A plain Image prefab used as a line between islands")]
        [SerializeField] Image linePrefab;
        [SerializeField] float lineThickness = 6f;
        [SerializeField] Color lineColor = new Color(1f, 1f, 1f, 0.35f);
        [SerializeField] Color travelledLineColor = new Color(1f, 0.82f, 0.4f, 0.9f);
        [Tooltip("Empty space at the edges of the content area, in pixels")]
        [SerializeField] Vector2 padding = new Vector2(90f, 70f);

        public void Build(Run run, Action<int> onNodeClicked)
        {
            UIUtil.ClearChildren(content);
            if (run == null || run.Map == null || run.Map.Nodes.Count == 0) return;

            Canvas.ForceUpdateCanvases();
            Rect r = content.rect;
            var pos = new Dictionary<int, Vector2>();
            foreach (var n in run.Map.Nodes) pos[n.Id] = Position(n, r);

            var reachable = run.Reachable();
            var config = GameManager.Instance.Config;

            // lines first so they are drawn under the islands
            foreach (var n in run.Map.Nodes)
                foreach (int next in n.Next)
                {
                    var m = run.Map.Get(next);
                    bool travelled = n.Visited && m != null && m.Visited;
                    Line(pos[n.Id], pos[next], travelled ? travelledLineColor : lineColor);
                }

            foreach (var n in run.Map.Nodes)
            {
                var b = Instantiate(nodePrefab, content);
                var rt = (RectTransform)b.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = pos[n.Id];

                NodeState s;
                if (n.Id == run.CurrentNode) s = NodeState.Current;
                else if (reachable.Contains(n.Id)) s = NodeState.Reachable;
                else if (n.Visited) s = NodeState.Visited;
                else s = NodeState.Locked;

                NodeType shown = run.ShownType(n);
                int id = n.Id;
                b.Setup(config.NodeIcon(shown.ToString()), MapGraph.TypeName(shown), s, () => onNodeClicked(id));
            }
        }

        // Position relative to the centre of content.
        Vector2 Position(MapNode n, Rect r)
        {
            float w = r.width - padding.x * 2f, h = r.height - padding.y * 2f;
            float x = -r.width / 2f + padding.x + w * n.Column / (MapGraph.Columns - 1);
            float y = r.height / 2f - padding.y - h * n.Lane / (MapGraph.Lanes - 1);
            if (n.Type == NodeType.Boss) y = 0f;
            return new Vector2(x, y);
        }

        void Line(Vector2 a, Vector2 b, Color color)
        {
            var img = Instantiate(linePrefab, content);
            img.color = color;
            img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            Vector2 d = b - a;
            rt.anchoredPosition = a;
            rt.sizeDelta = new Vector2(d.magnitude, lineThickness);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }
    }
}
