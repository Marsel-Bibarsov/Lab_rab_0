using System.Globalization;

Console.Write("Введите первое число: ");
string? inputA = Console.ReadLine();

Console.Write("Введите второе число: ");
string? inputB = Console.ReadLine();

// Поддерживаем и точку, и запятую в качестве десятичного разделителя
string normalizedA = (inputA ?? "").Trim().Replace(',', '.');
string normalizedB = (inputB ?? "").Trim().Replace(',', '.');

bool validA = double.TryParse(
    normalizedA,
    NumberStyles.Float,
    CultureInfo.InvariantCulture,
    out double a);

bool validB = double.TryParse(
    normalizedB,
    NumberStyles.Float,
    CultureInfo.InvariantCulture,
    out double b);

if (!validA || !validB)
{
    Console.WriteLine("Ошибка: введите корректные числа.");
    return;
}

Console.Write("Выберите действие (+ или -): ");
string? operation = (Console.ReadLine() ?? "").Trim();

switch (operation)
{
    case "+":
        double sum = a + b;
        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Результат: {a} + {b} = {sum}"));
        break;

    case "-":
        Console.WriteLine("Извините, пока такой функции нет.");
        break;

    default:
        Console.WriteLine("Ошибка: выберите '+' или '-'.");
        break;
}