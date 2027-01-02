using System.Collections.Generic;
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
[Ignore("WIP")]
[TestFixture(Description = "Easy" + "https://leetcode.com/problems/maximum-subarray-with-equal-products/")]
public class N03411_WIP_Easy_MaximumSubarrayWithEqualProducts
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(new [] { 1, 2, 1, 2, 1, 1, 1 }, 5);
        yield return new TestCaseData(new [] { 2, 3, 4, 5, 6 }, 3);
        yield return new TestCaseData(new [] { 1, 2, 3, 1, 4, 5, 1 }, 5);
        yield return new TestCaseData(new [] { 1, 3, 3 }, 2);
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int[] nums, int expected)
    {
        var ret = MaxLength(nums);
        Assert.That(ret, Is.EqualTo(expected), $"Result calculated incorrectly.");
    }
    
    public int MaxLength(int[] nums)
    {
        var ret = 0;
        
        var dict = new Dictionary<int, int>();

        var prod = 1;
        var gcd = 1;
        var lcm = 1;

        var length = 0;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 1)
            {
                length++;
                continue; 
            }
               
            

        }

        return ret;
    }

    private static int[] ToDivisors(int n)
    {
        if (n == 4)
        {
            return new[] { 2 };
        }

        if (n == 6)
            return new[] { 2, 3 };
        if (n == 8)
            return new[] { 2 };
        if (n == 9)
            return new[] { 3 };
        if (n == 10)
            return new[] { 2, 5 };
        
        return new[] { n };
    }
}