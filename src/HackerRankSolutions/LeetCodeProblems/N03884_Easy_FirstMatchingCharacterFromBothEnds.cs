using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Loop up to mid.
/// <see cref="FirstMatchingIndex"/>
/// 1 loop through array.
/// ---
/// RT = 0 ms, beats 100.00%.
/// M = 40.20 MB, beats 19.35%.
/// ---
/// <see cref="FirstMatchingIndex_Memory"/>
/// 1 loop through array + GC.Collect().
/// ---
/// RT = 75 ms, beats -.
/// M = 38.50 MB, beats 100.00%.
/// ---
/// Complexity Analysis:
/// O(n), O(1) space.
/// </summary>
[TestFixture(Description = "Easy" + "https://leetcode.com/problems/first-matching-character-from-both-ends/")]
public class N03884_Easy_FirstMatchingCharacterFromBothEnds
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData("abcacbd", 1);
        yield return new TestCaseData("abc", 1);
        yield return new TestCaseData("abcdab", -1);
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(string s, int expected)
    {
        var ret = FirstMatchingIndex(s);
        Assert.That(ret, Is.EqualTo(expected), $"Result calculated incorrectly.");
    }

    public int FirstMatchingIndex(string s)
    {
        var ret = -1;
        var n = s.Length;
        
        for (var i = 0; i < n / 2 + 1; i++)
        {
            if (s[i] == s[n - i - 1])
            {
                ret = i;
                break;
            }
        }

        return ret;
    }
    
    public int FirstMatchingIndex_Memory(string s)
    {
        var ret = -1;
        var n = s.Length;
        
        for (var i = 0; i < n / 2 + 1; i++)
        {
            if (s[i] == s[n - i - 1])
            {
                ret = i;
                break;
            }
        }
        
        // For memory time performance increasing.
        GC.Collect();

        return ret;
    }
}