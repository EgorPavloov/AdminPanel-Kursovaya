namespace AdminPanel.Data;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty; // Пароль в открытом виде не храним!
    public string Role { get; set; } = "Admin"; // Роль для авторизации
}