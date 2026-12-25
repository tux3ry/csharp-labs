namespace Task3;

class Program {
	public static void Main() {
		Console.WriteLine("Задание 3");
		OrderService service = new OrderService();
		EmailNotifier email = new EmailNotifier();
		SmsNotifier sms = new SmsNotifier();
		WarehouseService warehouse = new WarehouseService();

		service.OrderPlaced += email.OnOrderPlaced;
		service.OrderPlaced += sms.OnOrderPlaced;
		service.OrderPlaced += warehouse.OnOrderPlaced;

		service.PlaceOrder(1, 5000, "kaserka.caserca@gmail.com");
		service.PlaceOrder(2, 15000, "example.com");
		service.OrderPlaced -= sms.OnOrderPlaced;
		service.PlaceOrder(3, 12000, "user@mail.ru");
	}
}

class OrderPlacedEventArgs : EventArgs {
	public int OrderId { get; }
	public decimal Amount { get; }
	public string CustomerEmail { get; }
	public OrderPlacedEventArgs(int orderId, decimal amount, string customerEmail) {
		OrderId = orderId;
		Amount = amount;
		CustomerEmail = customerEmail;
	}
}

class OrderService {
	private EventHandler<OrderPlacedEventArgs>? _orderPlaced;
	public event EventHandler<OrderPlacedEventArgs>? OrderPlaced {
		add {
			_orderPlaced += value;
			Console.WriteLine($"Подписан {value?.Method.Name}");
		}
		remove {
			_orderPlaced -= value;
			Console.WriteLine($"Отписан {value?.Method.Name}");
		}
	}

	public void PlaceOrder(int id, decimal amount, string email) {
		Console.WriteLine($"\nЗаказ #{id} ({amount}):");
		OnOrderPlaced(new OrderPlacedEventArgs(id, amount, email));
	}

	protected virtual void OnOrderPlaced(OrderPlacedEventArgs e) {
		EventHandler<OrderPlacedEventArgs>? handlers = _orderPlaced;
		if (handlers == null) return;

		foreach (EventHandler<OrderPlacedEventArgs> handler in handlers.GetInvocationList()) {
			try {
				handler(this, e);
			} catch (Exception ex) {
				Console.WriteLine($"Ошибка: {ex.Message}");
			}
		}
	}
}

class EmailNotifier {
	public void OnOrderPlaced(object? sender, OrderPlacedEventArgs e) {
		Console.WriteLine($"Письмо на {e.CustomerEmail}: заказ #{e.OrderId} принят");
	}
}

class SmsNotifier {
	public void OnOrderPlaced(object? sender, OrderPlacedEventArgs e) {
		if (e.Amount > 10000) {
			throw new Exception("SMS-шлюз недоступен");
		}
		Console.WriteLine($"SMS Заказ #{e.OrderId}");
	}
}

class WarehouseService {
	public void OnOrderPlaced(object? sender, OrderPlacedEventArgs e) {
		Console.WriteLine($"Резерв товара для заказа #{e.OrderId}");
	}
}

