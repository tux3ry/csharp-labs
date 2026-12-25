Console.Write("1. Введите натуральное число: ");
if (uint.TryParse(Console.ReadLine(), out uint num) && num > 0) {
	Console.WriteLine($"Сумма цифр: {SumDigits(num)}\n");
} else {
	Console.WriteLine("Ошибка: Невалидные данные\n");
}
uint SumDigits(uint n) {
	if (n < 10) return n;
	return n % 10 + SumDigits(n / 10);
}

Console.Write("2. Первое число: ");
bool okA = uint.TryParse(Console.ReadLine(), out uint a);
Console.Write("Второе число: ");
bool okB = uint.TryParse(Console.ReadLine(), out uint b);
if (okA && okB && (a > 0 || b > 0)) {
	Console.WriteLine($"{Gcd(a, b)}");
} else {
	Console.WriteLine("Ошибка: Невалидные данные");
}
uint Gcd(uint x, uint y) {
	if (y == 0) return x;
	return Gcd(y, x % y);
}

Console.Write("3. Количество дисков: ");
if (int.TryParse(Console.ReadLine(), out int disks) && disks > 0) {
	Hanoi(disks, 'A', 'C', 'B');
} else {
	Console.WriteLine("Ошибка: Невалидные данные");
}
void Hanoi(int n, char from, char to, char aux) {
	if (n <= 0) return;
	Hanoi(n - 1, from, aux, to);
	Console.WriteLine($"Диск {n}: {from} -> {to}");
	Hanoi(n - 1, aux, to, from);
}

