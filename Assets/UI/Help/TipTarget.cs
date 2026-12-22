using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

// Marks a scene object that level tips can point at. Add it to the object and give it a unique `id`;
// then use that id as `target` in a level's tips (see Assets/UI/Help/README.md).
// Ids must be unique within a scene - duplicates are logged as errors.
// For a world-space UIDocument (e.g. the instruction monitor), set `uiElement` to the name of a
// VisualElement in it to outline just that element. Several TipTargets can sit on one object.
public class TipTarget : MonoBehaviour
{
    public string id;

    [Tooltip("Optional: name of a VisualElement in this object's world-space UIDocument to outline instead of its renderers.")]
    public string uiElement;

    static readonly Dictionary<string, TipTarget> registry = new();

    public static TipTarget Find(string id) =>
        id != null && registry.TryGetValue(id, out var t) && t != null ? t : null;

    void OnEnable()
    {
        if (string.IsNullOrEmpty(id)) return;
        if (registry.TryGetValue(id, out var other) && other != null && other != this)
            Debug.LogError($"TipTarget: duplicate id '{id}' on '{name}' and '{other.name}'.", this);
        registry[id] = this;
    }

    void OnDisable()
    {
        if (id != null && registry.TryGetValue(id, out var t) && t == this) registry.Remove(id);
    }

    // World-space bounds of the named UI element if set (and laid out), else of every renderer under this object.
    public Bounds GetWorldBounds()
    {
        if (!string.IsNullOrEmpty(uiElement) && TryGetUiElementBounds(out var uiBounds)) return uiBounds;

        var renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(transform.position, Vector3.one * 0.5f);
        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) b.Encapsulate(renderers[i].bounds);
        return b;
    }

    // On a world-space panel (Unity 6000.3), worldBound is already in the document's local space:
    // units (pixels-per-unit applied), y up, origin at the document pivot. So the rect's corners only
    // need the transform to reach world space.
    bool TryGetUiElementBounds(out Bounds bounds)
    {
        bounds = default;
        var doc = GetComponent<UIDocument>();
        var root = doc != null ? doc.rootVisualElement : null;
        var element = root?.Q(uiElement);
        if (element == null)
        {
            Debug.LogWarning($"TipTarget '{id}': no VisualElement named '{uiElement}' in a UIDocument on '{name}'.", this);
            return false;
        }

        Rect r = element.worldBound;
        if (float.IsNaN(r.width) || r.width <= 0) return false; // not laid out yet

        bounds = new Bounds(transform.TransformPoint(new Vector3(r.xMin, r.yMin, 0f)), Vector3.zero);
        bounds.Encapsulate(transform.TransformPoint(new Vector3(r.xMax, r.yMin, 0f)));
        bounds.Encapsulate(transform.TransformPoint(new Vector3(r.xMin, r.yMax, 0f)));
        bounds.Encapsulate(transform.TransformPoint(new Vector3(r.xMax, r.yMax, 0f)));
        return true;
    }
}
