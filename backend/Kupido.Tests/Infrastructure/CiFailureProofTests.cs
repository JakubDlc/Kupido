namespace Kupido.Tests.Infrastructure;

/// <summary>
/// REQ-NF-03 (Issue #15, Task 2.2): fails on purpose to show that a failing test turns the CI check red
/// and the coverage artifact is still uploaded. This commit gets reverted again.
/// </summary>
public sealed class CiFailureProofTests
{
    [Fact, Trait("Req", "REQ-NF-03")]
    public void DeliberatelyFailingTest_TurnsCiCheckRed()
    {
        Assert.Fail("Deliberate failure for the CI proof in #15.");
    }
}
