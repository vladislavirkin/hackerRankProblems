using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Describe the problem and the approach here.
/// </summary>
[TestFixture(Description = "Hard" + "https://leetcode.com/problems/sort-items-by-groups-respecting-dependencies/")]
public class N01203_Hard_SortItemsByGroupsRespectingDependencies
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        // Add test cases with inputs and expected results.
        yield break;
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve( /* Add inputs and expected result. */)
    {
        // Call the solution and assert the result.
    }

    public int[] SortItems(int n, int m, int[] group, IList<IList<int>> beforeItems)
    {
        var ret = new int[] { };

        return ret;
    }
    
}