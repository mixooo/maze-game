using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Editor helpers under the "Maze Game" menu:
///   Build Game UI            - start menu, HUD, win/lose screen, all wired to UIManager
///   Build Test Maze          - a placeholder maze, player and target to test with
///   Add Current Scene To Build Settings - needed for Restart / Next Level
/// </summary>
public static class MazeGameSetup
{
    // ================================================================ UI

    [MenuItem("Maze Game/1. Build Game UI")]
    static void BuildGameUI()
    {
        var existing = FindAny<UIManager>();
        if (existing != null)
        {
            Debug.LogWarning("A UIManager already exists in the scene; delete it first to rebuild.", existing);
            Selection.activeObject = existing.gameObject;
            return;
        }

        EnsureGameManager();
        EnsureEventSystem();

        var canvasGO = new GameObject("GameUI", typeof(RectTransform), typeof(Canvas),
                                      typeof(CanvasScaler), typeof(GraphicRaycaster));
        Undo.RegisterCreatedObjectUndo(canvasGO, "Build Game UI");
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        var scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        var ui = canvasGO.AddComponent<UIManager>();
        Transform root = canvasGO.transform;
        Vector2 center = new Vector2(0.5f, 0.5f);

        // ---------- Start menu ----------
        var start = MakePanel(root, "StartPanel", new Color(0.05f, 0.07f, 0.12f, 0.85f));
        MakeText(start, "Title", "SPACE ROVER MAZE GAME", 100, center, new Vector2(0, 250), new Vector2(1700, 170), bold: true);
        MakeText(start, "Controls",
            "Arrow keys: move     Drag mouse: rotate camera     Scroll: zoom\n" +
            "Reach the target before the 60-second timer runs out!\n" +
            "Stuck? Press R to restart.",
            38, center, new Vector2(0, 40), new Vector2(1600, 220));
        var startBtn = MakeButton(start, "StartButton", "START  (Enter)", new Vector2(0, -170), new Vector2(520, 100));
        UnityEventTools.AddPersistentListener(startBtn.onClick, ui.OnStartClicked);
        var quitBtn = MakeButton(start, "QuitButton", "QUIT", new Vector2(0, -290), new Vector2(520, 90),
                                 new Color(0.35f, 0.35f, 0.4f));
        UnityEventTools.AddPersistentListener(quitBtn.onClick, ui.OnQuitClicked);

        // ---------- HUD ----------
        var hud = MakePanel(root, "HUDPanel", Color.clear);
        var bar = new GameObject("TopBar", typeof(RectTransform), typeof(Image));
        bar.transform.SetParent(hud, false);
        var barRt = (RectTransform)bar.transform;
        barRt.anchorMin = new Vector2(0, 1); barRt.anchorMax = new Vector2(1, 1); barRt.pivot = new Vector2(0.5f, 1);
        barRt.anchoredPosition = Vector2.zero; barRt.sizeDelta = new Vector2(0, 150);
        var barImg = bar.GetComponent<Image>();
        barImg.color = new Color(0, 0, 0, 0.4f);
        barImg.raycastTarget = false;

        ui.timerText = MakeText(hud, "Timer", "1:00", 96, new Vector2(0.5f, 1), new Vector2(0, -20),
                                new Vector2(400, 110), bold: true);
        ui.scoreText = MakeText(hud, "Score", "Score: 0", 52, new Vector2(0, 1), new Vector2(40, -40),
                                new Vector2(600, 80), TextAlignmentOptions.Left);
        ui.levelText = MakeText(hud, "Level", "Level 1", 52, new Vector2(1, 1), new Vector2(-40, -40),
                                new Vector2(600, 80), TextAlignmentOptions.Right);
        var hint = MakeText(hud, "Hint", "R: restart", 32, new Vector2(0.5f, 0), new Vector2(0, 25),
                            new Vector2(600, 50));
        hint.color = new Color(1, 1, 1, 0.7f);

        // ---------- Win / lose screen ----------
        var end = MakePanel(root, "EndPanel", new Color(0.05f, 0.07f, 0.12f, 0.85f));
        ui.endTitleText = MakeText(end, "Title", "YOU WIN!", 130, center, new Vector2(0, 270),
                                   new Vector2(1700, 170), bold: true);
        ui.endScoreText = MakeText(end, "FinalScore", "Final score: 0", 56, center, new Vector2(0, 60),
                                   new Vector2(1400, 250));
        // Buttons sit in a row that re-centres itself when "Next Level" is hidden.
        var row = new GameObject("Buttons", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        row.transform.SetParent(end, false);
        var rowRt = (RectTransform)row.transform;
        rowRt.anchorMin = rowRt.anchorMax = rowRt.pivot = center;
        rowRt.anchoredPosition = new Vector2(0, -150);
        rowRt.sizeDelta = new Vector2(1200, 95);
        var layout = row.GetComponent<HorizontalLayoutGroup>();
        layout.spacing = 30;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = layout.childControlHeight = false;
        layout.childForceExpandWidth = layout.childForceExpandHeight = false;

        ui.nextLevelButton = MakeButton(row.transform, "NextLevelButton", "NEXT LEVEL", Vector2.zero, new Vector2(330, 95));
        UnityEventTools.AddPersistentListener(ui.nextLevelButton.onClick, ui.OnNextLevelClicked);
        var restartBtn = MakeButton(row.transform, "RestartButton", "PLAY AGAIN", Vector2.zero, new Vector2(330, 95));
        UnityEventTools.AddPersistentListener(restartBtn.onClick, ui.OnRestartClicked);
        var menuBtn = MakeButton(row.transform, "MenuButton", "MAIN MENU", Vector2.zero, new Vector2(330, 95),
                                 new Color(0.35f, 0.35f, 0.4f));
        UnityEventTools.AddPersistentListener(menuBtn.onClick, ui.OnMenuClicked);
        ui.endHintText = MakeText(end, "Hint", "Enter or R: play again", 36, center, new Vector2(0, -290),
                                  new Vector2(1200, 60));
        ui.endHintText.color = new Color(1, 1, 1, 0.7f);

        ui.startPanel = start.gameObject;
        ui.hudPanel = hud.gameObject;
        ui.endPanel = end.gameObject;

        // Show only the start menu while editing; UIManager switches panels at runtime.
        hud.gameObject.SetActive(false);
        end.gameObject.SetActive(false);

        EditorUtility.SetDirty(ui);
        Selection.activeObject = canvasGO;
        Debug.Log("Game UI built. Rename the title text to your game's name (GameUI > StartPanel > Title).");
    }

    // ================================================================ Test maze

    // # = wall, P = player start, T = target, . = floor
    static readonly string[] TestMap =
    {
        "###########",
        "#P..#.....#",
        "#.#.#.###.#",
        "#.#...#...#",
        "#.#####.#.#",
        "#.....#.#T#",
        "###########",
    };

    [MenuItem("Maze Game/2. Build Test Maze (placeholder)")]
    static void BuildTestMaze()
    {
        const float cell = 2f, wallHeight = 2f;
        int rows = TestMap.Length, cols = TestMap[0].Length;

        EnsureGameManager();

        var root = new GameObject("TestMaze (placeholder)");
        Undo.RegisterCreatedObjectUndo(root, "Build Test Maze");

        var floorMat = GetMaterial("Test_Floor", new Color(0.55f, 0.55f, 0.5f));
        var wallMat = GetMaterial("Test_Wall", new Color(0.35f, 0.4f, 0.55f));
        var playerMat = GetMaterial("Test_Player", new Color(0.2f, 0.6f, 1f));
        var targetMat = GetMaterial("Test_Target", new Color(0.9f, 0.15f, 0.15f));

        Vector3 center = new Vector3((cols - 1) * cell / 2f, 0, -(rows - 1) * cell / 2f);

        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.SetParent(root.transform);
        floor.transform.position = center + Vector3.down * 0.1f;
        floor.transform.localScale = new Vector3(cols * cell, 0.2f, rows * cell);
        floor.GetComponent<Renderer>().sharedMaterial = floorMat;

        var walls = new GameObject("Walls").transform;
        walls.SetParent(root.transform);

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                char ch = TestMap[r][c];
                Vector3 pos = new Vector3(c * cell, 0, -r * cell);

                if (ch == '#')
                {
                    var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    wall.name = $"Wall_{r}_{c}";
                    wall.transform.SetParent(walls);
                    wall.transform.position = pos + Vector3.up * wallHeight / 2f;
                    wall.transform.localScale = new Vector3(cell, wallHeight, cell);
                    wall.GetComponent<Renderer>().sharedMaterial = wallMat;
                }
                else if (ch == 'P')
                {
                    CreatePlaceholderPlayer(root.transform, pos, playerMat);
                }
                else if (ch == 'T')
                {
                    var target = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    target.name = "Target";
                    target.transform.SetParent(root.transform);
                    target.transform.position = pos + Vector3.up * 0.6f;
                    target.transform.localScale = Vector3.one * 0.8f;
                    target.GetComponent<Renderer>().sharedMaterial = targetMat;
                    target.GetComponent<Collider>().isTrigger = true;
                    target.AddComponent<GoalTrigger>();
                }
            }
        }

        // Temporary overhead camera until Member 3's third-person camera is in.
        var cam = Camera.main;
        if (cam == null)
        {
            var camGO = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGO.tag = "MainCamera";
            Undo.RegisterCreatedObjectUndo(camGO, "Create Camera");
            cam = camGO.GetComponent<Camera>();
        }
        Undo.RecordObject(cam.transform, "Move Camera");
        cam.transform.position = center + new Vector3(0, 18, -11);
        cam.transform.LookAt(center);

        Selection.activeObject = root;
        Debug.Log("Test maze built. Press Play: Enter to start, arrow keys to move, reach the red ball.");
    }

    static void CreatePlaceholderPlayer(Transform parent, Vector3 pos, Material mat)
    {
        // Root: physics + movement. Children: visuals only (no colliders).
        var player = new GameObject("Player (placeholder)");
        player.tag = "Player";
        player.transform.SetParent(parent);
        player.transform.position = pos + Vector3.up * 0.05f;

        var col = player.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0, 0.8f, 0);
        col.height = 1.6f;
        col.radius = 0.4f;
        player.AddComponent<Rigidbody>();
        player.AddComponent<PlayerController>();

        var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        body.name = "Body";
        Object.DestroyImmediate(body.GetComponent<Collider>());
        body.transform.SetParent(player.transform, false);
        body.transform.localPosition = new Vector3(0, 0.8f, 0);
        body.transform.localScale = Vector3.one * 0.8f;
        body.GetComponent<Renderer>().sharedMaterial = mat;

        // A "nose" so you can see which way the character faces.
        var nose = GameObject.CreatePrimitive(PrimitiveType.Cube);
        nose.name = "Nose";
        Object.DestroyImmediate(nose.GetComponent<Collider>());
        nose.transform.SetParent(player.transform, false);
        nose.transform.localPosition = new Vector3(0, 1.15f, 0.4f);
        nose.transform.localScale = new Vector3(0.25f, 0.15f, 0.25f);
    }

    // ================================================================ Build settings

    [MenuItem("Maze Game/3. Add Current Scene To Build Settings")]
    static void AddSceneToBuild()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (string.IsNullOrEmpty(scene.path))
        {
            EditorUtility.DisplayDialog("Save the scene first",
                "Save the scene (Ctrl+S) before adding it to Build Settings.", "OK");
            return;
        }

        var list = EditorBuildSettings.scenes.ToList();
        if (list.Any(s => s.path == scene.path))
        {
            Debug.Log($"'{scene.name}' is already in Build Settings.");
            return;
        }
        list.Add(new EditorBuildSettingsScene(scene.path, true));
        EditorBuildSettings.scenes = list.ToArray();
        Debug.Log($"Added '{scene.name}' to Build Settings (index {list.Count - 1}).");
    }

    // ================================================================ Helpers

    static void EnsureGameManager()
    {
        if (FindAny<GameManager>() != null) return;
        var go = new GameObject("GameManager", typeof(GameManager));
        Undo.RegisterCreatedObjectUndo(go, "Create GameManager");
    }

    static void EnsureEventSystem()
    {
        if (FindAny<EventSystem>() != null) return;
        var go = new GameObject("EventSystem", typeof(EventSystem));
#if ENABLE_INPUT_SYSTEM
        go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        go.AddComponent<StandaloneInputModule>();
#endif
        Undo.RegisterCreatedObjectUndo(go, "Create EventSystem");
    }

    static T FindAny<T>() where T : Object
    {
#if UNITY_2023_1_OR_NEWER
        return Object.FindFirstObjectByType<T>();
#else
        return Object.FindObjectOfType<T>();
#endif
    }

    static RectTransform MakePanel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        if (color.a > 0f) go.AddComponent<Image>().color = color;
        return rt;
    }

    static TextMeshProUGUI MakeText(Transform parent, string name, string text, float size,
                                    Vector2 anchor, Vector2 pos, Vector2 box,
                                    TextAlignmentOptions align = TextAlignmentOptions.Center,
                                    bool bold = false)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = box;

        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = Color.white;
        t.raycastTarget = false;
        if (bold) t.fontStyle = FontStyles.Bold;
        return t;
    }

    static Button MakeButton(Transform parent, string name, string label, Vector2 pos, Vector2 size,
                             Color? color = null)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        go.GetComponent<Image>().color = color ?? new Color(0.2f, 0.55f, 0.95f);

        var t = MakeText(go.transform, "Label", label, 40, new Vector2(0.5f, 0.5f), Vector2.zero, size, bold: true);
        var trt = t.rectTransform;
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        return go.GetComponent<Button>();
    }

    static Material GetMaterial(string name, Color color)
    {
        const string folder = "Assets/TestMaterials";
        string path = $"{folder}/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null) return mat;

        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets", "TestMaterials");

        // URP projects use "Universal Render Pipeline/Lit"; the built-in pipeline uses "Standard".
        var shader = Shader.Find("Universal Render Pipeline/Lit")
                  ?? Shader.Find("HDRP/Lit")
                  ?? Shader.Find("Standard");
        mat = new Material(shader) { color = color };
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }
}
