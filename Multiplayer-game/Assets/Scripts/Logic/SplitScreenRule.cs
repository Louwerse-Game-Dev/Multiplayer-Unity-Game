using System;

/*
* Pure rules for the dynamic camera mode: when do we switch from the shared camera to split screen?
* No Unity API in here, so this can be tested in EditMode without a scene.
*/
public static class SplitScreenRule
{
    /*
    * Returns how much of the view the players take up, on the axis where they are spread out the most.
    * 0 = all players on the same spot, 1 = the players are exactly at the edges of the view.
    */
    public static float ViewFill(float spreadX, float spreadY, float viewWidth, float viewHeight)
    {
        if (viewWidth <= 0f || viewHeight <= 0f) return 0f;

        return Math.Max(spreadX / viewWidth, spreadY / viewHeight);
    }

    /*
    * Returns true if the screen should be split.
    * Uses two thresholds (hysteresis): we split above splitAbove, but only merge again below mergeBelow.
    * With a single threshold the screen would flicker when players walk around that exact distance.
    */
    public static bool ShouldSplit(bool isSplit, float viewFill, float splitAbove, float mergeBelow)
    {
        if (isSplit) {
            return viewFill >= mergeBelow;
        }

        return viewFill > splitAbove;
    }
}
