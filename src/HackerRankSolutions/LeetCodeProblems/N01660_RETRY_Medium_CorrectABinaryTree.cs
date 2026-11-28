using System;
using System.Collections.Generic;
using HackerRankSolutions.LeetCodeProblems.Helpers.TreeNode;
using NUnit.Framework;

namespace HackerRankSolutions.LeetCodeProblems;

/// <summary>
/// # Main idea:
/// Right-first BFS || DFS || BFS followed by DFS.
/// <see cref="CorrectBinaryTree_BFS"/>
/// Traverse each level from right to left, keeping each node's parent in the queue.
/// If a node's right child is already in the current level's visited set,
/// remove that node from its parent and return the root.
/// ---
/// RT = 160 ms, beats 6.67%.
/// M = 63.18 MB, beats 40.00%.
/// ---
/// Complexity Analysis:
/// time: O(n);
/// space: O(n);
/// Expected O(n) time and O(n) space, assuming unique node values.
/// Node hashing is constant-time; the queue and visited set use O(n) space.
/// Hash set collisions can lead to O(n²) worst-case time.
/// <see cref="CorrectBinaryTree_DFS"/>
/// Traverse the tree with DFS, visiting right children before left children.
/// Track visited nodes; if a node's right child was already visited, remove that node and its subtree.
/// ---
/// RT = 118 ms, beats 100.00%.
/// M = 60.90 MB, beats 96.67%.
/// ---
/// Complexity Analysis:
/// time: O(n);
/// space: O(n);
/// Expected O(n) time and O(n) space, assuming unique node values.
/// Node hashing is constant-time; the visited set and recursion use O(n) space.
/// Hash set collisions can lead to O(n²) worst-case time.
/// <see cref="CorrectBinaryTree_Mine"/>
/// Use BFS to find the node whose right pointer points to another node on the same level.
/// Then use DFS to find its parent and remove the invalid node and its subtree.
/// ---
/// RT = 129 ms, beats 93.33%.
/// M = 61.96 MB, beats 43.33%.
/// ---
/// Complexity Analysis:
/// O(n²), O(n) space.
/// O(n²) time in the worst case because each level membership check scans a list;
/// O(n) space for the BFS queue, level list, and DFS recursion.
/// </summary>
[TestFixture(Description = "Medium" + "https://leetcode.com/problems/correct-a-binary-tree/")]
public class N01660_RETRY_Medium_CorrectABinaryTree
{
    public static IEnumerable<TestCaseData> TestSource()
    {
        yield return new TestCaseData(new int?[] { 1, 2, 3 }, 2, 3, new int?[] { 1, null, 3});
        yield return new TestCaseData(new int?[] { 8, 3, 1, 7, null, 9, 4, 2, null, null, null, 5, 6 }, 7, 4, new int?[] { 8, 3, 1, null, null, 9, 4, null, null, 5, 6 } );
    }

    [Test]
    [TestCaseSource(nameof(TestSource))]
    public void Solve(int?[] nums, int from, int to, int?[] expected)
    {
        var root = nums.BuildTree(from, to) ?? throw new ArgumentException("Root is null. Tree wa not built.");
        root.Print();
        var expectedTree = expected.BuildTree() ?? throw new ArgumentException("Expected is null. Tree wa not built.");
        
        // var ret = CorrectBinaryTree_BFS(root);
        // var ret = CorrectBinaryTree_DFS(root);
        var ret = CorrectBinaryTree_Mine(root);
        Assert.That(ret, Is.EqualTo(expectedTree), $"Result calculated incorrectly.");
    }
    
    public TreeNode CorrectBinaryTree_BFS(TreeNode root)
    {
        // Queue for BFS. Every element stores [node, parent]
        Queue<(TreeNode, TreeNode)> q = new Queue<(TreeNode, TreeNode)>();
        q.Enqueue((root, null));

        // Traverse Level by Level
        while (q.Count > 0)
        {
            // Nodes in the current level
            int n = q.Count;

            // Hash Set to store nodes of the current level
            HashSet<TreeNode> visited = new HashSet<TreeNode>();

            // Traverse all nodes in the current level
            for (int i = 0; i < n; i++)
            {
                // Pop the node and its parent from the queue
                (TreeNode node, TreeNode parent) = q.Dequeue();
                
                // If node.right is already visited, then node is defective
                if (visited.Contains(node.right))
                {
                    // Replace the child of node's parent with null and return the root
                    if (parent.left == node)
                        parent.left = null;
                    else
                        parent.right = null;
                    
                    return root;
                }

                // Add node to visited
                visited.Add(node);

                // Add child in queue for traversal in next level
                // They won't get popped in this level because of "n"
                // Add the right child first, so that we can explore right to left
                if (node.right != null)
                    q.Enqueue((node.right, node));
                if (node.left != null)
                    q.Enqueue((node.left, node));
            }
        }

        // For the sake of compilation
        return root;
    }
    
    public TreeNode CorrectBinaryTree_DFS(TreeNode root)
    {
        HashSet<TreeNode> visited = new();
        return Dfs(root, visited);
    }

    private TreeNode Dfs(TreeNode node, HashSet<TreeNode> visited)
    {
        if (node == null)
            return null;

        if (node.right != null && visited.Contains(node.right))
            return null;

        visited.Add(node);

        node.right = Dfs(node.right, visited);
        node.left = Dfs(node.left, visited);

        return node;
    }
    
    public TreeNode CorrectBinaryTree_Mine(TreeNode root)
    {
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        int found = -1;
        
        while (queue.Count > 0)
        {
            int levelSize = queue.Count;
            var currentLevel = new List<TreeNode?>();

            for (int i = 0; i < levelSize; i++)
            {
                TreeNode node = queue.Dequeue();
                currentLevel.Add(node);

                if (node.left != null)
                    queue.Enqueue(node.left);
                if (node.right != null)
                    queue.Enqueue(node.right);
            }

            for (int i = 0; i < currentLevel.Count; i++)
            {
                if (currentLevel[i]?.right != null && currentLevel.Contains(currentLevel[i]?.right!))
                {
                    found = currentLevel[i]!.val;
                    break;
                }
            }

            if (found != -1)
                break;
        }
        
        FixNode(ref root, found);
        return root;
    }
    
    private static bool FixNode(ref TreeNode? root, int target)
    {
        if (root == null)
            return false;
        if (root.left?.val == target)
        {
            root.left = null;
            return true;
        }
        if (root.right?.val == target)
        {
            root.right = null;
            return true;
        }
        
        return FixNode(ref root.left, target) || FixNode(ref root.right, target);
    }
}