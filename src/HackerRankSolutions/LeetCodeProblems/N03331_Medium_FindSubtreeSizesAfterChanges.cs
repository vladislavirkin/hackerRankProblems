using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Sort + solve cases || without sorting, but saving 3 max and 3 min elements
/// <see cref="MinimizeSum"/>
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
[TestFixture(Description = "Medium" + "https://leetcode.com/problems/find-subtree-sizes-after-changes/")]
public class N03331_Medium_FindSubtreeSizesAfterChanges
{
    
}