using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems.Helpers.TreeNode;

[TestFixture]
public class TreeNodeTests
{
    [Test]
    public void EqualsComparesAllNodesAndStructure()
    {
        var tree = new TreeNode(1, new TreeNode(2, new TreeNode(4)), new TreeNode(3, null, new TreeNode(5)));
        var equal = new TreeNode(1, new TreeNode(2, new TreeNode(4)), new TreeNode(3, null, new TreeNode(5)));
        var differentLeft = new TreeNode(1, new TreeNode(2, new TreeNode(6)), new TreeNode(3, null, new TreeNode(5)));
        var differentRight = new TreeNode(1, new TreeNode(2, new TreeNode(4)), new TreeNode(3, null, new TreeNode(6)));
        var differentStructure = new TreeNode(1, new TreeNode(2, new TreeNode(4)), new TreeNode(3, new TreeNode(5)));

        Assert.That(tree.Equals(equal), Is.True);
        Assert.That(tree.GetHashCode(), Is.EqualTo(equal.GetHashCode()));
        Assert.That(tree.Equals(differentLeft), Is.False);
        Assert.That(tree.Equals(differentRight), Is.False);
        Assert.That(tree.Equals(differentStructure), Is.False);
        Assert.That(tree.Equals(null), Is.False);
    }

    [Test]
    public void HashCodeDoesNotDependOnDescendants()
    {
        var root = new TreeNode(1, new TreeNode(2), new TreeNode(3));
        var hash = root.GetHashCode();

        root.left!.val = 42;
        root.right = null;

        Assert.That(root.GetHashCode(), Is.EqualTo(hash));
    }
}