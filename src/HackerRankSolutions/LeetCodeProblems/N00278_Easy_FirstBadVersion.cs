using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Binary search.
/// <see cref="FirstBadVersion"/>
/// Leetcode performance depends on the specific run.
/// Generally, everyone has the same solution.
/// ---
/// Performance:
/// RT = 20 ms, beats 100.00%.
/// M = 27.00 MB, beats 100.00%.
/// ---
/// Complexity Analysis:
/// Time: O(log(n));
/// Space: O(1).
/// </summary>
[TestFixture(Description = "Easy" + "https://leetcode.com/problems/first-bad-version/")]
public class N00278_Easy_FirstBadVersion
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(5, 4, 4);
        yield return new TestCaseData(1, 1, 1);
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int n, int bad, int expected)
    {
        var ret = FirstBadVersion(n, bad);
        Assert.That(ret, Is.EqualTo(expected), "Result calculated incorrectly.");
    }

    public int FirstBadVersion(int n, int bad)
    {
        var start = 1;
        var end = n;
        
        while (start < end)
        {
            int mid = start + (end - start) / 2;
            if (IsBadVersion(mid, bad))
                end = mid;
            else
                start = mid + 1;
        }

        return end;
    }

    private bool IsBadVersion(int n, int bad)
    {
        return n >= bad;
    }
}