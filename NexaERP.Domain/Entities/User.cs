namespace NexaERP.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public string Role { get; private set; }
    public bool IsActive { get; private set; }
    
    public User(string username, string passwordHash, string role)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new ArgumentException("Username cannot be null or whitespace.");
        if (string.IsNullOrWhiteSpace(passwordHash)) throw new ArgumentException("PasswordHash cannot be empty.");
        
        Username = username;
        PasswordHash = passwordHash;
        Role = role ?? "User";
        IsActive = true;
    }
    
    public void Deactivate()
    {
        IsActive = false;
    }
}