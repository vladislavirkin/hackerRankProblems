using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems.Helpers;

public static class Helper
{
    public static string ToString(this int[][] matrix)
    {
        var sb = new StringBuilder();
        foreach (var i in matrix)
        {
            var s = string.Empty;
            foreach (var j in i)
                s += j + " ";

            sb.Append('\n');
            sb.Append(s);
        }
        return sb.ToString();
    }

    public static IEnumerable<TestCaseData> TestSource___ArrayInt()
    {
        yield return new TestCaseData(new [] {7,1,5,3,6,4}, 5);
        yield return new TestCaseData(new [] {7,6,4,3,1}, 0);
    }
    
    public static IEnumerable<TestCaseData> TestSource___ArrayArray()
    {
        yield return new TestCaseData(new [] {1, 2, 4},  new [] {1, 1, 2, 3, 4, 4});
        yield return new TestCaseData(Array.Empty<int>(), Array.Empty<int>());
        yield return new TestCaseData(Array.Empty<int>(), new [] {0});
    }
    
    public static IEnumerable<TestCaseData> TestSource___GridInt()
    {
        yield return new TestCaseData(new [] {new [] {2,4}, new [] {6,8}}, 4);
        yield return new TestCaseData(new [] {new [] {1,5}, new [] {2,3}}, 5);
        yield return new TestCaseData(new [] {new [] {1,2}, new [] {3,4}}, -1);
        yield return new TestCaseData(new [] {new [] {146}}, 0);
        yield return new TestCaseData(new [] {new [] {1,1,10000}}, 1);
    }
    
    public static IEnumerable<TestCaseData> TestSource___StringBool()
    {
        yield return new TestCaseData("()", true);
        yield return new TestCaseData("()[]{}", true);
        yield return new TestCaseData("(}", false);
        yield return new TestCaseData("([])", true);
        yield return new TestCaseData("([)]", false);
    }
}