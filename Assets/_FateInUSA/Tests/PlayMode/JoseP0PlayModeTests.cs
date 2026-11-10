using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class JoseP0PlayModeTests
{
    private const string LevelScene = "Assets/_FateInUSA/Scenes/Level01_BarrioLogan.unity";
    private JosePlatformController controller;
    private Rigidbody2D body;

    [UnitySetUp]
    public IEnumerator LoadLevel()
    {
        // The Test Runner reuses this fixture instance between test cases. Clear
        // Unity object wrappers before unloading the previous scene so the next
        // setup cannot observe a destroyed controller or Rigidbody2D.
        controller = null;
        body = null;
        Time.timeScale = 1f;
        AsyncOperation load = SceneManager.LoadSceneAsync(LevelScene, LoadSceneMode.Single);
        Assert.That(load, Is.Not.Null, "Level 01 could not be loaded for the PlayMode test.");
        while (!load.isDone)
            yield return null;

        for (int i = 0; i < 120; i++)
        {
            controller = Object.FindFirstObjectByType<JosePlatformController>();
            if (controller != null && controller.isActiveAndEnabled)
                break;
            yield return null;
        }

        Assert.That(controller, Is.Not.Null, "Level 01 did not load its player controller.");
        body = controller.GetComponent<Rigidbody2D>();
        Assert.That(body, Is.Not.Null);
        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();
        yield return WaitForGrounded();
    }

    [UnityTest]
    public IEnumerator A01_OneGroundPressProducesOneJumpImpulse()
    {
        Assert.That(controller.IsGrounded(), Is.True);
        controller.QueueJumpInputEvent();
        yield return new WaitForFixedUpdate();
        Assert.That(body.linearVelocity.y, Is.GreaterThan(10f), "A ground press did not produce the configured upward impulse.");
        Assert.That(controller.IsGrounded(), Is.False, "The player still reports grounded after takeoff.");
    }

    [UnityTest]
    public IEnumerator A02_TenAirPressesNeverProduceASecondImpulse()
    {
        controller.QueueJumpInputEvent();
        yield return new WaitForFixedUpdate();
        float initialImpulse = body.linearVelocity.y;
        float jumpStartY = body.position.y;
        Assert.That(initialImpulse, Is.GreaterThan(10f));

        float peakY = body.position.y;
        for (int i = 0; i < 10; i++)
        {
            controller.QueueJumpInputEvent();
            yield return new WaitForFixedUpdate();
            peakY = Mathf.Max(peakY, body.position.y);
            Assert.That(body.linearVelocity.y, Is.LessThan(initialImpulse), "An airborne key-down edge added a second upward impulse.");
        }

        for (int i = 0; i < 45; i++)
        {
            yield return new WaitForFixedUpdate();
            peakY = Mathf.Max(peakY, body.position.y);
        }

        Assert.That(peakY - jumpStartY, Is.LessThan(3.2f), "The player rose farther than one configured jump can reach.");
    }

    [UnityTest]
    public IEnumerator A03_OnePressDoesNotRepeatWhileSpaceWouldRemainHeld()
    {
        controller.QueueJumpInputEvent();
        yield return new WaitForFixedUpdate();
        float startingY = body.position.y;
        float peakY = startingY;
        for (int i = 0; i < 160; i++)
        {
            yield return new WaitForFixedUpdate();
            peakY = Mathf.Max(peakY, body.position.y);
        }

        Assert.That(peakY - startingY, Is.LessThan(3.2f), "One key-down edge caused repeated or unbounded ascent.");
        Assert.That(controller.IsGrounded(), Is.True, "The player did not fall back onto the ground.");
        Assert.That(body.linearVelocity.y, Is.LessThan(0.1f));
    }

    [UnityTest]
    public IEnumerator A04_OnlyGroundAndPlatformSurfacesCanGroundThePlayer()
    {
        const float x = 500f;
        body.position = new Vector2(x, 10f);
        body.linearVelocity = Vector2.zero;
        Physics2D.SyncTransforms();

        GameObject decoration = new GameObject("A04 test decoration collider");
        decoration.layer = 0;
        decoration.transform.position = new Vector3(x, 9.9f, 0f);
        BoxCollider2D decorationCollider = decoration.AddComponent<BoxCollider2D>();
        decorationCollider.size = new Vector2(2f, 0.2f);

        GameObject trigger = new GameObject("A04 test trigger");
        trigger.layer = 9;
        trigger.transform.position = new Vector3(x, 9.9f, 0f);
        BoxCollider2D triggerCollider = trigger.AddComponent<BoxCollider2D>();
        triggerCollider.size = new Vector2(2f, 0.2f);
        triggerCollider.isTrigger = true;
        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();
        Assert.That(controller.IsGrounded(), Is.False, "Default decoration or a trigger was accepted as ground.");

        GameObject wall = new GameObject("A04 test vertical wall on Platforms layer");
        wall.layer = 7;
        wall.transform.position = new Vector3(x + 0.42f, 10f, 0f);
        BoxCollider2D wallCollider = wall.AddComponent<BoxCollider2D>();
        wallCollider.size = new Vector2(0.1f, 2f);
        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();
        Assert.That(controller.IsGrounded(), Is.False, "A vertical wall normal was accepted as ground.");

        GameObject ground = CreateSurface("A04 test valid ground", 6, x + 4f, 9.9f);
        body.position = new Vector2(x + 4f, 10f);
        body.linearVelocity = Vector2.zero;
        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();
        Assert.That(controller.IsGrounded(), Is.True, "A Ground layer surface was not accepted.");

        GameObject platform = CreateSurface("A04 test valid platform", 7, x + 8f, 9.9f);
        body.position = new Vector2(x + 8f, 10f);
        body.linearVelocity = Vector2.zero;
        Physics2D.SyncTransforms();
        yield return new WaitForFixedUpdate();
        Assert.That(controller.IsGrounded(), Is.True, "A Platforms layer surface was not accepted.");

        Object.Destroy(decoration);
        Object.Destroy(trigger);
        Object.Destroy(wall);
        Object.Destroy(ground);
        Object.Destroy(platform);
    }

    [UnityTest]
    public IEnumerator A05_HorizontalInputMovesBothDirectionsAndFacesTravel()
    {
        Vector2 start = body.position;
        controller.SetMovementInput(1f);
        for (int i = 0; i < 6; i++) yield return new WaitForFixedUpdate();
        Assert.That(body.linearVelocity.x, Is.GreaterThan(5f));
        Assert.That(controller.transform.localScale.x, Is.GreaterThan(0f));
        Assert.That(body.position.x, Is.GreaterThan(start.x));

        float rightmost = body.position.x;
        controller.SetMovementInput(-1f);
        for (int i = 0; i < 6; i++) yield return new WaitForFixedUpdate();
        Assert.That(body.linearVelocity.x, Is.LessThan(-5f));
        Assert.That(controller.transform.localScale.x, Is.LessThan(0f));
        Assert.That(body.position.x, Is.LessThan(rightmost));
    }

    [UnityTest]
    public IEnumerator A06_AnimatorTransitionsThroughThreeCompleteJumpCycles()
    {
        Animator animator = controller.GetComponent<Animator>();
        Assert.That(animator, Is.Not.Null);
        Assert.That(animator.applyRootMotion, Is.False);

        for (int cycle = 0; cycle < 3; cycle++)
        {
            controller.SetMovementInput(0f);
            yield return WaitForAnimatorState(animator, "Idle", 30);

            controller.SetMovementInput(1f);
            yield return WaitForAnimatorState(animator, "Walk", 30);

            controller.QueueJumpInputEvent();
            yield return WaitForAnimatorState(animator, "Jump", 30);
            yield return WaitForAnimatorState(animator, "Fall", 90);

            int landingFrames = 0;
            while (!controller.IsGrounded() && landingFrames++ < 150)
                yield return new WaitForFixedUpdate();
            Assert.That(controller.IsGrounded(), Is.True, "José did not land during animation cycle " + (cycle + 1));

            yield return WaitForAnimatorState(animator, "Walk", 30);
            controller.SetMovementInput(0f);
            yield return WaitForAnimatorState(animator, "Idle", 30);
        }
    }

    [UnityTest]
    public IEnumerator A07_JoseFramesKeepFootPivotScaleAndBaselineStable()
    {
        Animator animator = controller.GetComponent<Animator>();
        SpriteRenderer renderer = controller.GetComponent<SpriteRenderer>();
        Assert.That(animator.runtimeAnimatorController.animationClips.Length, Is.EqualTo(4));
        Assert.That(animator.applyRootMotion, Is.False);
        Assert.That(renderer, Is.Not.Null);

        HashSet<Sprite> observedSprites = new HashSet<Sprite>();
        yield return WaitForAnimatorState(animator, "Idle", 30);
        // Cover more than one full idle loop at 4 fps using fixed simulation
        // steps, independent of how quickly the editor renders test frames.
        for (int i = 0; i < 120; i++)
        {
            yield return new WaitForFixedUpdate();
            AssertFootPivotAndScale(renderer, controller.transform);
            observedSprites.Add(renderer.sprite);
        }

        controller.SetMovementInput(1f);
        yield return WaitForAnimatorState(animator, "Walk", 30);
        // Sample a full walk loop at 10 fps within the safe starting stretch.
        for (int i = 0; i < 30; i++)
        {
            yield return new WaitForFixedUpdate();
            AssertFootPivotAndScale(renderer, controller.transform);
            observedSprites.Add(renderer.sprite);
        }
        controller.SetMovementInput(0f);
        yield return WaitForAnimatorState(animator, "Idle", 30);

        controller.QueueJumpInputEvent();
        yield return new WaitForFixedUpdate();
        Assert.That(controller.IsGrounded(), Is.False, "José did not take off for the pivot check.");
        int flightFrames = 0;
        while (!controller.IsGrounded() && flightFrames++ < 150)
        {
            yield return new WaitForFixedUpdate();
            AssertFootPivotAndScale(renderer, controller.transform);
            observedSprites.Add(renderer.sprite);
        }
        Assert.That(controller.IsGrounded(), Is.True, "José did not return to the floor for the pivot check. Position=" + body.position + ", velocity=" + body.linearVelocity);
        Assert.That(observedSprites.Count, Is.GreaterThanOrEqualTo(8), "The check did not sample the idle, walk, and air poses.");

        foreach (Sprite sprite in observedSprites)
        {
            Assert.That(sprite.pivot.x, Is.EqualTo(sprite.rect.width * 0.5f).Within(0.01f), sprite.name + " is not centered horizontally.");
            Assert.That(sprite.pivot.y, Is.EqualTo(0f).Within(0.01f), sprite.name + " is not anchored at the feet.");
            Assert.That(sprite.pixelsPerUnit, Is.EqualTo(128f).Within(0.01f), sprite.name + " changed PPU.");
        }
    }

    private IEnumerator WaitForGrounded()
    {
        for (int i = 0; i < 120; i++)
        {
            if (controller != null && controller.IsGrounded())
                yield break;
            yield return new WaitForFixedUpdate();
        }
        Assert.Fail("José did not settle on a Ground or Platforms surface.");
    }

    private static IEnumerator WaitForAnimatorState(Animator animator, string stateName, int maxFrames)
    {
        for (int i = 0; i < maxFrames; i++)
        {
            if (animator.GetCurrentAnimatorStateInfo(0).IsName(stateName))
                yield break;
            // Advance physics deterministically: the jump's apex depends on
            // fixed simulation time, which may not match rendered frame count.
            yield return new WaitForFixedUpdate();
        }
        JosePlatformController movement = animator.GetComponent<JosePlatformController>();
        Rigidbody2D rigidbody = animator.GetComponent<Rigidbody2D>();
        Assert.Fail("Animator did not enter " + stateName + " within " + maxFrames + " fixed frames. Current=" + animator.GetCurrentAnimatorStateInfo(0).shortNameHash + ", VerticalSpeed=" + animator.GetFloat("VerticalSpeed") + ", Grounded=" + animator.GetBool("Grounded") + ", RigidbodyY=" + (rigidbody != null ? rigidbody.linearVelocity.y : 0f) + ", IsGrounded=" + (movement != null && movement.IsGrounded()) + ", IsInTransition=" + animator.IsInTransition(0));
    }

    private static void AssertFootPivotAndScale(SpriteRenderer renderer, Transform character)
    {
        Assert.That(renderer.sprite, Is.Not.Null);
        Assert.That(renderer.bounds.min.y, Is.EqualTo(character.position.y).Within(0.015f), renderer.sprite.name + " moved its visible foot line.");
        Assert.That(Mathf.Abs(character.localScale.x), Is.EqualTo(1f).Within(0.001f), "Horizontal facing deformed José's scale.");
    }

    private static GameObject CreateSurface(string name, int layer, float x, float y)
    {
        GameObject surface = new GameObject(name);
        surface.layer = layer;
        surface.transform.position = new Vector3(x, y, 0f);
        BoxCollider2D collider = surface.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(2f, 0.2f);
        return surface;
    }
}
