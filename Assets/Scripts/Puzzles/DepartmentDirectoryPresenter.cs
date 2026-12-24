// Builds only runtime-instance directory text; session initialization owns ordering and failure cleanup.
using System;
using System.Linq;
using EscapeTheOffice.Randomization;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class DepartmentDirectoryPresenter : MonoBehaviour
{
    [SerializeField] private Transform textAnchor;
    [SerializeField] private MeshRenderer backplate;
    private GameObject generated;

    public bool CanInitialize(RunConfiguration configuration, out string error)
    {
        error = null;
        string hint;
        if (!enabled || !gameObject.activeInHierarchy || textAnchor == null || backplate == null ||
            !textAnchor.IsChildOf(transform) || !backplate.transform.IsChildOf(transform) ||
            !textAnchor.gameObject.activeInHierarchy || !backplate.enabled || !backplate.gameObject.activeInHierarchy ||
            TMP_Settings.defaultFontAsset == null ||
            !InspectionClueText.TryFormat(configuration, InspectionClueSource.DepartmentHint, out hint))
        {
            error = "Department Directory binding or configuration is invalid.";
            return false;
        }
        return true;
    }

    public bool TryPrepare(RunConfiguration configuration, out string error)
    {
        Clear();
        if (!CanInitialize(configuration, out error)) return false;
        try
        {
            generated = new GameObject("GeneratedDepartmentDirectory");
            generated.hideFlags = HideFlags.DontSave;
            generated.transform.SetParent(textAnchor, false);
            // Only fixed-order row data affects appearance. Never highlight or reorder the target.
            var rows = Departments.All.Select(d => configuration.DepartmentClue.Assignments.Single(a => a.DepartmentId == d.Id)).ToArray();
            // TMP world units were measured: 0.7 produces approximately 0.48 m for six rows.
            AddText("Header", "Department Directory", new Vector2(0, .45f), new Vector2(1.08f, .16f), .9f, TextAlignmentOptions.Top);
            AddText("Departments", string.Join("\n", rows.Select(r => Departments.NameFor(r.DepartmentId))),
                new Vector2(-.13f, -.06f), new Vector2(.82f, .78f), .7f, TextAlignmentOptions.TopLeft);
            AddText("Codes", string.Join("\n", rows.Select(r => r.Code)),
                new Vector2(.43f, -.06f), new Vector2(.18f, .78f), .7f, TextAlignmentOptions.TopRight);
            return true;
        }
        catch (Exception)
        {
            Clear(); error = "Department Directory text initialization failed."; return false;
        }
    }

    private void AddText(string name, string content, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions alignment)
    {
        var child = new GameObject(name, typeof(RectTransform));
        child.hideFlags = HideFlags.DontSave;
        child.transform.SetParent(generated.transform, false);
        child.transform.localPosition = new Vector3(position.x, position.y, 0);
        var text = child.AddComponent<TextMeshPro>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSharedMaterial = text.font.material;
        text.color = Color.black; text.richText = false;
        text.fontSize = fontSize; text.enableAutoSizing = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.alignment = alignment; text.rectTransform.sizeDelta = size;
        text.text = content;
        text.ForceMeshUpdate(true, true);
        text.renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        text.renderer.receiveShadows = false;
        if (text.isTextOverflowing || text.textInfo.characterCount == 0)
            throw new InvalidOperationException("Directory text does not fit.");
    }

    public void Clear()
    {
        if (generated == null) return;
        generated.SetActive(false);
        if (Application.isPlaying) Destroy(generated); else DestroyImmediate(generated);
        generated = null;
    }

    private void OnDestroy() { Clear(); }
}
