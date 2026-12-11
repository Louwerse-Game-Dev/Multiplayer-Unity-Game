using NUnit.Framework;

public class SplitScreenRuleTests
{
    private const float SplitAbove = 0.75f;
    private const float MergeBelow = 0.55f;

    [Test]
    public void ShouldSplit_StaysTogether_WhenPlayersAreClose()
    {
        Assert.IsFalse(SplitScreenRule.ShouldSplit(false, 0.3f, SplitAbove, MergeBelow));
    }

    [Test]
    public void ShouldSplit_Splits_WhenFillGoesAboveSplitThreshold()
    {
        Assert.IsTrue(SplitScreenRule.ShouldSplit(false, 0.8f, SplitAbove, MergeBelow));
    }

    [Test]
    public void ShouldSplit_StaysTogether_BetweenThresholds_WhenNotSplit()
    {
        Assert.IsFalse(SplitScreenRule.ShouldSplit(false, 0.65f, SplitAbove, MergeBelow));
    }

    [Test]
    public void ShouldSplit_StaysSplit_BetweenThresholds_WhenSplit()
    {
        Assert.IsTrue(SplitScreenRule.ShouldSplit(true, 0.65f, SplitAbove, MergeBelow));
    }

    [Test]
    public void ShouldSplit_Merges_WhenFillGoesBelowMergeThreshold()
    {
        Assert.IsFalse(SplitScreenRule.ShouldSplit(true, 0.5f, SplitAbove, MergeBelow));
    }

    [Test]
    public void ViewFill_UsesTheAxisWithTheLargestSpread()
    {
        // 5 of 20 wide = 0.25, 6 of 10 high = 0.6
        Assert.AreEqual(0.6f, SplitScreenRule.ViewFill(5f, 6f, 20f, 10f), 0.0001f);
    }

    [Test]
    public void ViewFill_IsZero_WhenPlayersAreOnTheSameSpot()
    {
        Assert.AreEqual(0f, SplitScreenRule.ViewFill(0f, 0f, 20f, 10f), 0.0001f);
    }

    [Test]
    public void ViewFill_IsZero_WhenTheViewHasNoSize()
    {
        Assert.AreEqual(0f, SplitScreenRule.ViewFill(5f, 5f, 0f, 10f), 0.0001f);
    }
}
