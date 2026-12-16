using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using OopLab;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Local Editor command bridge; processes explicit workspace requests only.</summary>
[InitializeOnLoad]
public static class HocaSceneIntegration
{
    internal const float TeacherScale = 1.7f;
    internal const float ContactRadius = 0.299f;
    private const string Request = "Temp/HocaIntegration.request";
    static HocaSceneIntegration() { EditorApplication.update += ProcessRequest; }
    private static void ProcessRequest()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating || !File.Exists(Request)) return;
        string command = File.ReadAllText(Request).Trim(); File.Delete(Request);
        try
        {
            if (command == "report") Report();
            else if (command == "apply") { Apply(); Report(); }
            else if (command == "test") HocaFeatureVerification.Run();
            else if (command == "refresh") EditorApplication.delayCall += AssetDatabase.Refresh;
            else throw new InvalidOperationException("Unknown integration request: " + command);
        }
        catch (Exception e) { File.WriteAllText("Temp/HocaIntegration.error", e.ToString()); Debug.LogException(e); }
    }

    [MenuItem("Tools/Hoca/Volta ve Armut Bağlantılarını Kur")]
    public static void Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Önce Play modundan çıkın.");
        var scene = SceneManager.GetActiveScene();
        var all = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<Transform>(true)).ToArray();
        var oldBosses = all.Select(t => t.GetComponent<ProfessorBoss>()).Where(b => b != null).ToArray();
        var hoca = all.FirstOrDefault(t => t.GetComponent<HocaVolta>() != null)?.gameObject;
        if (hoca == null) hoca = all.FirstOrDefault(t => t.name == "Hoca")?.gameObject;
        if (hoca == null) hoca = new GameObject("Hoca", typeof(SpriteRenderer), typeof(Animator));
        hoca.name = "Hoca";
        Directory.CreateDirectory("Assets/Animations/Hoca"); Directory.CreateDirectory("Assets/Prefabs");
        AssetDatabase.Refresh();
        var frames = ImportAtlas();
        var pear = CreatePearPrefab();
        var clips = new[]
        {
            Clip("Volta_Yatay", "Assets/Volta_Yatay.anim", frames.Take(4).ToArray(), true, null, 0),
            Clip("Volta_Asagi", "Assets/Volta_Asagi.anim", frames.Skip(4).Take(4).ToArray(), true, null, 0),
            Clip("Volta_Yukari", "Assets/Volta_Yukarı.anim", frames.Skip(8).Take(4).ToArray(), true, null, 0),
            Clip("Armut_Atma", "Assets/Animations/Hoca/Armut_Atma.anim", frames.Skip(12).Take(4).ToArray(), false, "ArmutuFirlat", 2),
            Clip("Hasar_Alma_Armut", "Assets/Animations/Hoca/Hasar_Alma_Armut.anim", frames.Skip(16).Take(4).ToArray(), false, "ArmutKafaCarpmasi", 1)
        };
        const string controllerPath = "Assets/Hoca_SpriteSheet_0 1.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) ?? AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        if (controller.layers.Length == 0) controller.AddLayer("Base Layer");
        var machine = controller.layers[0].stateMachine;
        foreach (var clip in clips)
        {
            var state = machine.states.Select(s => s.state).FirstOrDefault(s => s.name == clip.name) ?? machine.AddState(clip.name);
            state.motion = clip; state.writeDefaultValues = true;
        }
        machine.defaultState = machine.states.First(s => s.state.name == "Volta_Yatay").state;
        Trigger(controller, machine, "Saldir", "Armut_Atma"); Trigger(controller, machine, "Hasar", "Hasar_Alma_Armut");
        var animator = hoca.GetComponent<Animator>(); if (animator == null) animator = hoca.AddComponent<Animator>();
        animator.runtimeAnimatorController = controller; animator.applyRootMotion = false;
        animator.enabled = true; animator.speed = 1;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var body = hoca.GetComponent<SpriteRenderer>(); if (body == null) body = hoca.AddComponent<SpriteRenderer>();
        body.sprite = frames[0]; body.color = Color.white; body.sortingOrder = 6;
        hoca.transform.localScale = Vector3.one * TeacherScale;
        hoca.transform.position = new Vector3(-5.5f, 8.7f, 0);
        var boss = hoca.GetComponent<ProfessorBoss>(); if (boss == null) boss = hoca.AddComponent<ProfessorBoss>();
        var old = oldBosses.FirstOrDefault(b => b != boss);
        if (old != null) EditorUtility.CopySerialized(old, boss);
        var student = all.Select(t => t.GetComponent<StudentPlayer>()).FirstOrDefault(s => s != null);
        if (student == null) throw new InvalidOperationException("Sahnede StudentPlayer bulunamadı.");
        Set(boss, "student", student);
        var hitbox = hoca.GetComponent<CircleCollider2D>(); if (hitbox == null) hitbox = hoca.AddComponent<CircleCollider2D>();
        // Keep the original contact radius in world space while the drawing grows.
        hitbox.radius = ContactRadius / hoca.transform.lossyScale.x;
        hitbox.offset = new Vector2(0, 0.44f); hitbox.isTrigger = false;
        var mover = hoca.GetComponent<HocaVolta>(); if (mover == null) mover = hoca.AddComponent<HocaVolta>();
        mover.enabled = true; boss.enabled = true; hoca.SetActive(true);
        var hand = hoca.transform.Find("Armut Eli");
        if (hand == null) { hand = new GameObject("Armut Eli").transform; hand.SetParent(hoca.transform, false); }
        hand.localPosition = new Vector3(0.48f, 0.66f, 0);
        Set(mover, "armutPrefab", pear); Set(mover, "el", hand);
        Set(mover, "solUst", null); Set(mover, "sagAlt", null);
        var flash = hoca.GetComponent<SpriteHitFlash>(); if (flash == null) flash = hoca.AddComponent<SpriteHitFlash>();
        Set(flash, "character", boss); Set(flash, "body", body);
        foreach (var previous in oldBosses.Where(b => b != boss))
        {
            var replacements = new System.Collections.Generic.Dictionary<UnityEngine.Object, UnityEngine.Object>
            { [previous] = boss, [previous.transform] = hoca.transform, [previous.gameObject] = hoca,
                [previous.GetComponent<SpriteRenderer>()] = body };
            foreach (var component in scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<MonoBehaviour>(true)))
            {
                if (component == null || component.gameObject == previous.gameObject) continue;
                var serialized = new SerializedObject(component); var property = serialized.GetIterator();
                while (property.Next(true))
                    if (property.propertyType == SerializedPropertyType.ObjectReference && property.objectReferenceValue != null &&
                        replacements.TryGetValue(property.objectReferenceValue, out var replacement)) property.objectReferenceValue = replacement;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            UnityEngine.Object.DestroyImmediate(previous.gameObject);
        }
        // Remove an obsolete duplicate even when its old health component is already missing.
        foreach (var t in all.Where(t => t != null && (t.name == "Prof" || t.name == "Professor Boss") && t.gameObject != hoca))
            UnityEngine.Object.DestroyImmediate(t.gameObject);
        // Scene references belong on the scene instance, not on the reusable prefab asset.
        var bossSerialized = new SerializedObject(boss);
        bossSerialized.FindProperty("patrolWaypoints").arraySize = 0; bossSerialized.ApplyModifiedPropertiesWithoutUndo();
        Set(boss, "student", null);
        PrefabUtility.SaveAsPrefabAsset(hoca, "Assets/Prefabs/Hoca.prefab");
        Set(boss, "student", student);
        var route = scene.GetRootGameObjects().FirstOrDefault(go => go.name == "Hoca Volta Rotası") ?? new GameObject("Hoca Volta Rotası");
        Vector2[] points = { new Vector2(-5.5f, 8.7f), new Vector2(5.5f, 8.7f), new Vector2(5.5f, -11.65f), new Vector2(-5.5f, -11.65f) };
        for (int i = 0; i < 4; i++)
        {
            var point = route.transform.Find("Köşe " + i);
            if (point == null) { point = new GameObject("Köşe " + i).transform; point.SetParent(route.transform); }
            point.position = points[i];
        }
        Set(mover, "solUst", route.transform.Find("Köşe 0")); Set(mover, "sagAlt", route.transform.Find("Köşe 2"));
        ValidateRoute(hoca, points, scene);
        EditorUtility.SetDirty(controller); AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Sahne kaydedilemedi.");
        Selection.activeGameObject = hoca;
        File.WriteAllText("Temp/HocaIntegration.applied", "Saved " + scene.path + "; Hoca + pear prefab + 5 animation clips + remapped references.");
        if (File.Exists("Temp/HocaIntegration.error")) File.Delete("Temp/HocaIntegration.error");
    }

    private static Sprite[] ImportAtlas()
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath("Assets/Hoca_SpriteSheet.png");
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = 128; importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false; importer.textureCompression = TextureImporterCompression.Uncompressed;
        var factories = new SpriteDataProviderFactories(); factories.Init();
        var provider = factories.GetSpriteEditorDataProviderFromObject(importer); provider.InitSpriteEditorDataProvider();
        var old = provider.GetSpriteRects(); var rects = new SpriteRect[20];
        for (int row = 0; row < 5; row++) for (int col = 0; col < 4; col++)
        {
            int i = row * 4 + col; var rect = new Rect(col * 128, (4 - row) * 128, 128, 128);
            var existing = old.FirstOrDefault(s => s.rect == rect);
            rects[i] = new SpriteRect { name = "Hoca_" + i.ToString("00"), rect = rect, pivot = new Vector2(0.5f, 0.08f),
                alignment = SpriteAlignment.Custom, spriteID = existing != null ? existing.spriteID : GUID.Generate() };
        }
        provider.SetSpriteRects(rects);
        provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        provider.Apply(); importer.SaveAndReimport();
        var frames = AssetDatabase.LoadAllAssetsAtPath("Assets/Hoca_SpriteSheet.png").OfType<Sprite>().OrderBy(s => s.name).ToArray();
        if (frames.Length != 20) throw new InvalidOperationException("Hoca atlası tam 20 kare olmalıdır.");
        return frames;
    }
    private static AnimationClip Clip(string name, string path, Sprite[] frames, bool loop, string eventName, int eventFrame)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null) { clip = new AnimationClip(); AssetDatabase.CreateAsset(clip, path); }
        clip.name = name; clip.frameRate = 8; clip.ClearCurves();
        var keys = new ObjectReferenceKeyframe[5];
        for (int i = 0; i < 5; i++) keys[i] = new ObjectReferenceKeyframe { time = i / 8f, value = frames[Mathf.Min(i, 3)] };
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite"), keys);
        var settings = AnimationUtility.GetAnimationClipSettings(clip); settings.loopTime = loop;
        settings.startTime = 0; settings.stopTime = 0.5f;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        AnimationUtility.SetAnimationEvents(clip, loop ? new AnimationEvent[0] : new[]
        { new AnimationEvent { time = eventFrame / 8f, functionName = eventName },
          new AnimationEvent { time = 0.5f, functionName = "EylemBitti" } });
        EditorUtility.SetDirty(clip); return clip;
    }
    private static void Trigger(AnimatorController controller, AnimatorStateMachine machine, string parameter, string stateName)
    {
        if (!controller.parameters.Any(p => p.name == parameter)) controller.AddParameter(parameter, AnimatorControllerParameterType.Trigger);
        var state = machine.states.First(s => s.state.name == stateName).state;
        if (machine.anyStateTransitions.Any(t => t.destinationState == state)) return;
        var transition = machine.AddAnyStateTransition(state); transition.hasExitTime = false;
        transition.duration = 0; transition.canTransitionToSelf = parameter == "Hasar";
        transition.AddCondition(AnimatorConditionMode.If, 0, parameter);
    }
    private static PearProjectile CreatePearPrefab()
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath("Assets/Armut_32x32.png");
        importer.textureType = TextureImporterType.Sprite; importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32; importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed; importer.SaveAndReimport();
        var go = new GameObject("Armut");
        try
        {
            go.transform.localScale = Vector3.one * 0.45f;
            var sprite = go.AddComponent<SpriteRenderer>(); sprite.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Armut_32x32.png"); sprite.sortingOrder = 30;
            var body = go.AddComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0; body.useFullKinematicContacts = true; body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            var collider = go.AddComponent<CircleCollider2D>(); collider.isTrigger = true; collider.radius = 0.28f;
            go.AddComponent<PearProjectile>();
            return PrefabUtility.SaveAsPrefabAsset(go, "Assets/Prefabs/Armut.prefab").GetComponent<PearProjectile>();
        }
        finally { UnityEngine.Object.DestroyImmediate(go); }
    }
    private static void Set(UnityEngine.Object target, string name, UnityEngine.Object value)
    { var so = new SerializedObject(target); so.FindProperty(name).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo(); }
    private static void ValidateRoute(GameObject hoca, Vector2[] points, Scene scene)
    {
        Physics2D.SyncTransforms();
        var bounds = hoca.GetComponent<CircleCollider2D>().bounds;
        Vector2 offset = bounds.center - hoca.transform.position;
        var obstacles = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<BoxCollider2D>())
            .Where(c => c.enabled && !c.isTrigger && !c.transform.IsChildOf(hoca.transform)).ToArray();
        for (int i = 0; i < 4; i++) for (int j = 0; j <= 100; j++)
        {
            Vector2 point = Vector2.Lerp(points[i], points[(i + 1) % 4], j / 100f) + offset;
            foreach (var collider in obstacles)
                if (Vector2.Distance(point, collider.ClosestPoint(point)) < bounds.extents.x)
                    throw new InvalidOperationException("Hoca rotası engelle çakışıyor: " + collider.name + " @ " + point);
        }
    }
    private static void Report()
    {
        var scene = SceneManager.GetActiveScene();
        var objects = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<Transform>(true))
            .Where(t => t.name.IndexOf("Hoca", StringComparison.OrdinalIgnoreCase) >= 0 ||
                t.name.IndexOf("Prof", StringComparison.OrdinalIgnoreCase) >= 0 ||
                t.name.StartsWith("Student Desk") || t.name.StartsWith("Patrol") || t.name == "Student Player")
            .Select(t => t.name + " position=" + t.position + " scale=" + t.lossyScale + " components=" +
                string.Join(",", t.GetComponents<Component>().Select(c => c == null ? "MISSING" : c.GetType().Name)));
        File.WriteAllText("Temp/HocaIntegration.report", "Scene=" + scene.path + " dirty=" + scene.isDirty + "\n" + string.Join("\n", objects));
    }
}
