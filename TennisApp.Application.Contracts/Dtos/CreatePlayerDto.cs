namespace TennisApp.Application.Contracts.Dtos
{
    public class CreatePlayerDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;    
        public string Email { get; set; } = string.Empty;    
        public string Gender { get; set; } = string.Empty;    
        public string PhoneNumber { get; set; } = string.Empty;    
        public DateTime DateOfBirth { get; set; } = DateTime.Now;
    }
}
