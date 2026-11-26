using System;
using System.Collections.Generic;
using HackerRankSolutions.LeetCodeProblems.Helpers.TreeNode;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Sort + solve cases || without sorting, but saving 3 max and 3 min elements
/// <see cref="MaxLength"/>
/// 1 loop through array, save:
/// max1 > max2 > max3;
/// min3 > min2 > min1.
/// Then, we again have 3 cases of changing elements:
/// 1. min1, min2 -> min3
/// 2. max1, max2 -> max3
/// 3. min1, max1 -> min2
/// Just find min of 3 cases.
/// ---
/// RT = 1 ms, beats 100.00%.
/// M = 57.86 MB, beats 57.14%.
/// ---
/// Complexity Analysis:
/// O(n), O(1) space.
/// </summary>
[TestFixture(Description = "Medium" + "https://leetcode.com/problems/correct-a-binary-tree/")]
public class N1660_Medium_CorrectABinaryTree
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(new [] { 1, 2, 1, 2, 1, 1, 1 }, 5);
        yield return new TestCaseData(new [] { 2, 3, 4, 5, 6 }, 3);
        yield return new TestCaseData(new [] { 1, 2, 3, 1, 4, 5, 1 }, 5);
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int?[] nums, int expected)
    {
        var root = nums.BuildTree() ?? throw new ArgumentException("Root is null. Tree wa not built.");
        
        var ret = CorrectBinaryTree(root);
        Assert.That(ret, Is.EqualTo(expected), $"Result calculated incorrectly.");
    }
    
    public TreeNode CorrectBinaryTree(TreeNode root)
    {
        return root;
    }
}