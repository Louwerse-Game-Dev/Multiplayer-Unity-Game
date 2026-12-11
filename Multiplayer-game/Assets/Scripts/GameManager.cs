using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Todo: this should probably be a Singleton see: https://gist.github.com/rickyah/271e3aa31ff8079365bc ?
[RequireComponent(typeof(PlayerInputManager))]
public class GameManager : MonoBehaviourSingleton<GameManager>
{
    [SerializeField]
    private List<GameObject> players;
    PlayerInputManager playerInputManager;

    // Called once from Awake in MonoBehaviourSingleton, so before OnEnable, OnDisable and Start.
    protected override void SingletonAwakened()
    {
        playerInputManager = GetComponent<PlayerInputManager>();
    }

    [ContextMenu("Toggle PlayerInputManager (Local Co-Op)")]
    public void togglePlayerInputManager()
    {
        playerInputManager.enabled = playerInputManager.enabled == false;
    }

    // No OnEnable: the PlayerInputManager stays off until TitleScreenManager turns it on for local co-op,
    // otherwise players could already join in the title screen.
    void OnDisable()
    {
        // Players can not join while the GameManager is turned off.
        if (playerInputManager != null && playerInputManager.enabled == true) {
            togglePlayerInputManager();
        }
    }

    /*
    * The OnPlayerJoined event triggered by the playerInputManager.
    * Which cameras are active is handled by the CameraDirector in the game scene.
    */
    void OnPlayerJoined(PlayerInput playerInput)
    {
        if (players.Contains(playerInput.gameObject) == false) {
            players.Add(playerInput.gameObject);
        }
    }

    /*
    * The onPlayerLeft event triggered by the playerInputManager.
    */
    void OnPlayerLeft(PlayerInput playerInput)
    {
        if (players.Contains(playerInput.gameObject) == true) {
            players.Remove(playerInput.gameObject);
        }
    }
}
