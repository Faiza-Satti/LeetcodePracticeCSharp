namespace Leetcode.FunctionClasses
{
    public static class ValidParetheses
    {
        static bool getValid(string s)
        {
            if ((s?.Length ?? 0) % 2 == 1) return false;

            var stack = new Stack<char>();
            var map = new Dictionary<char, char>
                {
                    { ')', '(' },
                    { ']', '[' },
                    { '}', '{' }
                };

            foreach (char c in s)
            {
                if (map.ContainsValue(c)) // opening bracket
                {
                    stack.Push(c);
                }
                else if (map.ContainsKey(c)) // closing bracket
                {
                    if (stack.Count == 0 || stack.Pop() != map[c])
                        return false;
                }
            }

            return stack.Count == 0;
        }

        public static void RunValidParenthesesSequence()
        {
            Console.WriteLine(getValid("()[]{}")); // true
            Console.WriteLine(getValid("(]"));     // true (counts match)
            Console.WriteLine(getValid("()[]"));   // true (counts match)
            Console.WriteLine(getValid("((()"));
        }

        static bool getValidNoSequence(string s)
        {
            if ((s?.Length ?? 0) % 2 == 1) return false;
            var counts = new Dictionary<char, int>
            {
                { '(', 0 }, { ')', 0 },
                { '[', 0 }, { ']', 0 },
                { '{', 0 }, { '}', 0 }
            };
            foreach (var ch in s)
            {
                if (counts.ContainsKey(ch))
                {
                    counts[ch]++;
                }
            }
            return counts['('] == counts[')'] &&
                   counts['['] == counts[']'] &&
                   counts['{'] == counts['}'];
        }

        public static void RunValidParenthesesNoSequence()
        {
            Console.WriteLine(getValidNoSequence("()[]{}")); // true
            Console.WriteLine(getValidNoSequence("(]"));     
            Console.WriteLine(getValidNoSequence("([)]"));
            Console.WriteLine(getValidNoSequence("((("));
        }     
    }
}
