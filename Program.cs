int[] numbers = { 12, 7 };

Console.WriteLine("До обмена:");
Console.WriteLine(string.Join(", ", numbers));

int temp = numbers[0];
numbers[0] = numbers[1];
numbers[1] = temp;

Console.WriteLine("После обмена:");
Console.WriteLine(string.Join(", ", numbers));

