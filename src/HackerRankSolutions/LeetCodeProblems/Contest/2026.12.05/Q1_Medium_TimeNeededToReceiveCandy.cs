using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems.Contest._2026._12._05;

/// <summary>
/// # Main idea:
/// Description idea.
/// <see cref="CandyDistribution"/>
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
[TestFixture(Description = "Difficulty" + "https://leetcode.com/problems/problem-slug/")]
public class Q1_Medium_TimeNeededToReceiveCandy
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(9, 15, 5);
        yield return new TestCaseData(6, 16, 5);
        yield return new TestCaseData(7, 3, 0);
        yield return new TestCaseData(9, 36, 15);
        yield return new TestCaseData(0, 12, 5);
        yield return new TestCaseData(6, 18, 10);
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int numAdults, int numChildren, int expected)
    {
        var ret = CandyDistribution(numAdults, numChildren);
        Assert.That(ret, Is.EqualTo(expected), "Result calculated incorrectly.");
    }

    public int CandyDistribution(int numAdults, int numChildren)
    {
        if (numChildren < 8)
            return 0;

        var ad = numAdults / 4;
        var ch = numChildren / 8;
        
        if (ad > ch)
            return ch * 5;
        
        numAdults -= ad * 4;
        numChildren = numChildren - (ad + 1) * 8 - (4 - numAdults);
        
        return numChildren < 0 ? ad * 5 : (ad + 1 + numChildren / 12) * 5;
    }
}