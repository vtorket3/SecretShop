using Microsoft.AspNetCore.Http;

using SecretShop.Models;

using System.Text.Json;

namespace SecretShop.Services
{
    public class GameService
    {
        private const string SessionKey = "PawnshopGame";

        private readonly ArtifactGenerator _generator;

        public GameService(ArtifactGenerator generator)
        {
            _generator = generator;
        }

        public GameState GetState(ISession session)
        {
            string? json = session.GetString(SessionKey);

            if (json != null)
            {
                var state = JsonSerializer.Deserialize<GameState>(json);

                if (state != null)
                    return state;
            }

            GameState newState = new GameState
            {
                CurrentCustomer = _generator.GenerateCustomer()
            };

            Save(session, newState);

            return newState;
        }

        public void Save(ISession session, GameState state)
        {
            string json = JsonSerializer.Serialize(state);

            session.SetString(SessionKey, json);
        }

        public void Reset(ISession session)
        {
            session.Remove(SessionKey);
        }
    }
}