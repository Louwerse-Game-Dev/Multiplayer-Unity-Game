using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/*
* One time setup for the camera modes, run it from the menu: Tools > Multiplayer Game > Set Up Camera Modes.
* - GameScene: adds a "Camera Director" object that points to the shared Main Camera.
* - TitleScreen: adds a "Camera Mode Button" to the menu, as a copy of the Settings Button.
* Safe to run more than once: objects that already exist are not added again.
*/
public static class CameraModeSceneSetup
{
    private const string GameScenePath = "Assets/Scenes/GameScene.unity";
    private const string TitleScenePath = "Assets/Scenes/TitleScreen.unity";
    private const string TemplateButtonName = "Settings Button";

    [MenuItem("Tools/Multiplayer Game/Set Up Camera Modes")]
    public static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) {
            Debug.LogError("Camera mode setup: stop Play mode first");
            return;
        }

        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() == false) return;

        string previousScenePath = SceneManager.GetActiveScene().path;

        SetUpGameScene();
        SetUpTitleScene();

        if (string.IsNullOrEmpty(previousScenePath) == false) {
            EditorSceneManager.OpenScene(previousScenePath);
        }
    }

    private static void SetUpGameScene()
    {
        Scene scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

        if (FindInScene<CameraDirector>(scene) != null) {
            Debug.Log("Camera mode setup: GameScene already has a Camera Director, skipped");
            return;
        }

        MultipleTargetCamera sharedCamera = FindInScene<MultipleTargetCamera>(scene);
        if (sharedCamera == null) {
            Debug.LogError("Camera mode setup: no MultipleTargetCamera found in GameScene");
            return;
        }

        GameObject directorObject = new GameObject("Camera Director");
        CameraDirector director = directorObject.AddComponent<CameraDirector>();

        // Private [SerializeField] fields are set through SerializedObject, the same way the Inspector does it.
        SerializedObject serializedDirector = new SerializedObject(director);
        serializedDirector.FindProperty("sharedCamera").objectReferenceValue = sharedCamera;
        serializedDirector.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Camera mode setup: added Camera Director to GameScene");
    }

    private static void SetUpTitleScene()
    {
        Scene scene = EditorSceneManager.OpenScene(TitleScenePath, OpenSceneMode.Single);

        if (FindInScene<CameraModeButton>(scene) != null) {
            Debug.Log("Camera mode setup: TitleScreen already has a Camera Mode Button, skipped");
            return;
        }

        Button template = FindButton(scene, TemplateButtonName);
        if (template == null) {
            Debug.LogError("Camera mode setup: no '" + TemplateButtonName + "' found in TitleScreen");
            return;
        }

        GameObject buttonObject = Object.Instantiate(template.gameObject, template.transform.parent);
        buttonObject.name = "Camera Mode Button";
        buttonObject.transform.SetSiblingIndex(template.transform.GetSiblingIndex() + 1);

        // Between the Settings Button (y -186) and the Exit Game Button (y -294).
        RectTransform buttonRect = (RectTransform)buttonObject.transform;
        buttonRect.anchoredPosition = new Vector2(0f, -240f);
        buttonRect.sizeDelta = new Vector2(220f, buttonRect.sizeDelta.y);

        // The copy still has the click handler of the Settings Button, the CameraModeButton script handles clicks itself.
        Button button = buttonObject.GetComponent<Button>();
        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--) {
            UnityEventTools.RemovePersistentListener(button.onClick, i);
        }

        TMP_Text label = buttonObject.GetComponentInChildren<TMP_Text>(true);
        if (label != null) {
            label.gameObject.name = "Camera Mode Text (TMP)";
            label.text = "Camera: Split screen";
            label.rectTransform.sizeDelta = new Vector2(260f, label.rectTransform.sizeDelta.y);
        }

        CameraModeButton cameraModeButton = buttonObject.AddComponent<CameraModeButton>();
        SerializedObject serializedButton = new SerializedObject(cameraModeButton);
        serializedButton.FindProperty("label").objectReferenceValue = label;
        serializedButton.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Camera mode setup: added Camera Mode Button to TitleScreen");
    }

    /*
    * Finds the first component of this type in the scene, also on inactive objects.
    */
    private static T FindInScene<T>(Scene scene) where T : Component
    {
        foreach (GameObject root in scene.GetRootGameObjects()) {
            T found = root.GetComponentInChildren<T>(true);
            if (found != null) return found;
        }

        return null;
    }

    private static Button FindButton(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects()) {
            foreach (Button button in root.GetComponentsInChildren<Button>(true)) {
                if (button.gameObject.name == name) return button;
            }
        }

        return null;
    }
}
