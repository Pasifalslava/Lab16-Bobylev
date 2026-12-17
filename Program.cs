int[] temperatures = { 18, 7, 23, 4, 15, 9 };

Console.WriteLine("Исходные температуры:");
Console.WriteLine(string.Join(", ", temperatures));

Array.Sort(temperatures);

Console.WriteLine("Отсортированные по возрастанию:");
Console.WriteLine(string.Join(", ", temperatures));
Console.WriteLine($"Самая низкая температура: {temperatures[0]}");
Console.WriteLine($"Самая высокая температура: {temperatures[temperatures.Length - 1]}");
