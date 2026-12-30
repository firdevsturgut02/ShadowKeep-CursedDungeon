// Konum: Assets/Editor/ShadowKeepBuilder.cs
//
// Hocam, bu bir EDİTÖR aracı; oyunun içine (build'e) girmiyor. Sahneleri elle
// kurarken layer, referans ve UI ayarlarında hata yapmamak için materyalleri,
// ScriptableObject'leri, prefab'ları ve iki sahneyi kodla kuruyorum.
// Menü: Tools > Shadow Keep > Build Project

using System.IO;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ShadowKeepBuilder
{
    private const string Data = "Assets/GameData/";
    private const string Mats = "Assets/Materials/";
    private const string Prefabs = "Assets/Prefabs/";
    private const string MenuPath = "Assets/Scenes/MainMenuScene.unity";
    private const string GamePath = "Assets/Scenes/GameScene.unity";

    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 TopRight = new Vector2(1f, 1f);
    private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    [MenuItem("Tools/Shadow Keep/Build Project")]
    private static void Build()
    {
        if (Resources.Load<TMP_Settings>("TMP Settings") == null)
        {
            EditorUtility.DisplayDialog("Shadow Keep",
                "First run: Window > TextMeshPro > Import TMP Essential Resources", "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Shadow Keep",
                "This overwrites MainMenuScene, GameScene and the generated assets.\n" +
                "Did you copy your project folder as a backup?", "Yes, build", "Cancel"))
            return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        foreach (string folder in new[] { Data, Mats, Prefabs, "Assets/Scenes/" })
            Directory.CreateDirectory(folder);
        AssetDatabase.Refresh();

        SetupLayers();
        CreateAssets();
        BuildGameScene();
        BuildMenuScene();

        // Sahne sırası: 0 = menü, 1 = oyun.
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuPath, true),
            new EditorBuildSettingsScene(GamePath, true)
        };
        AssetDatabase.SaveAssets();

        EditorUtility.DisplayDialog("Shadow Keep", "Done. Press Play in MainMenuScene.", "OK");
    }

    // ---------------- Layer'lar ----------------

    private static void SetupLayers()
    {
        SerializedObject tags = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tags.FindProperty("layers");

        foreach (string layer in new[] { "Player", "Enemy", "Obstacle", "Interactable", "Pickup" })
        {
            if (LayerMask.NameToLayer(layer) >= 0) continue;

            for (int i = 8; i < layers.arraySize; i++)
            {
                SerializedProperty slot = layers.GetArrayElementAtIndex(i);
                if (!string.IsNullOrEmpty(slot.stringValue)) continue;

                slot.stringValue = layer;
                tags.ApplyModifiedProperties();
                break;
            }
        }
    }

    private static int Mask(params string[] names) => LayerMask.GetMask(names);

    // ---------------- Materyal, veri ve prefab ----------------

    private static void CreateAssets()
    {
        MakeMaterial("Stone", "#6B6B73");
        MakeMaterial("Floor", "#34343C");
        MakeMaterial("Knight", "#B02A2A");
        MakeMaterial("Archer", "#2E8B57");
        MakeMaterial("Warlock", "#7A3DB8");
        MakeMaterial("Player", "#C9CED6");
        MakeMaterial("Steel", "#E8EEF5");
        MakeMaterial("Gold", "#E8B84A");
        MakeMaterial("SoulStone", "#35D6E8");
        MakeMaterial("Seal", "#FF3030");
        MakeMaterial("Portal", "#4060FF");

        BulletPrefab<Bullet>("PlayerOrb", PrimitiveType.Sphere, Vector3.one * 0.35f, "SoulStone", Mask("Obstacle", "Enemy"));
        BulletPrefab<Bullet>("EnemyArrow", PrimitiveType.Cube, new Vector3(0.15f, 0.15f, 0.8f), "Archer", Mask("Obstacle", "Player"));
        BulletPrefab<FrostBolt>("FrostBolt", PrimitiveType.Sphere, Vector3.one * 0.45f, "Warlock", Mask("Obstacle", "Player"));

        Weapon("PlayerWeapon", "PlayerOrb", 25f, 4f, 20f, 1.5f);
        Weapon("ArrowWeapon", "EnemyArrow", 8f, 2f, 18f, 1.5f);
        Weapon("FrostWeapon", "FrostBolt", 8f, 1f, 12f, 2f);

        //                     can  puan devriye kovalama bekle ara bölge görüş açı menzil bekleme
        Enemy("ArcherData", "Archer", 75, 150, 2.5f, 4f, 1f, 3f, 14f, 14f, 90f, 11f, 1.2f);
        Enemy("WarlockData", "Warlock", 75, 200, 2f, 3.5f, 1.5f, 3f, 14f, 12f, 90f, 9f, 2f);
        Enemy("KnightData", "Knight", 150, 300, 1.8f, 3.5f, 1.5f, 4f, 12f, 10f, 110f, 2.2f, 1.4f);

        Collectible("GoldOrb", PrimitiveType.Sphere, 0.5f, "Gold", 10, false);
        Collectible("SoulStone", PrimitiveType.Cube, 0.9f, "SoulStone", 100, true);
        AssetDatabase.SaveAssets();
    }

    private static void MakeMaterial(string name, string hex)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material material = new Material(shader);
        ColorUtility.TryParseHtmlString(hex, out Color color);
        material.color = color;
        AssetDatabase.CreateAsset(material, Mats + name + ".mat");
    }

    private static Material Mat(string name) =>
        AssetDatabase.LoadAssetAtPath<Material>(Mats + name + ".mat");

    private static void BulletPrefab<T>(string name, PrimitiveType shape, Vector3 scale,
        string material, int hitMask) where T : Bullet
    {
        GameObject go = Primitive(name, shape, Vector3.zero, scale, material, null);
        Object.DestroyImmediate(go.GetComponent<Collider>());

        SerializedObject so = new SerializedObject(go.AddComponent<T>());
        so.FindProperty("hitMask").intValue = hitMask;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(go, Prefabs + name + ".prefab");
        Object.DestroyImmediate(go);
    }

    private static void Weapon(string name, string bullet, float damage, float fireRate,
        float speed, float lifetime)
    {
        WeaponDataSO asset = ScriptableObject.CreateInstance<WeaponDataSO>();
        SerializedObject so = new SerializedObject(asset);
        so.FindProperty("weaponName").stringValue = name;
        so.FindProperty("damage").floatValue = damage;
        so.FindProperty("fireRate").floatValue = fireRate;
        so.FindProperty("bulletPrefab").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + bullet + ".prefab");
        so.FindProperty("bulletSpeed").floatValue = speed;
        so.FindProperty("bulletLifetime").floatValue = lifetime;
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.CreateAsset(asset, Data + name + ".asset");
    }

    private static void Enemy(string file, string name, float health, int score, float patrol,
        float chase, float wait, float search, float leash, float view, float angle,
        float range, float cooldown)
    {
        EnemyDataSO asset = ScriptableObject.CreateInstance<EnemyDataSO>();
        SerializedObject so = new SerializedObject(asset);
        so.FindProperty("enemyName").stringValue = name;
        so.FindProperty("maxHealth").floatValue = health;
        so.FindProperty("scoreValue").intValue = score;
        so.FindProperty("patrolSpeed").floatValue = patrol;
        so.FindProperty("chaseSpeed").floatValue = chase;
        so.FindProperty("waypointWaitTime").floatValue = wait;
        so.FindProperty("searchDuration").floatValue = search;
        so.FindProperty("leashRadius").floatValue = leash;
        so.FindProperty("viewRadius").floatValue = view;
        so.FindProperty("viewAngle").floatValue = angle;
        so.FindProperty("targetMask").intValue = Mask("Player");
        so.FindProperty("obstacleMask").intValue = Mask("Obstacle");
        so.FindProperty("attackRange").floatValue = range;
        so.FindProperty("attackCooldown").floatValue = cooldown;
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.CreateAsset(asset, Data + file + ".asset");
    }

    private static void Collectible(string name, PrimitiveType shape, float size,
        string material, int score, bool isSoulStone)
    {
        GameObject go = Primitive(name, shape, Vector3.zero, Vector3.one * size, material, "Pickup");
        go.GetComponent<Collider>().isTrigger = true;
        if (isSoulStone) go.transform.rotation = Quaternion.Euler(45f, 0f, 45f);

        SerializedObject so = new SerializedObject(go.AddComponent<CollectibleItem>());
        so.FindProperty("scoreValue").intValue = score;
        so.FindProperty("isSoulStone").boolValue = isSoulStone;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(go, Prefabs + name + ".prefab");
        Object.DestroyImmediate(go);
    }

    // ---------------- Yardımcılar ----------------

    private static GameObject Primitive(string name, PrimitiveType shape, Vector3 position,
        Vector3 scale, string material, string layer, Transform parent = null)
    {
        GameObject go = GameObject.CreatePrimitive(shape);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().sharedMaterial = Mat(material);
        if (layer != null) go.layer = LayerMask.NameToLayer(layer);
        return go;
    }

    // Sadece görsel parça (miğfer, kılıç, yay): collider'ı siliyorum.
    private static void Decor(Transform parent, string name, PrimitiveType shape,
        Vector3 position, Vector3 scale, string material)
    {
        GameObject go = Primitive(name, shape, position, scale, material, null, parent);
        Object.DestroyImmediate(go.GetComponent<Collider>());
    }

    private static Transform Empty(string name, Transform parent, Vector3 position)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        return go.transform;
    }

    private static void Assign(Component component, string field, Object value)
    {
        SerializedObject so = new SerializedObject(component);
        so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

    // ---------------- Oyun sahnesi ----------------

    private static void BuildGameScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Transform managers = Empty("--- MANAGERS ---", null, Vector3.zero);
        Transform environment = Empty("--- ENVIRONMENT ---", null, Vector3.zero);
        Transform entities = Empty("--- ENTITIES ---", null, Vector3.zero);
        Transform cameras = Empty("--- CAMERAS ---", null, Vector3.zero);
        Transform ui = Empty("--- UI ---", null, Vector3.zero);

        Light light = new GameObject("Sun").AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.1f;
        light.shadows = LightShadows.Soft;
        light.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
        light.transform.SetParent(environment);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.45f, 0.45f, 0.52f);

        Primitive("Floor", PrimitiveType.Plane, Vector3.zero, new Vector3(4f, 1f, 5f), "Floor", null, environment);

        Wall(environment, "Wall_West", -20.5f, 1.5f, 0f, 1f, 3f, 50f);
        Wall(environment, "Wall_East", 20.5f, 1.5f, 0f, 1f, 3f, 50f);
        Wall(environment, "Wall_South", 0f, 1.5f, -25.5f, 42f, 3f, 1f);
        Wall(environment, "Wall_North", 0f, 1.5f, 25.5f, 42f, 3f, 1f);
        Wall(environment, "GateWall_Left", -11f, 1.5f, 18f, 18f, 3f, 1f);
        Wall(environment, "GateWall_Right", 11f, 1.5f, 18f, 18f, 3f, 1f);
        // Kemerin üst taşı kameradan oyuncuyu kapattığı için sadece iki sütun var.
        Wall(environment, "Arch_PillarL", -2.5f, 2f, 18f, 1f, 4f, 1.4f);
        Wall(environment, "Arch_PillarR", 2.5f, 2f, 18f, 1f, 4f, 1.4f);
        Wall(environment, "Cover_Center", 0f, 1f, 0f, 3f, 2f, 3f);
        Wall(environment, "Cover_SW", -6f, 1f, -6f, 2f, 2f, 5f);
        Wall(environment, "Cover_SE", 6f, 1f, -6f, 2f, 2f, 5f);
        Wall(environment, "Cover_NW", -6f, 1f, 6f, 3f, 2f, 1.5f);
        Wall(environment, "Cover_NE", 6f, 1f, 6f, 3f, 2f, 1.5f);

        // NavMesh'i bariyer ve karakterler eklenmeden ÖNCE Bake ediyorum;
        // böylece kapı açılınca altındaki yol hazır oluyor.
        NavMeshSurface surface = Empty("NavMesh", environment, Vector3.zero).gameObject.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.All;
        surface.layerMask = Mask("Default", "Obstacle");
        surface.BuildNavMesh();
        AssetDatabase.CreateAsset(surface.navMeshData, Data + "GameNavMesh.asset");

        GameObject barrier = Primitive("LaserBarrier", PrimitiveType.Cube, new Vector3(0f, 1.5f, 18f),
            new Vector3(4f, 3f, 0.3f), "Seal", "Obstacle", environment);
        NavMeshObstacle obstacle = barrier.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.size = Vector3.one;
        obstacle.carving = true;

        GameObject terminal = Primitive("DoorTerminal", PrimitiveType.Cube, new Vector3(3.5f, 0.75f, 16.5f),
            new Vector3(1f, 1.5f, 1f), "Gold", "Interactable", environment);
        Assign(terminal.AddComponent<LaserDoor>(), "laserBarrier", barrier);

        GameObject portal = Primitive("ExitPortal", PrimitiveType.Cylinder, new Vector3(0f, 0.1f, 22f),
            new Vector3(3f, 0.1f, 3f), "Portal", "Pickup", environment);
        Object.DestroyImmediate(portal.GetComponent<Collider>());
        BoxCollider portalTrigger = portal.AddComponent<BoxCollider>();
        portalTrigger.isTrigger = true;
        portalTrigger.size = new Vector3(1f, 20f, 1f);
        portal.AddComponent<ExitPortal>();

        float[,] orbs = { { 0, -15 }, { 0, -9 }, { -6, -12 }, { 6, -12 }, { -12, 1 }, { 12, 1 }, { -4, 3 }, { 4, 3 } };
        for (int i = 0; i < orbs.GetLength(0); i++)
            Place("GoldOrb", entities, new Vector3(orbs[i, 0], 0.7f, orbs[i, 1]));

        Place("SoulStone", entities, new Vector3(-15f, 1f, 2f));
        Place("SoulStone", entities, new Vector3(15f, 1f, 2f));
        Place("SoulStone", entities, new Vector3(0f, 1f, 13f));

        Transform player = BuildPlayer(entities);

        BuildArcher(entities, environment);
        BuildWarlock(entities, environment);
        BuildKnight(entities, environment);

        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.gameObject.tag = "MainCamera";
        camera.gameObject.AddComponent<AudioListener>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.05f, 0.05f, 0.09f);
        camera.transform.SetParent(cameras);
        camera.transform.SetPositionAndRotation(new Vector3(0f, 15f, -28f), Quaternion.Euler(62f, 0f, 0f));
        Assign(camera.gameObject.AddComponent<CameraFollow>(), "target", player);

        BuildGameUI(ui, managers);
        EditorSceneManager.SaveScene(scene, GamePath);
    }

    private static void Wall(Transform parent, string name, float x, float y, float z,
        float width, float height, float depth)
    {
        Primitive(name, PrimitiveType.Cube, new Vector3(x, y, z),
            new Vector3(width, height, depth), "Stone", "Obstacle", parent);
    }

    private static void Place(string prefab, Transform parent, Vector3 position)
    {
        GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(Load<GameObject>(Prefabs + prefab + ".prefab"));
        go.transform.SetParent(parent);
        go.transform.position = position;
    }

    private static Transform BuildPlayer(Transform parent)
    {
        GameObject player = Primitive("Player", PrimitiveType.Capsule, new Vector3(0f, 1f, -20f),
            Vector3.one, "Player", "Player", parent);
        player.tag = "Player";
        Object.DestroyImmediate(player.GetComponent<Collider>());

        Decor(player.transform, "Visor", PrimitiveType.Cube, new Vector3(0f, 0.55f, 0.42f), new Vector3(0.6f, 0.15f, 0.2f), "Gold");
        Decor(player.transform, "Sword", PrimitiveType.Cube, new Vector3(0.62f, 0f, 0.55f), new Vector3(0.12f, 0.12f, 1.2f), "Steel");
        Transform firePoint = Empty("FirePoint", player.transform, new Vector3(0f, 0f, 0.6f));

        PlayerController controller = player.AddComponent<PlayerController>();
        SerializedObject so = new SerializedObject(controller);
        so.FindProperty("interactMask").intValue = Mask("Interactable");
        so.ApplyModifiedPropertiesWithoutUndo();

        player.AddComponent<PlayerHealth>();
        PlayerCombat combat = player.AddComponent<PlayerCombat>();
        Assign(combat, "weaponData", Load<WeaponDataSO>(Data + "PlayerWeapon.asset"));
        Assign(combat, "firePoint", firePoint);
        return player.transform;
    }

    private static void BuildArcher(Transform parent, Transform environment)
    {
        GameObject go = Guard("Archer", parent, new Vector3(-15f, 1f, -5f), Vector3.one);
        Decor(go.transform, "Bow", PrimitiveType.Cube, new Vector3(0f, 0.1f, 0.65f), new Vector3(1.1f, 0.1f, 0.1f), "Gold");

        SetupRanged(go.AddComponent<EmeraldArcher>(), "ArrowWeapon");
        SetupGuard(go, environment, "ArcherData",
            new[] { new Vector3(-15, 0, -5), new Vector3(-9, 0, -5), new Vector3(-9, 0, 8), new Vector3(-15, 0, 8) });
    }

    private static void BuildWarlock(Transform parent, Transform environment)
    {
        GameObject go = Guard("Warlock", parent, new Vector3(15f, 1f, -5f), Vector3.one);
        Decor(go.transform, "Hat", PrimitiveType.Cylinder, new Vector3(0f, 1.05f, 0f), new Vector3(0.8f, 0.25f, 0.8f), "Portal");
        Decor(go.transform, "Staff", PrimitiveType.Cube, new Vector3(0.65f, 0.2f, 0.3f), new Vector3(0.1f, 1.6f, 0.1f), "Gold");

        SetupRanged(go.AddComponent<CobaltWarlock>(), "FrostWeapon");
        SetupGuard(go, environment, "WarlockData",
            new[] { new Vector3(15, 0, -5), new Vector3(9, 0, -5), new Vector3(9, 0, 8), new Vector3(15, 0, 8) });
    }

    private static void BuildKnight(Transform parent, Transform environment)
    {
        GameObject go = Guard("Knight", parent, new Vector3(-6f, 1f, 12f), new Vector3(1.3f, 1f, 1.3f));
        Decor(go.transform, "Shield", PrimitiveType.Cube, new Vector3(-0.55f, 0f, 0.35f), new Vector3(0.15f, 0.9f, 0.7f), "Steel");
        Decor(go.transform, "Axe", PrimitiveType.Cube, new Vector3(0.6f, 0.1f, 0.55f), new Vector3(0.15f, 0.4f, 0.9f), "Steel");

        go.AddComponent<CrimsonKnight>();
        go.GetComponent<NavMeshAgent>().stoppingDistance = 1.4f;
        SetupGuard(go, environment, "KnightData", new[] { new Vector3(-6, 0, 12), new Vector3(6, 0, 12) });
    }

    private static GameObject Guard(string name, Transform parent, Vector3 position, Vector3 scale) =>
        Primitive(name, PrimitiveType.Capsule, position, scale, name, "Enemy", parent);

    private static void SetupRanged(RangedEnemy enemy, string weapon)
    {
        Assign(enemy, "weaponData", Load<WeaponDataSO>(Data + weapon + ".asset"));
        Assign(enemy, "firePoint", Empty("FirePoint", enemy.transform, new Vector3(0f, 0f, 0.6f)));
    }

    private static void SetupGuard(GameObject go, Transform environment, string data, Vector3[] points)
    {
        go.GetComponent<NavMeshAgent>().baseOffset = 1f;
        BaseEnemy enemy = go.GetComponent<BaseEnemy>();
        Assign(enemy, "data", Load<EnemyDataSO>(Data + data + ".asset"));

        SerializedObject so = new SerializedObject(enemy);
        SerializedProperty waypoints = so.FindProperty("waypoints");
        waypoints.arraySize = points.Length;

        for (int i = 0; i < points.Length; i++)
            waypoints.GetArrayElementAtIndex(i).objectReferenceValue =
                Empty(go.name + "_WP" + (i + 1), environment, points[i]);

        so.ApplyModifiedPropertiesWithoutUndo();
    }

    // ---------------- UI ----------------

    private static Transform MakeCanvas(string name, Transform parent, int order, bool clickable)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        go.transform.SetParent(parent, false);

        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = order;

        CanvasScaler scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Tıklanmayan canvas'larda Raycaster yok (optimizasyon).
        if (clickable) go.AddComponent<GraphicRaycaster>();
        return go.transform;
    }

    // Anchor ve pivot aynı noktaya ayarlanıyor; eleman ekran dışına taşmıyor.
    private static void SetRect(GameObject go, Transform parent, Vector2 anchor, float x, float y,
        float width, float height)
    {
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(width, height);
    }

    private static Image Box(string name, Transform parent, Vector2 anchor, float x, float y,
        float width, float height, string hex, bool raycast = false)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        SetRect(go, parent, anchor, x, y, width, height);

        Image image = go.GetComponent<Image>();
        ColorUtility.TryParseHtmlString(hex, out Color color);
        image.color = color;
        image.raycastTarget = raycast;
        return image;
    }

    private static TMP_Text Label(string name, Transform parent, string content, Vector2 anchor,
        float x, float y, float width, float height, float size, string hex,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
        SetRect(go, parent, anchor, x, y, width, height);

        ColorUtility.TryParseHtmlString(hex, out Color color);
        text.text = content;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
        return text;
    }

    private static Button MakeButton(string label, Transform parent, float x, float y, string hex)
    {
        Image image = Box(label + " Button", parent, Center, x, y, 340f, 90f, hex, true);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        TMP_Text text = Label("Label", image.transform, label, Center, 0f, 0f, 340f, 90f, 36f, "#FFFFFF");
        text.fontStyle = FontStyles.Bold;
        return button;
    }

    private static GameObject Panel(string name, Transform parent, string title, string titleColor,
        out TMP_Text result, out Button restart)
    {
        Image panel = Box(name, parent, Center, 0f, 0f, 0f, 0f, "#000000D9", true);
        RectTransform rect = panel.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;

        Label("Title", panel.transform, title, Center, 0f, 190f, 1200f, 130f, 90f, titleColor);
        result = Label("ResultText", panel.transform, "", Center, 0f, 20f, 800f, 150f, 44f, "#FFFFFF");
        restart = MakeButton("PLAY AGAIN", panel.transform, 0f, -160f, "#2E8B57");
        return panel.gameObject;
    }

    private static void EventSystemObject(Transform parent)
    {
        GameObject go = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        go.transform.SetParent(parent);
    }

    private static void BuildGameUI(Transform ui, Transform managers)
    {
        Transform staticCanvas = MakeCanvas("StaticCanvas", ui, 0, false);
        Transform dynamicCanvas = MakeCanvas("DynamicCanvas", ui, 1, false);
        Transform panelCanvas = MakeCanvas("PanelCanvas", ui, 10, true);

        Box("HealthBg", staticCanvas, TopLeft, 40f, -40f, 420f, 40f, "#222222");
        Image health = Box("HealthFill", dynamicCanvas, TopLeft, 44f, -44f, 412f, 32f, "#D63A3A");
        Image interact = Box("InteractFill", dynamicCanvas, BottomCenter, 0f, 130f, 420f, 28f, "#E8B84A");

        TMP_Text score = Label("ScoreText", dynamicCanvas, "Score: 0", TopRight, -40f, -36f, 460f, 56f, 42f, "#FFFFFF", TextAlignmentOptions.Right);
        TMP_Text stones = Label("StoneText", dynamicCanvas, "Soul Stones: 0/3", TopRight, -40f, -96f, 460f, 50f, 34f, "#35D6E8", TextAlignmentOptions.Right);
        TMP_Text objective = Label("ObjectiveText", dynamicCanvas, "Collect 3 Soul Stones", TopCenter, 0f, -110f, 1100f, 56f, 36f, "#E8B84A");

        PlayerHUD hud = dynamicCanvas.gameObject.AddComponent<PlayerHUD>();
        Assign(hud, "healthFill", health);
        Assign(hud, "interactFill", interact);
        Assign(hud, "scoreText", score);
        Assign(hud, "crystalText", stones);
        Assign(hud, "objectiveText", objective);

        GameObject lose = Panel("GameOverPanel", panelCanvas, "YOU HAVE FALLEN", "#FF5050", out TMP_Text loseText, out Button loseButton);
        GameObject win = Panel("WinPanel", panelCanvas, "YOU ESCAPED", "#E8B84A", out TMP_Text winText, out Button winButton);

        GameManager manager = Empty("GameManager", managers, Vector3.zero).gameObject.AddComponent<GameManager>();
        Assign(manager, "gameOverPanel", lose);
        Assign(manager, "winPanel", win);
        Assign(manager, "gameOverScoreText", loseText);
        Assign(manager, "winScoreText", winText);
        Assign(manager, "gameOverRestartButton", loseButton);
        Assign(manager, "winRestartButton", winButton);

        EventSystemObject(ui);
    }

    // ---------------- Ana menü ----------------

    private static void BuildMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Camera camera = new GameObject("Main Camera").AddComponent<Camera>();
        camera.gameObject.tag = "MainCamera";
        camera.gameObject.AddComponent<AudioListener>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.05f, 0.06f, 0.1f);

        Transform canvas = MakeCanvas("MenuCanvas", null, 0, true);
        Box("Background", canvas, Center, 0f, 0f, 4000f, 2400f, "#0E0F1A");
        Transform panel = Box("MainPanel", canvas, Center, 0f, 0f, 1300f, 1000f, "#1A1C2B").transform;

        Label("TitleText", panel, "SHADOW KEEP", Center, 0f, 400f, 1200f, 110f, 96f, "#E8B84A").fontStyle = FontStyles.Bold;
        Label("SubtitleText", panel, "CURSED DUNGEON", Center, 0f, 315f, 1200f, 60f, 44f, "#35D6E8");

        Transform story = Box("StoryCard", panel, Center, 0f, 155f, 1140f, 230f, "#25283A").transform;
        Label("StoryText", story,
            "You were the king's last knight. You wake beneath Shadow Keep,\n" +
            "where three cursed guards watch over the Soul Stones.\n" +
            "Claim all three, break the seal at the altar,\n" +
            "and escape through the northern gate.",
            Center, 0f, 0f, 1100f, 210f, 34f, "#E6E6E6");

        Transform controls = Box("ControlsCard", panel, Center, 0f, -110f, 1140f, 260f, "#25283A").transform;
        Label("ControlsText", controls,
            "WASD / Arrow Keys - Move\nSpace - Cast energy orb\nQ - Dash\n" +
            "E (hold) - Activate the altar\nGold Orbs add score. Soul Stones open the way out.",
            Center, 0f, 0f, 1100f, 240f, 32f, "#E6E6E6");

        TMP_Text highScore = Label("HighScoreText", panel, "High Score: 0", Center, 0f, -295f, 700f, 55f, 40f, "#E8B84A");
        Button start = MakeButton("START", panel, -200f, -400f, "#2E8B57");
        Button quit = MakeButton("QUIT", panel, 200f, -400f, "#A33A3A");

        MainMenuController menu = new GameObject("MenuController").AddComponent<MainMenuController>();
        Assign(menu, "startButton", start);
        Assign(menu, "quitButton", quit);
        Assign(menu, "highScoreText", highScore);

        new GameObject("AudioManager").AddComponent<AudioManager>();
        EventSystemObject(null);
        EditorSceneManager.SaveScene(scene, MenuPath);
    }
}
