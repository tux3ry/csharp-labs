Console.Write("1. Длина масива: ");
try {
	uint length = uint.Parse(Console.ReadLine() ?? "");
	string[] data = new string[length];
	for (int i = 0; i < length; i++) {
		Console.Write($"Значение для элемента {i}: ");
		data[i] = Console.ReadLine() ?? "";
	}
	Console.WriteLine(string.Join(", ", data));
} catch {
	Console.WriteLine("Ошибка: Невалидные данные");
}

Console.Write("2. Длина масива: ");
try {
	uint x = uint.Parse(Console.ReadLine() ?? "");
	int[] arr2 = new int[x];
	int first = 0;
	int last = (int)x - 1;
	for (int i = 0; i < x; i++) {
		if (i % 2 == 0) {
			Console.Write($"Введите элемент [{last}]: ");
			arr2[last] = int.Parse(Console.ReadLine() ?? "");
			last--;
		} else {
			Console.Write($"Введите элемент [{first}]: ");
			arr2[first] = int.Parse(Console.ReadLine() ?? "");
			first++;
		}
	}
	Console.WriteLine(string.Join(", ", arr2));	
} catch {
	Console.WriteLine("Ошибка: Невалидные данные");
}

int[,] matrix = new int[10, 10];
int maxRowSum = 0;
long maxColProd = 0;
for (int i = 0; i < 10; i++) {
	for (int j = 0; j < 10; j++) {
		matrix[i, j] = Random.Shared.Next(1, 5);
	}
}
for (int i = 0; i < 10; i++) {
	int rowSum = 0;
	for (int j = 0; j < 10; j++) {
		Console.Write($"{matrix[i, j]} ");
		rowSum += matrix[i, j];
	}
	Console.WriteLine($"| Сумма: {rowSum}");
	if (rowSum > maxRowSum) maxRowSum = rowSum;
}
Console.Write("Произведения: ");
for (int j = 0; j < 10; j++) {
	long colProd = 1;
	for (int i = 0; i < 10; i++) {
		colProd *= matrix[i, j];
	}
	Console.Write($"{colProd} ");
	if (colProd > maxColProd) maxColProd = colProd;
}
Console.WriteLine($"\nМаксимальная сумма строки: {maxRowSum}");
Console.WriteLine($"Максимальное произведение столбца: {maxColProd}");

