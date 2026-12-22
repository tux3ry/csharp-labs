Console.WriteLine("1. Пример разницы между while и do while");
int x = 10;
Console.Write("while (x < 5): ");
while (x < 5) {
    Console.Write(x);
}
Console.Write("\ndo while (x < 5): ");
do {
    Console.Write(x);
} while (x < 5);
Console.WriteLine();

Console.Write("2. Введите ограничение: ");
try {
	int limit = int.Parse(Console.ReadLine() ?? "");
	int num = 1;
	while (num <= limit) {
	    Console.Write($"{num} ");
	    num *= 2;
	}
	Console.WriteLine();
} catch {
	Console.WriteLine("Ошибка: Невалидные данные");
}

Console.Write("3. Количество чисел Фибоначчи: ");
try {
	uint count = uint.Parse(Console.ReadLine() ?? "");

	long num1 = 0;
	long num2 = 1;
	int i = 0;

	while (i < count) {
		Console.Write($"{num1} ");
		long next = num1 + num2;
		num1 = num2;
		num2 = next;
		i++;
	}
	Console.WriteLine();
} catch {
	Console.WriteLine("Ошибка: Невалидные данные");
}

