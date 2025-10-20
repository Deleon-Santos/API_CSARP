namespace BibliotecaApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string LastName { get; set; } = string.Empty; // login
        public string Password { get; set; } = string.Empty; // senha 
    }
}
