using System;
using System.Collections.Generic;

public class TwoSum
{
    // 풀이 1. 이중 반복문
    public static int[] FindIndicesBruteForce(int[] nums, int target)
    {
        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                {
                    return new int[] { i, j };
                }
            }
        }

        return Array.Empty<int>();
    }

    // 풀이 2. Dictionary로 한 번만 훑기
    public static int[] FindIndices(int[] nums, int target)
    {
        var numDict = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            int complement = target - nums[i];
            if (numDict.ContainsKey(complement))
            {
                return new int[] { numDict[complement], i };
            }
            numDict[nums[i]] = i;
        }

        return Array.Empty<int>();
    }

    public static void Main()
    {
        Test(new[] { 3, 8, 5, 14 }, 13); // 1, 2
        Test(new[] { 6, 1, 6 }, 12);     // 0, 2
        Test(new[] { 5, 2, 8 }, 10);     // 1, 2
    }

    static void Test(int[] nums, int target)
    {
        Console.WriteLine(string.Join(", ", FindIndicesBruteForce(nums, target)));
        Console.WriteLine(string.Join(", ", FindIndices(nums, target)));
    }
}