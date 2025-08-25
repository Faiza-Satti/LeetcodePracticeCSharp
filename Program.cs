using Leetcode.FunctionClasses;

Console.WriteLine("Hello, World!");

// duplicates in array

//int[] arr = { 1, 2, 4, 4, 5 };

//HashSet<int> set = new HashSet<int>(arr);

//if(set.Count == arr.Length)
//{
//    Console.WriteLine("No duplicates found.");
//}
//else
//{
//    Console.WriteLine("Duplicates found.");
//}


// missing number less than 2

//int[] arr = { 0, 1, 2, 4, 5 };
//HashSet<int> set = new HashSet<int>(arr);
////Range of 0 to arr.Length+1 sum - sum(set)

//var length = arr.Length;
//var actualSum = Enumerable.Range(0, length + 1).Sum();
//var setSum = set.Sum();
//if (setSum != actualSum)
//{
//    Console.WriteLine("Missing number found: " + (actualSum - setSum));
//}
//else
//{
//    Console.WriteLine("not found.");
//}


// missing numbers more than one

//int[] arr = { 0, 1, 2, 5 };
//HashSet<int> set = new HashSet<int>(arr);
//int max = arr.Max();
//set = new HashSet<int>(Enumerable.Range(0, max + 1)); 
//set.ExceptWith(arr);

//foreach (var item in set)
//{
//    Console.WriteLine(item);
//}


//TWO SUM
//static int[] TwoSum(int[] nums, int target)
//{
//    var map = new Dictionary<int, int>();

//    for (int i = 0; i < nums.Length; i++)
//    {
//        int complement = target - nums[i];
//        if (map.ContainsKey(complement))
//        {
//            return new int[] { map[complement], i };
//        }
//        map[nums[i]] = i; // store value against index
//    }
//    throw new InvalidOperationException("No two sum solution found.");
//}
//int[] nums = { 11, 7, 2, 15 };
//int target = 26;

//int[] result = TwoSum(nums, target);
//Console.WriteLine($"Indices: {result[0]}, {result[1]}"); // Output: 0, 1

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


//Valid parentheses
//for no sequence ([)]
//static bool getValid(string s)
//{
//    if ((s?.Length ?? 0) % 2 == 1) return false;
//    var counts = new Dictionary<char, int>
//    {
//        { '(', 0 }, { ')', 0 },
//        { '[', 0 }, { ']', 0 },
//        { '{', 0 }, { '}', 0 }
//    };
//    foreach (var ch in s)
//    {
//        if (counts.ContainsKey(ch))
//        {
//            counts[ch]++;
//        }
//    }
//    return counts['('] == counts[')'] &&
//           counts['['] == counts[']'] &&
//           counts['{'] == counts['}'];
//}

//Console.WriteLine(getValid("()[]{}")); // true
//Console.WriteLine(getValid("(]"));     // true (counts match)
//Console.WriteLine(getValid("([)]"));   // true (counts match)
//Console.WriteLine(getValid("((("));

//for sequence ()[]
//static bool getValid(string s)
//{
//    if ((s?.Length ?? 0) % 2 == 1) return false;

//    var stack = new Stack<char>();
//    var map = new Dictionary<char, char>
//        {
//            { ')', '(' },
//            { ']', '[' },
//            { '}', '{' }
//        };

//    foreach (char c in s)
//    {
//        if (map.ContainsValue(c)) // opening bracket
//        {
//            stack.Push(c);
//        }
//        else if (map.ContainsKey(c)) // closing bracket
//        {
//            if (stack.Count == 0 || stack.Pop() != map[c])
//                return false;
//        }
//    }

//    return stack.Count == 0;
//}

//Console.WriteLine(getValid("()[]{}")); // true
//Console.WriteLine(getValid("(]"));     // true (counts match)
//Console.WriteLine(getValid("()[]"));   // true (counts match)
//Console.WriteLine(getValid("((()"));


while (true)
{
    Console.WriteLine("\nChoose a problem to run:");
    Console.WriteLine("1. Duplicates in Array");
    Console.WriteLine("2. Missing Number (Single)");
    Console.WriteLine("3. Missing Numbers (Multiple)");
    Console.WriteLine("4. Two Sum");
    Console.WriteLine("5. Valid Parentheses - for sequence");
    Console.WriteLine("6. Valid Parentheses - for no sequence");
    Console.WriteLine("0. Exit");
    Console.Write("Enter option number: ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            DuplicatesInArray.CheckDuplicatesInArray();
            break;
        case "2":
            Missing.FindSingleMissing();
            break;
        case "3":
            Missing.FindSingleMissing();
            break;
        case "4":
            TwoSum.RunTwoSum();
            break;
        case "5":
            ValidParetheses.RunValidParenthesesSequence();
            break;
        case "6":
            ValidParetheses.RunValidParenthesesNoSequence();
            break;
        case "0":
            return; // exit program
        default:
            Console.WriteLine("Invalid choice, try again.");
            break;
    }
}
