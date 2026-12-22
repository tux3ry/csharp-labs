try {
	Console.Write("1. Двоичное число (до 8 знаков): ");
	string binaryInput = Console.ReadLine() ?? "";
	Console.WriteLine($"Результат: {Convert.ToByte(binaryInput, 2)}");

	Console.Write("2. Десятичное число (целое): ");
	string demicalInput = Console.ReadLine() ?? "";
	int number = int.Parse(demicalInput);
	Console.WriteLine($"Результат: {Convert.ToString(number, 2)}");

	Console.WriteLine("3. Расчёт времени доставки:");
	int hours = ReadIntWithRange("Текущие часы (0-23): ", 0, 23);
	int minutes = ReadIntWithRange("Текущие минуты (0-59): ", 0, 59);
	int offset = ReadIntWithRange("Время доставки (мин): ", 0, int.MaxValue);
	
	int total = hours * 60 + minutes + offset;
	int resultHours = (total / 60) % 24;
	int resultMinutes = total % 60;
	
	Console.WriteLine($"Время доставки: {resultHours:D2}:{resultMinutes:D2}");
} catch {
	Console.WriteLine("Ошибка: Некорректные данные");
}

int ReadIntWithRange(string prompt, int min, int max) {
	Console.Write(prompt);
	string input = Console.ReadLine() ?? "";
	int number = int.Parse(input);
	if (number < min || number > max) {
		throw new Exception();
	}
	return number;
}

