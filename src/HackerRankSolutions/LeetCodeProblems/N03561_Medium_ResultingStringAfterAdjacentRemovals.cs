using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Loop && Stack.
/// <see cref="ResultingString"/>
/// For each char from the string peek previous from stack and check if it is pair.
/// ---
/// Performance:
/// RT = 88 ms, beats -%.
/// M = 62.83 MB, beats 25.00%.
/// ---
/// Complexity Analysis:
/// Time: O(n);
/// Space: O(n).
/// <see cref="ResultingString_Runtime"/>
/// Use array for increasing time.
/// ---
/// Performance:
/// RT = 60 ms, beats 50.00%.
/// M = 61.09 MB, beats 75.00%.
/// ---
/// Complexity Analysis:
/// Time: O(n);
/// Space: O(n).
/// <see cref="ResultingString_BestRuntime"/>
/// Reuse string for read and write pointers.
/// ---
/// Performance:
/// RT = 39 ms, beats 100.00%.
/// M = 60.99 MB, beats 75.00%.
/// ---
/// Complexity Analysis:
/// Time: O(n);
/// Space: O(n).
/// </summary>
[TestFixture(Description = "Medium" + "https://leetcode.com/problems/resulting-string-after-adjacent-removals/")]
public class N03561_Medium_ResultingStringAfterAdjacentRemovals
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData("abc", "c");
        yield return new TestCaseData("adcb", "");
        yield return new TestCaseData("zadb", "db");
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(string s, string expected)
    {
        var ret = ResultingString(s);
        Assert.That(ret, Is.EqualTo(expected), "Result calculated incorrectly.");
    }

    public string ResultingString(string s)
    {
        var ret = new Stack<char>();

        foreach (var c in s)
        {
            if (ret.Count == 0 || !IsPair(c, ret.Peek()))
            {
                ret.Push(c);
            }
            else
            {
                ret.Pop();
            }
        }
        
        return string.Join("", ret.Reverse());
    }
    
    private bool IsPair(char a, char b)
    {
        if (a == 'z' && b == 'a')
            return true;
        if (b == 'z' && a == 'a')
            return true;
        
        return (char)(a + 1) == b || (char)(b + 1) == a;
    }
    
    public string ResultingString_BestRuntime(string s)
    {
        if (string.IsNullOrEmpty(s))
            return s;

        char[] chars = s.ToCharArray();
        int w = 1;

        for (int r = 1; r < chars.Length; r++)
        {
            int diff = w > 0 ? Math.Abs(chars[w - 1] - chars[r]) : 0;
            if (diff == 1 || diff == 25)
                w--;
            else
                chars[w++] = chars[r];
        }

        return new string(chars, 0, w);
    }
    
    public string ResultingString_Runtime(string s)
    {
        var ret = new char[s.Length];
        int top = 0;
        foreach (var c in s)
        {
            int d = top > 0 ? (ret[top-1] - c) % 26 : 0;
            if (d < 0)
                d+=26;
            if( top > 0 && ( d == 1 || d == 25 ))
                top--;
            else
                ret[top++] = c;
        }
        return new string(ret,0,top);
    }
}