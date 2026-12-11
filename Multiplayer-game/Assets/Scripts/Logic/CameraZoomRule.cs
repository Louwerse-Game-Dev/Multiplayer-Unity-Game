using System;

/*
* Pure rule for the zoom of the shared camera: how far does it have to zoom out to keep all players in view?
* No Unity API in here, so this can be tested in EditMode without a scene.
*/
public static class CameraZoomRule
{
    /*
    * Returns the orthographic size that fits the players, between smallestSize and largestSize.
    * The orthographic size is half the height of the view in world units, the width is the height times the aspect.
    * So height and width each need their own size, and the largest of the two wins.
    * margin is the extra size on top of that, so the players do not stand exactly on the edge.
    */
    public static float RequiredSize(float spreadX, float spreadY, float aspect, float margin, float smallestSize, float largestSize)
    {
        float sizeForHeight = spreadY / 2f;
        float sizeForWidth = aspect > 0f ? spreadX / (2f * aspect) : 0f;

        float size = Math.Max(sizeForHeight, sizeForWidth) + margin;

        return Math.Min(Math.Max(size, smallestSize), largestSize);
    }
}
