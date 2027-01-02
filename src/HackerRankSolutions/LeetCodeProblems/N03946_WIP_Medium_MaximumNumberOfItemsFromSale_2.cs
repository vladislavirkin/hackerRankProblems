using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Right-first BFS || DFS || BFS followed by DFS.
/// <see cref="CorrectBinaryTree_BFS"/>
/// Traverse each level from right to left, keeping each node's parent in the queue.
/// If a node's right child is already in the current level's visited set,
/// remove that node from its parent and return the root.
/// ---
/// RT = 160 ms, beats 6.67%.
/// M = 63.18 MB, beats 40.00%.
/// ---
/// Complexity Analysis:
/// time: O(n);
/// space: O(n);
/// Expected O(n) time and O(n) space, assuming unique node values.
/// Node hashing is constant-time; the queue and visited set use O(n) space.
/// Hash set collisions can lead to O(n²) worst-case time.
/// </summary>
[TestFixture(Description = "Medium" + "https://leetcode.com/problems/correct-a-binary-tree/")]
public class N03946_WIP_Medium_MaximumNumberOfItemsFromSale_2
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(3, 2, 3, 5, 4);
        yield return new TestCaseData(4, 2, 3, 4, 6);
        yield return new TestCaseData(5, 2, 11, 13, 10);
    }

    [Test]
    [Ignore("WIP")]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int n, int a, int b, int c, int expected)
    {
        var ret = NthUglyNumber(n, a, b, c);
        Assert.That(ret, Is.EqualTo(expected), $"Result calculated incorrectly.");
    }
    
    public int NthUglyNumber(int n, int a, int b, int c)
    {
        var ret = 0;

        var i = 0;
        var aj = 0;
        var bk = 0;
        var cm = 0;
        
        while (i < n)
        {
            
            
        }

        return ret;
    }
}