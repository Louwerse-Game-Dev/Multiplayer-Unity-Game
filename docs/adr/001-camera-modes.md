# 001 — Camera modes

## Context

The game has two ways to show local co-op: one shared camera that follows all players
(`MultipleTargetCamera`) and split screen with a camera per player. Both must stay available,
the player picks one in the menu, and a third mode has to switch between them automatically
when players move too far apart.

Switching used to live in `GameManager.toggleSplitScreen()`. It flipped whatever was active at
that moment, looked cameras up by tag through an editor-only API, and the menu had no way to
reach it because the menu and the game are different scenes.

## Decision

- `CameraMode` (`Shared`, `SplitScreen`, `Dynamic`) is stored in the static class `GameSettings`.
  The menu writes it, the game scene reads it. No reference between the two scenes is needed.
- One component in the game scene, `CameraDirector`, owns which cameras are active. Every frame
  it works out whether the screen should be split and applies that as a complete state
  (shared camera on or off, player cameras on or off, one audio listener) when the answer or the
  set of players changes. It reads the players from `PlayerInput.all`, so it also sees a player
  that was spawned without the `PlayerInputManager`.
- During split screen the shared camera object stays active and only its `Camera` and
  `AudioListener` components are disabled. `MultipleTargetCamera` keeps following the players, so
  the shared view is already in place when the screen merges again.
- `PlayerInputManager.splitScreen` stays on. It only assigns each player camera its part of the
  screen; the director decides whether those cameras render at all.
- The rule for the dynamic mode is a plain C# class, `SplitScreenRule`, in its own assembly
  (`MultiplayerGame.Logic`) so EditMode tests can reference it. It compares how much of the fully
  zoomed out shared view the players fill against two thresholds: split above one, merge below a
  lower one, so the screen does not flicker around a single distance.
- The dynamic mode switches hard between the two views. A split line that rotates with the
  players needs render textures and a shader and is left for later.

## Consequences

- `GameManager` no longer handles cameras or audio listeners and no longer depends on `UnityEditor`.
- The chosen mode is kept in memory only; it resets to split screen when the game restarts.
- The shared camera object starts inactive in the scene; the director activates it when the scene
  starts and it stays active from then on.
- The split thresholds are relative to the shared camera's largest zoom (`minZoom`); changing the
  zoom settings changes the distance at which the screen splits.
