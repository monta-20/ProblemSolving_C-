using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Test.LeetCode
{
    internal class EasyProblems
    {
        public int[] LeetCode_66_PlusOne(int[] nums)
        {
            for (int i = nums.Length - 1; i >= 0; i--)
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
        public int MySqrt(int x)
        {
            //O(sqrt(n))
            //for (int i = 0; i <= x; i++)
            //{
            //    int n = i * i; 
            //    if ( n > x )
            //    {
            //        return i -1; 
            //    }
            //    else if( n == x)
            //    {
            //        return i; 
            //    }
            //}
            //return 0;
            //O(log(n))
            int r = x, l = 0;
            int ans = -1;
            while (l <= r)
            {
                long m = (l + r) / 2;
                long n = m * m;
                if (n > x)
                {
                    r = (int)m - 1;
                }
                else if (n < x)
                {
                    ans = (int)m;
                    l = (int)m + 1;
                }
                else
                {
                    ans = (int)m;
                    return ans;
                }
            }
            return ans;
        }
        public bool IsPerfectSquare(int x)
        {
            long r = x, l = 0;
            while (l <= r)
            {
                long m = (l + r) / 2;
                int n = (int)m * (int)m;
                if (n == x)
                {
                    return true;
                }
                else if (n > x)
                {
                    r = (int)m - 1;
                }
                else
                {
                    l = (int)m + 1;
                }

            }
            return false;
        }

        public string ToHex(int num)
        {
            return num.ToString("X").ToLower(); 
            //if (num == 0) return "0";
            //uint uNum = (uint)num; 
            //string res = ""; 
            //while (uNum > 0 )
            //{
            //    uint r = uNum % 16; 
            //    if(r < 10)
            //    {
            //        res += r.ToString(); 
            //    }
            //    else
            //    {
            //        char c = (char)(r + 55);
            //        res += c; 
            //    }
            //    num /= 16; 
            //}
            //return new string(res.Reverse().ToArray()); 
        }
    }
}
