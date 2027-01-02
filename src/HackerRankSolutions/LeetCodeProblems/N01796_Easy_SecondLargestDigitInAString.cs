using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Single pass, tracking the largest and second-largest distinct digits.
/// <see cref="SecondHighest"/>
/// Just check.
/// ---
/// Performance:
/// RT = 01 ms, beats 97.56%.
/// M = 39.22 MB, beats 41.46%.
/// ---
/// Complexity Analysis:
/// Time: O(length(s));
/// Space: O(1).
/// </summary>
[TestFixture(Description = "Easy" + "https://leetcode.com/problems/second-largest-digit-in-a-string/")]
public class N01796_Easy_SecondLargestDigitInAString
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData("dfa12321afd", 2);
        yield return new TestCaseData("abc11111", -1);
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(string s, int expected)
    {
        var ret = SecondHighest(s);
        Assert.That(ret, Is.EqualTo(expected), "Result calculated incorrectly.");
    }

    public int SecondHighest(string s)
    {
        var max = -1;
        var ret = -1;
        
        foreach (var ch in s)
        {
            if (!char.IsDigit(ch))
                continue; 
            
            var num = ch - '0';
            if (num > max)
            {
                ret = max;
                max = num;
                continue;
            }

            if (num > ret && num < max)
                ret = num; 
        }
        
        return ret;
    }
}