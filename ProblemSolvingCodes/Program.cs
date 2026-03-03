#region SearchFirstDuplicate
//static int? SearchFirstDuplicate(int[] arr)
//{
//    var Numbers = new Dictionary<int, int>();

//    foreach (var num in arr)
//    {
//        if (!Numbers.ContainsKey(num))
//            Numbers[num] = 0;

//        Numbers[num]++;

//        if (Numbers[num] == 2)
//            return num;
//    }

//    return null;
//}

//int[] arr = { 2, 5, 1, 2, 3, 5, 1 };
//Console.WriteLine(SearchFirstDuplicate(arr));
#endregion
#region Plindrome
//static bool IsPalindrome(char[] arr)
//{
//    int n = arr.Length;

//    for (int i = 0; i < n; i++)
//    {
//        for (int j = n - 1 - i; j >= 0; j--)
//        {
//            if (i + j == n - 1) 
//            {
//                if (arr[i] != arr[j])
//                    return false;

//                break;
//            }
//        }
//    }
//    return true;
//}
//string Name ;
//Console.WriteLine("Enter Name :");
//Name = Console.ReadLine();
// Name=Name.ToLower();
//Name=Name.Replace(" ","");
//char[] arr = Name.ToCharArray();
//Console.WriteLine(IsPalindrome( arr));
#endregion
#region LongestSubArray
//static int LongestSubArray(int[] arr, int k)
//{
//    int maxVal = 0;

//    for (int i = 0; i < arr.Length; i++)
//    {
//        int sum = 0;

//        for (int j = i; j < arr.Length; j++)
//        {
//            sum += arr[j];

//            if (sum == k)
//            {
//                int length = j - i + 1;
//                if (length > maxVal)
//                    maxVal = length;
//            }
//        }
//    }

//    return maxVal;
//}

//int[] arr = { 1, -1, 5, -2, 3 };
//int k = 3;

//Console.WriteLine(LongestSubArray(arr, k));
#endregion
