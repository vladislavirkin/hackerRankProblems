# LeetCode test fixture template

## Rider setup

In Rider's **Settings → Editor → File Templates**, copy the C# **Class**
template and name the copy **LeetCode test fixture**. Replace its body with
the following, keeping the copied `CLASS` parameter and its filename macro.
Save to the **Solution team-shared** layer to share it with this solution.

```csharp
using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Describe the problem and the approach here.
/// </summary>
[TestFixture(Description = "Difficulty" + "https://leetcode.com/problems/problem-slug/")]
public class $CLASS$
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        // Add test cases with inputs and expected results.
        yield break;
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(/* Add inputs and expected result. */)
    {
        // Call the solution and assert the result.
    }

    // Add the solution method here.
    $END$
}
```

Once saved, select **LeetCode test fixture** from the New menu in
`LeetCodeProblems` and enter the full class name as the filename.

## Manual template

Create a C# file in `LeetCodeProblems` named `N00000_Difficulty_ProblemName.cs`.
Replace `00000` with the problem number padded to five digits, `Difficulty`
with `Easy`, `Medium`, or `Hard`, and `ProblemName` with the PascalCase title.
Use the same name for the class. Replace the summary and URL with the current
problem's details, then add its test cases and solution.

```csharp
using System.Collections.Generic;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Describe the problem and the approach here.
/// </summary>
[TestFixture(Description = "Difficulty" + "https://leetcode.com/problems/problem-slug/")]
public class N00000_Difficulty_ProblemName
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        // Add test cases with inputs and expected results.
        yield break;
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(/* Add inputs and expected result. */)
    {
        // Call the solution and assert the result.
    }

    // Add the solution method here.
}
```