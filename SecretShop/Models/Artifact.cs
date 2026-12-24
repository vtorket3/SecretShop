using SecretShop.Models;

namespace SecretShop.Models
{
    public class Artifact
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";
        public int BasePrice { get; set; }

        public List<ArtifactTag> Tags { get; set; } = new();
    }
}