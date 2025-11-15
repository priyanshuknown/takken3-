
# Unity Setup for Tekken-Style Fighting Game

This guide will walk you through setting up the Unity project for the Tekken-style fighting game.

## 1. Animator Setup

For both the Player and Enemy characters, you'll need to set up an Animator Controller.

1.  **Create Animator Controller:** In the `Assets/Animations` folder, right-click and create a new `Animator Controller`. Name one `PlayerAnimator` and another `EnemyAnimator`.
2.  **Open the Animator Window:** Double-click on the `PlayerAnimator` to open the Animator window.
3.  **Create Parameters:** In the Animator window, go to the "Parameters" tab and add the following parameters:
    *   `isWalking` (Bool)
    *   `isBlocking` (Bool)
    *   `punch` (Trigger)
    *   `kick` (Trigger)
    *   `takeHit` (Trigger)
    *   `knockout` (Trigger)
4.  **Add Animation States:** Drag your animation clips (idle, walk, punch, kick, block, take hit, knockout) into the Animator window to create states.
5.  **Create Transitions:** Create transitions between the states based on the parameters. For example:
    *   From `Idle` to `Walk`: a transition with the condition `isWalking` is `true`.
    *   From `Walk` to `Idle`: a transition with the condition `isWalking` is `false`.
    *   From `Any State` to `Punch`: a transition with the condition `punch` trigger.
6.  **Repeat for Enemy:** Repeat steps 2-5 for the `EnemyAnimator`.

## 2. Prefab Structure

1.  **Create Player Prefab:**
    *   Drag your player model into the scene.
    *   Attach the `PlayerController` script to it.
    *   In the Inspector for the `PlayerController` script, drag the appropriate hand and foot hitbox GameObjects into the `punchHitbox` and `kickHitbox` fields.
    *   Add a `Capsule Collider` and a `Rigidbody` component.
    *   Create empty GameObjects for the hands and feet and attach the `Hitbox` script to them. Set the `isPlayer` boolean to `true` and assign the appropriate damage. Disable these hitbox objects by default.
    *   Tag the player object as "Player".
    *   Drag the configured player object from the Hierarchy into the `Assets/Prefabs` folder to create a prefab.
2.  **Create Enemy Prefab:**
    *   Follow the same steps for the enemy model, but attach the `EnemyAI` script instead.
    *   In the Inspector for the `EnemyAI` script, drag the appropriate hand and foot hitbox GameObjects into the `punchHitbox` and `kickHitbox` fields.
    *   Tag the enemy object as "Enemy".
    *   Set the `isPlayer` boolean on the `Hitbox` script to `false`.
    *   Drag the configured enemy object into the `Assets/Prefabs` folder.

## 3. Scene Setup

1.  **Create the Arena:** Create a simple 3D cylinder or plane to serve as the fighting arena.
2.  **Add Player and Enemy:** Drag the `Player` and `Enemy` prefabs into the scene and position them facing each other.
3.  **Set up the Camera:**
    *   Create a new camera in the scene.
    *   Attach the `CameraFollow` script to it.
    *   In the `CameraFollow` script component, drag the `Player` and `Enemy` objects from the Hierarchy into the `player` and `enemy` fields.
4.  **Set up the UI:**
    *   Create a new `Canvas` in the scene (Create -> UI -> Canvas).
    *   Add two `Slider` elements to the Canvas for the health bars (Create -> UI -> Slider).
    *   Create a `Text` element for the game messages (Create -> UI -> Text).
    *   Create an empty GameObject and name it "UIManager". Attach the `HealthBarUI` and `GameManager` scripts to it.
    *   In the `HealthBarUI` component, drag the `Player` and `Enemy` objects and the two sliders into the appropriate fields.
    *   In the `GameManager` component, drag the `Player`, `Enemy`, and the message `Text` object into the appropriate fields.

## 4. Animation Events for Hitboxes

In your `punch` and `kick` animation clips, you need to add animation events to enable and disable the hitboxes at the correct time.

1.  Open the Animation window (Window -> Animation -> Animation).
2.  Select the player or enemy in the scene.
3.  Select the `punch` animation clip.
4.  Scrub through the timeline to find the frame where the punch is most extended.
5.  Click the "Add Event" button.
6.  In the Inspector, select a function to call on a script attached to the animated object. You'll need to add simple public functions to your `PlayerController` and `EnemyAI` scripts like `EnablePunchHitbox()` and `DisablePunchHitbox()`.
7.  Add another event at the end of the swing to call `DisablePunchHitbox()`.
8.  Repeat this process for the `kick` animation.

Now you have all the pieces in place for a simple Tekken-style fighting game!
