namespace SecretShop.Models
{
    public class ArtifactTag
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";


        public double PriceMultiplier { get; set; }

        public int InspectionCost { get; set; } = 1;
        public bool IsRevealed { get; set; } = false;

        public string RequiredTool { get; set; } = "magnifier";
    }
}