using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class MetroRunnerSetup
{
    private const float LaneDistance = 2.5f;

    [MenuItem("MetroRunner/Build Scene and Prefabs")]
    public static void SetupProject()
    {
        EnsureFolders();
        EnsureTags("Obstacle", "Coin");
        ConfigureAndroidPortrait();

        // Materials
        Material matPlayer = CreateOrUpdateMaterial("Assets/Materials/Mat_Player.mat", new Color(0.1f, 0.78f, 1f));
        Material matGround = CreateOrUpdateMaterial("Assets/Materials/Mat_Ground.mat", new Color(0.18f, 0.2f, 0.24f));
        Material matLane = CreateOrUpdateMaterial("Assets/Materials/Mat_LaneLine.mat", new Color(0.75f, 0.78f, 0.82f));
        Material matLowObs = CreateOrUpdateMaterial("Assets/Materials/Mat_LowObstacle.mat", new Color(1f, 0.45f, 0.1f));
        Material matHighObs = CreateOrUpdateMaterial("Assets/Materials/Mat_HighObstacle.mat", new Color(0.95f, 0.2f, 0.6f));
        Material matTrain = CreateOrUpdateMaterial("Assets/Materials/Mat_Train.mat", new Color(0.8f, 0.15f, 0.18f));
        Material matCoin = CreateOrUpdateMaterial("Assets/Materials/Mat_Coin.mat", new Color(1f, 0.84f, 0.1f));

        // Base obstacle & coin prefabs
        GameObject coinPrefab = CreateCoinPrefab(matCoin);
        GameObject lowBarrierPrefab = CreateLowBarrierPrefab(matLowObs);
        GameObject highBarrierPrefab = CreateHighBarrierPrefab(matHighObs);
        GameObject trainPrefab = CreateTrainPrefab(matTrain);

        // Track tile prefabs
        CreateTilePrefab("Tile_01_Empty", matGround, matLane, coinPrefab, lowBarrierPrefab, highBarrierPrefab, trainPrefab, 0);
        CreateTilePrefab("Tile_02_LowBarriers", matGround, matLane, coinPrefab, lowBarrierPrefab, highBarrierPrefab, trainPrefab, 1);
        CreateTilePrefab("Tile_03_HighBarriers", matGround, matLane, coinPrefab, lowBarrierPrefab, highBarrierPrefab, trainPrefab, 2);
        CreateTilePrefab("Tile_04_Trains", matGround, matLane, coinPrefab, lowBarrierPrefab, highBarrierPrefab, trainPrefab, 3);
        CreateTilePrefab("Tile_05_Mixed", matGround, matLane, coinPrefab, lowBarrierPrefab, highBarrierPrefab, trainPrefab, 4);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        TrackTile[] tilePrefabs = new TrackTile[5];
        string[] tileNames = { "Tile_01_Empty", "Tile_02_LowBarriers", "Tile_03_HighBarriers", "Tile_04_Trains", "Tile_05_Mixed" };
        for (int i = 0; i < tileNames.Length; i++)
        {
            GameObject prefabGo = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Resources/Tiles/{tileNames[i]}.prefab");
            tilePrefabs[i] = prefabGo != null ? prefabGo.GetComponent<TrackTile>() : null;
        }

        // Build MainScene
        BuildMainScene(matPlayer, tilePrefabs);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MetroRunnerSetup] Scene, prefabs, materials, and Android Portrait settings built successfully.");
    }

    public static void SetupProjectFromCLI()
    {
        SetupProject();
    }

    [MenuItem("MetroRunner/Build Android APK")]
    public static void BuildAndroidAPK()
    {
        string buildDir = "Builds/Android";
        if (!Directory.Exists(buildDir))
            Directory.CreateDirectory(buildDir);

        string apkPath = Path.Combine(buildDir, "MetroRunner3D.apk");
        string[] scenes = { "Assets/Scenes/MainScene.unity" };

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = apkPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log($"[MetroRunnerSetup] Android APK built successfully: {Path.GetFullPath(apkPath)} ({report.summary.totalSize} bytes)");
        }
        else
        {
            Debug.LogError($"[MetroRunnerSetup] Android APK build failed: {report.summary.result} (Errors: {report.summary.totalErrors})");
            if (Application.isBatchMode)
                EditorApplication.Exit(1);
        }
    }

    private static void EnsureFolders()
    {
        string[] folders = { "Assets/Scripts", "Assets/Prefabs", "Assets/Resources", "Assets/Resources/Tiles", "Assets/Materials", "Assets/Scenes", "Assets/Editor" };
        foreach (string folder in folders)
        {
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
        }
        AssetDatabase.Refresh();
    }

    private static void EnsureTags(params string[] tags)
    {
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        foreach (string tag in tags)
        {
            bool found = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag)
                {
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
            }
        }

        tagManager.ApplyModifiedProperties();
    }

    private static void ConfigureAndroidPortrait()
    {
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = false;
        PlayerSettings.allowedAutorotateToLandscapeRight = false;
        PlayerSettings.productName = "MetroRunner3D";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.metrorunner.game3d");

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }
    }

    private static Material CreateOrUpdateMaterial(string path, Color color)
    {
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static GameObject CreateCoinPrefab(Material matCoin)
    {
        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "Coin";
        coin.tag = "Coin";
        coin.transform.localScale = new Vector3(0.7f, 0.08f, 0.7f);
        coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        coin.GetComponent<Renderer>().sharedMaterial = matCoin;

        Object.DestroyImmediate(coin.GetComponent<Collider>());
        SphereCollider col = coin.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.75f;

        coin.AddComponent<CoinSpin>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(coin, "Assets/Prefabs/Coin.prefab");
        Object.DestroyImmediate(coin);
        return prefab;
    }

    private static GameObject CreateLowBarrierPrefab(Material matLow)
    {
        GameObject root = new GameObject("LowBarrier");
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "Bar";
        box.tag = "Obstacle";
        box.transform.SetParent(root.transform);
        box.transform.localPosition = new Vector3(0f, 0.55f, 0f);
        box.transform.localScale = new Vector3(2.1f, 1.1f, 0.7f);
        box.GetComponent<Renderer>().sharedMaterial = matLow;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/LowBarrier.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static GameObject CreateHighBarrierPrefab(Material matHigh)
    {
        GameObject root = new GameObject("HighBarrier");

        // Top bar (player must slide under)
        GameObject topBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        topBar.name = "TopBar";
        topBar.tag = "Obstacle";
        topBar.transform.SetParent(root.transform);
        topBar.transform.localPosition = new Vector3(0f, 1.75f, 0f);
        topBar.transform.localScale = new Vector3(2.2f, 1.1f, 0.6f);
        topBar.GetComponent<Renderer>().sharedMaterial = matHigh;

        // Left & right support posts (visual)
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
            post.name = side < 0 ? "LeftPost" : "RightPost";
            post.transform.SetParent(root.transform);
            post.transform.localPosition = new Vector3(side * 1.05f, 1.1f, 0f);
            post.transform.localScale = new Vector3(0.15f, 2.2f, 0.3f);
            post.GetComponent<Renderer>().sharedMaterial = matHigh;
            Object.DestroyImmediate(post.GetComponent<Collider>());
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/HighBarrier.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static GameObject CreateTrainPrefab(Material matTrain)
    {
        GameObject root = new GameObject("TrainCar");
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.tag = "Obstacle";
        body.transform.SetParent(root.transform);
        body.transform.localPosition = new Vector3(0f, 1.4f, 0f);
        body.transform.localScale = new Vector3(2.15f, 2.8f, 8.5f);
        body.GetComponent<Renderer>().sharedMaterial = matTrain;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/TrainCar.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static TrackTile CreateTilePrefab(
        string tileName,
        Material matGround,
        Material matLane,
        GameObject coinPrefab,
        GameObject lowBarrierPrefab,
        GameObject highBarrierPrefab,
        GameObject trainPrefab,
        int pattern)
    {
        GameObject root = new GameObject(tileName);
        TrackTile trackTile = root.AddComponent<TrackTile>();

        // Ground (30m long)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.SetParent(root.transform);
        ground.transform.localPosition = new Vector3(0f, -0.25f, 15f);
        ground.transform.localScale = new Vector3(9f, 0.5f, 30f);
        ground.GetComponent<Renderer>().sharedMaterial = matGround;

        // Lane divider lines
        for (int i = -1; i <= 1; i += 2)
        {
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = i < 0 ? "LineLeft" : "LineRight";
            line.transform.SetParent(root.transform);
            line.transform.localPosition = new Vector3(i * (LaneDistance * 0.5f), 0.01f, 15f);
            line.transform.localScale = new Vector3(0.1f, 0.02f, 30f);
            line.GetComponent<Renderer>().sharedMaterial = matLane;
            Object.DestroyImmediate(line.GetComponent<Collider>());
        }

        // Side curbs
        for (int side = -1; side <= 1; side += 2)
        {
            GameObject curb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            curb.name = side < 0 ? "CurbLeft" : "CurbRight";
            curb.transform.SetParent(root.transform);
            curb.transform.localPosition = new Vector3(side * 4.7f, 0.25f, 15f);
            curb.transform.localScale = new Vector3(0.4f, 0.5f, 30f);
            curb.GetComponent<Renderer>().sharedMaterial = matLane;
        }

        // Populate obstacles & coins by pattern
        switch (pattern)
        {
            case 0: // Safe empty tile with center coins
                SpawnCoinRow(root.transform, coinPrefab, 0f, 10f, 5, 2.2f);
                break;

            case 1: // Low barriers to jump over
                SpawnPrefabAt(lowBarrierPrefab, root.transform, -LaneDistance, 0f, 10f);
                SpawnPrefabAt(lowBarrierPrefab, root.transform, 0f, 0f, 20f);
                SpawnPrefabAt(lowBarrierPrefab, root.transform, LaneDistance, 0f, 20f);
                SpawnCoinRow(root.transform, coinPrefab, LaneDistance, 6f, 4, 2f);
                SpawnCoinRow(root.transform, coinPrefab, -LaneDistance, 16f, 4, 2f);
                break;

            case 2: // High barriers to slide under
                SpawnPrefabAt(highBarrierPrefab, root.transform, 0f, 0f, 10f);
                SpawnPrefabAt(highBarrierPrefab, root.transform, -LaneDistance, 0f, 20f);
                SpawnPrefabAt(highBarrierPrefab, root.transform, LaneDistance, 0f, 20f);
                SpawnCoinRow(root.transform, coinPrefab, 0f, 7f, 4, 2f);
                SpawnCoinRow(root.transform, coinPrefab, -LaneDistance, 17f, 4, 2f);
                break;

            case 3: // Trains in 2 lanes, clear path with coins
                SpawnPrefabAt(trainPrefab, root.transform, -LaneDistance, 0f, 12f);
                SpawnPrefabAt(trainPrefab, root.transform, LaneDistance, 0f, 18f);
                SpawnCoinRow(root.transform, coinPrefab, 0f, 8f, 6, 2.2f);
                break;

            case 4: // Mixed
                SpawnPrefabAt(trainPrefab, root.transform, 0f, 0f, 10f);
                SpawnPrefabAt(lowBarrierPrefab, root.transform, -LaneDistance, 0f, 12f);
                SpawnPrefabAt(highBarrierPrefab, root.transform, LaneDistance, 0f, 22f);
                SpawnCoinRow(root.transform, coinPrefab, LaneDistance, 8f, 5, 2f);
                SpawnCoinRow(root.transform, coinPrefab, -LaneDistance, 18f, 4, 2f);
                break;
        }

        GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, $"Assets/Resources/Tiles/{tileName}.prefab");
        Object.DestroyImmediate(root);
        return saved.GetComponent<TrackTile>();
    }

    private static void SpawnPrefabAt(GameObject prefab, Transform parent, float x, float y, float z)
    {
        GameObject obj = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        obj.transform.localPosition = new Vector3(x, y, z);
    }

    private static void SpawnCoinRow(Transform parent, GameObject coinPrefab, float x, float startZ, int count, float spacing)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnPrefabAt(coinPrefab, parent, x, 0.9f, startZ + i * spacing);
        }
    }

    private static void BuildMainScene(Material matPlayer, TrackTile[] tilePrefabs)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Light
        GameObject lightGo = new GameObject("Directional Light");
        Light light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Player
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 0f, 2f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.4f;
        cc.center = new Vector3(0f, 1f, 0f);

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        visual.name = "Visual";
        visual.transform.SetParent(player.transform);
        visual.transform.localPosition = new Vector3(0f, 1f, 0f);
        visual.GetComponent<Renderer>().sharedMaterial = matPlayer;
        Object.DestroyImmediate(visual.GetComponent<Collider>());

        PlayerController playerCtrl = player.AddComponent<PlayerController>();
        SerializedObject playerSo = new SerializedObject(playerCtrl);
        playerSo.FindProperty("visualRoot").objectReferenceValue = visual.transform;
        playerSo.ApplyModifiedPropertiesWithoutUndo();

        // Main Camera
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0f, 5.2f, -5.8f);
        camGo.transform.LookAt(new Vector3(0f, 1.2f, 8f));
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.12f, 0.16f, 0.25f);
        camGo.AddComponent<AudioListener>();
        CameraFollow camFollow = camGo.AddComponent<CameraFollow>();
        SerializedObject camSo = new SerializedObject(camFollow);
        camSo.FindProperty("target").objectReferenceValue = player.transform;
        camSo.ApplyModifiedPropertiesWithoutUndo();

        // TileSpawner
        GameObject spawnerGo = new GameObject("TileSpawner");
        TileSpawner spawner = spawnerGo.AddComponent<TileSpawner>();
        SerializedObject spawnerSo = new SerializedObject(spawner);
        SerializedProperty prefabsProp = spawnerSo.FindProperty("tilePrefabs");
        prefabsProp.arraySize = tilePrefabs.Length;
        for (int i = 0; i < tilePrefabs.Length; i++)
            prefabsProp.GetArrayElementAtIndex(i).objectReferenceValue = tilePrefabs[i];
        spawnerSo.FindProperty("playerTransform").objectReferenceValue = player.transform;
        spawnerSo.ApplyModifiedPropertiesWithoutUndo();

        // EventSystem
        GameObject eventSystemGo = new GameObject("EventSystem");
        eventSystemGo.AddComponent<EventSystem>();
        eventSystemGo.AddComponent<InputSystemUIInputModule>();

        // UI Canvas (Portrait 1080x1920)
        GameObject canvasGo = new GameObject("Canvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // HUD Panel
        GameObject hudPanel = CreatePanel(canvasGo.transform, "HUDPanel", new Color(0f, 0f, 0f, 0f));
        Text distanceText = CreateText(hudPanel.transform, "DistanceText", "0 m", defaultFont, 54, TextAnchor.UpperLeft,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -60f), new Vector2(450f, 100f));
        Text coinsText = CreateText(hudPanel.transform, "CoinsText", "Monedas: 0", defaultFont, 48, TextAnchor.UpperRight,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -60f), new Vector2(450f, 100f));
        coinsText.color = new Color(1f, 0.85f, 0.15f);

        // Start Panel
        GameObject startPanel = CreatePanel(canvasGo.transform, "StartPanel", new Color(0.05f, 0.08f, 0.14f, 0.82f));
        CreateText(startPanel.transform, "TitleText", "METRO RUNNER 3D", defaultFont, 76, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 260f), new Vector2(900f, 140f));
        CreateText(startPanel.transform, "ControlsText", "PC: WASD / Flechas / Espacio\nMóvil: Desliza (Swipe)", defaultFont, 38, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), new Vector2(900f, 140f));
        Button playBtn = CreateButton(startPanel.transform, "PlayButton", "JUGAR", defaultFont, new Color(0.15f, 0.72f, 0.35f), new Vector2(0f, -120f));

        // Game Over Panel
        GameObject gameOverPanel = CreatePanel(canvasGo.transform, "GameOverPanel", new Color(0.12f, 0.03f, 0.05f, 0.88f));
        Text goTitle = CreateText(gameOverPanel.transform, "GameOverTitle", "GAME OVER", defaultFont, 84, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(850f, 140f));
        goTitle.color = new Color(1f, 0.35f, 0.35f);
        Text finalScoreText = CreateText(gameOverPanel.transform, "FinalScoreText", "Distancia: 0 m\nMonedas: 0", defaultFont, 50, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(850f, 180f));
        Button retryBtn = CreateButton(gameOverPanel.transform, "RetryButton", "Reintentar", defaultFont, new Color(0.2f, 0.55f, 0.95f), new Vector2(0f, -140f));
        gameOverPanel.SetActive(false);

        // GameManager
        GameObject gmGo = new GameObject("GameManager");
        GameManager gm = gmGo.AddComponent<GameManager>();
        SerializedObject gmSo = new SerializedObject(gm);
        gmSo.FindProperty("playerTransform").objectReferenceValue = player.transform;
        gmSo.FindProperty("startPanel").objectReferenceValue = startPanel;
        gmSo.FindProperty("hudPanel").objectReferenceValue = hudPanel;
        gmSo.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
        gmSo.FindProperty("distanceText").objectReferenceValue = distanceText;
        gmSo.FindProperty("coinsText").objectReferenceValue = coinsText;
        gmSo.FindProperty("finalScoreText").objectReferenceValue = finalScoreText;
        gmSo.ApplyModifiedPropertiesWithoutUndo();

        // Persistent button listeners
        UnityEventTools.AddPersistentListener(playBtn.onClick, gm.StartGame);
        UnityEventTools.AddPersistentListener(retryBtn.onClick, gm.RestartGame);

        // Save scene & set Build Settings
        string scenePath = "Assets/Scenes/MainScene.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
    }

    private static GameObject CreatePanel(Transform parent, string name, Color bgColor)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent, false);
        RectTransform rt = panel.AddComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        Image img = panel.AddComponent<Image>();
        img.color = bgColor;
        img.raycastTarget = bgColor.a > 0.01f;
        return panel;
    }

    private static Text CreateText(
        Transform parent,
        string name,
        string content,
        Font font,
        int fontSize,
        TextAnchor alignment,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 anchoredPos,
        Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Text txt = go.AddComponent<Text>();
        txt.text = content;
        txt.font = font;
        txt.fontSize = fontSize;
        txt.alignment = alignment;
        txt.color = Color.white;
        txt.raycastTarget = false;
        return txt;
    }

    private static Button CreateButton(Transform parent, string name, string label, Font font, Color bgColor, Vector2 anchoredPos)
    {
        GameObject btnGo = new GameObject(name);
        btnGo.transform.SetParent(parent, false);
        RectTransform rt = btnGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = new Vector2(440f, 120f);

        Image img = btnGo.AddComponent<Image>();
        img.color = bgColor;
        Button btn = btnGo.AddComponent<Button>();

        GameObject txtGo = new GameObject("Text");
        txtGo.transform.SetParent(btnGo.transform, false);
        RectTransform txtRt = txtGo.AddComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero;
        txtRt.offsetMax = Vector2.zero;

        Text txt = txtGo.AddComponent<Text>();
        txt.text = label;
        txt.font = font;
        txt.fontSize = 52;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.raycastTarget = false;

        return btn;
    }
}
