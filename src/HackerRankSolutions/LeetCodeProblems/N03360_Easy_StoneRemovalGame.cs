using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// If-else || loop.
/// <see cref="CanAliceWin"/>
/// While.
/// ---
/// RT = 0 ms, beats 100.00%.
/// M = 29.97 MB, beats 88.89%.
/// ---
/// Complexity Analysis:
/// O(1), O(1) space.
/// <see cref="CanAliceWin_First"/>
/// If-else.
/// ---
/// RT = 0 ms, beats 100.00%.
/// M = 30.26 MB, beats 44.44%.
/// ---
/// Complexity Analysis:
/// O(1), O(1) space.
/// </summary>
[TestFixture(Description = "Easy" + "https://leetcode.com/problems/stone-removal-game/")]
public class N03360_Easy_StoneRemovalGame
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(12, true);
        yield return new TestCaseData(1, false);
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int n, bool expected)
    {
        var ret = CanAliceWin(n);
        Assert.That(ret, Is.EqualTo(expected), $"Result calculated incorrectly.");
    }
    
    public bool CanAliceWin(int n)
    {
        int current = n; //текущее число камней в куче
        int number_id = 0; //номер игрока, кто ходит сейчас, первая Алиса
        int rate = 10; // ставка, которую вычитаем из кучи

        while(current - rate >= 0)
        {
            current -= rate;
            number_id++;
            rate--;
            
        }
        return number_id % 2 > 0;
    }
    
    public bool CanAliceWin_First(int n)
    {
        if (n < 10)
            return false;
        
        if (n < 19)
            return true;
        
        if (n < 27)
            return false;
        
        if (n < 34)
            return true;
        
        if (n < 40)
            return false;
        
        if (n < 45)
            return true;
        
        if (n < 49)
            return false;
        
        return true;
    }
}