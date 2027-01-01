using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Description idea.
/// <see cref="MinLights"/>
/// Extra explanation.
/// ---
/// Performance:
/// RT = 00 ms, beats 000.00%.
/// M = 00.00 MB, beats 00.00%.
/// ---
/// Complexity Analysis:
/// Time: O(1);
/// Space: O(1).
/// </summary>
[TestFixture(Description = "Medium" + "https://leetcode.com/problems/minimum-lights-to-illuminate-a-road/")]
public class N03964_Medium_MinimumLightTtoIlluminateARoad
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(new [] {0, 0, 0, 0}, 2);
        yield return new TestCaseData(new [] {0, 0, 0, 2, 0}, 1);
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int[] lights, int expected)
    {
        var ret = MinLights(lights);
        Assert.That(ret, Is.EqualTo(expected), "Result calculated incorrectly.");
    }

    public int MinLights(int[] lights)
    {
        var ret = 0;

        return ret;
    }
}