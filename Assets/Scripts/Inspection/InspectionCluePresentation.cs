// Adds trusted instance-only 3D text after strict base-prefab validation; never edits ItemData or prefabs.
using System;
using System.Linq;
using EscapeTheOffice.Randomization;
using TMPro;
using UnityEngine;

[Serializable]
public sealed class InspectionClueBinding
{
    public ItemData item;
    public InspectionClueSource source;
}

public static class InspectionCluePresentation
{
    public const string AnchorName = "InspectionTextAnchor";

    public static void Populate(GameObject instance, string content)
    {
        var anchors = instance.GetComponentsInChildren<Transform>(true).Where(t => t.name == AnchorName).ToArray();
        if (anchors.Length != 1 || TMP_Settings.defaultFontAsset == null)
            throw new InvalidOperationException("Inspection requires one text anchor and an existing font.");
        var child = new GameObject("GeneratedInspectionText", typeof(RectTransform));
        child.transform.SetParent(anchors[0], false);
        var text = child.AddComponent<TextMeshPro>();
        text.font = TMP_Settings.defaultFontAsset;
        text.fontSharedMaterial = text.font.material;
        text.color = Color.black;
        text.richText = false;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.enableAutoSizing = true;
        text.fontSize = text.fontSizeMax = 3f;
        text.fontSizeMin = 0.2f;
        text.rectTransform.sizeDelta = new Vector2(0.23f, 0.15f);
        text.text = content;
        // Include generated glyphs/submeshes in the subsequent layer and model-fit pass.
        text.ForceMeshUpdate(true, true);
        if (text.isTextOverflowing || text.textInfo.characterCount == 0)
            throw new InvalidOperationException("Inspection text does not fit its paper surface.");
    }
}
