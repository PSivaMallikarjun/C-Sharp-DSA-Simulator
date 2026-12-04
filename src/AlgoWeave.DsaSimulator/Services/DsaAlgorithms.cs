using System.Text;
using System.Text.RegularExpressions;

namespace AlgoWeave.DsaSimulator.Services;

public sealed record AlgorithmCard(
    string Id,
    string Category,
    string Name,
    string Summary,
    string Complexity,
    string ExampleInput,
    string InputHint,
    string Code);

public sealed record AlgorithmRunResult(bool Succeeded, string Output, string Trace);

public static partial class DsaAlgorithms
{
    public static IReadOnlyList<AlgorithmCard> Catalog { get; } =
    [
        new("two-sum", "Arrays", "Two Sum", "Find two values that add up to a target.", "O(n) time · O(n) space", "2, 7, 11, 15 | target=9", "Integers, then | target=number", """
            var seen = new Dictionary<int, int>();
            for (var i = 0; i < values.Length; i++)
            {
                var needed = target - values[i];
                if (seen.TryGetValue(needed, out var index))
                    return [index, i];
                seen[values[i]] = i;
            }
            return [];
            """),
        new("reverse-array", "Arrays", "Reverse an Array", "Swap values from both ends until pointers meet.", "O(n) time · O(1) space", "3, 8, 1, 6, 2", "Comma-separated integers", """
            var left = 0;
            var right = values.Length - 1;
            while (left < right)
            {
                (values[left], values[right]) = (values[right], values[left]);
                left++;
                right--;
            }
            """),
        new("binary-search", "Search", "Binary Search", "Find a target in a sorted array by halving the range.", "O(log n) time · O(1) space", "1, 3, 5, 7, 9 | target=7", "Sorted integers, then | target=number", """
            var low = 0;
            var high = values.Length - 1;
            while (low <= high)
            {
                var middle = low + (high - low) / 2;
                if (values[middle] == target) return middle;
                if (values[middle] < target) low = middle + 1;
                else high = middle - 1;
            }
            return -1;
            """),
        new("quick-sort", "Sorting", "Quick Sort", "Partition around a pivot, then sort each side.", "Average O(n log n) · worst O(n²)", "9, 2, 7, 4, 1, 6", "Comma-separated integers", """
            void QuickSort(int[] values, int low, int high)
            {
                if (low >= high) return;
                var pivot = Partition(values, low, high);
                QuickSort(values, low, pivot - 1);
                QuickSort(values, pivot + 1, high);
            }
            """),
        new("max-subarray", "Arrays", "Maximum Subarray", "Track the best contiguous sum with Kadane's algorithm.", "O(n) time · O(1) space", "-2, 1, -3, 4, -1, 2, 1, -5, 4", "Comma-separated integers", """
            var best = values[0];
            var endingHere = values[0];
            for (var i = 1; i < values.Length; i++)
            {
                endingHere = Math.Max(values[i], endingHere + values[i]);
                best = Math.Max(best, endingHere);
            }
            return best;
            """),
        new("balanced-brackets", "Stacks & Queues", "Balanced Brackets", "Use a stack to match each closing bracket.", "O(n) time · O(n) space", "([{}])", "A string containing brackets", """
            foreach (var character in text)
            {
                if (IsOpening(character)) stack.Push(character);
                else if (!Matches(stack, character)) return false;
            }
            return stack.Count == 0;
            """),
        new("tree-inorder", "Trees", "Tree Inorder", "Visit left subtree, node, then right subtree.", "O(n) time · O(h) space", "4, 2, 6, 1, 3, 5, 7", "Level-order integers (complete tree)", """
            void Inorder(int index)
            {
                if (index >= values.Length) return;
                Inorder(2 * index + 1);
                result.Add(values[index]);
                Inorder(2 * index + 2);
            }
            """),
        new("breadth-first-search", "Graphs", "Breadth-First Search", "Visit graph vertices level by level from a start node.", "O(V + E) time · O(V) space", "A:B, A:C, B:D, C:E | start=A", "Undirected edges A:B, then | start=A", """
            var queue = new Queue<string>();
            var visited = new HashSet<string> { start };
            queue.Enqueue(start);
            while (queue.TryDequeue(out var node))
                foreach (var next in graph[node])
                    if (visited.Add(next)) queue.Enqueue(next);
            """),
        new("fibonacci", "Dynamic Programming", "Fibonacci", "Build the sequence using two rolling values.", "O(n) time · O(1) space", "10", "An integer from 0 to 92", """
            long previous = 0;
            long current = 1;
            for (var i = 2; i <= n; i++)
                (previous, current) = (current, previous + current);
            return n == 0 ? 0 : current;
            """),
        new("coin-change", "Dynamic Programming", "Coin Change", "Find the minimum number of coins for an amount.", "O(amount × coins) time · O(amount) space", "1, 2, 5 | amount=11", "Coin values, then | amount=number", """
            var dp = Enumerable.Repeat(amount + 1, amount + 1).ToArray();
            dp[0] = 0;
            for (var value = 1; value <= amount; value++)
                foreach (var coin in coins)
                    if (coin <= value) dp[value] = Math.Min(dp[value], dp[value - coin] + 1);
            return dp[amount] > amount ? -1 : dp[amount];
            """),
        new("longest-common-subsequence", "Strings", "Longest Common Subsequence", "Use a 2D dynamic program over two strings.", "O(m × n) time · O(m × n) space", "ABCBDAB | BDCABA", "Two strings separated by |", """
            if (left[i - 1] == right[j - 1])
                dp[i, j] = dp[i - 1, j - 1] + 1;
            else
                dp[i, j] = Math.Max(dp[i - 1, j], dp[i, j - 1]);
            """),
    ];

    public static AlgorithmRunResult Run(string id, string input)
    {
        return id switch
        {
            "two-sum" => RunTwoSum(input),
            "reverse-array" => RunReverse(input),
            "binary-search" => RunBinarySearch(input),
            "quick-sort" => RunQuickSort(input),
            "max-subarray" => RunMaxSubarray(input),
            "balanced-brackets" => RunBalancedBrackets(input),
            "tree-inorder" => RunTreeInorder(input),
            "breadth-first-search" => RunBreadthFirstSearch(input),
            "fibonacci" => RunFibonacci(input),
            "coin-change" => RunCoinChange(input),
            "longest-common-subsequence" => RunLongestCommonSubsequence(input),
            _ => new(false, "Choose an algorithm from the catalogue first.", string.Empty),
        };
    }

    private static AlgorithmRunResult RunTwoSum(string input)
    {
        if (!TryParseTargetArray(input, out var values, out var target, out var error))
            return new(false, error, string.Empty);
        var seen = new Dictionary<int, int>();
        for (var index = 0; index < values.Length; index++)
        {
            var needed = (long)target - values[index];
            if (needed is >= int.MinValue and <= int.MaxValue
                && seen.TryGetValue((int)needed, out var match))
                return new(true, $"Indices [{match}, {index}] contain {values[match]} + {values[index]} = {target}.", "One pass stores each prior value and its index in a hash map.");
            seen[values[index]] = index;
        }

        return new(true, $"No pair in [{string.Join(", ", values)}] adds to {target}.", "Each value was checked against the complement target - value.");
    }

    private static AlgorithmRunResult RunReverse(string input)
    {
        if (!TryParseIntegerList(input, out var values, out var error)) return new(false, error, string.Empty);
        Array.Reverse(values);
        return new(true, $"[{string.Join(", ", values)}]", "Two pointers swap the outer values and move inward.");
    }

    private static AlgorithmRunResult RunBinarySearch(string input)
    {
        if (!TryParseTargetArray(input, out var values, out var target, out var error)) return new(false, error, string.Empty);
        if (!values.SequenceEqual(values.Order())) return new(false, "Binary search needs values sorted in ascending order.", string.Empty);

        var low = 0;
        var high = values.Length - 1;
        while (low <= high)
        {
            var middle = low + (high - low) / 2;
            if (values[middle] == target) return new(true, $"Target {target} found at index {middle}.", $"Each comparison discarded half of the remaining range. Final range: [{low}, {high}].");
            if (values[middle] < target) low = middle + 1;
            else high = middle - 1;
        }

        return new(true, $"Target {target} was not found (index -1).", "The search range became empty.");
    }

    private static AlgorithmRunResult RunQuickSort(string input)
    {
        if (!TryParseIntegerList(input, out var values, out var error)) return new(false, error, string.Empty);
        QuickSort(values, 0, values.Length - 1);
        return new(true, $"[{string.Join(", ", values)}]", "Partitioning around the final value recursively sorts each side.");
    }

    private static void QuickSort(int[] values, int low, int high)
    {
        if (low >= high) return;
        var pivot = Partition(values, low, high);
        QuickSort(values, low, pivot - 1);
        QuickSort(values, pivot + 1, high);
    }

    private static int Partition(int[] values, int low, int high)
    {
        var pivot = values[high];
        var boundary = low;
        for (var index = low; index < high; index++)
        {
            if (values[index] > pivot) continue;
            (values[boundary], values[index]) = (values[index], values[boundary]);
            boundary++;
        }
        (values[boundary], values[high]) = (values[high], values[boundary]);
        return boundary;
    }

    private static AlgorithmRunResult RunMaxSubarray(string input)
    {
        if (!TryParseIntegerList(input, out var values, out var error)) return new(false, error, string.Empty);
        long best = values[0];
        long current = values[0];
        var start = 0;
        var bestStart = 0;
        var bestEnd = 0;
        for (var index = 1; index < values.Length; index++)
        {
            if (values[index] > current + values[index])
            {
                current = values[index];
                start = index;
            }
            else current += values[index];

            if (current <= best) continue;
            best = current;
            bestStart = start;
            bestEnd = index;
        }

        return new(true, $"Maximum sum is {best}, from indices [{bestStart}, {bestEnd}].", "At each index, extend the current segment or start a new one.");
    }

    private static AlgorithmRunResult RunBalancedBrackets(string input)
    {
        var text = input.Trim();
        if (text.Length == 0) return new(false, "Enter a bracket string to check.", string.Empty);
        var matching = new Dictionary<char, char> { [')'] = '(', [']'] = '[', ['}'] = '{' };
        var stack = new Stack<char>();
        foreach (var character in text)
        {
            if (character is '(' or '[' or '{') stack.Push(character);
            else if (matching.TryGetValue(character, out var opening)
                && (stack.Count == 0 || stack.Pop() != opening))
                return new(true, "Not balanced.", $"A closing '{character}' did not match the most recent opening bracket.");
        }

        return stack.Count == 0
            ? new(true, "Balanced.", "Every closing bracket matched the most recent opening bracket.")
            : new(true, "Not balanced.", $"{stack.Count} opening bracket(s) remain.");
    }

    private static AlgorithmRunResult RunTreeInorder(string input)
    {
        if (!TryParseIntegerList(input, out var values, out var error)) return new(false, error, string.Empty);
        var result = new List<int>();
        Visit(0);
        return new(true, $"[{string.Join(", ", result)}]", "The example treats the input as a complete binary tree in level order.");

        void Visit(int index)
        {
            if (index >= values.Length) return;
            Visit(2 * index + 1);
            result.Add(values[index]);
            Visit(2 * index + 2);
        }
    }

    private static AlgorithmRunResult RunBreadthFirstSearch(string input)
    {
        var parts = input.Split('|', 2, StringSplitOptions.TrimEntries);
        if (parts.Length != 2 || !parts[1].StartsWith("start=", StringComparison.OrdinalIgnoreCase))
            return new(false, "Use edges like A:B, B:C | start=A.", string.Empty);
        var start = parts[1]["start=".Length..].Trim();
        if (start.Length == 0) return new(false, "Enter a start vertex after start=.", string.Empty);

        var graph = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var edge in parts[0].Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var vertices = edge.Split(':', 2, StringSplitOptions.TrimEntries);
            if (vertices.Length != 2 || vertices.Any(string.IsNullOrWhiteSpace))
                return new(false, $"Invalid edge '{edge}'. Use A:B.", string.Empty);
            AddEdge(vertices[0], vertices[1]);
            AddEdge(vertices[1], vertices[0]);
        }

        if (!graph.ContainsKey(start)) return new(false, $"Start vertex '{start}' does not appear in the graph.", string.Empty);
        var queue = new Queue<string>();
        var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { start };
        var order = new List<string>();
        queue.Enqueue(start);
        while (queue.TryDequeue(out var vertex))
        {
            order.Add(vertex);
            foreach (var neighbor in graph[vertex])
            {
                if (!visited.Add(neighbor)) continue;
                queue.Enqueue(neighbor);
            }
        }

        return new(true, string.Join(" → ", order), $"BFS visited {order.Count} of {graph.Count} reachable vertices.");

        void AddEdge(string from, string to)
        {
            if (!graph.TryGetValue(from, out var neighbors)) graph[from] = neighbors = [];
            if (!neighbors.Contains(to, StringComparer.OrdinalIgnoreCase)) neighbors.Add(to);
        }
    }

    private static AlgorithmRunResult RunFibonacci(string input)
    {
        if (!int.TryParse(input.Trim(), out var number) || number is < 0 or > 92)
            return new(false, "Enter an integer from 0 to 92.", string.Empty);
        long previous = 0;
        long current = 1;
        for (var index = 2; index <= number; index++)
            (previous, current) = (current, previous + current);
        var result = number == 0 ? 0 : current;
        return new(true, $"F({number}) = {result}", "Two rolling values keep the space constant.");
    }

    private static AlgorithmRunResult RunCoinChange(string input)
    {
        var parts = input.Split('|', 2, StringSplitOptions.TrimEntries);
        if (parts.Length != 2) return new(false, "Use coin values followed by | amount=number.", string.Empty);
        if (!TryParseIntegerList(parts[0], out var coins, out var error))
            return new(false, error, string.Empty);
        var amountMatch = AmountPattern().Match(parts[1]);
        if (!amountMatch.Success || !int.TryParse(amountMatch.Groups[1].Value, out var amount) || amount is < 0 or > 100_000)
            return new(false, "Enter an amount from 0 to 100000 after amount=.", string.Empty);
        if (coins.Any(coin => coin <= 0)) return new(false, "Coin values must all be positive.", string.Empty);

        var unreachable = amount + 1;
        var dp = Enumerable.Repeat(unreachable, amount + 1).ToArray();
        dp[0] = 0;
        for (var value = 1; value <= amount; value++)
        {
            foreach (var coin in coins)
            {
                if (coin <= value) dp[value] = Math.Min(dp[value], dp[value - coin] + 1);
            }
        }

        return dp[amount] == unreachable
            ? new(true, $"Amount {amount} cannot be formed from [{string.Join(", ", coins)}].", "The dynamic program marks unreachable amounts with a sentinel.")
            : new(true, $"Minimum coins for {amount}: {dp[amount]}.", "Each amount stores the best result from a smaller reachable amount.");
    }

    private static AlgorithmRunResult RunLongestCommonSubsequence(string input)
    {
        var parts = input.Split('|', 2, StringSplitOptions.TrimEntries);
        if (parts.Length != 2 || parts.Any(string.IsNullOrWhiteSpace))
            return new(false, "Enter two strings separated by |.", string.Empty);
        var left = parts[0];
        var right = parts[1];
        var dp = new int[left.Length + 1, right.Length + 1];
        for (var i = 1; i <= left.Length; i++)
        {
            for (var j = 1; j <= right.Length; j++)
            {
                dp[i, j] = left[i - 1] == right[j - 1]
                    ? dp[i - 1, j - 1] + 1
                    : Math.Max(dp[i - 1, j], dp[i, j - 1]);
            }
        }

        var subsequence = new StringBuilder();
        var row = left.Length;
        var column = right.Length;
        while (row > 0 && column > 0)
        {
            if (left[row - 1] == right[column - 1])
            {
                subsequence.Insert(0, left[row - 1]);
                row--;
                column--;
            }
            else if (dp[row - 1, column] >= dp[row, column - 1]) row--;
            else column--;
        }

        return new(true, $"Length {dp[left.Length, right.Length]} · subsequence \"{subsequence}\"", "The table stores the longest common subsequence for every pair of prefixes.");
    }

    private static bool TryParseTargetArray(string input, out int[] values, out int target, out string error)
    {
        var parts = input.Split('|', 2, StringSplitOptions.TrimEntries);
        if (parts.Length != 2)
        {
            values = [];
            target = 0;
            error = "Use comma-separated values followed by | target=number.";
            return false;
        }
        if (!TryParseIntegerList(parts[0], out values, out error))
        {
            target = 0;
            return false;
        }

        var match = TargetPattern().Match(parts[1]);
        if (match.Success && int.TryParse(match.Groups[1].Value, out target))
        {
            error = string.Empty;
            return true;
        }

        error = "Enter a valid integer after target=.";
        target = 0;
        return false;
    }

    private static bool TryParseIntegerList(string input, out int[] values, out string error)
    {
        var numbers = input.Split([',', ' ', ';', '[', ']'], StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (numbers.Length == 0 || numbers.Any(value => !int.TryParse(value, out _)))
        {
            values = [];
            error = "Enter one or more comma-separated whole numbers.";
            return false;
        }

        values = numbers.Select(int.Parse).ToArray();
        error = string.Empty;
        return true;
    }

    [GeneratedRegex(@"target\s*=\s*(-?\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex TargetPattern();

    [GeneratedRegex(@"amount\s*=\s*(\d+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex AmountPattern();
}
