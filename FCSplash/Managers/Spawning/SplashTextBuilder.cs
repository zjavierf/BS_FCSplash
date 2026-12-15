using System.Collections.Generic;
using FCSplash.Configuration;
using TMPro;
using UnityEngine;

namespace FCSplash.Managers.Spawning;

public static class SplashTextBuilder
{
    private const int Fixed3DLayers = 5;
    private const float FixedDepthStep = 1.2f;
    private const float FixedLayerYOffset = 0.4f;
    private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");

    private static readonly List<Material> CreatedMaterials = new();

    public static RectTransform BuildTextStack(Transform parent, PluginConfig.TextSettings txtCfg)
    {
        GameObject textStackObj = new("SplashText3D_Stack");
        textStackObj.transform.SetParent(parent, false);
        textStackObj.transform.localRotation = Quaternion.identity;

        RectTransform textParentRect = textStackObj.AddComponent<RectTransform>();
        ConfigureCenteredRect(textParentRect, new Vector2(700f, 100f), new Vector2(0f, -90f));

        int layerCount = txtCfg.Enable3DText ? Fixed3DLayers : 1;

        FontStyles style = FontStyles.Normal;
        if (txtCfg.EnableBold) style |= FontStyles.Bold;
        if (txtCfg.EnableItalic) style |= FontStyles.Italic;

        Color mainColor = txtCfg.TextColor;
        Material? sharedBackMaterial = null;
        Material? frontOutlineMaterial = null;

        for (int i = layerCount - 1; i >= 0; i--)
        {
            GameObject layerObj = new($"Layer_{i}");
            layerObj.transform.SetParent(textStackObj.transform, false);

            TextMeshProUGUI layerText = layerObj.AddComponent<TextMeshProUGUI>();
            if (layerText.font == null && TMP_Settings.defaultFontAsset != null)
            {
                layerText.font = TMP_Settings.defaultFontAsset;
            }

            layerText.text = txtCfg.TextContent;
            layerText.fontSize = txtCfg.FontSize;
            layerText.fontStyle = style;
            layerText.alignment = TextAlignmentOptions.Center;
            layerText.enableWordWrapping = false;
            layerText.raycastTarget = false;

            if (i == 0)
            {
                layerText.color = mainColor;
                if (layerText.font != null && layerText.fontSharedMaterial != null)
                {
                    if (frontOutlineMaterial == null)
                    {
                        frontOutlineMaterial = new Material(layerText.fontSharedMaterial);
                        if (frontOutlineMaterial.HasProperty(OutlineWidthId))
                        {
                            frontOutlineMaterial.SetFloat(OutlineWidthId, 0.35f);
                        }
                        CreatedMaterials.Add(frontOutlineMaterial);
                    }

                    layerText.fontMaterial = frontOutlineMaterial;
                }
            }
            else
            {
                float shade = layerCount > 1
                    ? Mathf.Lerp(0.35f, 0.85f, (float)i / (layerCount - 1))
                    : 0.7f;
                layerText.color = new Color(
                    mainColor.r * shade,
                    mainColor.g * shade,
                    mainColor.b * shade,
                    mainColor.a);

                if (sharedBackMaterial == null && layerText.fontSharedMaterial != null)
                {
                    sharedBackMaterial = new Material(layerText.fontSharedMaterial);
                    if (sharedBackMaterial.HasProperty(OutlineWidthId))
                    {
                        sharedBackMaterial.SetFloat(OutlineWidthId, 0f);
                    }
                    CreatedMaterials.Add(sharedBackMaterial);
                }

                if (sharedBackMaterial != null)
                {
                    layerText.fontMaterial = sharedBackMaterial;
                }
            }

            RectTransform layerRect = layerText.rectTransform;
            ConfigureCenteredRect(layerRect, new Vector2(700f, 100f), new Vector2(0f, i * FixedLayerYOffset));
            layerObj.transform.localPosition = new Vector3(0f, 0f, i * FixedDepthStep);
        }

        return textParentRect;
    }

    public static void CleanupMaterials()
    {
        for (int i = 0; i < CreatedMaterials.Count; i++)
        {
            Material mat = CreatedMaterials[i];
            if (mat != null)
            {
                Object.Destroy(mat);
            }
        }
        CreatedMaterials.Clear();
    }

    private static void ConfigureCenteredRect(RectTransform rect, Vector2 sizeDelta, Vector2 anchoredPosition)
    {
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = sizeDelta;
        rect.anchoredPosition = anchoredPosition;
    }
}