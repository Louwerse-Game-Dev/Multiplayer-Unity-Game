using NUnit.Framework;

public class CameraZoomRuleTests
{
    private const float Tolerance = 0.0001f;

    [Test]
    public void RequiredSize_FitsTheHeight_WhenPlayersAreSpreadVertically()
    {
        // 8 high needs half of that (4), plus a margin of 1.
        Assert.AreEqual(5f, CameraZoomRule.RequiredSize(0f, 8f, 2f, 1f, 1f, 10f), Tolerance);
    }

    [Test]
    public void RequiredSize_UsesTheAspect_WhenPlayersAreSpreadHorizontally()
    {
        // 16 wide on a view that is 2 times as wide as high needs 16 / (2 * 2) = 4, plus a margin of 1.
        Assert.AreEqual(5f, CameraZoomRule.RequiredSize(16f, 0f, 2f, 1f, 1f, 10f), Tolerance);
    }

    [Test]
    public void RequiredSize_UsesTheAxisThatNeedsTheMostRoom()
    {
        // Width needs 4, height needs 6: the height wins. Plus a margin of 1.
        Assert.AreEqual(7f, CameraZoomRule.RequiredSize(16f, 12f, 2f, 1f, 1f, 10f), Tolerance);
    }

    [Test]
    public void RequiredSize_IsNeverSmallerThanTheSmallestSize()
    {
        Assert.AreEqual(4.6f, CameraZoomRule.RequiredSize(0f, 0f, 2f, 1f, 4.6f, 7f), Tolerance);
    }

    [Test]
    public void RequiredSize_IsNeverLargerThanTheLargestSize()
    {
        Assert.AreEqual(7f, CameraZoomRule.RequiredSize(100f, 100f, 2f, 1f, 4.6f, 7f), Tolerance);
    }
}
