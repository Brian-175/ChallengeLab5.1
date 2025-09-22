using System.Diagnostics;
using System.Net.Mime;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 1, 3, 1, 3, 3, 5};
        string result = UniqueNumber(numbers);
        Console.WriteLine(result);

    }

    static string UniqueNumber(int[] nums)
    {
        Dictionary<int, int> dictionary = new Dictionary<int, int>();
        foreach (int num in nums)
        {
            if (dictionary.ContainsKey(num))
            {
                dictionary[num]++;
            }
            else
            {
                dictionary[num] = 1;
            }
        }
        foreach (var pair in dictionary)
        {
            if (pair.Value == 1)
            {
                return Convert.ToString(pair.Key);
                
            }
        }
        return "No unique number found.";
    }

}
