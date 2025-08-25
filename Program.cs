using Leetcode.FunctionClasses;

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
