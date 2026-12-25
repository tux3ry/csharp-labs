namespace Task1;

class Program {
	public static void Main() {
		Console.WriteLine("Задание 1");
		Counter counter = new Counter(3);

		ThresholdReachedHandler onThresholdLambda = val => Console.WriteLine("Lambda");

		counter.ThresholdReached += onThresholdMethod;
		counter.ThresholdReached += onThresholdLambda;

		counter.Increment();
		counter.Increment();
		counter.Increment();
		counter.Increment();
		counter.Increment();

		counter.ThresholdReached -= onThresholdLambda;
		counter.Increment();
	}

	static void onThresholdMethod(int val) {
		Console.WriteLine("Method");
	}
}

public delegate void ThresholdReachedHandler(int currentValue);

class Counter {
	private int _threshold;
	public int Value {get; private set;}
	public event ThresholdReachedHandler? ThresholdReached;

	public Counter(int threshold) {
		_threshold = threshold;
	}

	public void Increment() {
		Value++;
		if (Value == _threshold) {
			ThresholdReached?.Invoke(Value);
		}
	}
}
