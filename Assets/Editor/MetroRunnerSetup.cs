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
        Material matJacket = CreateOrUpdateMaterial("Assets/Materials/Mat_Player_Jacket.mat", new Color(0.1f, 0.72f, 1f));
        Material matSkin = CreateOrUpdateMaterial("Assets/Materials/Mat_Player_Skin.mat", new Color(0.96f, 0.78f, 0.65f));
        Material matPants = CreateOrUpdateMaterial("Assets/Materials/Mat_Player_Pants.mat", new Color(0.14f, 0.18f, 0.28f));
        Material matCap = CreateOrUpdateMaterial("Assets/Materials/Mat_Player_Cap.mat", new Color(1f, 0.32f, 0.2f));
        Material matShield = CreateTransparentMaterial("Assets/Materials/Mat_Shield.mat", new Color(0.2f, 0.9f, 1f, 0.28f));

        Material matGround = CreateOrUpdateMaterial("Assets/Materials/Mat_Ground.mat", new Color(0.14f, 0.16f, 0.21f));
        Material matLane = CreateOrUpdateMaterial("Assets/Materials/Mat_LaneLine.mat", new Color(0.75f, 0.78f, 0.84f));
        Material matRail = CreateOrUpdateMaterial("Assets/Materials/Mat_Rail.mat", new Color(0.45f, 0.5f, 0.58f));
        Material matBuilding = CreateOrUpdateMaterial("Assets/Materials/Mat_Building.mat", new Color(0.1f, 0.13f, 0.2f));
        Material matWindow = CreateEmissiveMaterial("Assets/Materials/Mat_Window.mat", new Color(0.35f, 0.82f, 1f), 1.4f);

        Material matLowObs = CreateOrUpdateMaterial("Assets/Materials/Mat_LowObstacle.mat", new Color(1f, 0.48f, 0.1f));
        Material matHighObs = CreateOrUpdateMaterial("Assets/Materials/Mat_HighObstacle.mat", new Color(0.95f, 0.18f, 0.55f));
        Material matTrain = CreateOrUpdateMaterial("Assets/Materials/Mat_Train.mat", new Color(0.82f, 0.16f, 0.2f));
        Material matTrainRoof = CreateOrUpdateMaterial("Assets/Materials/Mat_TrainRoof.mat", new Color(0.22f, 0.25f, 0.3f));
        Material matHeadlight = CreateEmissiveMaterial("Assets/Materials/Mat_Headlight.mat", new Color(1f, 0.92f, 0.45f), 2f);

        Material matCoin = CreateEmissiveMaterial("Assets/Materials/Mat_Coin.mat", new Color(1f, 0.84f, 0.1f), 0.6f);
        Material matMagnet = CreateEmissiveMaterial("Assets/Materials/Mat_PowerUp_Magnet.mat", new Color(0.25f, 0.65f, 1f), 1.2f);
        Material matPuShield = CreateEmissiveMaterial("Assets/Materials/Mat_PowerUp_Shield.mat", new Color(0.2f, 0.95f, 0.95f), 1.2f);
        Material matPuMult = CreateEmissiveMaterial("Assets/Materials/Mat_PowerUp_Mult.mat", new Color(0.25f, 0.92f, 0.45f), 1.2f);

        // Base prefabs
        GameObject coinPrefab = CreateCoinPrefab(matCoin);
        GameObject lowBarrierPrefab = CreateLowBarrierPrefab(matLowObs, matLane);
        GameObject highBarrierPrefab = CreateHighBarrierPrefab(matHighObs, matHeadlight);
        GameObject trainPrefab = CreateTrainPrefab(matTrain, matTrainRoof, matWindow, matHeadlight);

        GameObject magnetPrefab = CreatePowerUpPrefab("PowerUp_Magnet", PowerUpType.Magnet, matMagnet);
        GameObject shieldPuPrefab = CreatePowerUpPrefab("PowerUp_Shield", PowerUpType.Shield, matPuShield);
        GameObject multPuPrefab = CreatePowerUpPrefab("PowerUp_Multiplier", PowerUpType.Multiplier, matPuMult);

        // Track tile prefabs in Resources/Tiles
        string[] tileNames = { "Tile_01_Empty", "Tile_02_LowBarriers", "Tile_03_HighBarriers", "Tile_04_Trains", "Tile_05_Mixed" };
        for (int i = 0; i < tileNames.Length; i++)
        {
            CreateTilePrefab(
                tileNames[i], matGround, matLane, matRail, matBuilding, matWindow,
                coinPrefab, lowBarrierPrefab, highBarrierPrefab, trainPrefab,
                magnetPrefab, shieldPuPrefab, multPuPrefab, i);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        TrackTile[] tilePrefabs = new TrackTile[tileNames.Length];
        for (int i = 0; i < tileNames.Length; i++)
        {
            GameObject prefabGo = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Resources/Tiles/{tileNames[i]}.prefab");
            tilePrefabs[i] = prefabGo != null ? prefabGo.GetComponent<TrackTile>() : null;
        }

        // Build MainScene
        BuildMainScene(matJacket, matSkin, matPants, matCap, matShield, tilePrefabs);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[MetroRunnerSetup] v1.1.2 Scene, prefabs, materials, and Android Portrait settings built successfully.");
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
        PlayerSettings.bundleVersion = "1.1.2";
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
            Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Material CreateEmissiveMaterial(string path, Color color, float intensity)
    {
        Material mat = CreateOrUpdateMaterial(path, color);
        mat.EnableKeyword("_EMISSION");
        if (mat.HasProperty("_EmissionColor"))
            mat.SetColor("_EmissionColor", color * intensity);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static Material CreateTransparentMaterial(string path, Color color)
    {
        Material mat = CreateOrUpdateMaterial(path, color);
        if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
        if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.renderQueue = 3000;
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
        col.radius = 0.8f;

        coin.AddComponent<CoinSpin>();
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(coin, "Assets/Prefabs/Coin.prefab");
        Object.DestroyImmediate(coin);
        return prefab;
    }

    private static GameObject CreatePowerUpPrefab(string name, PowerUpType type, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
        go.transform.rotation = Quaternion.Euler(45f, 45f, 0f);
        go.GetComponent<Renderer>().sharedMaterial = mat;

        Object.DestroyImmediate(go.GetComponent<Collider>());
        SphereCollider col = go.AddComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 0.9f;

        PowerUp pu = go.AddComponent<PowerUp>();
        SerializedObject puSo = new SerializedObject(pu);
        puSo.FindProperty("powerUpType").enumValueIndex = (int)type;
        puSo.ApplyModifiedPropertiesWithoutUndo();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"Assets/Prefabs/{name}.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static GameObject CreateLowBarrierPrefab(Material matLow, Material matTrim)
    {
        GameObject root = new GameObject("LowBarrier");
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = "Bar";
        box.tag = "Obstacle";
        box.transform.SetParent(root.transform);
        box.transform.localPosition = new Vector3(0f, 0.65f, 0f);
        box.transform.localScale = new Vector3(2.15f, 0.75f, 0.55f);
        box.GetComponent<Renderer>().sharedMaterial = matLow;

        for (int s = -1; s <= 1; s += 2)
        {
            GameObject leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leg.name = s < 0 ? "LegL" : "LegR";
            leg.transform.SetParent(root.transform);
            leg.transform.localPosition = new Vector3(s * 0.92f, 0.3f, 0f);
            leg.transform.localScale = new Vector3(0.18f, 0.6f, 0.5f);
            leg.GetComponent<Renderer>().sharedMaterial = matTrim;
            Object.DestroyImmediate(leg.GetComponent<Collider>());
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/LowBarrier.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static GameObject CreateHighBarrierPrefab(Material matHigh, Material matGlow)
    {
        GameObject root = new GameObject("HighBarrier");

        GameObject topBar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        topBar.name = "TopBar";
        topBar.tag = "Obstacle";
        topBar.transform.SetParent(root.transform);
        topBar.transform.localPosition = new Vector3(0f, 1.78f, 0f);
        topBar.transform.localScale = new Vector3(2.2f, 1.05f, 0.55f);
        topBar.GetComponent<Renderer>().sharedMaterial = matHigh;

        GameObject stripe = GameObject.CreatePrimitive(PrimitiveType.Cube);
        stripe.name = "WarningStripe";
        stripe.transform.SetParent(root.transform);
        stripe.transform.localPosition = new Vector3(0f, 1.35f, -0.29f);
        stripe.transform.localScale = new Vector3(2.1f, 0.14f, 0.05f);
        stripe.GetComponent<Renderer>().sharedMaterial = matGlow;
        Object.DestroyImmediate(stripe.GetComponent<Collider>());

        for (int side = -1; side <= 1; side += 2)
        {
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cube);
            post.name = side < 0 ? "LeftPost" : "RightPost";
            post.transform.SetParent(root.transform);
            post.transform.localPosition = new Vector3(side * 1.05f, 1.15f, 0f);
            post.transform.localScale = new Vector3(0.16f, 2.3f, 0.3f);
            post.GetComponent<Renderer>().sharedMaterial = matHigh;
            Object.DestroyImmediate(post.GetComponent<Collider>());
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/HighBarrier.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static GameObject CreateTrainPrefab(Material matTrain, Material matRoof, Material matWindow, Material matHeadlight)
    {
        GameObject root = new GameObject("TrainCar");
        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
        body.name = "Body";
        body.tag = "Obstacle";
        body.transform.SetParent(root.transform);
        body.transform.localPosition = new Vector3(0f, 1.35f, 0f);
        body.transform.localScale = new Vector3(2.15f, 2.7f, 8.5f);
        body.GetComponent<Renderer>().sharedMaterial = matTrain;

        GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
        roof.name = "Roof";
        roof.transform.SetParent(root.transform);
        roof.transform.localPosition = new Vector3(0f, 2.75f, 0f);
        roof.transform.localScale = new Vector3(2.0f, 0.22f, 8.3f);
        roof.GetComponent<Renderer>().sharedMaterial = matRoof;
        Object.DestroyImmediate(roof.GetComponent<Collider>());

        // Front windshield + headlights
        GameObject windshield = GameObject.CreatePrimitive(PrimitiveType.Cube);
        windshield.name = "Windshield";
        windshield.transform.SetParent(root.transform);
        windshield.transform.localPosition = new Vector3(0f, 1.85f, -4.27f);
        windshield.transform.localScale = new Vector3(1.6f, 0.75f, 0.05f);
        windshield.GetComponent<Renderer>().sharedMaterial = matWindow;
        Object.DestroyImmediate(windshield.GetComponent<Collider>());

        for (int s = -1; s <= 1; s += 2)
        {
            GameObject light = GameObject.CreatePrimitive(PrimitiveType.Cube);
            light.name = s < 0 ? "HeadlightL" : "HeadlightR";
            light.transform.SetParent(root.transform);
            light.transform.localPosition = new Vector3(s * 0.65f, 0.75f, -4.27f);
            light.transform.localScale = new Vector3(0.35f, 0.22f, 0.05f);
            light.GetComponent<Renderer>().sharedMaterial = matHeadlight;
            Object.DestroyImmediate(light.GetComponent<Collider>());
        }

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, "Assets/Prefabs/TrainCar.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static TrackTile CreateTilePrefab(
        string tileName,
        Material matGround,
        Material matLane,
        Material matRail,
        Material matBuilding,
        Material matWindow,
        GameObject coinPrefab,
        GameObject lowBarrierPrefab,
        GameObject highBarrierPrefab,
        GameObject trainPrefab,
        GameObject magnetPrefab,
        GameObject shieldPuPrefab,
        GameObject multPuPrefab,
        int pattern)
    {
        GameObject root = new GameObject(tileName);
        TrackTile trackTile = root.AddComponent<TrackTile>();

        // Ground (30m long)
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Ground";
        ground.transform.SetParent(root.transform);
        ground.transform.localPosition = new Vector3(0f, -0.25f, 15f);
        ground.transform.localScale = new Vector3(9.4f, 0.5f, 30f);
        ground.GetComponent<Renderer>().sharedMaterial = matGround;

        // Rails on all 3 lanes
        for (int lane = -1; lane <= 1; lane++)
        {
            float laneX = lane * LaneDistance;
            for (int r = -1; r <= 1; r += 2)
            {
                GameObject rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                rail.name = $"Rail_{lane}_{r}";
                rail.transform.SetParent(root.transform);
                rail.transform.localPosition = new Vector3(laneX + r * 0.55f, 0.02f, 15f);
                rail.transform.localScale = new Vector3(0.08f, 0.05f, 30f);
                rail.GetComponent<Renderer>().sharedMaterial = matRail;
                Object.DestroyImmediate(rail.GetComponent<Collider>());
            }
        }

        // Lane dividers & curbs
        for (int i = -1; i <= 1; i += 2)
        {
            GameObject line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = i < 0 ? "LineLeft" : "LineRight";
            line.transform.SetParent(root.transform);
            line.transform.localPosition = new Vector3(i * (LaneDistance * 0.5f), 0.01f, 15f);
            line.transform.localScale = new Vector3(0.08f, 0.02f, 30f);
            line.GetComponent<Renderer>().sharedMaterial = matLane;
            Object.DestroyImmediate(line.GetComponent<Collider>());

            GameObject curb = GameObject.CreatePrimitive(PrimitiveType.Cube);
            curb.name = i < 0 ? "CurbLeft" : "CurbRight";
            curb.transform.SetParent(root.transform);
            curb.transform.localPosition = new Vector3(i * 4.85f, 0.3f, 15f);
            curb.transform.localScale = new Vector3(0.45f, 0.6f, 30f);
            curb.GetComponent<Renderer>().sharedMaterial = matLane;
        }

        // Urban buildings on both sides
        for (int side = -1; side <= 1; side += 2)
        {
            for (int b = 0; b < 3; b++)
            {
                float h = 7f + ((b + pattern) % 3) * 3.5f;
                GameObject bldg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bldg.name = $"Building_{side}_{b}";
                bldg.transform.SetParent(root.transform);
                bldg.transform.localPosition = new Vector3(side * 8.4f, h * 0.5f - 0.5f, 5f + b * 10f);
                bldg.transform.localScale = new Vector3(5f, h, 8.8f);
                bldg.GetComponent<Renderer>().sharedMaterial = matBuilding;
                Object.DestroyImmediate(bldg.GetComponent<Collider>());

                GameObject win = GameObject.CreatePrimitive(PrimitiveType.Cube);
                win.name = $"WindowStrip_{side}_{b}";
                win.transform.SetParent(root.transform);
                win.transform.localPosition = new Vector3(side * 5.85f, 3.2f, 5f + b * 10f);
                win.transform.localScale = new Vector3(0.08f, 0.5f, 6.5f);
                win.GetComponent<Renderer>().sharedMaterial = matWindow;
                Object.DestroyImmediate(win.GetComponent<Collider>());
            }
        }

        // Obstacles, coins & power-ups
        switch (pattern)
        {
            case 0:
                SpawnCoinRow(root.transform, coinPrefab, 0f, 10f, 5, 2.2f);
                break;
            case 1:
                SpawnPrefabAt(lowBarrierPrefab, root.transform, -LaneDistance, 0f, 10f);
                SpawnPrefabAt(lowBarrierPrefab, root.transform, 0f, 0f, 20f);
                SpawnPrefabAt(lowBarrierPrefab, root.transform, LaneDistance, 0f, 20f);
                SpawnCoinRow(root.transform, coinPrefab, LaneDistance, 6f, 4, 2f);
                SpawnCoinRow(root.transform, coinPrefab, -LaneDistance, 16f, 4, 2f);
                SpawnPrefabAt(magnetPrefab, root.transform, 0f, 1.1f, 12f);
                break;
            case 2:
                SpawnPrefabAt(highBarrierPrefab, root.transform, 0f, 0f, 10f);
                SpawnPrefabAt(highBarrierPrefab, root.transform, -LaneDistance, 0f, 20f);
                SpawnPrefabAt(highBarrierPrefab, root.transform, LaneDistance, 0f, 20f);
                SpawnCoinRow(root.transform, coinPrefab, 0f, 7f, 4, 2f);
                SpawnCoinRow(root.transform, coinPrefab, -LaneDistance, 17f, 4, 2f);
                SpawnPrefabAt(shieldPuPrefab, root.transform, LaneDistance, 1.1f, 10f);
                break;
            case 3:
                SpawnPrefabAt(trainPrefab, root.transform, -LaneDistance, 0f, 12f);
                SpawnPrefabAt(trainPrefab, root.transform, LaneDistance, 0f, 18f);
                SpawnCoinRow(root.transform, coinPrefab, 0f, 8f, 6, 2.2f);
                break;
            case 4:
                SpawnPrefabAt(trainPrefab, root.transform, 0f, 0f, 10f);
                SpawnPrefabAt(lowBarrierPrefab, root.transform, -LaneDistance, 0f, 12f);
                SpawnPrefabAt(highBarrierPrefab, root.transform, LaneDistance, 0f, 22f);
                SpawnCoinRow(root.transform, coinPrefab, LaneDistance, 8f, 5, 2f);
                SpawnCoinRow(root.transform, coinPrefab, -LaneDistance, 18f, 4, 2f);
                SpawnPrefabAt(multPuPrefab, root.transform, -LaneDistance, 1.1f, 25f);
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
            SpawnPrefabAt(coinPrefab, parent, x, 0.95f, startZ + i * spacing);
    }

    private static void BuildMainScene(
        Material matJacket,
        Material matSkin,
        Material matPants,
        Material matCap,
        Material matShield,
        TrackTile[] tilePrefabs)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Fog & Atmosphere
        Color skyColor = new Color(0.08f, 0.12f, 0.22f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = skyColor;
        RenderSettings.fogStartDistance = 45f;
        RenderSettings.fogEndDistance = 135f;

        // Light
        GameObject lightGo = new GameObject("Directional Light");
        Light light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.35f;
        light.color = new Color(1f, 0.96f, 0.9f);
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Player (Articulated Runner)
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(0f, 0f, 2f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.4f;
        cc.center = new Vector3(0f, 1f, 0f);

        GameObject visual = new GameObject("Visual");
        visual.transform.SetParent(player.transform, false);

        CreateBodyPart(visual.transform, "Torso", PrimitiveType.Cube, new Vector3(0f, 1.15f, 0f), new Vector3(0.55f, 0.68f, 0.32f), matJacket);
        CreateBodyPart(visual.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.72f, 0f), new Vector3(0.42f, 0.42f, 0.42f), matSkin);
        CreateBodyPart(visual.transform, "Cap", PrimitiveType.Cube, new Vector3(0f, 1.9f, 0.05f), new Vector3(0.44f, 0.14f, 0.52f), matCap);

        Transform lArm = CreateLimb(visual.transform, "LeftArm", new Vector3(-0.38f, 1.42f, 0f), new Vector3(0f, -0.25f, 0f), new Vector3(0.18f, 0.55f, 0.18f), matJacket);
        Transform rArm = CreateLimb(visual.transform, "RightArm", new Vector3(0.38f, 1.42f, 0f), new Vector3(0f, -0.25f, 0f), new Vector3(0.18f, 0.55f, 0.18f), matJacket);
        Transform lLeg = CreateLimb(visual.transform, "LeftLeg", new Vector3(-0.15f, 0.8f, 0f), new Vector3(0f, -0.38f, 0f), new Vector3(0.22f, 0.75f, 0.22f), matPants);
        Transform rLeg = CreateLimb(visual.transform, "RightLeg", new Vector3(0.15f, 0.8f, 0f), new Vector3(0f, -0.38f, 0f), new Vector3(0.22f, 0.75f, 0.22f), matPants);

        GameObject shieldAura = CreateBodyPart(visual.transform, "ShieldAura", PrimitiveType.Sphere, new Vector3(0f, 1.05f, 0f), new Vector3(1.55f, 2.25f, 1.55f), matShield);
        shieldAura.SetActive(false);

        PlayerAnimator pAnim = player.AddComponent<PlayerAnimator>();
        SerializedObject animSo = new SerializedObject(pAnim);
        animSo.FindProperty("leftArm").objectReferenceValue = lArm;
        animSo.FindProperty("rightArm").objectReferenceValue = rArm;
        animSo.FindProperty("leftLeg").objectReferenceValue = lLeg;
        animSo.FindProperty("rightLeg").objectReferenceValue = rLeg;
        animSo.FindProperty("shieldVisual").objectReferenceValue = shieldAura;
        animSo.ApplyModifiedPropertiesWithoutUndo();

        PlayerController playerCtrl = player.AddComponent<PlayerController>();
        SerializedObject playerSo = new SerializedObject(playerCtrl);
        playerSo.FindProperty("visualRoot").objectReferenceValue = visual.transform;
        playerSo.FindProperty("playerAnimator").objectReferenceValue = pAnim;
        playerSo.ApplyModifiedPropertiesWithoutUndo();

        // Main Camera
        GameObject camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0f, 5.2f, -5.8f);
        camGo.transform.LookAt(new Vector3(0f, 1.2f, 8f));
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = skyColor;
        camGo.AddComponent<AudioListener>();
        CameraFollow camFollow = camGo.AddComponent<CameraFollow>();
        SerializedObject camSo = new SerializedObject(camFollow);
        camSo.FindProperty("target").objectReferenceValue = player.transform;
        camSo.ApplyModifiedPropertiesWithoutUndo();

        // AudioManager
        GameObject audioGo = new GameObject("AudioManager");
        audioGo.AddComponent<AudioManager>();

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

        // Modern UI Canvas (1080x1920 Portrait)
        GameObject canvasGo = new GameObject("Canvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // --- HUD PANEL ---
        GameObject hudPanel = CreateFullscreenPanel(canvasGo.transform, "HUDPanel", new Color(0f, 0f, 0f, 0f));

        GameObject distCard = CreateCard(hudPanel.transform, "DistanceCard", new Vector2(0f, 1f), new Vector2(30f, -45f), new Vector2(320f, 110f), new Color(0.06f, 0.09f, 0.16f, 0.8f));
        Text distanceText = CreateText(distCard.transform, "DistanceText", "0 m", font, 52, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        GameObject multBadge = CreateCard(hudPanel.transform, "MultiplierBadge", new Vector2(0f, 1f), new Vector2(365f, -60f), new Vector2(110f, 75f), new Color(0.18f, 0.78f, 0.35f, 0.95f));
        CreateText(multBadge.transform, "MultText", "x2", font, 42, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        multBadge.SetActive(false);

        GameObject coinsCard = CreateCard(hudPanel.transform, "CoinsCard", new Vector2(1f, 1f), new Vector2(-160f, -45f), new Vector2(260f, 110f), new Color(0.06f, 0.09f, 0.16f, 0.8f));
        Text coinsText = CreateText(coinsCard.transform, "CoinsText", "0", font, 52, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        coinsText.color = new Color(1f, 0.85f, 0.15f);

        Button pauseBtn = CreateAnchoredButton(hudPanel.transform, "PauseButton", "II", font, new Color(0.15f, 0.2f, 0.32f, 0.9f),
            new Vector2(1f, 1f), new Vector2(-30f, -45f), new Vector2(110f, 110f), 44);

        // PowerUp Bar (Top-Center)
        GameObject powerUpRoot = CreateCard(hudPanel.transform, "PowerUpBar", new Vector2(0.5f, 1f), new Vector2(0f, -180f), new Vector2(520f, 74f), new Color(0.06f, 0.09f, 0.16f, 0.85f));
        GameObject fillGo = new GameObject("Fill");
        fillGo.transform.SetParent(powerUpRoot.transform, false);
        RectTransform fillRt = fillGo.AddComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = new Vector2(6f, 6f);
        fillRt.offsetMax = new Vector2(-6f, -6f);
        Image powerUpFill = fillGo.AddComponent<Image>();
        powerUpFill.type = Image.Type.Filled;
        powerUpFill.fillMethod = Image.FillMethod.Horizontal;
        powerUpFill.color = Color.cyan;
        Text powerUpLabel = CreateText(powerUpRoot.transform, "PowerUpLabel", "IMÁN 8.0s", font, 34, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        powerUpRoot.SetActive(false);

        // --- START PANEL ---
        GameObject startPanel = CreateFullscreenPanel(canvasGo.transform, "StartPanel", new Color(0.04f, 0.07f, 0.14f, 0.78f));
        GameObject startCard = CreateCard(startPanel.transform, "StartCard", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(880f, 980f), new Color(0.08f, 0.12f, 0.22f, 0.96f));

        CreateText(startCard.transform, "TitleText", "METRO RUNNER 3D", font, 72, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 330f), new Vector2(820f, 120f));
        Text versionText = CreateText(startCard.transform, "VersionText", "v1.1.2  •  EDICIÓN MÓVIL", font, 32, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 240f), new Vector2(600f, 60f));
        versionText.color = new Color(0.35f, 0.85f, 1f);

        GameObject statsBox = CreateCard(startCard.transform, "StatsBox", new Vector2(0.5f, 0.5f), new Vector2(0f, 100f), new Vector2(740f, 110f), new Color(0.12f, 0.17f, 0.28f, 1f));
        Text startStatsText = CreateText(statsBox.transform, "StartStatsText", "Récord: 0 m   |   Monedas: 0", font, 36, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        startStatsText.color = new Color(1f, 0.88f, 0.35f);

        CreateText(startCard.transform, "ControlsHint", "PC: WASD / Flechas / Espacio\nMóvil: Desliza (Swipe) + Power-Ups", font, 32, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -35f), new Vector2(780f, 110f));

        Button playBtn = CreateAnchoredButton(startCard.transform, "PlayButton", "JUGAR", font, new Color(0.16f, 0.74f, 0.38f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -195f), new Vector2(540f, 130f), 54);
        Button startSettingsBtn = CreateAnchoredButton(startCard.transform, "SettingsButton", "AJUSTES", font, new Color(0.22f, 0.3f, 0.45f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -345f), new Vector2(440f, 100f), 40);

        // --- PAUSE PANEL ---
        GameObject pausePanel = CreateFullscreenPanel(canvasGo.transform, "PausePanel", new Color(0.03f, 0.05f, 0.1f, 0.82f));
        GameObject pauseCard = CreateCard(pausePanel.transform, "PauseCard", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(780f, 760f), new Color(0.08f, 0.12f, 0.22f, 0.98f));
        CreateText(pauseCard.transform, "PauseTitle", "PAUSA", font, 70, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 240f), new Vector2(600f, 110f));
        Button resumeBtn = CreateAnchoredButton(pauseCard.transform, "ResumeButton", "Reanudar", font, new Color(0.16f, 0.74f, 0.38f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, 60f), new Vector2(500f, 115f), 46);
        Button pauseSettingsBtn = CreateAnchoredButton(pauseCard.transform, "PauseSettingsButton", "Ajustes", font, new Color(0.22f, 0.32f, 0.48f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -85f), new Vector2(500f, 105f), 42);
        Button pauseRestartBtn = CreateAnchoredButton(pauseCard.transform, "PauseRestartButton", "Reiniciar", font, new Color(0.78f, 0.28f, 0.28f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -225f), new Vector2(500f, 105f), 42);
        pausePanel.SetActive(false);

        // --- SETTINGS PANEL ---
        GameObject settingsPanel = CreateFullscreenPanel(canvasGo.transform, "SettingsPanel", new Color(0.03f, 0.05f, 0.1f, 0.85f));
        GameObject settingsCard = CreateCard(settingsPanel.transform, "SettingsCard", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(840f, 860f), new Color(0.08f, 0.12f, 0.22f, 0.98f));
        CreateText(settingsCard.transform, "SettingsTitle", "AJUSTES", font, 66, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 310f), new Vector2(700f, 100f));

        Button soundToggleBtn = CreateAnchoredButton(settingsCard.transform, "SoundButton", "Sonido: ACTIVADO", font, new Color(0.2f, 0.45f, 0.72f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, 155f), new Vector2(620f, 105f), 40);
        Text soundButtonText = soundToggleBtn.GetComponentInChildren<Text>();

        Text sensLabel = CreateText(settingsCard.transform, "SensitivityLabel", "Sensibilidad Swipe: Normal (50 px)", font, 36, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(740f, 70f));
        Slider sensSlider = CreateSlider(settingsCard.transform, "SensitivitySlider", new Vector2(0f, -45f), new Vector2(620f, 55f), 25f, 95f, 50f);

        Button resetRecordBtn = CreateAnchoredButton(settingsCard.transform, "ResetRecordButton", "Reiniciar Récord", font, new Color(0.65f, 0.25f, 0.25f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -170f), new Vector2(480f, 95f), 36);
        Button closeSettingsBtn = CreateAnchoredButton(settingsCard.transform, "CloseSettingsButton", "Volver", font, new Color(0.16f, 0.74f, 0.38f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -305f), new Vector2(480f, 110f), 44);
        settingsPanel.SetActive(false);

        // --- GAME OVER PANEL ---
        GameObject gameOverPanel = CreateFullscreenPanel(canvasGo.transform, "GameOverPanel", new Color(0.1f, 0.02f, 0.04f, 0.85f));
        GameObject goCard = CreateCard(gameOverPanel.transform, "GameOverCard", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(840f, 840f), new Color(0.12f, 0.07f, 0.11f, 0.98f));

        Text goTitle = CreateText(goCard.transform, "GameOverTitle", "GAME OVER", font, 76, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 270f), new Vector2(760f, 110f));
        goTitle.color = new Color(1f, 0.35f, 0.35f);

        GameObject newRecordBadge = CreateCard(goCard.transform, "NewRecordBadge", new Vector2(0.5f, 0.5f), new Vector2(0f, 165f), new Vector2(460f, 70f), new Color(0.95f, 0.72f, 0.1f));
        CreateText(newRecordBadge.transform, "RecordText", "¡NUEVO RÉCORD!", font, 36, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        newRecordBadge.SetActive(false);

        Text finalScoreText = CreateText(goCard.transform, "FinalScoreText", "Distancia: 0 m\nMonedas: 0\nMejor Récord: 0 m", font, 44, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 5f), new Vector2(760f, 210f));
        Button retryBtn = CreateAnchoredButton(goCard.transform, "RetryButton", "Reintentar", font, new Color(0.2f, 0.55f, 0.95f),
            new Vector2(0.5f, 0.5f), new Vector2(0f, -220f), new Vector2(520f, 125f), 50);
        gameOverPanel.SetActive(false);

        // --- GameManager ---
        GameObject gmGo = new GameObject("GameManager");
        GameManager gm = gmGo.AddComponent<GameManager>();
        SerializedObject gmSo = new SerializedObject(gm);
        gmSo.FindProperty("playerTransform").objectReferenceValue = player.transform;
        gmSo.FindProperty("playerController").objectReferenceValue = playerCtrl;
        gmSo.FindProperty("startPanel").objectReferenceValue = startPanel;
        gmSo.FindProperty("hudPanel").objectReferenceValue = hudPanel;
        gmSo.FindProperty("pausePanel").objectReferenceValue = pausePanel;
        gmSo.FindProperty("settingsPanel").objectReferenceValue = settingsPanel;
        gmSo.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
        gmSo.FindProperty("startStatsText").objectReferenceValue = startStatsText;
        gmSo.FindProperty("distanceText").objectReferenceValue = distanceText;
        gmSo.FindProperty("coinsText").objectReferenceValue = coinsText;
        gmSo.FindProperty("multiplierBadge").objectReferenceValue = multBadge;
        gmSo.FindProperty("powerUpBarRoot").objectReferenceValue = powerUpRoot;
        gmSo.FindProperty("powerUpLabel").objectReferenceValue = powerUpLabel;
        gmSo.FindProperty("powerUpFill").objectReferenceValue = powerUpFill;
        gmSo.FindProperty("newRecordBadge").objectReferenceValue = newRecordBadge;
        gmSo.FindProperty("finalScoreText").objectReferenceValue = finalScoreText;
        gmSo.FindProperty("soundButtonText").objectReferenceValue = soundButtonText;
        gmSo.FindProperty("sensitivitySlider").objectReferenceValue = sensSlider;
        gmSo.FindProperty("sensitivityValueText").objectReferenceValue = sensLabel;
        gmSo.ApplyModifiedPropertiesWithoutUndo();

        // Persistent Listeners
        UnityEventTools.AddPersistentListener(playBtn.onClick, gm.StartGame);
        UnityEventTools.AddBoolPersistentListener(startSettingsBtn.onClick, gm.OpenSettings, false);
        UnityEventTools.AddPersistentListener(pauseBtn.onClick, gm.PauseGame);
        UnityEventTools.AddPersistentListener(resumeBtn.onClick, gm.ResumeGame);
        UnityEventTools.AddBoolPersistentListener(pauseSettingsBtn.onClick, gm.OpenSettings, true);
        UnityEventTools.AddPersistentListener(pauseRestartBtn.onClick, gm.RestartGame);
        UnityEventTools.AddPersistentListener(soundToggleBtn.onClick, gm.ToggleSound);
        UnityEventTools.AddPersistentListener(sensSlider.onValueChanged, gm.OnSensitivityChanged);
        UnityEventTools.AddPersistentListener(resetRecordBtn.onClick, gm.ResetHighScore);
        UnityEventTools.AddPersistentListener(closeSettingsBtn.onClick, gm.CloseSettings);
        UnityEventTools.AddPersistentListener(retryBtn.onClick, gm.RestartGame);

        string scenePath = "Assets/Scenes/MainScene.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(scenePath, true) };
    }

    private static GameObject CreateBodyPart(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = pos;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(part.GetComponent<Collider>());
        return part;
    }

    private static Transform CreateLimb(Transform parent, string name, Vector3 pivotPos, Vector3 meshOffset, Vector3 meshScale, Material mat)
    {
        GameObject pivot = new GameObject(name + "Pivot");
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = pivotPos;
        CreateBodyPart(pivot.transform, name, PrimitiveType.Cube, meshOffset, meshScale, mat);
        return pivot.transform;
    }

    private static GameObject CreateFullscreenPanel(Transform parent, string name, Color bgColor)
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

    private static GameObject CreateCard(Transform parent, string name, Vector2 anchor, Vector2 anchoredPos, Vector2 size, Color bgColor)
    {
        GameObject card = new GameObject(name);
        card.transform.SetParent(parent, false);
        RectTransform rt = card.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;
        Image img = card.AddComponent<Image>();
        img.color = bgColor;
        Outline outline = card.AddComponent<Outline>();
        outline.effectColor = new Color(1f, 1f, 1f, 0.14f);
        outline.effectDistance = new Vector2(3f, -3f);
        return card;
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
        if (anchorMin == anchorMax)
        {
            rt.pivot = anchorMin;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
        }
        else
        {
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        Text txt = go.AddComponent<Text>();
        txt.text = content;
        txt.font = font;
        txt.fontSize = fontSize;
        txt.alignment = alignment;
        txt.color = Color.white;
        txt.raycastTarget = false;
        return txt;
    }

    private static Button CreateAnchoredButton(
        Transform parent,
        string name,
        string label,
        Font font,
        Color bgColor,
        Vector2 anchor,
        Vector2 anchoredPos,
        Vector2 size,
        int fontSize)
    {
        GameObject btnGo = new GameObject(name);
        btnGo.transform.SetParent(parent, false);
        RectTransform rt = btnGo.AddComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        Image img = btnGo.AddComponent<Image>();
        img.color = bgColor;
        Outline outline = btnGo.AddComponent<Outline>();
        outline.effectColor = new Color(1f, 1f, 1f, 0.2f);
        outline.effectDistance = new Vector2(2f, -2f);

        Button btn = btnGo.AddComponent<Button>();

        CreateText(btnGo.transform, "Text", label, font, fontSize, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        return btn;
    }

    private static Slider CreateSlider(Transform parent, string name, Vector2 anchoredPos, Vector2 size, float minVal, float maxVal, float defaultVal)
    {
        GameObject sliderGo = new GameObject(name);
        sliderGo.transform.SetParent(parent, false);
        RectTransform rt = sliderGo.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos;
        rt.sizeDelta = size;

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(sliderGo.transform, false);
        RectTransform bgRt = bg.AddComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0f, 0.25f);
        bgRt.anchorMax = new Vector2(1f, 0.75f);
        bgRt.offsetMin = Vector2.zero;
        bgRt.offsetMax = Vector2.zero;
        bg.AddComponent<Image>().color = new Color(0.18f, 0.24f, 0.36f);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform faRt = fillArea.AddComponent<RectTransform>();
        faRt.anchorMin = new Vector2(0f, 0.25f);
        faRt.anchorMax = new Vector2(1f, 0.75f);
        faRt.offsetMin = Vector2.zero;
        faRt.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRt = fill.AddComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero;
        fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero;
        fillRt.offsetMax = Vector2.zero;
        fill.AddComponent<Image>().color = new Color(0.2f, 0.75f, 1f);

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderGo.transform, false);
        RectTransform haRt = handleArea.AddComponent<RectTransform>();
        haRt.anchorMin = Vector2.zero;
        haRt.anchorMax = Vector2.one;
        haRt.offsetMin = Vector2.zero;
        haRt.offsetMax = Vector2.zero;

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform hRt = handle.AddComponent<RectTransform>();
        hRt.sizeDelta = new Vector2(44f, 55f);
        handle.AddComponent<Image>().color = Color.white;

        Slider slider = sliderGo.AddComponent<Slider>();
        slider.minValue = minVal;
        slider.maxValue = maxVal;
        slider.value = defaultVal;
        slider.fillRect = fillRt;
        slider.handleRect = hRt;
        slider.targetGraphic = handle.GetComponent<Image>();

        return slider;
    }
}
