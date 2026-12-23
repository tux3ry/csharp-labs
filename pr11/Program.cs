Console.Write("1. Введите число: ");
if (uint.TryParse(Console.ReadLine(), out uint num1)) {
	Console.WriteLine(Factorial((int)num1));
} else {
	Console.WriteLine("Ошибка: Невалидные данные");
}
long Factorial(int n) {
	if (n <= 1) return 1;
	return n * Factorial(n - 1);
}

Console.Write("2. Введите длину ряда: ");
if (int.TryParse(Console.ReadLine(), out int num2) && num2 > 0) {
	Fibonachi(num2);
	Console.WriteLine();
} else {
	Console.WriteLine("Ошибка: Невалидные данные");
}
void Fibonachi(int count, int a = 0, int b = 1) {
	if (count <= 0) return;
	Console.Write($"{a} ");
	Fibonachi(count - 1, b, a + b);
}

Console.Write("3. Длина массива: ");
if (int.TryParse(Console.ReadLine(), out int len) && len > 0) {
	int[] numbers = new int[len];
	for (int i = 0; i < len; i++) {
		numbers[i] = Random.Shared.Next(1, 255);
	}
	Console.WriteLine($"Масив: {string.Join(", ", numbers)}");
	Console.WriteLine($"Максимум: {FindMax(numbers, 0)}");
} else {
	Console.WriteLine("Ошибка: Невалидные данные");
}
int FindMax(int[] arr, int idx) {
	if (idx >= arr.Length - 1) {
		return arr[idx];
	}
	int next = FindMax(arr, idx + 1);
	if (next > arr[idx]) {
		return next;
	}
	return arr[idx];
}

