Card card = new Card("Мир", 5000);
CreditCard credit = new CreditCard("Visa", 10000, 50000);
card.Balance = -100;
Card[] cards = { card, credit };
foreach (Card c in cards) {
	c.ShowInfo();
}

class Card {
	private decimal _balance;
	public string System { get; }
	public decimal Balance {
		get { return _balance; }
		set {
			if (value >= 0) {
				_balance = value;
			} else {
				Console.WriteLine("Ошибка: баланс должен быть больше 0");
			}
		}
	}
	public Card(string system, decimal balance) {
		System = system;
		Balance = balance;
	}
	public virtual void ShowInfo() {
		Console.WriteLine($"Платёжная система: {System}, баланс: {Balance} руб.");
	}
}

class CreditCard : Card {
	public decimal Limit { get; }
	public CreditCard(string system, decimal balance, decimal limit) : base(system, balance) {
		Limit = limit;
	}
	public override void ShowInfo() {
		Console.WriteLine($"Платёжная система: {System}, баланс: {Balance} руб., лимит {Limit} руб.");
	}
}

