int[] numbers = { 15, 3, 21, 8, 1, 12 };

for (int i = 0; i < numbers.Length - 1; i++)
{
    for (int j = 0; j < numbers.Length - 1; j++)
    {
        if (numbers[j] < numbers[j + 1])
        {
            int temp = numbers[j];
            numbers[j] = numbers[j + 1];
            numbers[j + 1] = temp;
        }
    }
}

Console.WriteLine("Пузырьковая сортировка по убыванию:");
Console.WriteLine(string.Join(", ", numbers));

int[] values = { 42, 15, 7, 33, 21, 7, 18 };
Array.Sort(values);

Console.WriteLine("Array.Sort по возрастанию:");
Console.WriteLine(string.Join(", ", values));
