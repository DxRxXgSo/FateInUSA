using System.IO;
using UnityEditor.Animations;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RescateV2CriticalActions
{
    private const string ScenePath = "Assets/_FateInUSA/Scenes/Level01_BarrioLogan.unity";
    private const int GroundLayer = 6;
    private const int PlatformsLayer = 7;
    private const int PlayerLayer = 8;
    private const int TriggersLayer = 9;

    [MenuItem("Fate in USA/Rescate V2/Apply P0 Ground and Jump Fix")]
    public static void ApplyGroundAndJumpFix()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Stop Play Mode before applying the P0 ground fix.");
            return;
        }

        ConfigureLayerNames();
        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        GameObject ground = Find(scene, "Ground");
        GameObject platforms = Find(scene, "Platforms");
        GameObject jose = Find(scene, "Jose Morales White");
        GameObject exit = Find(scene, "LevelExit");
        GameObject car = Find(scene, "Car - platform");
        GameObject dumpster = Find(scene, "Dumpster - platform");
        if (ground == null || platforms == null || jose == null || exit == null)
        {
            Debug.LogError("P0 fix stopped: required Ground, Platforms, José, or LevelExit object is missing.");
            return;
        }

        ground.layer = GroundLayer;
        platforms.layer = PlatformsLayer;
        jose.layer = PlayerLayer;
        exit.layer = TriggersLayer;
        if (car != null) car.layer = PlatformsLayer;
        if (dumpster != null) dumpster.layer = PlatformsLayer;

        Transform groundCheck = jose.transform.Find("GroundCheck");
        if (groundCheck != null) groundCheck.gameObject.layer = PlayerLayer;
        JosePlatformController[] controllers = jose.GetComponents<JosePlatformController>();
        if (controllers.Length != 1)
        {
            Debug.LogError("P0 fix stopped: expected exactly one JosePlatformController; found " + controllers.Length + ".");
            return;
        }

        SerializedObject serialized = new SerializedObject(controllers[0]);
        SetReference(serialized, "groundCheck", groundCheck);
        SetInt(serialized, "groundMask", (1 << GroundLayer) | (1 << PlatformsLayer));
        SetFloat(serialized, "groundProbeDistance", 0.06f);
        SetFloat(serialized, "minimumGroundNormalY", 0.65f);
        SetFloat(serialized, "sensorRadius", 0.08f);
        serialized.ApplyModifiedPropertiesWithoutUndo();

        Rigidbody2D body = jose.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.freezeRotation = true;
            body.gravityScale = 3f;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("P0 ground fix saved: Ground=6, Platforms=7, Player=8, Triggers=9; queries use only Ground/Platforms, ignore triggers, and require an upward contact normal.");
    }

    [MenuItem("Fate in USA/Rescate V2/Apply P0 Animator and Foot Pivots")]
    public static void ApplyAnimatorAndFootPivots()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Stop Play Mode before applying the P0 animation fix.");
            return;
        }

        int joseFrames = ApplyFootPivots("JOSE");
        int carlosFrames = ApplyFootPivots("Carlos");
        AssetDatabase.SaveAssets();

        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        GameObject jose = Find(scene, "Jose Morales White");
        if (jose == null)
        {
            Debug.LogError("P0 animation fix stopped: José is missing from Level 01.");
            return;
        }

        jose.transform.position = new Vector3(1f, 1f, 0f);
        jose.transform.localScale = Vector3.one;
        jose.layer = PlayerLayer;

        SpriteRenderer joseRenderer = jose.GetComponent<SpriteRenderer>();
        if (joseRenderer == null) joseRenderer = jose.AddComponent<SpriteRenderer>();
        joseRenderer.sprite = LoadCharacterSprite("JOSE", 1, 1);
        joseRenderer.enabled = true;
        joseRenderer.sortingOrder = 12;

        BoxCollider2D joseCollider = jose.GetComponent<BoxCollider2D>();
        if (joseCollider != null)
            joseCollider.offset = new Vector2(0f, joseCollider.size.y * 0.5f);

        Transform groundCheck = jose.transform.Find("GroundCheck");
        if (groundCheck != null)
        {
            groundCheck.gameObject.layer = PlayerLayer;
            groundCheck.localPosition = new Vector3(0f, -0.021f, 0f);
        }

        JosePlatformController controller = jose.GetComponent<JosePlatformController>();
        if (controller == null)
        {
            Debug.LogError("P0 animation fix stopped: JosePlatformController is missing.");
            return;
        }
        SerializedObject controllerData = new SerializedObject(controller);
        SetReference(controllerData, "groundCheck", groundCheck);
        SetInt(controllerData, "groundMask", (1 << GroundLayer) | (1 << PlatformsLayer));
        controllerData.ApplyModifiedPropertiesWithoutUndo();

        Animator joseAnimator = jose.GetComponent<Animator>();
        if (joseAnimator == null) joseAnimator = jose.AddComponent<Animator>();
        joseAnimator.applyRootMotion = false;
        joseAnimator.runtimeAnimatorController = LoganLevelArtBuilder.BuildJoseAnimator();

        GameObject carlos = Find(scene, "Carlos - resident");
        if (carlos != null)
        {
            carlos.transform.position = new Vector3(5.5f, 1f, 0f);
            SpriteRenderer carlosRenderer = carlos.GetComponent<SpriteRenderer>();
            if (carlosRenderer == null) carlosRenderer = carlos.AddComponent<SpriteRenderer>();
            carlosRenderer.sprite = LoadCharacterSprite("Carlos", 1, 1);
            Animator carlosAnimator = carlos.GetComponent<Animator>();
            if (carlosAnimator == null) carlosAnimator = carlos.AddComponent<Animator>();
            carlosAnimator.applyRootMotion = false;
            carlosAnimator.runtimeAnimatorController = LoganLevelArtBuilder.BuildCarlosAnimator();
            EditorUtility.SetDirty(carlos);
        }

        EditorUtility.SetDirty(jose);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log($"P0 animation fix saved: {joseFrames} José frames and {carlosFrames} Carlos frames use centered foot pivots; the clips use directional Idle/Walk/Jump/Fall transitions without Any State re-entry; root motion is off.");
    }

    [MenuItem("Fate in USA/Rescate V2/Verify Builder Idempotence")]
    public static void VerifyBuilderIdempotence()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Stop Play Mode before checking the Logan builder.");
            return;
        }

        Scene scene = SceneManager.GetActiveScene();
        if (scene.path != ScenePath)
            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Transform decorations = Find(scene, "Decorations")?.transform;
        if (decorations == null)
        {
            Debug.LogError("Builder idempotence check stopped: Decorations group is missing.");
            return;
        }

        GameObject manualSentinel = new GameObject("A17 Manual Sentinel - temporary QA object");
        manualSentinel.transform.SetParent(decorations, false);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);

        LoganLevelArtBuilder.BuildFromCommandLine();
        string firstFingerprint = GeneratedFingerprint(SceneManager.GetActiveScene());
        bool sentinelSurvivedFirst = Find(SceneManager.GetActiveScene(), manualSentinel.name) != null;

        LoganLevelArtBuilder.BuildFromCommandLine();
        string secondFingerprint = GeneratedFingerprint(SceneManager.GetActiveScene());
        bool sentinelSurvivedSecond = Find(SceneManager.GetActiveScene(), manualSentinel.name) != null;

        GameObject remainingSentinel = Find(SceneManager.GetActiveScene(), manualSentinel.name);
        if (remainingSentinel != null) Object.DestroyImmediate(remainingSentinel);
        Scene finalScene = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(finalScene);
        EditorSceneManager.SaveScene(finalScene, ScenePath);
        AssetDatabase.SaveAssets();

        if (!sentinelSurvivedFirst || !sentinelSurvivedSecond || firstFingerprint != secondFingerprint)
        {
            Debug.LogError("A17 FAIL: repeated Logan builds changed generated content or removed the manual sentinel.");
            return;
        }

        Debug.Log("A17 PASS: two consecutive Logan builds produced identical generated-object fingerprints; a manually owned Decorations object survived both and was removed after the check.");
    }

    private static string GeneratedFingerprint(Scene scene)
    {
        GameObject environment = Find(scene, "Environment");
        if (environment == null) return "<missing Environment>";
        System.Collections.Generic.List<string> names = new System.Collections.Generic.List<string>();
        foreach (Transform item in environment.GetComponentsInChildren<Transform>(true))
        {
            if (item.name == "_Generated by LoganLevelBuilder" ||
                item.name.StartsWith("Logan Platform Route ", System.StringComparison.Ordinal))
            {
                if (item.name == "_Generated by LoganLevelBuilder")
                {
                    foreach (Transform child in item)
                        names.Add(item.parent.name + "/" + item.name + "/" + child.name);
                }
                else
                {
                    names.Add("Platforms/" + item.name);
                }
            }
        }
        names.Sort(System.StringComparer.Ordinal);
        return string.Join("\n", names);
    }

    private static int ApplyFootPivots(string character)
    {
        string fullFolder = Path.Combine(Application.dataPath, "_FateInUSA/Art/Prepared/Characters/" + character);
        int changed = 0;
        foreach (string fullPath in Directory.GetFiles(fullFolder, "frame_r*_c*.png"))
        {
            string assetPath = "Assets/" + Path.GetRelativePath(Application.dataPath, fullPath).Replace('\\', '/');
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) continue;

            SpriteMetaData[] sprites = importer.spritesheet;
            bool modified = false;
            for (int i = 0; i < sprites.Length; i++)
            {
                SpriteMetaData sprite = sprites[i];
                Vector2 footCenter = new Vector2(0.5f, 0f);
                if (sprite.alignment != (int)SpriteAlignment.Custom || (sprite.pivot - footCenter).sqrMagnitude > 0.000001f)
                {
                    sprite.alignment = (int)SpriteAlignment.Custom;
                    sprite.pivot = footCenter;
                    sprites[i] = sprite;
                    modified = true;
                }
            }

            if (!modified) continue;
            importer.spritesheet = sprites;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.SaveAndReimport();
            changed++;
        }
        return changed;
    }

    private static Sprite LoadCharacterSprite(string character, int row, int column)
    {
        string path = $"Assets/_FateInUSA/Art/Prepared/Characters/{character}/frame_r{row:00}_c{column:00}.png";
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static void ConfigureLayerNames()
    {
        Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets.Length == 0)
            throw new System.InvalidOperationException("ProjectSettings/TagManager.asset could not be loaded.");

        SerializedObject tagManager = new SerializedObject(assets[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");
        if (layers == null || layers.arraySize <= TriggersLayer)
            throw new System.InvalidOperationException("The project's layer list does not have the expected size.");

        layers.GetArrayElementAtIndex(GroundLayer).stringValue = "Ground";
        layers.GetArrayElementAtIndex(PlatformsLayer).stringValue = "Platforms";
        layers.GetArrayElementAtIndex(PlayerLayer).stringValue = "Player";
        layers.GetArrayElementAtIndex(TriggersLayer).stringValue = "Triggers";
        tagManager.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
    }

    private static GameObject Find(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (root.name == name) return root;
            foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                if (child.gameObject.name == name) return child.gameObject;
        }
        return null;
    }

    private static void SetReference(SerializedObject target, string propertyName, Object value)
    {
        SerializedProperty property = target.FindProperty(propertyName);
        if (property != null) property.objectReferenceValue = value;
    }

    private static void SetInt(SerializedObject target, string propertyName, int value)
    {
        SerializedProperty property = target.FindProperty(propertyName);
        if (property != null) property.intValue = value;
    }

    private static void SetFloat(SerializedObject target, string propertyName, float value)
    {
        SerializedProperty property = target.FindProperty(propertyName);
        if (property != null) property.floatValue = value;
    }
}
