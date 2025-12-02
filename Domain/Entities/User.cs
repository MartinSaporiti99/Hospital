namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public int phoneNumber { get; set; }
        public DateOnly birthDate { get; set; }
        public int idRole { get; set; }
        public bool isActive { get; set; }

    }
}
