using System;
using System.Collections.Generic;
using HackerRankSolutions.LeetCodeProblems.Helpers.TreeNode;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Description idea.
/// <see cref="Method"/>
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
public class N01740_Medium_FindDistanceInABinaryTree
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(new int?[] { 3, 5, 1, 6, 2, 0, 8, null, null, 7, 4 }, 5, 1, 3);
        yield return new TestCaseData(new int?[] { 3, 5, 1, 6, 2, 0, 8, null, null, 7, 4 }, 5, 4, 5);
        yield return new TestCaseData(new int?[] { 3, 5, 1, 6, 2, 0, 8, null, null, 7, 4 }, 5, 10, null);
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int?[] array, int pValue, int qValue, int? expectedValue)
    {
        var root = array.BuildTree() ?? throw new ArgumentException("Root is null. Tree wa not built.");
        var p = TreeNode.FindNode(root, pValue);
        if (p is null)
        {
            Console.WriteLine($"Node p {pValue} was not wound in the tree.");
            p = new TreeNode(pValue);
        }
        var q = TreeNode.FindNode(root, qValue);
        if (q is null)
        {
            Console.WriteLine($"Node q {qValue} was not wound in the tree.");
            q = new TreeNode(qValue);
        }
        
        var expected = expectedValue is not null ? TreeNode.FindNode(root, expectedValue.Value) : null;
        if (expected is null)
        {
            Console.WriteLine($"Node expected {expectedValue} was not wound in the tree.");
        }
        
        var ret = FindDistance(root, p, q);
        Assert.That(ret, Is.EqualTo(expected), $"Result calculated incorrectly.");
    }

    public int FindDistance(TreeNode root, TreeNode p, TreeNode q)
    {
        var ret = 0;

        return ret;
    }
}