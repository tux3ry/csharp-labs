Console.Write("1. Введите строку: ");
char[] chars = (Console.ReadLine() ?? "").ToCharArray();
for (int i = 0; i < chars.Length; i++) {
	if (i % 2 == 0) {
		chars[i] = char.ToUpper(chars[i]);
	} else {
		chars[i] = char.ToLower(chars[i]);
	}
}
Console.WriteLine(chars);

Console.Write("2. Введите число до 1000: ");
try {
	ushort number = ushort.Parse(Console.ReadLine() ?? "");
	if (number > 1000) throw new Exception();
	for (int i = 0; i < number; i++) {
		Console.Write($"{i}, ");
	}
	Console.WriteLine(number);
} catch {
	Console.WriteLine("Ошибка: Невалидные данные");
}

Console.WriteLine("3. Перебор массива в обратном порядке:");
int[] arr = new int[5];

Console.Write("Исходный:");
for (int i = 0; i < arr.Length; i++)
{
	arr[i] = i + 1;
	Console.Write($" {arr[i]}");
}

Console.Write("\nОбратный:");
for (int i = arr.Length - 1; i >= 0; i--)
{
	Console.Write($" {arr[i]}");
}
Console.WriteLine();

