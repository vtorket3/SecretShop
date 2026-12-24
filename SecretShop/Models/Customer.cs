using SecretShop.Models;

namespace SecretShop.Models
{
    public class Customer
    {
        public string Name { get; set; } = "";

        public string Dialogue { get; set; } = "";

        public int AskingPrice { get; set; }

        public int MinimumAcceptedPrice { get; set; }
        public int Patience { get; set; } = 2;

        public Artifact Artifact { get; set; } = new();
    }
}