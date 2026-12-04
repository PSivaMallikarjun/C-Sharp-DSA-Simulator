namespace AlgoWeave.DsaSimulator.Services;

public sealed record DsaExample(string Question, string Answer);

public static class DsaCorpus
{
    public static IReadOnlyList<DsaExample> Examples { get; } =
    [
        new("How does two sum work?", "Scan once with a dictionary. Before storing each value, look for target minus value. This takes O(n) time and O(n) space."),
        new("How do I reverse an array?", "Use two pointers at the ends. Swap their values and move inward until they meet. This takes O(n) time and O(1) extra space."),
        new("Explain binary search.", "On a sorted array, compare the middle value with the target and discard half of the remaining range. This takes O(log n) time and O(1) space."),
        new("What is merge sort?", "Split the array in half, sort each half recursively, then merge the sorted halves. It takes O(n log n) time and O(n) extra space."),
        new("When should I use quicksort?", "Quicksort partitions values around a pivot and sorts each side. Average time is O(n log n); worst-case time is O(n squared)."),
        new("How can I find a maximum subarray?", "Use Kadane's algorithm. Extend the current sum or restart at the current value, while tracking the largest sum. Time is O(n), space O(1)."),
        new("How do sliding windows help?", "Maintain a window with two pointers and update its state as the boundaries move. Many contiguous-subarray problems then take O(n) time."),
        new("What is a prefix sum?", "Store cumulative totals so a range sum is the difference of two prefix values. Building the array takes O(n), and each range query takes O(1)."),
        new("How do I detect a linked list cycle?", "Use slow and fast pointers. If they meet, a cycle exists; if the fast pointer reaches null, there is no cycle. Time O(n), space O(1)."),
        new("How does a stack work?", "A stack is last-in, first-out. Push and pop at the top are O(1); use it for parsing, undo history, and depth-first traversal."),
        new("How does a queue work?", "A queue is first-in, first-out. Enqueue at the back and dequeue at the front in O(1) with a linked list or circular buffer."),
        new("How do I check balanced brackets?", "Push each opening bracket. For a closing bracket, require the matching opener at the top. The string is balanced when no mismatch occurs and the stack is empty."),
        new("What is a binary tree traversal?", "Preorder visits node, left, right. Inorder visits left, node, right. Postorder visits left, right, node. Each traversal is O(n)."),
        new("How do I find a tree's maximum depth?", "Recursively return zero for an empty node and one plus the larger child depth. Every node is visited once, so time is O(n)."),
        new("When do I use breadth-first search?", "BFS uses a queue to visit vertices level by level. It finds shortest paths in unweighted graphs in O(V + E) time."),
        new("When do I use depth-first search?", "DFS explores one path before backtracking, using recursion or a stack. It runs in O(V + E) time and supports cycle and component checks."),
        new("How does Dijkstra's algorithm work?", "For non-negative edge weights, repeatedly settle the unvisited vertex with the smallest distance and relax its outgoing edges. With a binary heap it is O((V + E) log V)."),
        new("What is topological sorting?", "For a directed acyclic graph, use indegrees and a queue, or DFS finishing order, to produce a valid dependency order in O(V + E) time."),
        new("How do I count islands in a grid?", "Scan each cell. When an unvisited land cell appears, run BFS or DFS and mark the whole component. Time is O(rows times columns)."),
        new("How can I test graph bipartiteness?", "Color each component with two colors using BFS. If an edge joins equal colors, the graph is not bipartite. Time is O(V + E)."),
        new("What is dynamic programming?", "Dynamic programming stores answers to overlapping subproblems. Define a state, recurrence, base case, and evaluation order before coding."),
        new("How do I compute Fibonacci efficiently?", "Use two rolling values from F(0) and F(1), updating through n. This takes O(n) time and O(1) space."),
        new("How does coin change work?", "Let dp[a] be the fewest coins needed for amount a. For each coin, update reachable amounts from that coin upward. Time is O(amount times coin count)."),
        new("How do I solve 0/1 knapsack?", "Use dp[c] for the best value at capacity c. Process capacities downward for each item so it is used at most once. Time is O(items times capacity)."),
        new("What is longest common subsequence?", "For prefixes of two strings, extend the diagonal on a match; otherwise take the larger top or left state. Time and space are O(m times n)."),
        new("How does a trie support prefix search?", "Store characters along paths from a root. Lookup and prefix checks take O(length of the key), independent of the number of stored words."),
        new("How do I find the top k values?", "Maintain a min-heap of at most k values. Replace its minimum when a larger value arrives. Time is O(n log k), space O(k)."),
        new("What is union find?", "Disjoint-set union tracks connected components. Path compression and union by rank give nearly constant amortized operations."),
        new("How does backtracking work?", "Choose an option, recurse, then undo the choice. Prune partial states that cannot lead to a valid answer."),
        new("How do I solve a maze?", "Model cells as graph vertices and legal moves as edges. Use BFS for a shortest unweighted route, marking cells when enqueued."),
        new("How can I detect a cycle in a directed graph?", "Use DFS states unvisited, active, and complete. Reaching an active node reveals a back edge and therefore a cycle."),
        new("How does a heap sort work?", "Build a max heap, repeatedly move its root to the array end, and restore the heap. Time is O(n log n), space O(1)."),
        new("How do I find a string palindrome?", "Compare matching characters from both ends and move inward. Stop on a mismatch. Time is O(n), extra space O(1)."),
        new("What is an amortized array append?", "Dynamic arrays occasionally resize by a factor. A single append can cost O(n), but append over a long sequence is O(1) amortized."),
        new("How do I implement an LRU cache?", "Combine a hash map with a doubly linked list. The map locates entries and the list tracks recency, enabling O(1) get and put."),
        new("How does a monotonic stack help?", "Keep values in increasing or decreasing order. Popping each index at most once solves next-greater and histogram problems in O(n)."),
        new("What is a segment tree?", "A segment tree stores summaries for intervals. It supports point updates and range queries in O(log n) time."),
        new("How do I solve a shortest path with negative edges?", "Use Bellman-Ford to relax all edges V minus one times, then check for another improvement to detect a negative cycle."),
        new("When should I use a hash set?", "Use a hash set for fast membership and deduplication. Expected lookup, insert, and remove are O(1), with O(n) storage."),
        new("How do I rotate an array?", "Normalize the shift modulo array length, reverse the whole array, then reverse each partition. This takes O(n) time and O(1) space."),
    ];
}
