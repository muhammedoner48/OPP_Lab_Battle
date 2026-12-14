using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace OopLab.Editor
{
    /// <summary>Builds a complete scene with persistent art, question assets and serialized UI bindings.</summary>
    public static class LabSceneSetup
    {
        private const string Generated = "Assets/Scripts/Generated";
        private static readonly Color Ink = new Color(0.035f, 0.065f, 0.09f, 0.98f);
        private static readonly Color Mint = new Color(0.35f, 0.95f, 0.74f);
        private static Font font;

        [MenuItem("Tools/OOP Lab/Create Playable Lab Scene")]
        public static void CreateScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (!TryBuildActiveScene()) return;
            var scene = SceneManager.GetActiveScene();
            string path = AssetDatabase.GenerateUniqueAssetPath(Generated + "/OopLab.unity");
            if (EditorSceneManager.SaveScene(scene, path)) AddToBuildList(path);
        }

        /// <summary>Populates the active scene, preserving its existing objects and saved content.</summary>
        public static void BuildActiveScene()
        {
            TryBuildActiveScene();
        }

        private static bool TryBuildActiveScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return false;
            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !scene.isLoaded || EditorSceneManager.IsPreviewScene(scene))
            {
                Debug.LogError("Open a normal scene before building the OOP Lab.");
                return false;
            }
            if (UnityEditor.SceneManagement.PrefabStageUtility.GetCurrentPrefabStage() != null)
            {
                Debug.LogError("Exit Prefab Mode before building the OOP Lab.");
                return false;
            }
            Undo.IncrementCurrentGroup();
            int undoGroup = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Rebuild OOP Lab");
            try
            {
                CleanupGeneratedObjects(scene);
                Directory.CreateDirectory(Generated);
                var questions = GenerateQuestions();
                var square = CreateSprite("Pixel", null);
                var studentArt = CreateSprite("Student", new[] {
                    "................", ".....HHHHHH.....", "....HHHHHHHH....", "....HSSSSSSH....",
                    "....HSSSSSSH....", ".....SSSSSS.....", "......SSSS......", "....CCCCCCCC....",
                    "...CCCCCCCCCC...", "...CSCCCCCSC...", "...SSCCCCSSS...", "....CCCCCCCC....",
                    ".....PPPPPP.....", ".....PP.PPP.....", ".....PP.PPP.....", "....BBB.BBBB...." });
                font = TurkishFontSupport.DefaultFont();
                var labRoot = new GameObject("OOP Lab (Generated)");
                SceneManager.MoveGameObjectToScene(labRoot, scene);
                // Register the root first; child creation is included in the same undo transaction below.
                Undo.RegisterCreatedObjectUndo(labRoot, "Build OOP Lab");

                var room = new GameObject("Computer Lab - 8 Rows x 4 Columns").AddComponent<LabRoomLayout>();
                room.transform.SetParent(labRoot.transform, false);
                Ref(room, "square", square); Ref(room, "studentSprite", studentArt); room.Build();

                var seat = RequireTransform(room.Seats, LabRoomLayout.PlayerSeatIndex, "Player seat");
                var anchor = RequireTransform(room.Route, 0, "Professor anchor");
                var student = Character<StudentPlayer>("Student Player", seat.position, studentArt, 100, labRoot.transform);
                var teacherPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Hoca.prefab");
                ProfessorBoss professor;
                if (teacherPrefab != null)
                {
                    var teacher = (GameObject)PrefabUtility.InstantiatePrefab(teacherPrefab, labRoot.transform);
                    teacher.name = "Hoca"; teacher.transform.position = new Vector3(-5.5f, 8.7f, 0);
                    professor = teacher.GetComponent<ProfessorBoss>();
                }
                else throw new InvalidOperationException("Hoca prefabı bulunamadı. Tools/Hoca/Volta ve Armut Bağlantılarını Kur komutunu çalıştırın.");
                Ref(professor, "student", student); Refs(professor, "patrolWaypoints", room.Route.Cast<UnityEngine.Object>().ToArray());

                var combat = new GameObject("Coding Combat").AddComponent<CodingCombatController>();
                combat.transform.SetParent(labRoot.transform, false);
                Ref(combat, "student", student); Ref(combat, "professor", professor);
                Refs(combat, "questions", questions.Cast<UnityEngine.Object>().ToArray());

                var camera = InScene<Camera>(scene).FirstOrDefault(c => c.CompareTag("MainCamera"));
                if (camera == null)
                {
                    var go = new GameObject("Main Camera"); go.transform.SetParent(labRoot.transform, false);
                    go.tag = "MainCamera"; camera = go.AddComponent<Camera>();
                }
                var cameraObject = camera.gameObject;
                Undo.RecordObjects(new UnityEngine.Object[] { camera, camera.transform }, "Configure Lab Camera");
                cameraObject.transform.position = new Vector3(0, 0, -10);
                cameraObject.transform.rotation = Quaternion.identity;
                camera.enabled = true; camera.orthographic = true; camera.rect = new Rect(0, 0, 1, 1);
                camera.cullingMask = -1;
                camera.orthographicSize = 15; camera.backgroundColor = new Color(0.025f, 0.04f, 0.065f);
                camera.clearFlags = CameraClearFlags.SolidColor; camera.allowHDR = false; camera.allowMSAA = false;
                if (cameraObject.GetComponent<AudioListener>() == null) Undo.AddComponent<AudioListener>(cameraObject);
                AddPixelPerfectCamera(cameraObject);
                var shake = cameraObject.GetComponent<ScreenShake>();
                if (shake == null) shake = Undo.AddComponent<ScreenShake>(cameraObject);

                var terminal = new GameObject("Player Computer Terminal").AddComponent<ComputerTerminal>();
                terminal.transform.SetParent(labRoot.transform, false);
                terminal.transform.position = student.transform.position + Vector3.up * 1.05f;
                var muzzle = new GameObject("Monitor Code Origin").transform; muzzle.SetParent(terminal.transform, false);
                Ref(terminal, "combat", combat); Ref(terminal, "owner", student); Ref(terminal, "muzzle", muzzle);
                Ref(student, "terminal", terminal);

                var canvas = new GameObject("Lab HUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvas.transform.SetParent(labRoot.transform, false);
                canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
                var scaler = canvas.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1600, 1000); scaler.matchWidthOrHeight = 0.5f;
                var quiz = canvas.AddComponent<QuizPanelUI>(); Ref(quiz, "combat", combat); Ref(terminal, "quiz", quiz);
                BuildHud(canvas.transform, combat, quiz, camera);

                var input = new GameObject("Lab Input").AddComponent<LabInput>(); Ref(input, "student", student); Ref(input, "quiz", quiz);
                input.transform.SetParent(labRoot.transform, false);
                var eventSystem = InScene<EventSystem>(scene).FirstOrDefault(e => e.isActiveAndEnabled);
                if (eventSystem == null)
                {
                    var go = new GameObject("EventSystem", typeof(EventSystem));
                    go.transform.SetParent(labRoot.transform, false); eventSystem = go.GetComponent<EventSystem>();
                }
                ConfigureInputModule(eventSystem.gameObject);
                var effects = new GameObject("Combat Feedback").AddComponent<CombatFeedback>();
                effects.transform.SetParent(labRoot.transform, false);
                Ref(effects, "combat", combat); Ref(effects, "terminal", terminal); Ref(effects, "screenShake", shake);
                Ref(effects, "blastSprite", square); Ref(effects, "font", font);

                // Register the finished hierarchy so Undo/Redo also retains generated children and bindings.
                Undo.RegisterFullObjectHierarchyUndo(labRoot, "Build OOP Lab");
                EditorSceneManager.MarkSceneDirty(scene);
                if (!string.IsNullOrEmpty(scene.path)) AddToBuildList(scene.path);
                AssetDatabase.SaveAssets(); Selection.activeGameObject = student.gameObject;
                Debug.Log("OOP laboratuvarı kuruldu. Sahneyi kaydedin, Play ve E tuşlarına basın. Enter yeni satır ekler, Ctrl+Enter kodu çalıştırır; Escape düzenleyiciyi kapatır.", labRoot);
                Undo.CollapseUndoOperations(undoGroup);
                return true;
            }
            catch (Exception exception)
            {
                // Restore the previous lab and reused scene objects instead of leaving a partial rebuild.
                Undo.RevertAllDownToGroup(undoGroup);
                Debug.LogException(exception);
                return false;
            }
        }

        private static Transform RequireTransform(IList<Transform> values, int index, string description)
        {
            if (values == null || index < 0 || index >= values.Count || values[index] == null)
                throw new InvalidOperationException(description + " was not generated. Check the classroom layout.");
            return values[index];
        }

        private static void CleanupGeneratedObjects(Scene scene)
        {
            var candidates = new HashSet<GameObject>(scene.GetRootGameObjects()
                .Where(go => go.name == "OOP Lab (Generated)" || go.name == "Hoca Volta Rotası"));
            foreach (var room in InScene<LabRoomLayout>(scene)) candidates.Add(room.gameObject);
            // Older versions generated these as independent objects, without a common parent.
            foreach (var component in InScene<MonoBehaviour>(scene))
            {
                if (component == null) continue;
                bool legacy = (component is StudentPlayer && component.name == "Student Player") ||
                    (component is ProfessorBoss && (component.name == "Professor Boss" || component.name == "Hoca")) ||
                    (component is CodingCombatController && component.name == "Coding Combat") ||
                    (component is ComputerTerminal && component.name == "Player Computer Terminal") ||
                    (component is LabInput && component.name == "Lab Input") ||
                    (component is CombatFeedback && component.name == "Combat Feedback") ||
                    ((component is QuizPanelUI || component is LabHud) && component.name == "Lab HUD");
                if (legacy) candidates.Add(component.gameObject);
            }
            var topLevel = candidates.Where(go => !candidates.Any(other => other != go &&
                go.transform.IsChildOf(other.transform))).ToArray();
            foreach (var go in topLevel) Undo.DestroyObjectImmediate(go);
        }

        private static IEnumerable<T> InScene<T>(Scene scene) where T : Component
        {
            return scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true));
        }

        private static void ConfigureInputModule(GameObject events)
        {
#if ENABLE_INPUT_SYSTEM
            BaseInputModule module = events.GetComponent<InputSystemUIInputModule>();
            if (module == null) module = Undo.AddComponent<InputSystemUIInputModule>(events);
#else
            BaseInputModule module = events.GetComponent<StandaloneInputModule>();
            if (module == null) module = Undo.AddComponent<StandaloneInputModule>(events);
#endif
            foreach (var candidate in events.GetComponents<BaseInputModule>())
            {
                Undo.RecordObject(candidate, "Configure UI Input"); candidate.enabled = candidate == module;
            }
        }

        private static void AddToBuildList(string path)
        {
            var builds = EditorBuildSettings.scenes.ToList();
            int index = builds.FindIndex(s => s.path == path);
            if (index >= 0) builds[index] = new EditorBuildSettingsScene(path, true);
            else builds.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = builds.ToArray();
        }

        [MenuItem("Tools/OOP Lab/Generate Sample Question Assets")]
        public static void GenerateQuestionAssets() { GenerateQuestions(); }

        public static CodingQuestionSO[] GenerateQuestions()
        {
            Directory.CreateDirectory(Generated + "/Questions"); AssetDatabase.Refresh();
            var result = new List<CodingQuestionSO>();
            foreach (var sample in SampleQuestionFactory.Create())
            {
                string path = Generated + "/Questions/" + sample.name + ".asset";
                var existing = AssetDatabase.LoadAssetAtPath<CodingQuestionSO>(path);
                if (existing != null)
                {
                    if (!existing.IsValid || existing.CourseLevel != sample.CourseLevel || existing.DifficultyLevel != sample.DifficultyLevel)
                    {
                        EditorUtility.CopySerialized(sample, existing);
                        EditorUtility.SetDirty(existing);
                    }
                    result.Add(existing); UnityEngine.Object.DestroyImmediate(sample);
                }
                else { AssetDatabase.CreateAsset(sample, path); result.Add(sample); }
            }
            AssetDatabase.SaveAssets(); return result.ToArray();
        }

        private static T Character<T>(string name, Vector3 position, Sprite sprite, int hp, Transform parent) where T : LabCharacter
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false); go.transform.position = position;
            var body = go.AddComponent<SpriteRenderer>(); body.sprite = sprite; body.sortingOrder = 6;
            var collider = go.AddComponent<CircleCollider2D>(); collider.radius = 0.3f;
            var character = go.AddComponent<T>(); Number(character, "maxHealth", hp);
            var flash = go.AddComponent<SpriteHitFlash>(); Ref(flash, "character", character); Ref(flash, "body", body);
            return character;
        }

        private static void BuildHud(Transform root, CodingCombatController combat, QuizPanelUI quiz, Camera worldCamera)
        {
            var hud = root.gameObject.AddComponent<LabHud>(); Ref(hud, "combat", combat);
            var left = Panel("Student HUD", root, new Vector2(0, 1), new Vector2(20, -20), new Vector2(520, 100));
            var studentText = Label("Motivation", left, new Vector2(15, -10), new Vector2(490, 25), "ÖĞRENCİ MOTİVASYONU / GNO", 19);
            var studentFill = Bar("Motivation Bar", left, new Vector2(15, -42), new Vector2(490, 16), Mint);
            var combo = Label("Combo", left, new Vector2(15, -65), new Vector2(490, 25), "KOMBO x1,00", 18);
            var right = Panel("Professor HUD", root, Vector2.one, new Vector2(-20, -20), new Vector2(520, 100));
            var bossText = Label("Patience", right, new Vector2(15, -10), new Vector2(490, 25), "Alper Gülbe (OOP 1)", 19);
            var bossFill = Bar("Patience Bar", right, new Vector2(15, -42), new Vector2(490, 16), new Color(1, 0.58f, 0.32f));
            var stage = Label("Stage", right, new Vector2(15, -65), new Vector2(490, 25), "AŞAMA 1 / ZORLUK 1/12", 18);
            Ref(hud, "studentFill", studentFill); Ref(hud, "bossFill", bossFill);
            Ref(hud, "studentLabel", studentText); Ref(hud, "bossLabel", bossText);
            Ref(hud, "comboLabel", combo); Ref(hud, "stageLabel", stage);

            var open = Button("Open Terminal", root, new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(280, 55), TerminalEditorLayout.OpenLabel, out _);
            UnityEventTools.AddPersistentListener(open.onClick, combat.Student.UseTerminal);

            var panel = Panel("Retro IDE", root, new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(1120, TerminalEditorLayout.PanelHeight));
            Ref(quiz, "panel", panel.gameObject);
            Label("IDE Title", panel, new Vector2(20, -12), new Vector2(850, 28), TerminalEditorLayout.HeaderLabel, 21).color = Mint;
            var close = Button("Close", panel, new Vector2(1, 1), new Vector2(-12, -10), new Vector2(160, 30), "KAPAT [ESC]", out _);
            UnityEventTools.AddPersistentListener(close.onClick, quiz.Hide);
            Ref(quiz, "prompt", Label("Prompt", panel, new Vector2(20, -55), new Vector2(1080, 65), "Alper Hoca: Arkadaşlar, derse başlayalım!", 21));
            var code = Label("Code", panel, new Vector2(25, -125), new Vector2(1070, 30), "", 19);
            code.supportRichText = true; Ref(quiz, "code", code);
            TerminalEditorLayout.Create(panel, font, out var codeInput, out var run);
            Ref(quiz, "codeInput", codeInput);
            UnityEventTools.AddPersistentListener(run.onClick, quiz.SubmitCode); Ref(quiz, "runButton", run);
            Ref(quiz, "feedback", Label("Compiler Output", panel, new Vector2(20, -520), new Vector2(1080, 70), "Kodunuz hazır olduğunda Ctrl+Enter ile çalıştırın.", 18));
            panel.gameObject.SetActive(false);

            var end = Panel("Result", root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 330));
            Ref(hud, "endPanel", end.gameObject);
            Ref(hud, "endTitle", Label("Result Title", end, new Vector2(40, -40), new Vector2(820, 65), "", 44));
            Ref(hud, "endMessage", Label("Result Message", end, new Vector2(40, -125), new Vector2(820, 70), "", 25));
            var restart = Button("Restart", end, new Vector2(0.5f, 0), new Vector2(0, 30), new Vector2(300, 65), "YENİDEN DENE", out _);
            UnityEventTools.AddPersistentListener(restart.onClick, hud.Restart); end.gameObject.SetActive(false);

            var transition = Panel("Boss Transition", root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1050, 180));
            Ref(hud, "transitionPanel", transition.gameObject);
            Ref(hud, "transitionLabel", Label("Transition Message", transition, new Vector2(30, -40), new Vector2(990, 110), "", 30));
            transition.gameObject.SetActive(false);
            var bubble = Panel("Professor Speech", root, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(450, 115));
            bubble.SetAsFirstSibling(); bubble.GetComponent<Image>().raycastTarget = false;
            var speech = Label("Speech", bubble, new Vector2(12, -10), new Vector2(426, 95), "Alper Hoca: Arkadaşlar, hoş geldiniz!", 17);
            var speaker = root.gameObject.AddComponent<ProfessorSpeechUI>();
            Ref(speaker, "combat", combat); Ref(speaker, "worldCamera", worldCamera);
            Ref(speaker, "bubble", bubble); Ref(speaker, "speech", speech);
        }

        private static RectTransform Box(string name, Transform parent, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform)); var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false); rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
            rt.anchoredPosition = offset; rt.sizeDelta = size; return rt;
        }
        private static RectTransform Panel(string name, Transform parent, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            var rt = Box(name, parent, anchor, offset, size); rt.gameObject.AddComponent<Image>().color = Ink; return rt;
        }
        private static Text Label(string name, Transform parent, Vector2 offset, Vector2 size, string value, int fontSize)
        {
            var rt = Box(name, parent, new Vector2(0, 1), offset, size);
            var text = rt.gameObject.AddComponent<Text>(); text.font = font; text.fontSize = fontSize;
            text.color = new Color(0.86f, 0.94f, 0.95f); text.text = value; text.raycastTarget = false;
            text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }
        private static Image Bar(string name, Transform parent, Vector2 offset, Vector2 size, Color color)
        {
            var rt = Box(name, parent, new Vector2(0, 1), offset, size);
            rt.gameObject.AddComponent<Image>().color = new Color(0.18f, 0.24f, 0.28f);
            var fill = Box("Fill", rt, new Vector2(0, 1), Vector2.zero, size).gameObject.AddComponent<Image>();
            fill.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Generated + "/Pixel.png");
            fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal; fill.color = color;
            fill.raycastTarget = false; return fill;
        }
        private static Button Button(string name, Transform parent, Vector2 anchor, Vector2 offset, Vector2 size, string title, out Text label)
        {
            var rt = Box(name, parent, anchor, offset, size);
            var graphic = rt.gameObject.AddComponent<Image>(); graphic.color = new Color(0.12f, 0.25f, 0.29f);
            var button = rt.gameObject.AddComponent<Button>();
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            button.targetGraphic = graphic;
            label = Label("Label", rt, new Vector2(8, -4), size - new Vector2(16, 8), title, 18);
            label.alignment = TextAnchor.MiddleLeft; return button;
        }

        private static Sprite CreateSprite(string name, string[] pixels)
        {
            string path = Generated + "/" + name + ".png";
            if (!File.Exists(path))
            {
                var texture = new Texture2D(16, 16, TextureFormat.RGBA32, false);
                for (int y = 0; y < 16; y++)
                    for (int x = 0; x < 16; x++)
                    {
                        char p = ReadPixel(pixels, x, y);
                        Color c = Color.clear;
                        switch (p)
                        {
                            case 'W': c = Color.white; break;
                            case 'H': c = new Color(0.19f, 0.12f, 0.1f); break;
                            case 'S': c = new Color(0.88f, 0.63f, 0.43f); break;
                            case 'C': c = new Color(0.25f, 0.75f, 0.65f); break;
                            case 'P': c = new Color(0.17f, 0.25f, 0.4f); break;
                            case 'B': case 'K': c = new Color(0.05f, 0.06f, 0.09f); break;
                            case 'R': c = new Color(0.84f, 0.22f, 0.2f); break;
                        }
                        texture.SetPixel(x, y, c);
                    }
                texture.Apply(); File.WriteAllBytes(path, texture.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(texture);
            }
            AssetDatabase.ImportAsset(path);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new InvalidOperationException("Could not import sprite: " + path);
            importer.textureType = TextureImporterType.Sprite; importer.spritePixelsPerUnit = 16;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point; importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.alphaIsTransparency = true; importer.SaveAndReimport();
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new InvalidOperationException("Sprite import produced no sprite: " + path);
            return sprite;
        }
        internal static char ReadPixel(string[] pixels, int x, int y)
        {
            if (x < 0 || x >= 16 || y < 0 || y >= 16) return '.';
            if (pixels == null) return 'W';
            int row = 15 - y;
            if (row >= pixels.Length || pixels[row] == null || x >= pixels[row].Length) return '.';
            return pixels[row][x];
        }
        private static void AddPixelPerfectCamera(GameObject camera)
        {
            Type type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("UnityEngine.U2D.PixelPerfectCamera"))
                .FirstOrDefault(t => t != null);
            if (type == null)
            {
                Debug.Log("Pixel Perfect Camera package is optional. Install 2D Pixel Perfect to enable integer pixel scaling. Art already uses 16 PPU and Point filtering.");
                return;
            }
            var component = camera.GetComponent(type);
            if (component == null) component = Undo.AddComponent(camera, type);
            Undo.RecordObject(component, "Configure Pixel Perfect Camera");
            type.GetProperty("assetsPPU")?.SetValue(component, 16);
            type.GetProperty("refResolutionX")?.SetValue(component, 480);
            type.GetProperty("refResolutionY")?.SetValue(component, 480);
        }
        private static void Ref(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            if (value == null) throw new InvalidOperationException("Missing reference: " + field);
            var so = new SerializedObject(target); RequireProperty(so, field).objectReferenceValue = value; so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void Refs(UnityEngine.Object target, string field, UnityEngine.Object[] values)
        {
            if (values == null || values.Length == 0 || values.Any(value => value == null))
                throw new InvalidOperationException("Missing array entries: " + field);
            var so = new SerializedObject(target); var property = RequireProperty(so, field);
            if (!property.isArray) throw new InvalidOperationException(field + " must be an array.");
            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++) property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static void Number(UnityEngine.Object target, string field, int value)
        {
            var so = new SerializedObject(target); RequireProperty(so, field).intValue = value; so.ApplyModifiedPropertiesWithoutUndo();
        }
        private static SerializedProperty RequireProperty(SerializedObject target, string field)
        {
            var property = target.FindProperty(field);
            if (property == null) throw new InvalidOperationException("Serialized field not found: " + field);
            return property;
        }
    }
}
