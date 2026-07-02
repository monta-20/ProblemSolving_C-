using System.Formats.Asn1;
using Test.LeetCode;

class Program
{
    static void Main()
    {
        EasyProblems s = new EasyProblems();
        int[] nums = { 9,9,9 };
        int[] res = s.LeetCode_66_PlusOne(nums);
      //  Console.WriteLine(string.Join("," , res));

        int x = 1457893245;
        int r = s.MySqrt(x);
      // Console.WriteLine($"The value of sqrt {x} is {r}");

        int y = 1;
        bool b = s.IsPerfectSquare(y);
        // Console.WriteLine($"The result is {b}");

        int X =26; 
        string R = s.ToHex(X);
        Console.WriteLine($"The hexadecimal representation of {X} is {R}");

    }
}
