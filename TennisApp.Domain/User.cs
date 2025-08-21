namespace TennisApp.Domain
{
    using System;

    public class User: BaseEntity
    {
        public string Auth0Id { get; private set; } = null;
        public string Email { get; private set; }

        public Guid? PlayerId { get; private set; }
        public Player? Player { get; private set; }

        private User() { }

        public static User Create(string auth0Id, string email)
        {
            if (string.IsNullOrEmpty(auth0Id)) throw new ArgumentException("Auth0Id cannot be empty.", nameof(auth0Id));
            if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email cannot be empty.", nameof(email));

            return new User
            {
                Id = Guid.NewGuid(),
                Auth0Id = auth0Id,
                Email = email,  
            };
        }

        public void LinkToPlayer(Player player)
        {
            if (PlayerId != null)
                throw new InvalidOperationException("User is already linked to a Player.");

            PlayerId = player.Id;
            Player = player;
        }
    }

}
