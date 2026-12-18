#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// Repairs Cinzel and EB Garamond TMP Font Assets that were generated with an oversized
/// sampling point size (310-359pt) and tiny 8px padding on a 2048x2048 static atlas,
/// which caused broken thin strokes and double-edge aliasing at normal UI font sizes.
///
/// Rebuilds them in-place at 72pt / 9px padding / 1024x1024 Dynamic SDFAA while preserving
/// every asset GUID and sub-asset Material fileID so no scenes or prefabs lose references.
/// </summary>
[InitializeOnLoad]
public static class CrispFontAssetRepair
{
    private const int TargetPointSize = 72;
    private const int TargetPadding = 9;
    private const int TargetAtlasSize = 1024;

    private const string PrepopulateCharacters =
        " !\"#$%&'()*+,-./0123456789:;<=>?@" +
        "ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`" +
        "abcdefghijklmnopqrstuvwxyz{|}~" +
        "\u2014\u2013\u00B7\u2022\u2026\u201C\u201D\u2018\u2019\u00A0\u25B8";

    static CrispFontAssetRepair()
    {
        EditorApplication.delayCall += AutoRepairIfNeeded;
    }

    private static void AutoRepairIfNeeded()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        if (!HasOversizedFontAssets())
            return;

        RebuildAllProjectFonts(false);
    }

    [MenuItem("Tools/The Last Report/Rebuild Crisp TMP Fonts")]
    public static void RebuildAllProjectFontsFromMenu()
    {
        RebuildAllProjectFonts(true);
    }

    private static bool HasOversizedFontAssets()
    {
        string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets/Fonts" });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (fontAsset != null && fontAsset.faceInfo.pointSize > 120)
                return true;
        }

        return false;
    }

    private static void RebuildAllProjectFonts(bool forceAll)
    {
        string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset", new[] { "Assets/Fonts" });
        if (guids == null || guids.Length == 0)
            return;

        FontEngine.InitializeFontEngine();

        int rebuiltCount = 0;
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            if (fontAsset == null)
                continue;

            if (!forceAll && fontAsset.faceInfo.pointSize <= 120)
                continue;

            Font sourceTtf = FindMatchingSourceFont(assetPath);
            if (sourceTtf == null)
            {
                Debug.LogWarning("CrispFontAssetRepair: Matching .ttf not found for " + assetPath);
                continue;
            }

            if (RepairFontAssetInPlace(fontAsset, sourceTtf))
                rebuiltCount++;
        }

        if (rebuiltCount > 0)
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log(
                "CrispFontAssetRepair: Rebuilt " + rebuiltCount +
                " TMP Font Assets at " + TargetPointSize + "pt / " + TargetPadding +
                "px padding (" + TargetAtlasSize + "x" + TargetAtlasSize + " Dynamic SDFAA)."
            );
        }
    }

    private static Font FindMatchingSourceFont(string sdfAssetPath)
    {
        string directory = Path.GetDirectoryName(sdfAssetPath);
        string fileNameNoExt = Path.GetFileNameWithoutExtension(sdfAssetPath);

        if (fileNameNoExt.EndsWith(" SDF"))
            fileNameNoExt = fileNameNoExt.Substring(0, fileNameNoExt.Length - 4);

        string ttfPath = Path.Combine(directory ?? string.Empty, fileNameNoExt + ".ttf").Replace("\\", "/");
        Font font = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
        if (font != null)
            return font;

        string otfPath = Path.Combine(directory ?? string.Empty, fileNameNoExt + ".otf").Replace("\\", "/");
        return AssetDatabase.LoadAssetAtPath<Font>(otfPath);
    }

    private static bool RepairFontAssetInPlace(TMP_FontAsset fontAsset, Font sourceTtf)
    {
        FontEngineError loadError = FontEngine.LoadFontFace(sourceTtf, TargetPointSize);
        if (loadError != FontEngineError.Success)
        {
            Debug.LogError(
                "CrispFontAssetRepair: FontEngine failed to load '" + sourceTtf.name +
                "' (" + loadError + ").",
                fontAsset
            );
            return false;
        }

        FaceInfo newFaceInfo = FontEngine.GetFaceInfo();
        string ttfPath = AssetDatabase.GetAssetPath(sourceTtf);
        string ttfGuid = AssetDatabase.AssetPathToGUID(ttfPath);

        SerializedObject serializedFont = new SerializedObject(fontAsset);
        SetIntProp(serializedFont, "m_AtlasWidth", TargetAtlasSize);
        SetIntProp(serializedFont, "m_AtlasHeight", TargetAtlasSize);
        SetIntProp(serializedFont, "m_AtlasPadding", TargetPadding);
        SetIntProp(serializedFont, "m_AtlasRenderMode", (int)GlyphRenderMode.SDFAA);
        SetIntProp(serializedFont, "m_AtlasPopulationMode", (int)AtlasPopulationMode.Dynamic);
        SetBoolProp(serializedFont, "m_IsMultiAtlasTexturesEnabled", true);
        SetObjectProp(serializedFont, "m_SourceFontFile", sourceTtf);
        SetObjectProp(serializedFont, "m_SourceFontFile_EditorRef", sourceTtf);
        SetStringProp(serializedFont, "m_SourceFontFileGUID", ttfGuid);
        serializedFont.ApplyModifiedPropertiesWithoutUndo();

        fontAsset.faceInfo = newFaceInfo;
        fontAsset.ClearFontAssetData(false);

        if (fontAsset.material != null)
        {
            ShaderUtilities.GetShaderPropertyIDs();
            Material mat = fontAsset.material;
            mat.SetFloat(ShaderUtilities.ID_TextureWidth, TargetAtlasSize);
            mat.SetFloat(ShaderUtilities.ID_TextureHeight, TargetAtlasSize);
            mat.SetFloat(ShaderUtilities.ID_GradientScale, TargetPadding + 1);
            mat.SetFloat(ShaderUtilities.ID_FaceDilate, 0.05f);
            mat.SetFloat(ShaderUtilities.ID_Sharpness, 0.25f);
            ShaderUtilities.UpdateShaderRatios(mat);
            EditorUtility.SetDirty(mat);
        }

        fontAsset.TryAddCharacters(PrepopulateCharacters, out string _);
        fontAsset.ReadFontAssetDefinition();

        if (fontAsset.atlasTexture != null)
            EditorUtility.SetDirty(fontAsset.atlasTexture);

        EditorUtility.SetDirty(fontAsset);
        TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(true, fontAsset);
        return true;
    }

    private static void SetIntProp(SerializedObject so, string name, int value)
    {
        SerializedProperty p = so.FindProperty(name);
        if (p != null) p.intValue = value;
    }

    private static void SetBoolProp(SerializedObject so, string name, bool value)
    {
        SerializedProperty p = so.FindProperty(name);
        if (p != null) p.boolValue = value;
    }

    private static void SetStringProp(SerializedObject so, string name, string value)
    {
        SerializedProperty p = so.FindProperty(name);
        if (p != null) p.stringValue = value;
    }

    private static void SetObjectProp(SerializedObject so, string name, Object value)
    {
        SerializedProperty p = so.FindProperty(name);
        if (p != null) p.objectReferenceValue = value;
    }
}
#endif
