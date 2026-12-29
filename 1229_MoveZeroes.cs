using System;

// 문제: 정수 배열에서 0을 모두 맨 뒤로 보내고, 나머지 숫자의 순서는 유지한다. (새 배열 사용 금지)
// 예: [0, 3, 0, 1, 5] -> [3, 1, 5, 0, 0]
public class MoveZeroes
{
    // 풀이 1. 뒤에서부터 0을 찾아 한 칸씩 교환하며 맨 뒤로 보낸다.
    // 시간 O(n^2), 추가 공간 O(1)
    public static void MoveZeroesBySwap(int[] arr)
    {
        int endPos = arr.Length - 1; // 0이 쌓일 끝 경계
        int cur = arr.Length - 1;    // 탐색할 현재 인덱스

        while (cur >= 0)
        {
            if (arr[cur] == 0)
            {
                // 끝 경계까지만 이동하므로 이미 쌓인 0은 건드리지 않는다.
                for (int i = cur; i < endPos; i++)
                {
                    int temp = arr[i];
                    arr[i] = arr[i + 1];
                    arr[i + 1] = temp;
                }
                endPos--;
            }
            cur--;
        }
    }

    // 풀이 2. 투 포인터: 0이 아닌 숫자를 앞으로 당긴다.
    // write 앞쪽에는 0이 아닌 숫자가 원래 순서대로 쌓이고, write부터 read 앞까지는 모두 0이다.
    // 시간 O(n), 추가 공간 O(1)
    public static void MoveZeroesTwoPointers(int[] arr)
    {
        int write = 0; // 0이 아닌 숫자가 들어갈 자리

        for (int read = 0; read < arr.Length; read++)
        {
            if (arr[read] != 0)
            {
                int temp = arr[read];
                arr[read] = arr[write];
                arr[write] = temp;
                write++;
            }
        }
    }

    public static void Main()
    {
        int[] arr1 = { 0, 3, 0, 1, 5 };
        int[] arr2 = { 0, 3, 0, 1, 5 };

        MoveZeroesBySwap(arr1);
        MoveZeroesTwoPointers(arr2);

        Console.WriteLine(string.Join(", ", arr1)); // 3, 1, 5, 0, 0
        Console.WriteLine(string.Join(", ", arr2)); // 3, 1, 5, 0, 0
    }
}
