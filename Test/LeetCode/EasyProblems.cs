using System;
using System.Collections.Generic;
using System.Text;

namespace Test.LeetCode
{
    internal class EasyProblems
    {
        public int[] LeetCode_66_PlusOne(int[] nums)
        {
            for ( int i = nums.Length - 1 ; i >=0; i--)
            {
                if (nums[i] == 9) nums[i] = 0; 
                else
                {
                    nums[i]++;
                    return nums; 
                }
            }
            int[] res = new int[nums.Length + 1];
            res[0] = 1;
            return res; 
        }
    }
}
