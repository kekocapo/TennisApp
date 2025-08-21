namespace TennisApp.Domain
{
    using System;

    public class Player: BaseEntity
    {
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public DateTime BirthDate { get; private set; }
        public string? Nationality { get; private set; }
        public string Gender  { get; private set; }
        public string PhoneNumber { get; private set; }
        public User? User { get; private set; }
        public Guid? UserId { get; private set; }

        public string Email { get; private set; }
        // Navigation
        public ICollection<Registration> Registrations { get; private set; } = new List<Registration>();
        public ICollection<TeamPlayer> Teams { get; private set; } = new List<TeamPlayer>();

        private Player() { }

        public static Player Create(string firstName,
            string lastName,
            DateTime dateOfBirth,
            string gender,
            string phoneNumber,
            string email,
            Guid? userId
            )
        {
            return new Player
            {
                Id = Guid.NewGuid(), // or managed by the DB
                FirstName = firstName,
                LastName = lastName,
                BirthDate = dateOfBirth,
                Gender = gender,
                PhoneNumber = phoneNumber,
                UserId = userId,
                Email = email
            };
        }

        public void LinkUser(User user)
        {
            if (UserId != null)
                throw new InvalidOperationException("Player is already linked to a User.");

            UserId = user.Id;
            User = user;
        }
    }

}
