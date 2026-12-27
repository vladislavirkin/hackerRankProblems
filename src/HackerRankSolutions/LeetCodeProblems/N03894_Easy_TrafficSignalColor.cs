using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// If cases.
/// <see cref="TrafficSignal"/>
/// Checking conditions.
/// ---
/// Performance:
/// RT = 00 ms, beats 100.00%.
/// M = 40.52 MB, beats 38.10%.
/// ---
/// Complexity Analysis:
/// Time: O(1);
/// Space: O(1).
/// </summary>
[TestFixture(Description = "Easy" + "https://leetcode.com/problems/traffic-signal-color/")]
public class N03894_Easy_TrafficSignalColor
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(0, "Green");
        yield return new TestCaseData(60, "Red");
        yield return new TestCaseData(5, "Invalid");
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int timer, string expected)
    {
        var ret = TrafficSignal(timer);
        Assert.That(ret, Is.EqualTo(expected), "Result calculated incorrectly.");
    }
    
    public string TrafficSignal(int timer)
    {
        if (timer == 0)
            return "Green";
        if (timer == 30)
            return "Orange";
        if (30 < timer && timer <= 90)
            return "Red";

        return "Invalid";
    }
}