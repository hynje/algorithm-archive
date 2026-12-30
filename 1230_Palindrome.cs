using System;

public class Palindrome
{
    public static bool IsPalindrome(string s)
    {
        int left = 0;
        int right = s.Length - 1;

        while (left < right)
        {
            // 왼쪽 문자가 알파벳|숫자가 아닌 경우
            if (!char.IsLetterOrDigit(s[left]))
            {
                left++;
                continue;
            }

            // 오른쪽 문자가 알파벳|숫자가 아닌 경우
            if (!char.IsLetterOrDigit(s[right]))
            {
                right--;
                continue;
            }

            // 대소문자를 구분하지 않고 비교
            if (char.ToLower(s[left]) != char.ToLower(s[right]))
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

    public static void Main()
    {
        string str1 = "Was it a car or a cat I saw?";
        string str2 = "Unity 6";
        string str3 = "1AA2";

        Console.WriteLine(IsPalindrome(str1)); // True
        Console.WriteLine(IsPalindrome(str2)); // False
        Console.WriteLine(IsPalindrome(str3)); // False
    }
}
