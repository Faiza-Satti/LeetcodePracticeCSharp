namespace Leetcode.FunctionClasses
{
    public static class Missing
    {
       public static void FindSingleMissing()
       {
            int[] arr = { 0, 1, 2, 4, 5 };
            HashSet<int> set = new HashSet<int>(arr);

            var length = arr.Length;
            var actualSum = Enumerable.Range(0, length + 1).Sum();
            var setSum = set.Sum();
            if (setSum != actualSum)
            {
                Console.WriteLine("Missing number found: " + (actualSum - setSum));
            }
            else
            {
                Console.WriteLine("not found.");
            }
        }
       public static void FindMultipleMissing()
       {
            int[] arr = { 0, 1, 2, 5 };
            HashSet<int> set = new HashSet<int>(arr);
            int max = arr.Max();
            set = new HashSet<int>(Enumerable.Range(0, max + 1));
            set.ExceptWith(arr);

            foreach (var item in set)
            {
                Console.WriteLine(item);
            }
        }
    }
}
