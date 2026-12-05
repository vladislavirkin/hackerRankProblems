# Create LeetCode test fixture template

Need to create a template for leetcode problems. And add this template to templates list, not only my machine.
The template should include:
1. namespace - HackerRankSolutions.LeetCodeProblems;
2. Summary - example
```
/// <summary>
/// # Main idea:
/// Description idea.
/// <see cref="Method"/>
/// Extra explantion.
/// ---
/// Perfomance:
/// RT = 00 ms, beats 000.00%.
/// M = 00.00 MB, beats 00.00%.
/// ---
/// Complexity Analysis:
/// Time: O(1);
/// Space: O(1).
/// </summary>
```
3. Name - pattern - N_Number_Difficulty_TaskName.
example - N03884_Easy_FirstMatchingCharacterFromBothEnds
4. TestFixture attribute with description.
example - [TestFixture(Description = "Easy" + "https://leetcode.com/problems/first-matching-character-from-both-ends/")]
5. Boilerplate for each task - 
```csharp
public static IEnumerable<TestCaseData> TestSource()
{
    // Add test cases with inputs and expected results.
    yield break;
}

[Test]
[TestCaseSource(nameof(TestSource))]
public void Solve(int expected)
{
    var ret = Method();
    Assert.That(ret, Is.EqualTo(expected), $"Result calculated incorrectly.");
}

public void Method()
{
}
```