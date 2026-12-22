try {
	Console.WriteLine("Калькулятор (+, -, *, /, %, ^, sqrt, eq)");

	Console.Write("Выберите операцию: ");
	string operation = (Console.ReadLine() ?? "").Trim().ToLower();

	if (operation == "eq") {
		SolveEquation();
	} else {
		Calculate(operation);
	}
} catch {
	Console.WriteLine("Ошибка: Некорректные данные");
}

void SolveEquation() {
	double a = ReadDouble("a = ");
	if (a == 0) {
		Console.WriteLine("Ошибка: a не должно равняться 0");
		return;
	}
	double b = ReadDouble("b = ");
	double c = ReadDouble("c = ");

	double d = b * b - 4 * a * c;

	if (d > 0) {
		double x1 = (-b + Math.Sqrt(d)) / (2 * a);
		double x2 = (-b - Math.Sqrt(d)) / (2 * a);
		Console.WriteLine($"Результат: x1 = {x1}; x2 = {x2}");
	} else if (d == 0) {
		Console.WriteLine($"Результат: x = {-b / (2 * a)}");
	} else {
		Console.WriteLine("Результат: Корней нет");
	}
}

void Calculate(string operation) {
	double num1 = ReadDouble("Первое число: ");
	
	if (operation == "sqrt") {
		if (num1 < 0) {
			Console.WriteLine("Ошибка: Число не может быть меньше 0");
			return;
		}
		Console.WriteLine($"Результат: {Math.Sqrt(num1)}");
		return;
	}

	double num2 = ReadDouble("Второе число: ");

	switch (operation) {
		case "+":
			Console.WriteLine($"Результат: {num1 + num2}");
			break;
		case "-":
			Console.WriteLine($"Результат: {num1 - num2}");
			break;
		case "*":
			Console.WriteLine($"Результат: {num1 * num2}");
			break;
		case "/":
			if (num2 == 0) {
				Console.WriteLine("Ошибка: Делить на 0 нельзя");
				return;
			}
			Console.WriteLine($"Результат: {num1 / num2}");
			break;
		case "^":
			Console.WriteLine($"Результат: {Math.Pow(num1, num2)}");
			break;
		case "%":
			if (num2 == 0) {
				Console.WriteLine("Ошибка: Делить на 0 нельзя");
				return;
			}
			Console.WriteLine($"Результат: {num1 % num2}");
			break;
		default:
			Console.WriteLine("Ошибка: Неизвестная операция");
			break;
	}
}

double ReadDouble(string prompt) {
	Console.Write(prompt);
	return double.Parse(Console.ReadLine() ?? "");
}

