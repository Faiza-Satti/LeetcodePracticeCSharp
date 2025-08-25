namespace Leetcode.FunctionClasses
{
    public static class TwoSum
    {
        static int[] RunFunction(int[] nums, int target)
        {
            var map = new Dictionary<int, int>();

            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];
                if (map.ContainsKey(complement))
                {
                    return new int[] { map[complement], i };
                }
                map[nums[i]] = i; // store value against index
            }
            throw new InvalidOperationException("No two sum solution found.");
        }

        public static void RunTwoSum()
        {
            int[] nums = { 11, 7, 2, 15 };
            int target = 26;

            int[] result = RunFunction(nums, target);
            Console.WriteLine($"Indices: {result[0]}, {result[1]}"); // Output: 0, 1
        }

        #region Explanation
        //11 - 26=15 (added 11, 0)
        //7 - 26 = 19(added 7, 1)
        //2-26 = 24(added 2, 2)
        //15-26 = 11 found return (0, 3)

        //Time Complexity: O(n)
        //loop O(n)
        //containsKey if condition O(1)
        //insertion O(1)
        //O(1) + O(1) = O(1) (plus when sequentially)
        //O(n) * O(1) = O(n) (multiply when nested loop)

        //Why not use hashset?
        //HashSet<T> vs Dictionary<TKey, TValue>
        //Dictionary<TKey, TValue> → stores key-value pairs.
        //HashSet<T> → stores only unique values (keys), no associated index/value.
        #endregion Explanation
    }
}
