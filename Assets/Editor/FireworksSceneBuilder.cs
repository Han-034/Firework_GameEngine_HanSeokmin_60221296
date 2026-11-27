using System;
using System.IO;
using System.Linq;
using FireworksAssignment;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public static partial class FireworksSceneBuilder
{
    const string MenuPath = "Assets/Scenes/MainMenuScene.unity";
    const string StagePath = "Assets/Scenes/FireworksScene.unity";
    const string Prefabs = "Assets/Prefabs/Fireworks";
    const string Data = "Assets/FireworksData";
    static TMP_FontAsset font;
    static Material glowPreset;

    [MenuItem("Tools/Build Fireworks Assignment")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode first.");
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (var dir in new[] { Data, Prefabs, "Assets/Audio", "Assets/Scenes", "Assets/Fonts" })
            Directory.CreateDirectory(dir);
        AssetDatabase.Refresh();
        var background = AssetDatabase.LoadAllAssetsAtPath("Assets/Textures/bg_fireworks.png").OfType<Sprite>().FirstOrDefault();
        if (!background) throw new InvalidOperationException("Import Assets/Textures/bg_fireworks.png as Sprite (2D and UI).");
        font = FindFont();
        if (!font) throw new InvalidOperationException("Import TMP Essential Resources and build again.");
        glowPreset = PrepareGlow(font);
        var catalog = PrepareCatalog();

        var stage = NewStage(background);
        Camera.main.gameObject.AddComponent<ReturnToMenu>();
        PrefabUtility.InstantiatePrefab(PrepareShowPrefab(), stage);
        Save(stage, StagePath);
        var menu = NewStage(background);
        new GameObject("AudioManager").AddComponent<AudioManager>();
        AddEvents(null);
        MakeMenu(catalog);
        Save(menu, MenuPath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(MenuPath, true), new EditorBuildSettingsScene(StagePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("Fireworks Assignment: built the menu and the playable fireworks show.");
    }

    static Scene NewStage(Sprite background)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0, 0, -10);
        var camera = cameraObject.GetComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color32(10, 30, 77, 255);
        camera.allowHDR = false;
        var art = new GameObject("Night Panorama", typeof(SpriteRenderer), typeof(BackdropCover));
        var renderer = art.GetComponent<SpriteRenderer>();
        renderer.sprite = background;
        renderer.sharedMaterial = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
        renderer.sortingOrder = -100;
        art.transform.localScale = Vector3.one * (10 / background.bounds.size.y);
        var fit = art.GetComponent<BackdropCover>();
        fit.sceneCamera = camera;
        fit.artwork = renderer;
        return scene;
    }

    static void Save(Scene scene, string path)
    {
        if (!EditorSceneManager.SaveScene(scene, path)) throw new IOException("Could not save " + path);
    }

    static void AddEvents(Transform parent)
    {
        var go = new GameObject("EventSystem", typeof(EventSystem));
        go.transform.SetParent(parent, false);
#if ENABLE_INPUT_SYSTEM
        go.AddComponent<InputSystemUIInputModule>();
#else
        go.AddComponent<StandaloneInputModule>();
#endif
    }

    static TMP_FontAsset FindFont()
    {
        var folders = new[] { "Assets/Fonts" };
        var paths = AssetDatabase.FindAssets("t:TMP_FontAsset", folders).Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.IndexOf("Galmuri", StringComparison.OrdinalIgnoreCase) >= 0)
            .OrderByDescending(p => Path.GetFileNameWithoutExtension(p).StartsWith("Galmuri11 ", StringComparison.OrdinalIgnoreCase))
            .ThenBy(p => p, StringComparer.Ordinal).ToArray();
        if (paths.Length > 0) return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(paths[0]);
        var source = AssetDatabase.LoadAssetAtPath<Font>("Assets/Fonts/Galmuri11.ttf");
        if (!source) return TMP_Settings.defaultFontAsset;
        var result = TMP_FontAsset.CreateFontAsset(source, 48, 8, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
        result.name = "Galmuri11 SDF";
        AssetDatabase.CreateAsset(result, "Assets/Fonts/Galmuri11 SDF.asset");
        result.atlasTexture.name = "Galmuri11 Atlas";
        result.material.name = "Galmuri11 Material";
        AssetDatabase.AddObjectToAsset(result.atlasTexture, result);
        AssetDatabase.AddObjectToAsset(result.material, result);
        EditorUtility.SetDirty(result);
        return result;
    }

    static Material PrepareGlow(TMP_FontAsset asset)
    {
        var shader = Shader.Find("TextMeshPro/Distance Field");
        if (!shader) return null;
        string path = Data + "/Menu Glow.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        bool create = !mat;
        if (create) mat = new Material(shader);
        mat.shader = shader;
        mat.CopyPropertiesFromMaterial(asset.material);
        mat.mainTexture = asset.atlasTexture;
        mat.EnableKeyword("GLOW_ON");
        mat.SetColor("_GlowColor", new Color(.56f, .8f, 1, 0));
        mat.SetFloat("_GlowOuter", .2f);
        mat.SetFloat("_GlowPower", 0);
        if (create) AssetDatabase.CreateAsset(mat, path);
        else EditorUtility.SetDirty(mat);
        return mat;
    }

    static PromptCatalog PrepareCatalog()
    {
        string path = Data + "/PromptCatalog.asset";
        var asset = AssetDatabase.LoadAssetAtPath<PromptCatalog>(path);
        if (asset) return asset;
        asset = ScriptableObject.CreateInstance<PromptCatalog>();
        asset.entries.Add(new PromptCatalog.Entry { title = "[01] 과제 기획", source = AssetDatabase.LoadAssetAtPath<TextAsset>(Data + "/Prompt01.txt") });
        asset.entries.Add(new PromptCatalog.Entry { title = "[02] 프로젝트 제작 명세", source = AssetDatabase.LoadAssetAtPath<TextAsset>(Data + "/Prompt02.txt") });
        asset.entries.Add(new PromptCatalog.Entry { title = "[03]" });
        AssetDatabase.CreateAsset(asset, path);
        return asset;
    }
}
