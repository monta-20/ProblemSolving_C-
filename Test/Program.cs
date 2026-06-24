using Test.LeetCode;

class Program
{
    static void Main()
    {
        EasyProblems s = new EasyProblems();
        int[] nums = { 9,9,9 };
        int[] res = s.LeetCode_66_PlusOne(nums);
        Console.WriteLine(string.Join("," , res));
    }
}
