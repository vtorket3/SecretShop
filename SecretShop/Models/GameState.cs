

namespace SecretShop.Models
{
    public class GameState
    {
        public int Day { get; set; } = 1;

        public int Money { get; set; } = 500;

        public int InspectionPoints { get; set; } = 5;

        public int CustomersServed { get; set; } = 0;

        public Customer? CurrentCustomer { get; set; }

        public List<Artifact> Inventory { get; set; } = new();

        public string Message { get; set; } = "Добро пожаловать в ломбард.";

        public int CustomersToday { get; set; } = 0;

        public int CustomersPerDay { get; set; } = 4;

        public int DailyPayment { get; set; } = 150;

        public bool IsGameOver { get; set; } = false;
    }
}
