# Coding round

## Method

Clarify inputs and constraints, state the simple solution, improve it, name time and space complexity, test edge cases aloud, then code. Prefer readable correctness over a clever shortcut.

## Practice set

| # | Problem | Expected approach | Time / extra space |
|---|---|---|---|
| 1 | Reverse words without reversing letters | Scan tokens or split, reverse token order | O(n) / O(n) |
| 2 | First non-repeating character | Frequency dictionary, second pass | O(n) / O(k) |
| 3 | Valid palindrome ignoring punctuation | Two pointers | O(n) / O(1) |
| 4 | Longest substring without repeats | Sliding window and last-seen dictionary | O(n) / O(k) |
| 5 | Two-sum indices | Dictionary of value to index | O(n) / O(n) |
| 6 | Move zeroes in place | Read/write pointers | O(n) / O(1) |
| 7 | Merge overlapping intervals | Sort by start, sweep | O(n log n) / O(n) |
| 8 | Maximum subarray sum | Kadane's algorithm | O(n) / O(1) |
| 9 | Top K frequent values | Frequency map and heap/buckets | O(n log k) / O(n) |
| 10 | Balanced brackets | Stack | O(n) / O(n) |
| 11 | Queue using two stacks | Input/output stacks, amortized transfer | O(1) amortized / O(n) |
| 12 | Detect linked-list cycle | Slow and fast pointers | O(n) / O(1) |
| 13 | Reverse a linked list | Previous/current/next pointers | O(n) / O(1) |
| 14 | Binary search first occurrence | Store match, continue left | O(log n) / O(1) |
| 15 | Merge sort | Divide, recursively sort, merge | O(n log n) / O(n) |
| 16 | Generate all subsets | Backtracking include/exclude | O(n*2^n) / O(n) stack |
| 17 | Fibonacci with bounded recomputation | Iteration or memoization | O(n) / O(1) iterative |
| 18 | Thread-safe hit counter design | Atomic increment or concurrent keyed counters | O(1) / O(k) |
| 19 | Newest ticket per category | `ROW_NUMBER()` partitioned by category | O(n log n), engine-dependent |
| 20 | Paginated agent queue | Filter, stable sort, `OFFSET/FETCH`; index filter/order keys | Engine-dependent |

## Worked C# examples

```csharp
static int[] TwoSum(int[] values, int target)
{
    var seen = new Dictionary<int, int>();
    for (var index = 0; index < values.Length; index++)
    {
        var complement = target - values[index];
        if (seen.TryGetValue(complement, out var match))
            return [match, index];

        seen[values[index]] = index;
    }

    return [];
}
```

```csharp
static bool HasCycle(Node? head)
{
    var slow = head;
    var fast = head;
    while (fast?.Next is not null)
    {
        slow = slow?.Next;
        fast = fast.Next.Next;
        if (ReferenceEquals(slow, fast)) return true;
    }

    return false;
}
```

```csharp
static int BinarySearchFirst(int[] sorted, int target)
{
    var left = 0;
    var right = sorted.Length - 1;
    var answer = -1;
    while (left <= right)
    {
        var middle = left + (right - left) / 2;
        if (sorted[middle] >= target) right = middle - 1;
        else left = middle + 1;
        if (sorted[middle] == target) answer = middle;
    }

    return answer;
}
```

Define `Node` as a linked-list node with `Node? Next` during the exercise. Discuss null, empty, duplicate, overflow, Unicode, ordering, and large-input cases before claiming completion.

## SQL coding prompts

Use [`003_interview_lab.sql`](../database/003_interview_lab.sql) to explain joins, grouping, windows, CTEs, views, procedures, triggers, transactions, isolation, constraints, and indexes. For every query, explain logical correctness first and index support second; an index cannot repair an incorrect query.
