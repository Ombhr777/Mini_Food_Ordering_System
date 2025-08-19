namespace FoodOrderingSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; } // For demo purposes, plain text (better: hash in real app)
        public string Role { get; set; }     // "Admin" or "Customer"
    }

}
