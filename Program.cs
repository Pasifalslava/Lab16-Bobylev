int[] scores = { 74, 91, 58, 83, 67, 100, 42 };

Array.Sort(scores);
Array.Reverse(scores);

Console.WriteLine("Рейтинг по убыванию:");
Console.WriteLine(string.Join(", ", scores));
Console.WriteLine($"Первый (максимальный) элемент: {scores[0]}");
Console.WriteLine($"Последний (минимальный) элемент: {scores[scores.Length - 1]}");

int[] prices = { 450, 120, 780, 230, 560, 310 };
Array.Sort(prices);
Array.Reverse(prices);

Console.WriteLine("Цены от дорогих к дешёвым:");
Console.WriteLine(string.Join(", ", prices));
