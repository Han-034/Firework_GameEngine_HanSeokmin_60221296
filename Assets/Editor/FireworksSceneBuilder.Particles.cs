using System.IO;
using System.Linq;
using FireworksAssignment;
using UnityEditor;
using UnityEngine;

public static partial class FireworksSceneBuilder
{
    enum Flower { Peony, Willow, RingBurst }
    static readonly Color Gold = new Color32(255, 209, 102, 255);
    static readonly Color Pearl = new Color32(255, 242, 204, 255);
    static readonly Color Rose = new Color32(255, 47, 125, 255);
    static readonly Color Violet = new Color32(171, 66, 255, 255);
    static readonly Color Aqua = new Color32(23, 238, 255, 255);
    static readonly Color Mint = new Color32(39, 255, 137, 255);
    static readonly Color Amber = new Color32(255, 135, 28, 255);

    static Gradient Spectrum(params Color[] colors)
    {
        var keys = new GradientColorKey[colors.Length];
        for (int i = 0; i < colors.Length; i++)
            keys[i] = new GradientColorKey(colors[i], (float)i / (colors.Length - 1));
        var gradient = new Gradient();
        gradient.SetKeys(keys, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });
        return gradient;
    }

    static Gradient Palette(Flower style)
    {
        switch (style)
        {
            case Flower.Willow: return Spectrum(Amber, Gold, Pearl);
            case Flower.RingBurst: return Spectrum(Mint, Aqua, Violet);
            default: return Spectrum(new Color32(57, 126, 255, 255), Aqua, Violet, Rose);
        }
    }

    static GameObject PrepareShowPrefab()
    {
        string path = Data + "/Spark.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!mat)
        {
            mat = new Material(Shader.Find("Fireworks/Soft Spark"));
            AssetDatabase.CreateAsset(mat, path);
        }
        var show = new GameObject("FireworksShow");
        var director = show.AddComponent<FireworksDirector>();
        director.peony = FlowerPrefab(Flower.Peony, mat);
        director.willow = FlowerPrefab(Flower.Willow, mat);
        director.ring = FlowerPrefab(Flower.RingBurst, mat);
        string showPath = Prefabs + "/FireworksShow.prefab";
        var previous = AssetDatabase.LoadAssetAtPath<GameObject>(showPath);
        var saved = previous ? previous.GetComponent<FireworksDirector>() : null;
        if (saved) director.silentDuration = saved.silentDuration;
        director.lachelnRecording = FindClip("MapleStory — Lacheln, The City of Dreams", saved ? saved.lachelnRecording : null);
        director.music = saved && saved.music ? saved.music : director.lachelnRecording;
        if (!director.music) director.music = FindClip("bgm_fireworks", null);
        director.launchSound = FindClip("sfx_launch", saved ? saved.launchSound : null);
        director.burstSound = FindClip("sfx_burst", saved ? saved.burstSound : null);
        var end = CanvasRoot("Finale", show.transform);
        director.finale = end.gameObject.AddComponent<CanvasGroup>();
        director.finale.alpha = 0;
        director.finale.blocksRaycasts = director.finale.interactable = false;
        var replay = Rect("Replay", end);
        Fit(replay, .5f, .12f, .5f, .12f, -252, -30, 12, -30);
        director.replayButton = Action(replay, "다시 감상하기", 25);
        var menu = Rect("Main menu", end);
        Fit(menu, .5f, .12f, .5f, .12f, 12, -30, -252, -30);
        director.menuButton = Action(menu, "메인화면으로", 25);
        AddEvents(show.transform);
        return SavePrefab(show, showPath);
    }

    static AudioClip FindClip(string name, AudioClip saved)
    {
        if (saved) return saved;
        var path = AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio" })
            .Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == name);
        return path == null ? null : AssetDatabase.LoadAssetAtPath<AudioClip>(path);
    }

    static GameObject SavePrefab(GameObject root, string path)
    {
        try
        {
            var asset = PrefabUtility.SaveAsPrefabAsset(root, path);
            if (!asset) throw new IOException("Could not save " + path);
            return asset;
        }
        finally { Object.DestroyImmediate(root); }
    }

    static GameObject FlowerPrefab(Flower style, Material mat)
    {
        var shell = new GameObject(style.ToString());
        var trail = Particles("Launch Trail 1", shell.transform, mat, 1);
        var main = trail.main;
        main.startLifetime = 1.14f;
        main.startSpeed = 0;
        main.startSize = .095f;
        main.startColor = Pearl;
        var shape = trail.shape;
        shape.enabled = false;
        var velocity = trail.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        var still = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 0, 1, 0));
        velocity.x = velocity.z = still;
        velocity.y = new ParticleSystem.MinMaxCurve(5.6f, AnimationCurve.Linear(0, 1, 1, .04f));
        AddTrails(trail, .26f);
        trail.gameObject.AddComponent<FireworkSoundTrigger>();

        bool willow = style == Flower.Willow;
        bool ring = style == Flower.RingBurst;
        var palette = Palette(style);
        var burst = Particles("Main Burst", trail.transform, mat, willow ? 64 : 92);
        main = burst.main;
        main.startLifetime = willow ? new ParticleSystem.MinMaxCurve(2, 2.55f) : new ParticleSystem.MinMaxCurve(.94f, 1.4f);
        main.startSpeed = ring ? new ParticleSystem.MinMaxCurve(1.55f) : new ParticleSystem.MinMaxCurve(1.1f, willow ? 2.15f : 1.85f);
        main.startSize = new ParticleSystem.MinMaxCurve(.09f, .15f);
        main.gravityModifier = willow ? .17f : ring ? .015f : .065f;
        var startColors = new ParticleSystem.MinMaxGradient(palette) { mode = ParticleSystemGradientMode.RandomColor };
        main.startColor = startColors;
        shape = burst.shape;
        shape.enabled = true;
        shape.shapeType = ring ? ParticleSystemShapeType.Circle : ParticleSystemShapeType.Sphere;
        shape.radius = .025f;
        shape.radiusThickness = 0;
        if (ring) shape.arcMode = ParticleSystemShapeMultiModeValue.BurstSpread;
        var inherit = burst.inheritVelocity;
        inherit.enabled = true;
        inherit.mode = ParticleSystemInheritVelocityMode.Initial;
        inherit.curve = .15f;
        FadeParticle(burst);
        AddTrails(burst, willow ? .58f : .15f);

        var sparks = Particles("Secondary Sparkle", burst.transform, mat, 2);
        main = sparks.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(.18f, .43f);
        main.startSize = new ParticleSystem.MinMaxCurve(.03f, .066f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(.15f, .55f);
        main.startColor = startColors;
        main.gravityModifier = .07f;
        shape = sparks.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = .012f;
        FadeParticle(sparks);
        DeathEmitter(burst, sparks);
        DeathEmitter(trail, burst);
        return SavePrefab(shell, Prefabs + "/" + style + ".prefab");
    }

    static ParticleSystem Particles(string name, Transform parent, Material mat, int count)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.playOnAwake = false;
        main.loop = false;
        main.duration = .05f;
        main.maxParticles = 1024;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0, (short)count) });
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = mat;
        renderer.sortingOrder = 1;
        return ps;
    }

    static void DeathEmitter(ParticleSystem parent, ParticleSystem child)
    {
        var sub = parent.subEmitters;
        sub.enabled = true;
        sub.AddSubEmitter(child, ParticleSystemSubEmitterType.Death, ParticleSystemSubEmitterProperties.InheritNothing);
    }

    static void AddTrails(ParticleSystem ps, float seconds)
    {
        var trails = ps.trails;
        trails.enabled = true;
        trails.lifetime = seconds;
        trails.worldSpace = true;
        trails.dieWithParticles = false;
        trails.minVertexDistance = .035f;
        trails.widthOverTrail = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0));
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.trailMaterial = renderer.sharedMaterial;
    }

    static void FadeParticle(ParticleSystem ps)
    {
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, 1, 1, .15f));
        var fade = ps.colorOverLifetime;
        fade.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(.92f, .55f), new GradientAlphaKey(0, 1) });
        fade.color = gradient;
    }
}
