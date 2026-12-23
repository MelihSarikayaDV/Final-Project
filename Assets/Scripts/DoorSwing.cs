using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Fakes a 3D door swing on a UI Image: the hinge stays, the free edge moves in and grows.</summary>
[RequireComponent(typeof(Image))]
public class DoorSwing : BaseMeshEffect
{
    [SerializeField] private RectTransform knob;
    [SerializeField] private float narrow = 0.6f;
    [SerializeField] private float flare = 0.07f;

    private float open;

    /// <summary>0 is closed, 1 is fully open.</summary>
    public float Open
    {
        get => open;
        set
        {
            open = value;
            if (graphic != null) graphic.SetVerticesDirty();
            if (knob != null) knob.anchoredPosition = new Vector2(-18f - ((RectTransform)transform).rect.width * narrow * open, 0f);
        }
    }

    public override void ModifyMesh(VertexHelper helper)
    {
        if (!IsActive()) return;

        var vertices = new List<UIVertex>();
        helper.GetUIVertexStream(vertices);
        Rect rect = graphic.rectTransform.rect;

        for (int i = 0; i < vertices.Count; i++)
        {
            UIVertex vertex = vertices[i];
            float across = Mathf.InverseLerp(rect.xMin, rect.xMax, vertex.position.x);
            vertex.position.x = rect.xMin + (vertex.position.x - rect.xMin) * (1f - narrow * open);
            vertex.position.y += (vertex.position.y - rect.center.y) * flare * open * across;
            Color color = vertex.color;
            vertex.color = Color.Lerp(color, new Color(color.r * 0.45f, color.g * 0.45f, color.b * 0.45f, color.a), open);
            vertices[i] = vertex;
        }

        helper.Clear();
        helper.AddUIVertexTriangleStream(vertices);
    }
}
