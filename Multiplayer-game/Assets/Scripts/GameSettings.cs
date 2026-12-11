public enum CameraMode
{
    // One camera that follows all players.
    Shared,
    // Every player has their own camera and part of the screen.
    SplitScreen,
    // Shared camera while the players are close together, split screen when they move too far apart.
    Dynamic
}

/*
* Settings chosen in the menu and read by the game scene.
* Static, so the values survive loading another scene. They are not saved to disk.
*/
public static class GameSettings
{
    public static CameraMode CameraMode = CameraMode.SplitScreen;

    /*
    * Switches to the next camera mode and returns it. After the last mode we start at the first again.
    */
    public static CameraMode CycleCameraMode()
    {
        switch (CameraMode) {
            case CameraMode.Shared:
                CameraMode = CameraMode.SplitScreen;
                break;
            case CameraMode.SplitScreen:
                CameraMode = CameraMode.Dynamic;
                break;
            default:
                CameraMode = CameraMode.Shared;
                break;
        }

        return CameraMode;
    }
}
