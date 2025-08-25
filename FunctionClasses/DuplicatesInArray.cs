namespace Leetcode.FunctionClasses
{
    public static class DuplicatesInArray
    {
       public static void CheckDuplicatesInArray()
        {
            int[] arr = { 1, 2, 4, 4, 5 };

            HashSet<int> set = new HashSet<int>(arr);

            if (set.Count == arr.Length)
            {
                Console.WriteLine("No duplicates found.");
            }
            else
            {
                Console.WriteLine("Duplicates found.");
            }
        }
    }
}
