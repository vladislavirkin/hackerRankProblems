using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Describe the problem and the approach here.
/// </summary>
[Ignore("WIP")]
[TestFixture(Description = "Medium" + "https://leetcode.com/problems/smallest-string-with-swaps/")]
public class N01202_WIP_Medium_SmallestStringWithSwaps
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData("dcab", new List<IList<int>> { new List<int> { 0, 3 }, new List<int> { 1, 2 } }, "bacd");
        yield return new TestCaseData("dcab", new List<IList<int>> { new List<int> { 0, 3 }, new List<int> { 1, 2 }, new List<int> { 0, 2 } }, "abcd");
        yield return new TestCaseData("cba", new List<IList<int>> { new List<int> { 0, 1 }, new List<int> { 1, 2 } }, "abc");
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(string s, IList<IList<int>> pairs, string expected)
    {
        var ret = SmallestStringWithSwaps(s, pairs);
        Assert.That(ret, Is.EqualTo(expected), $"Result calculated incorrectly.");
    }

    public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs)
    {
        return string.Empty;
    }
}