using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
* Menu button that switches to the next camera mode on every click and shows the current mode in its label.
*/
[RequireComponent(typeof(Button))]
public class CameraModeButton : MonoBehaviour
{
    [SerializeField]
    private TMP_Text label;

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
    }

    void OnEnable()
    {
        button.onClick.AddListener(OnClick);
        UpdateLabel();
    }

    void OnDisable()
    {
        button.onClick.RemoveListener(OnClick);
    }

    private void OnClick()
    {
        GameSettings.CycleCameraMode();
        UpdateLabel();
    }

    private void UpdateLabel()
    {
        if (label == null) return;

        label.text = "Camera: " + GetModeName(GameSettings.CameraMode);
    }

    private static string GetModeName(CameraMode mode)
    {
        switch (mode) {
            case CameraMode.Shared:
                return "Shared";
            case CameraMode.SplitScreen:
                return "Split screen";
            default:
                return "Dynamic";
        }
    }
}
