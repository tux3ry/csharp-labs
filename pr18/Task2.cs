namespace Task2;

class Program {
	public static void Main() {
		Console.WriteLine("Задание 2");
		TemperatureSensor sensor = new TemperatureSensor();
		Display display = new Display();
		Alarm alarm = new Alarm();
		Logger logger = new Logger();

		sensor.TemperatureChanged += display.OnTemperatureChanged;
		sensor.TemperatureChanged += alarm.OnTemperatureChanged;
		sensor.TemperatureChanged += logger.OnTemperatureChanged;
		
		sensor.SetTemperature(10);
		sensor.SetTemperature(81);
		
		sensor.TemperatureChanged -= alarm.OnTemperatureChanged;
		
		Console.WriteLine("Вызов с отпиской");
		sensor.SetTemperature(90);

		Console.WriteLine("История: ");
		foreach (string item in logger.History) {
			Console.WriteLine($" - {item}");
		}
	}
}

class TemperatureChangedEventArgs: EventArgs {
	public double OldValue { get; }
	public double NewValue { get; }
	public TemperatureChangedEventArgs(double oldValue, double newValue) {
		OldValue = oldValue;
		NewValue = newValue;
	}
}

class TemperatureSensor {
	private double _current;
	public event EventHandler<TemperatureChangedEventArgs>? TemperatureChanged;

	public void SetTemperature(double t) {
		if (_current != t) {
			double oldValue = _current;
			_current = t;
			TemperatureChanged?.Invoke(this, new TemperatureChangedEventArgs(oldValue, _current));
		}
	}
}

class Display {
	public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e) {
		Console.WriteLine($"{e.OldValue} -> {e.NewValue}");
	}
}

class Alarm {
	public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e) {
		if (e.NewValue > 80) {
			Console.WriteLine("ПЕРЕГРЕВ!");
		}
	}
}

class Logger {
	public List<string> History = new List<string>();

	public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e) {
		History.Add($"{e.OldValue} -> {e.NewValue}");
	}
}

