//222222222222222222222222222222222222222
//using System;

//class Program
//{
//    static void Main()
//    {
//        const int n = 5;
//        int[,] arr = new int[n, n];
//        Random rnd = new Random();
//        Console.WriteLine("array 5x5:");
//        for (int i = 0; i < n; i++)
//        {
//            for (int j = 0; j < n; j++)
//            {
//                arr[i, j] = rnd.Next(-100, 101);
//                Console.Write(arr[i, j].ToString().PadLeft(5));
//            }
//            Console.WriteLine();
//        }
//        int minVal = arr[0, 0], maxVal = arr[0, 0];
//        int minIndex = 0, maxIndex = 0;
//        int linearIndex = 0;

//        for (int i = 0; i < n; i++)
//        {
//            for (int j = 0; j < n; j++, linearIndex++)
//            {
//                int v = arr[i, j];
//                if (v < minVal)
//                {
//                    minVal = v;
//                    minIndex = linearIndex;
//                }
//                if (v > maxVal)
//                {
//                    maxVal = v;
//                    maxIndex = linearIndex;
//                }
//            }
//        }
//        Console.WriteLine($"\nMinimum: {minVal}, index = {minIndex}");
//        Console.WriteLine($"Maximum: {maxVal}, index = {maxIndex}");
//        int start = Math.Min(minIndex, maxIndex);
//        int end = Math.Max(minIndex, maxIndex);
//        int sum = 0;
//        linearIndex = 0;
//        for (int i = 0; i < n; i++)
//        {
//            for (int j = 0; j < n; j++, linearIndex++)
//            {
//                if (linearIndex > start && linearIndex < end)
//                    sum += arr[i, j];
//            }
//        }
//        Console.WriteLine($"\n sum of elements between minimum and maximum ={sum} ");
//    }
//}



//============================================== 6
//using System;
//using System.Text;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Enter the text:");
//        string input = Console.ReadLine();

//        string result = CapitalizeSentences(input);

//        Console.WriteLine("\nResult:");
//        Console.WriteLine(result);
//    }
//    static string CapitalizeSentences(string text)
//    {
//        if (string.IsNullOrWhiteSpace(text))
//            return text;
//        StringBuilder sb = new StringBuilder(text);
//        bool capitalizeNext = true;
//        for (int i = 0; i < sb.Length; i++)
//        {
//            if (capitalizeNext && char.IsLetter(sb[i]))
//            {
//                sb[i] = char.ToUpper(sb[i]);
//                capitalizeNext = false;
//            }
//            if (sb[i] == '.' || sb[i] == '!' || sb[i] == '?')
//                capitalizeNext = true;
//        }
//        return sb.ToString();
//    }
//}
