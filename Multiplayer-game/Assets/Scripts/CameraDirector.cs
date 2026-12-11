using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

/*
* Decides which cameras show the game: the shared camera that follows all players,
* or the camera of each player (split screen). The mode comes from GameSettings.CameraMode.
*
* Runs before other scripts (DefaultExecutionOrder), so the shared camera always gets
* an up to date list of targets before it moves in its own LateUpdate.
*/
[DefaultExecutionOrder(-100)]
public class CameraDirector : MonoBehaviour
{
    [SerializeField]
    private MultipleTargetCamera sharedCamera;

    [Header("Dynamic mode")]
    [Tooltip("Split the screen when the players fill more than this part of the fully zoomed out shared camera view.")]
    [SerializeField, Range(0f, 1f)]
    private float splitAbove = 0.75f;
    [Tooltip("Go back to the shared camera when the players fill less than this part of the view. Keep this below Split Above.")]
    [SerializeField, Range(0f, 1f)]
    private float mergeBelow = 0.55f;

    // The players and targets we last applied the camera state for.
    private readonly List<PlayerInput> appliedPlayers = new List<PlayerInput>();
    private readonly List<GameObject> targets = new List<GameObject>();
    private bool isSplit;
    private bool hasApplied;

    // The components on the shared camera object that we turn on and off.
    private Camera sharedCameraView;
    private AudioListener sharedListener;

    void Awake()
    {
        if (sharedCamera == null) {
            Debug.LogError("CameraDirector has no Shared Camera assigned", this);
            enabled = false;
            return;
        }

        sharedCameraView = sharedCamera.GetComponent<Camera>();
        sharedListener = sharedCamera.GetComponent<AudioListener>();

        // The shared camera reads this list every frame, we only change its contents.
        sharedCamera.targets = targets;

        // Keep the object itself active, also during split screen: its MultipleTargetCamera script then keeps
        // following the players. Apply() only turns the Camera (drawing) and the AudioListener on or off.
        sharedCamera.gameObject.SetActive(true);
    }

    void OnValidate()
    {
        if (mergeBelow > splitAbove) {
            mergeBelow = splitAbove;
        }
    }

    void LateUpdate()
    {
        // All enabled players, also a player that was spawned without the PlayerInputManager (single player).
        ReadOnlyArray<PlayerInput> players = PlayerInput.all;

        bool split = WantsSplit(players);
        if (hasApplied && split == isSplit && PlayersChanged(players) == false) return;

        Apply(players, split);
    }

    [ContextMenu("Cycle Camera Mode")]
    public void cycleCameraMode()
    {
        Debug.Log("Camera mode: " + GameSettings.CycleCameraMode());
    }

    private bool WantsSplit(ReadOnlyArray<PlayerInput> players)
    {
        // Without players there is no player camera to show, the shared camera keeps the screen from going black.
        if (players.Count == 0) return false;

        switch (GameSettings.CameraMode) {
            case CameraMode.Shared:
                return false;
            case CameraMode.SplitScreen:
                return true;
            default:
                return SplitScreenRule.ShouldSplit(isSplit, GetViewFill(players), splitAbove, mergeBelow);
        }
    }

    /*
    * Returns how much of the fully zoomed out shared camera view the players take up (1 = exactly at the edges).
    */
    private float GetViewFill(ReadOnlyArray<PlayerInput> players)
    {
        if (players.Count < 2) return 0f;

        Vector3 first = players[0].transform.position;
        float minX = first.x, maxX = first.x, minY = first.y, maxY = first.y;
        for (int i = 1; i < players.Count; i++) {
            Vector3 position = players[i].transform.position;
            minX = Mathf.Min(minX, position.x);
            maxX = Mathf.Max(maxX, position.x);
            minY = Mathf.Min(minY, position.y);
            maxY = Mathf.Max(maxY, position.y);
        }

        // An orthographic camera shows 2 * orthographicSize world units in height. minZoom is the largest size.
        float viewHeight = 2f * sharedCamera.minZoom;
        float viewWidth = viewHeight * Screen.width / Screen.height;

        return SplitScreenRule.ViewFill(maxX - minX, maxY - minY, viewWidth, viewHeight);
    }

    private bool PlayersChanged(ReadOnlyArray<PlayerInput> players)
    {
        if (players.Count != appliedPlayers.Count) return true;

        for (int i = 0; i < players.Count; i++) {
            if (players[i] != appliedPlayers[i]) return true;
        }

        return false;
    }

    /*
    * Sets the state of all cameras. Safe to call more than once, the result only depends on the arguments.
    */
    private void Apply(ReadOnlyArray<PlayerInput> players, bool split)
    {
        isSplit = split;
        hasApplied = true;

        // The shared camera only stops drawing. It keeps moving and zooming with the players,
        // so it is already in the right place when the screen merges again.
        sharedCameraView.enabled = split == false;
        if (sharedListener != null) {
            sharedListener.enabled = split == false;
        }

        appliedPlayers.Clear();
        targets.Clear();
        bool listenerAssigned = false;

        for (int i = 0; i < players.Count; i++) {
            PlayerInput player = players[i];
            appliedPlayers.Add(player);
            targets.Add(player.gameObject);

            Camera playerCamera = player.camera;
            if (playerCamera == null) {
                Debug.LogError("CameraDirector: player has no camera assigned on its PlayerInput", player);
                continue;
            }

            playerCamera.gameObject.SetActive(split);

            // Unity wants exactly one active AudioListener: in split screen that is the first player camera.
            AudioListener listener = playerCamera.GetComponent<AudioListener>();
            if (listener != null) {
                listener.enabled = listenerAssigned == false;
                listenerAssigned = true;
            }
        }
    }
}
