Console.Write("1. Введите пароль: ");
string pass = Console.ReadLine() ?? "";
bool hasDigit = false, hasUpper = false, hasSpecial = false;
foreach (char c in pass) {
	if (char.IsDigit(c)) hasDigit = true;
	else if (char.IsUpper(c)) hasUpper = true;
	else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
}
if (pass.Length >= 8 && hasDigit && hasUpper && hasSpecial) {
	Console.WriteLine("Пароль надёжный\n");
} else {
	Console.WriteLine("Пароль ненадёжный\n");
}

Console.Write("2. Введите число: ");
if (int.TryParse(Console.ReadLine(), out int n) && n > 0 && n % 2 != 0) {
	int spaces = n / 2;
	int stars = 1;
	while (stars <= n) {
		for (int i = 0; i < spaces; i++) {
			Console.Write(" ");
		}
		for (int i = 0; i < stars; i++) {
			Console.Write("*");
		}
		Console.WriteLine();
		spaces--;
		stars += 2;
	}
	spaces = 1;
	stars = n - 2;
	while (stars > 0) {
		for (int i = 0; i < spaces; i++) {
			Console.Write(" ");
		}
		for (int i = 0; i < stars; i++) {
			Console.Write("*");
		}
		Console.WriteLine();
		spaces++;
		stars -= 2;
	}
}

Console.WriteLine("3. Угадывание числа");
bool playAgain = true;
while (playAgain) {
	int secret = Random.Shared.Next(1, 101);
	int attempts = 0;
	while (true) {
		Console.Write("Ваш вариант: ");
		if (!int.TryParse(Console.ReadLine(), out int guess) || guess < 1 || guess > 100) {
			Console.WriteLine("Ошибка: Введите число от 1 до 100");
			continue;
		}
		attempts++;
		if (guess < secret) {
			Console.WriteLine("Больше");
		} else if (guess > secret) {
			Console.WriteLine("Меньше");
		} else {
			Console.WriteLine($"Правильный ответ, попыток: {attempts}");
			break;
		}
	}
	Console.Write("Повторная игра (yes/no): ");
	playAgain = (Console.ReadLine() ?? "").Trim().ToLower() == "yes";
}

