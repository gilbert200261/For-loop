
using System.Globalization;

int[] numbers = { 2 ,3, 12, 21, 30};

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] % 2 == 0)
    {
        Console.WriteLine(numbers[i] + " is even");
    }
    else
    {
       Console.WriteLine(numbers[i] + " is odd"); 
    }
}