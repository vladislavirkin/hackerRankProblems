using System.Collections.Generic;
using System.Text;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Loop && shift.
/// <see cref="ReplaceDigits"/>
/// .
/// ---
/// Performance:
/// RT = 00 ms, beats 100.00%.
/// M = 39.06 MB, beats 52.38%.
/// ---
/// Complexity Analysis:
/// Time: O(n);
/// Space: O(n).
/// </summary>
[TestFixture(Description = "Easy" + "https://leetcode.com/problems/replace-all-digits-with-characters/")]
public class N01844_Easy_ReplaceAllDigitsWithCharacters
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData("a1c1e1", "abcdef");
        yield return new TestCaseData("a1b2c3d4e", "abbdcfdhe");
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(string s, string expected)
    {
        var ret = ReplaceDigits(s);
        Assert.That(ret, Is.EqualTo(expected), "Result calculated incorrectly.");
    }

    public string ReplaceDigits(string s)
    {
        var ret = new StringBuilder(s);
        for (int i = 1; i < s.Length; i+=2)
            ret[i] = Shift(s[i - 1], s[i] - '0');

        return ret.ToString();
    }

    private char Shift(char c, int x)
    {
        string alphabet = "abcdefghijklmnopqrstuvwxyz";
        return alphabet[(alphabet.IndexOf(c) + x) % 26];
    }
}