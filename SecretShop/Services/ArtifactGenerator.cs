
using SecretShop.Models;

namespace SecretShop.Services
{
    public class ArtifactGenerator
    {
        private readonly string[] artifactNames =
        {
            "Серебряный идол",
            "Сломанный астролябий",
            "Кольцо забытого короля",
            "Чёрная книга",
            "Кристалл из руин",
            "Золотая маска",
            "Старинный кинжал",
            "Механическое сердце"
        };

        private readonly string[] customerNames =
        {
            "Эдвард",
            "Морис",
            "Виктор",
            "Элиза",
            "Генрих",
            "Мария",
            "Оскар",
            "Изабель"
        };

        private readonly string[] dialogues =
        {
            "Мне срочно нужны деньги. Возьмёте эту вещь?",
            "Эту реликвию хранила ещё моя бабушка.",
            "Я не хочу знать, откуда она появилась.",
            "Предмет совершенно безопасен. Наверное.",
            "Предлагаю не задавать лишних вопросов."
        };

        private readonly (string Name, string Description, double Multiplier, int Cost, string ToolId)[] tagTemplates =
        {
            ("Древняя реликвия", "Предмет имеет историческую ценность.", 1.8, 2, "catalog"),
("Магические свойства", "Внутри предмета заключена магическая энергия.", 1.5, 2, "uv"),
("Редкий материал", "Предмет изготовлен из ценного материала.", 1.3, 1, "scales"),
("Хорошее состояние", "Предмет практически не повреждён.", 1.2, 1, "magnifier"),
("Подделка", "Предмет является дешёвой копией оригинала.", 0.3, 1, "magnifier"),
("Проклятие", "Предмет несёт на себе древнее проклятие.", 0.6, 2, "uv"),
("Повреждение", "Внутренний механизм или структура повреждены.", 0.75, 1, "magnifier"),
("Коллекционная ценность", "Коллекционеры готовы дорого заплатить за предмет.", 1.4, 1, "catalog")
        };

        public Artifact GenerateArtifact()
        {
            int tagCount = Random.Shared.Next(1, 4);

            var selectedTags = tagTemplates
                .OrderBy(x => Random.Shared.Next())
                .Take(tagCount)
                .ToList();

            Artifact artifact = new Artifact
            {
                Name = artifactNames[Random.Shared.Next(artifactNames.Length)],
                Description = "Необычный предмет неизвестного происхождения.",
                BasePrice = Random.Shared.Next(50, 201)
            };

            foreach (var tag in selectedTags)
            {
                artifact.Tags.Add(new ArtifactTag
                {
                    Name = tag.Name,
                    Description = tag.Description,
                    PriceMultiplier = tag.Multiplier,
                    InspectionCost = tag.Cost,
                    IsRevealed = false,
                    RequiredTool = tag.ToolId
                });
            }

            return artifact;
        }

        public int CalculateTruePrice(Artifact artifact)
        {
            double multiplier = 1.0;

            foreach (var tag in artifact.Tags)
            {
                multiplier *= tag.PriceMultiplier;
            }

            return Math.Max(1, (int)Math.Round(artifact.BasePrice * multiplier));
        }

        public Customer GenerateCustomer()
        {
            Artifact artifact = GenerateArtifact();

            int truePrice = CalculateTruePrice(artifact);

  
            int askingPrice = (int)(truePrice *
                (Random.Shared.Next(80, 151) / 100.0));

       
            int minimumPrice = (int)(truePrice *
                (Random.Shared.Next(35, 66) / 100.0));

            return new Customer
            {
                Name = customerNames[Random.Shared.Next(customerNames.Length)],

                Dialogue = dialogues[Random.Shared.Next(dialogues.Length)],

                AskingPrice = Math.Max(1, askingPrice),

                MinimumAcceptedPrice = Math.Max(1, minimumPrice),

                Patience = 2,

                Artifact = artifact
            };
        }
    }
}