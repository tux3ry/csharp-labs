try {
	Console.Write("1. Введите строку: ");
	string str = Console.ReadLine() ?? "";
	Console.Write("Введите символ: ");
	string[] parts = str.Split(Console.ReadLine() ?? "");
	Console.WriteLine(string.Join(" ", parts));

	Console.Write("2. Введите строку: ");
	char[] chars = (Console.ReadLine() ?? "").ToCharArray();
	Console.Write("Введите символ: ");
	char symbol = char.Parse(Console.ReadLine() ?? "");
	int count = 0;
	for (int i = 0; i < chars.Length; i++) {
		if (chars[i] == symbol) {
			count++;
			chars[i] = char.ToUpper(chars[i]);
		}
	}

	Console.WriteLine($"Кол-во: {count}");
	Console.WriteLine(chars);

	Console.Write("3. Режим (1 - зашифровать, 2 - расшифровать): ");
	string mode = Console.ReadLine() ?? "";
	Console.Write("Введите слово: ");
	string word = (Console.ReadLine() ?? "").ToLower();
	Console.Write("Введите сдвиг: ");
	int shift = int.Parse(Console.ReadLine() ?? "");
	if (mode == "2") {
		shift = -shift;
	}
	string alphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
	string result = "";
	foreach (char c in word) {
		int idx = alphabet.IndexOf(c);
		if (idx == -1) {
			result += c;
		} else {
			int newIdx = idx + shift;
			while (newIdx >= 33) newIdx -= 33;
			while (newIdx < 0) newIdx += 33;
			result += alphabet[newIdx];
		}
	}
	Console.WriteLine(result);
} catch {
	Console.WriteLine("Ошибка: Невалидные данные");
}
