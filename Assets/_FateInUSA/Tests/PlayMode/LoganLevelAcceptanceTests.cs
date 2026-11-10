using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;

public sealed class LoganLevelAcceptanceTests
{
    private const string LevelScene = "Assets/_FateInUSA/Scenes/Level01_BarrioLogan.unity";
    private const int GroundLayer = 6;
    private const int PlatformsLayer = 7;

    private JosePlatformController controller;
    private Rigidbody2D body;
    private Collider2D bodyCollider;

    [UnitySetUp]
    public IEnumerator LoadCompleteLogan()
    {
        controller = null;
        body = null;
        bodyCollider = null;
        Time.timeScale = 1f;
        AsyncOperation load = SceneManager.LoadSceneAsync(LevelScene, LoadSceneMode.Single);
        Assert.That(load, Is.Not.Null, "The built Level 01 scene could not be loaded.");
        while (!load.isDone)
            yield return null;

        for (int i = 0; i < 120; i++)
        {
            controller = Object.FindFirstObjectByType<JosePlatformController>();
            if (controller != null && controller.isActiveAndEnabled)
                break;
            yield return null;
        }

        Assert.That(controller, Is.Not.Null, "José's existing player controller is missing.");
        body = controller.GetComponent<Rigidbody2D>();
        bodyCollider = controller.GetComponent<Collider2D>();
        Assert.That(body, Is.Not.Null);
        Assert.That(bodyCollider, Is.Not.Null);
        Physics2D.SyncTransforms();
        for (int i = 0; i < 120 && !controller.IsGrounded(); i++)
            yield return new WaitForFixedUpdate();
        Assert.That(controller.IsGrounded(), Is.True, "José did not settle on the new ground at spawn.");
    }

    [UnityTest]
    public IEnumerator A08_ResidentialZoneHasCompleteBuildingsAndAPlayableSidewalk()
    {
        GameObject zone = GameObject.Find("Zone A - Residential Logan");
        Assert.That(zone, Is.Not.Null);
        Assert.That(GameObject.Find("Logan Residence 01 | Level 1 | Bay 1"), Is.Not.Null);
        Assert.That(GameObject.Find("Logan Residence 05 | Level 1 | Bay 1"), Is.Not.Null);
        Assert.That(GameObject.Find("Residential Fire Escape Stair"), Is.Not.Null);
        Assert.That(GameObject.Find("Residential Overhead Wires"), Is.Not.Null);
        Assert.That(GameObject.Find("Car - platform"), Is.Not.Null);
        Assert.That(GameObject.Find("Carlos - resident"), Is.Not.Null);

        int facadeSprites = CountSprites(zone.transform, "Logan Residence ");
        Assert.That(facadeSprites, Is.GreaterThan(35), "Zone A does not contain assembled multi-floor buildings.");
        Tilemap ground = Find("Ground")?.GetComponent<Tilemap>();
        Assert.That(ground, Is.Not.Null);
        Assert.That(ground.GetTile(new Vector3Int(47, 0, 0)), Is.Not.Null, "The residential sidewalk route ends before its checkpoint.");
        yield return CaptureGameView("A08_ZoneA_GameView.png");
    }

    [UnityTest]
    public IEnumerator A09_CommercialZoneHasRecognizableShopsAndUpperFloors()
    {
        GameObject zone = GameObject.Find("Zone B - Logan Businesses");
        Assert.That(zone, Is.Not.Null);
        Assert.That(GameObject.Find("Lavanderia Storefront"), Is.Not.Null);
        Assert.That(GameObject.Find("Tacos del Barrio Storefront"), Is.Not.Null);
        Assert.That(GameObject.Find("Neighborhood Produce Stand"), Is.Not.Null);
        Assert.That(GameObject.Find("Neighborhood Clothing Stall"), Is.Not.Null);
        Assert.That(GameObject.Find("Lavanderia Red Awning"), Is.Not.Null);
        Assert.That(CountSprites(zone.transform, "Logan Businesses "), Is.GreaterThan(35));
        yield return StageViewAt(new Vector2(74f, 1f));
        yield return CaptureGameView("A09_ZoneB_GameView.png");
    }

    [UnityTest]
    public IEnumerator A10_AlleyZoneUsesOnePerspectiveOpeningAndHasAConnectedRoofRoute()
    {
        GameObject zone = GameObject.Find("Zone C - Alley and Roofs");
        Assert.That(zone, Is.Not.Null);
        Assert.That(GameObject.Find("Alley Side Wall Panel 1"), Is.Not.Null);
        Assert.That(GameObject.Find("Alley Graffiti Logan"), Is.Not.Null);
        Assert.That(GameObject.Find("Alley Fire Escape Lower"), Is.Not.Null);
        Assert.That(GameObject.Find("Alley Roof Segment East"), Is.Not.Null);
        Assert.That(GameObject.Find("Alley Chain Fence"), Is.Not.Null);

        SpriteRenderer[] sprites = zone.GetComponentsInChildren<SpriteRenderer>(true);
        int perspectivePanels = 0;
        foreach (SpriteRenderer sprite in sprites)
            if (sprite.sprite != null && sprite.sprite.name == "wall_alley_05") perspectivePanels++;
        Assert.That(perspectivePanels, Is.EqualTo(1), "The complete perspective alley image must be used once, not as a repeating wall tile.");
        yield return StageViewAt(new Vector2(126f, 1f));
        yield return CaptureGameView("A10_ZoneC_GameView.png");
    }

    [UnityTest]
    public IEnumerator A11_RequiredJumpSurfacesAreReachableWithLandingMargin()
    {
        Collider2D car = GameObject.Find("Car - platform")?.GetComponent<Collider2D>();
        Collider2D route1 = GameObject.Find("Logan Platform Route 01")?.GetComponent<Collider2D>();
        Collider2D route2 = GameObject.Find("Logan Platform Route 02")?.GetComponent<Collider2D>();
        Collider2D route3 = GameObject.Find("Logan Platform Route 03")?.GetComponent<Collider2D>();
        Collider2D route4 = GameObject.Find("Logan Platform Route 04")?.GetComponent<Collider2D>();
        Assert.That(car, Is.Not.Null);
        Assert.That(route1, Is.Not.Null);
        Assert.That(route2, Is.Not.Null);
        Assert.That(route3, Is.Not.Null);
        Assert.That(route4, Is.Not.Null);

        yield return JumpToSurface(car, 5.4f, 1f);
        yield return JumpToSurface(route1, 15f, 1f);
        yield return JumpToSurface(route2, 22.5f, 2f);
        yield return JumpToSurface(route3, 29.5f, 3f);
        yield return JumpToSurface(route4, 37.5f, 4f);
    }

    [UnityTest]
    public IEnumerator A12_VisibleFloorAndPlatformsMatchTheirPhysicsColliders()
    {
        GameObject groundObject = Find("Ground");
        Tilemap ground = groundObject?.GetComponent<Tilemap>();
        CompositeCollider2D groundCollider = groundObject?.GetComponent<CompositeCollider2D>();
        Assert.That(ground, Is.Not.Null);
        Assert.That(groundCollider, Is.Not.Null);
        Assert.That(groundObject.layer, Is.EqualTo(GroundLayer));
        Assert.That(groundCollider.bounds.max.y, Is.EqualTo(1f).Within(0.02f));
        Assert.That(ground.GetTile(new Vector3Int(1, 0, 0)), Is.Not.Null);

        GameObject routeVisualObject = Find("Visible Balcony and Roof Routes");
        Tilemap routeVisual = routeVisualObject?.GetComponent<Tilemap>();
        GameObject platformsObject = Find("Platforms");
        Assert.That(routeVisual, Is.Not.Null);
        Assert.That(platformsObject, Is.Not.Null);
        int visibleCellCount = 0;
        BoundsInt cells = routeVisual.cellBounds;
        foreach (Vector3Int cell in cells.allPositionsWithin)
            if (routeVisual.GetTile(cell) != null) visibleCellCount++;

        BoxCollider2D[] routeColliders = platformsObject.GetComponentsInChildren<BoxCollider2D>(true);
        int generatedRouteCount = 0;
        float physicalWidth = 0f;
        foreach (BoxCollider2D route in routeColliders)
        {
            if (!route.gameObject.name.StartsWith("Logan Platform Route ")) continue;
            generatedRouteCount++;
            physicalWidth += route.size.x;
            Assert.That(route.gameObject.layer, Is.EqualTo(PlatformsLayer));
            Assert.That(route.usedByEffector, Is.True);
            Assert.That(route.GetComponent<PlatformEffector2D>()?.useOneWay, Is.True);
            float expectedTop = routeVisual.GetCellCenterWorld(new Vector3Int(
                Mathf.RoundToInt(route.bounds.min.x),
                Mathf.RoundToInt(route.bounds.max.y) - 1, 0)).y + 0.5f;
            Assert.That(route.bounds.max.y, Is.EqualTo(expectedTop).Within(0.03f));
        }
        Assert.That(generatedRouteCount, Is.GreaterThanOrEqualTo(15));
        Assert.That(physicalWidth, Is.EqualTo(visibleCellCount).Within(0.02f), "Every visible platform cell needs matching collision width.");

        List<GameObject> overlays = DrawPhysicsOverlay(groundCollider, routeColliders, controller.transform.Find("GroundCheck"));
        yield return CaptureGameView("A12_Physics2D_GroundCheck.png");
        foreach (GameObject overlay in overlays)
            Object.Destroy(overlay);
    }

    [UnityTest]
    public IEnumerator A13_CameraFollowsThePlayerAndClampsToLevelBounds()
    {
        Camera camera = Camera.main;
        SideCameraFollow follow = camera != null ? camera.GetComponent<SideCameraFollow>() : null;
        Assert.That(camera, Is.Not.Null);
        Assert.That(follow, Is.Not.Null);
        Assert.That(camera.orthographic, Is.True);
        Assert.That(camera.orthographicSize, Is.EqualTo(7f).Within(0.01f));

        Vector2 min = (Vector2)typeof(SideCameraFollow).GetField("min", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(follow);
        Vector2 max = (Vector2)typeof(SideCameraFollow).GetField("max", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(follow);
        float initialX = camera.transform.position.x;
        body.position = new Vector2(70f, 1f);
        Physics2D.SyncTransforms();
        yield return WaitFixedFrames(60);
        Assert.That(camera.transform.position.x, Is.GreaterThan(initialX + 40f));
        body.position = new Vector2(1000f, 1f);
        Physics2D.SyncTransforms();
        yield return WaitFixedFrames(150);
        Assert.That(camera.transform.position.x, Is.InRange(min.x - 0.1f, max.x + 0.1f));
        Assert.That(camera.transform.position.x, Is.EqualTo(max.x).Within(0.15f));
    }

    [UnityTest]
    public IEnumerator A14_WalksFromSpawnToTheRealExitWithoutTeleporting()
    {
        // This test deliberately never assigns Rigidbody2D.position or Transform.position.
        Assert.That(body.position.x, Is.EqualTo(1f).Within(0.05f), "The test must begin at the saved scene spawn.");
        LevelExit exit = GameObject.Find("LevelExit")?.GetComponent<LevelExit>();
        TMP_Text label = GameObject.Find("LevelCompleteLabel")?.GetComponent<TMP_Text>();
        Assert.That(exit, Is.Not.Null);
        Assert.That(label, Is.Not.Null);
        Assert.That(label.text, Does.Not.Contain("Nivel 1 completado"));

        bool carJumpQueued = false;
        bool dumpsterJumpQueued = false;
        bool crossedZoneA = false;
        bool crossedZoneB = false;
        bool crossedZoneC = false;
        float bestX = body.position.x;
        int stalledFrames = 0;
        controller.SetMovementInput(1f);

        for (int frame = 0; frame < 2300; frame++)
        {
            if (controller.IsGrounded())
            {
                if (!carJumpQueued && body.position.x >= 5.2f && body.position.x <= 6.5f)
                {
                    controller.QueueJumpInputEvent();
                    carJumpQueued = true;
                }
                if (!dumpsterJumpQueued && body.position.x >= 34.7f && body.position.x <= 35.9f)
                {
                    controller.QueueJumpInputEvent();
                    dumpsterJumpQueued = true;
                }
            }

            yield return new WaitForFixedUpdate();
            if (body.position.x > bestX + 0.02f)
            {
                bestX = body.position.x;
                stalledFrames = 0;
            }
            else if (++stalledFrames > 180)
            {
                Assert.Fail("The real route stopped progressing near X=" + body.position.x + ".");
            }

            crossedZoneA |= body.position.x >= 48f;
            crossedZoneB |= body.position.x >= 99f;
            crossedZoneC |= body.position.x >= 145f;
            if (label.enabled && label.text.Contains("Nivel 1 completado")) break;
        }

        controller.SetMovementInput(0f);
        Assert.That(carJumpQueued, Is.True, "The live route never triggered its car jump.");
        Assert.That(dumpsterJumpQueued, Is.True, "The live route never triggered its dumpster jump.");
        Assert.That(crossedZoneA && crossedZoneB && crossedZoneC, Is.True, "José did not walk through all three connected zones.");
        Assert.That(body.position.x, Is.GreaterThan(149f));
        Assert.That(label.enabled, Is.True, "The real exit trigger did not show the completion message.");
        Assert.That(label.text, Does.Contain("Nivel 1 completado"));
        yield return CaptureGameView("A14_Victory_from_spawn.png");
    }

    [UnityTest]
    public IEnumerator A15_ExitMessageIsAbsentAtSpawnAndTheTriggerIsOneShot()
    {
        TMP_Text label = GameObject.Find("LevelCompleteLabel")?.GetComponent<TMP_Text>();
        Assert.That(label, Is.Not.Null);
        Assert.That(label.text, Does.Not.Contain("Nivel 1 completado"));
        Assert.That(label.enabled, Is.False);

        body.position = new Vector2(148.5f, 1f);
        body.linearVelocity = Vector2.zero;
        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();
        Assert.That(label.enabled, Is.False, "The exit activated before José entered the trigger.");

        LogAssert.Expect(LogType.Log, new Regex("LevelExit activated for Jose Morales White.*"));
        controller.SetMovementInput(1f);
        for (int i = 0; i < 30 && !label.text.Contains("Nivel 1 completado"); i++)
            yield return new WaitForFixedUpdate();
        Assert.That(label.text, Does.Contain("Nivel 1 completado"));
        string completedText = label.text;

        controller.SetMovementInput(-1f);
        yield return WaitFixedFrames(50);
        controller.SetMovementInput(1f);
        yield return WaitFixedFrames(50);
        Assert.That(label.text, Is.EqualTo(completedText));
        LogAssert.NoUnexpectedReceived();
        controller.SetMovementInput(0f);
    }

    [UnityTest]
    public IEnumerator A16_SceneReloadsWithRequiredReferencesAndNoMissingScripts()
    {
        Assert.That(SceneManager.GetActiveScene().path, Is.EqualTo(LevelScene));
        Assert.That(GameObject.Find("Main Camera")?.GetComponent<Camera>(), Is.Not.Null);
        Assert.That(GameObject.Find("Jose Morales White")?.GetComponent<Animator>()?.runtimeAnimatorController, Is.Not.Null);
        Assert.That(GameObject.Find("Car - platform")?.GetComponent<Collider2D>(), Is.Not.Null);
        Assert.That(GameObject.Find("Dumpster - platform")?.GetComponent<Collider2D>(), Is.Not.Null);
        Assert.That(GameObject.Find("LevelExit")?.GetComponent<LevelExit>()?.label, Is.Not.Null);

        foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (MonoBehaviour component in root.GetComponentsInChildren<MonoBehaviour>(true))
                Assert.That(component, Is.Not.Null, "A missing script remains under " + root.name + ".");
        yield return null;
    }

    [UnityTest]
    public IEnumerator A17_ManagedGroupsContainNoDuplicateGeneratedObjects()
    {
        Transform environment = GameObject.Find("Environment")?.transform;
        Assert.That(environment, Is.Not.Null);
        foreach (Transform group in environment.GetComponentsInChildren<Transform>(true))
        {
            if (group.name != "_Generated by LoganLevelBuilder") continue;
            HashSet<string> childNames = new HashSet<string>();
            foreach (Transform child in group)
                Assert.That(childNames.Add(child.name), Is.True, "Duplicate generated object in " + group.parent.name + ": " + child.name);
        }
        Assert.That(GameObject.Find("Zone A - Residential Logan")?.transform.Find("_Generated by LoganLevelBuilder"), Is.Not.Null);
        Assert.That(GameObject.Find("Zone B - Logan Businesses")?.transform.Find("_Generated by LoganLevelBuilder"), Is.Not.Null);
        Assert.That(GameObject.Find("Zone C - Alley and Roofs")?.transform.Find("_Generated by LoganLevelBuilder"), Is.Not.Null);
        yield return null;
    }

    [UnityTest]
    public IEnumerator A18_QualityCheckHasNoRepeatedPerspectiveWallTilesOrFloatingPlatforms()
    {
        GameObject zone = GameObject.Find("Zone C - Alley and Roofs");
        SpriteRenderer[] sprites = zone.GetComponentsInChildren<SpriteRenderer>(true);
        int perspectiveCount = 0;
        foreach (SpriteRenderer renderer in sprites)
            if (renderer.sprite != null && renderer.sprite.name == "wall_alley_05") perspectiveCount++;
        Assert.That(perspectiveCount, Is.EqualTo(1));
        Assert.That(GameObject.Find("Alley Side Wall Panel 1"), Is.Not.Null);
        Assert.That(GameObject.Find("Alley Fire Escape Lower"), Is.Not.Null);

        Transform platformRoot = GameObject.Find("Platforms")?.transform;
        foreach (BoxCollider2D collider in platformRoot.GetComponentsInChildren<BoxCollider2D>(true))
        {
            if (!collider.gameObject.name.StartsWith("Logan Platform Route ")) continue;
            Assert.That(collider.GetComponent<PlatformEffector2D>(), Is.Not.Null);
            Assert.That(collider.bounds.size.y, Is.EqualTo(0.15f).Within(0.02f));
        }
        yield return StageViewAt(new Vector2(126f, 1f));
        yield return CaptureGameView("A18_QualityReview_GameView.png");
    }

    [UnityTest]
    public IEnumerator A19_ThreeZonesAreDistinctAndConnectedByContinuousGround()
    {
        GameObject zoneA = GameObject.Find("Zone A - Residential Logan");
        GameObject zoneB = GameObject.Find("Zone B - Logan Businesses");
        GameObject zoneC = GameObject.Find("Zone C - Alley and Roofs");
        Assert.That(zoneA, Is.Not.Null);
        Assert.That(zoneB, Is.Not.Null);
        Assert.That(zoneC, Is.Not.Null);
        Assert.That(GameObject.Find("Lavanderia Storefront"), Is.Not.Null);
        Assert.That(GameObject.Find("Alley Graffiti Logan"), Is.Not.Null);
        Assert.That(GameObject.Find("Residential Bench"), Is.Not.Null);

        Tilemap ground = GameObject.Find("Ground")?.GetComponent<Tilemap>();
        for (int x = -3; x < 154; x++)
            Assert.That(ground.GetTile(new Vector3Int(x, 0, 0)), Is.Not.Null, "The main sidewalk route has a gap at X=" + x + ".");
        yield return null;
    }

    [UnityTest]
    public IEnumerator A20_MapLengthMatchesSixToNineEffectiveCameraWidths()
    {
        Camera camera = Camera.main;
        Tilemap ground = GameObject.Find("Ground")?.GetComponent<Tilemap>();
        Assert.That(camera, Is.Not.Null);
        Assert.That(ground, Is.Not.Null);
        int tileCount = 0;
        for (int x = -3; x < 154; x++)
            for (int y = -1; y <= 0; y++)
                if (ground.GetTile(new Vector3Int(x, y, 0)) != null) tileCount++;
        Assert.That(tileCount, Is.EqualTo(157 * 2));
        float effectiveCameraWidth = camera.orthographicSize * 2f * camera.aspect;
        float cameraWidths = 157f / effectiveCameraWidth;
        Assert.That(cameraWidths, Is.InRange(6f, 9f));
        Assert.That(GameObject.Find("Distant Logan Roofline 9"), Is.Not.Null);
        yield return null;
    }

    private IEnumerator JumpToSurface(Collider2D target, float startX, float startFeetY)
    {
        controller.SetMovementInput(0f);
        body.position = new Vector2(startX, startFeetY);
        body.linearVelocity = Vector2.zero;
        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Assert.That(controller.IsGrounded(), Is.True, "The isolated jump did not start on a real support surface at X=" + startX + ".");

        float startY = body.position.y;
        float peakY = startY;
        bool landedOnTarget = false;
        controller.SetMovementInput(1f);
        controller.QueueJumpInputEvent();
        for (int i = 0; i < 120; i++)
        {
            yield return new WaitForFixedUpdate();
            peakY = Mathf.Max(peakY, body.position.y);
            if (controller.IsGrounded() && target.IsTouching(bodyCollider))
            {
                landedOnTarget = true;
                break;
            }
        }

        controller.SetMovementInput(0f);
        Assert.That(landedOnTarget, Is.True, "José failed to land on " + target.name + " using Rigidbody2D physics.");
        Assert.That(peakY - startY, Is.GreaterThan(2.1f), "The jump did not reach its measured peak.");
        float usableLeft = target.bounds.min.x + bodyCollider.bounds.extents.x;
        float usableRight = target.bounds.max.x - bodyCollider.bounds.extents.x;
        float landingMargin = Mathf.Min(body.position.x - usableLeft, usableRight - body.position.x);
        Assert.That(landingMargin, Is.GreaterThan(0.2f), "Landing on " + target.name + " had insufficient horizontal margin.");
    }

    private IEnumerator StageViewAt(Vector2 position)
    {
        body.position = position;
        body.linearVelocity = Vector2.zero;
        Physics2D.SyncTransforms();
        yield return WaitFixedFrames(75);
    }

    private static IEnumerator WaitFixedFrames(int count)
    {
        for (int i = 0; i < count; i++)
            yield return new WaitForFixedUpdate();
    }

    private static IEnumerator CaptureGameView(string filename)
    {
        yield return new WaitForEndOfFrame();
        Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        Assert.That(screenshot, Is.Not.Null, "Unity did not return a GameView frame for " + filename + ".");
        string directory = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Docs", "Screenshots", "RescateV2"));
        Directory.CreateDirectory(directory);
        File.WriteAllBytes(Path.Combine(directory, filename), screenshot.EncodeToPNG());
        Object.Destroy(screenshot);
    }

    private static List<GameObject> DrawPhysicsOverlay(CompositeCollider2D ground, Collider2D[] platformColliders, Transform groundCheck)
    {
        List<GameObject> overlays = new List<GameObject>();
        if (ground != null)
        {
            Bounds bounds = ground.bounds;
            CreateLine("QA Ground Collider Top", new[]
            {
                new Vector3(bounds.min.x, bounds.max.y, -0.1f),
                new Vector3(bounds.max.x, bounds.max.y, -0.1f)
            }, new Color(0.1f, 0.85f, 1f, 1f), overlays);
        }

        if (groundCheck != null)
        {
            Vector3 center = groundCheck.position;
            List<Vector3> circle = new List<Vector3>();
            for (int i = 0; i <= 20; i++)
            {
                float angle = i / 20f * Mathf.PI * 2f;
                circle.Add(center + new Vector3(Mathf.Cos(angle) * 0.08f, Mathf.Sin(angle) * 0.08f, -0.1f));
            }
            CreateLine("QA GroundCheck Radius", circle.ToArray(), Color.yellow, overlays);
            CreateLine("QA GroundCheck Probe", new[]
            {
                center,
                center + Vector3.down * 0.06f
            }, Color.yellow, overlays);
        }

        foreach (Collider2D collider in platformColliders)
        {
            if (!collider.gameObject.name.StartsWith("Logan Platform Route 01")) continue;
            Bounds bounds = collider.bounds;
            CreateLine("QA Platform Collider Bounds", new[]
            {
                new Vector3(bounds.min.x, bounds.min.y, -0.1f),
                new Vector3(bounds.min.x, bounds.max.y, -0.1f),
                new Vector3(bounds.max.x, bounds.max.y, -0.1f),
                new Vector3(bounds.max.x, bounds.min.y, -0.1f),
                new Vector3(bounds.min.x, bounds.min.y, -0.1f)
            }, Color.magenta, overlays);
            break;
        }
        return overlays;
    }

    private static void CreateLine(string name, Vector3[] points, Color color, List<GameObject> created)
    {
        GameObject lineObject = new GameObject(name, typeof(LineRenderer));
        LineRenderer line = lineObject.GetComponent<LineRenderer>();
        Shader shader = Shader.Find("Sprites/Default");
        if (shader != null) line.material = new Material(shader);
        line.useWorldSpace = true;
        line.positionCount = points.Length;
        line.SetPositions(points);
        line.startColor = color;
        line.endColor = color;
        line.startWidth = 0.04f;
        line.endWidth = 0.04f;
        line.sortingOrder = 50;
        created.Add(lineObject);
    }

    private static int CountSprites(Transform root, string prefix)
    {
        int count = 0;
        foreach (SpriteRenderer renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
            if (renderer.sprite != null && renderer.gameObject.name.StartsWith(prefix)) count++;
        return count;
    }

    private static GameObject Find(string name)
    {
        return GameObject.Find(name);
    }
}
