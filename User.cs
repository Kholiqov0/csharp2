public class User
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Username { get; set; }
    public string PasswordHash { get; set; }
    public bool IsLoggedIn { get; set; }
    public DateTime CreatedAt { get; set; }

    public User(string firstName, string lastName, string username, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        Username = username;
        PasswordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        IsLoggedIn = false;
        CreatedAt = DateTime.Now; 
    }

    public void Login(string username, string password)
    {
        string incomingHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        if (Username == username && incomingHash == PasswordHash)
        {
            IsLoggedIn = true;
            Console.WriteLine($"Welcome, {FirstName}!");
        }
        else
        {
            Console.WriteLine("Error: chek your login or password.");
        }
    }

    public void Logout()
    {
        IsLoggedIn = false;
        Console.WriteLine("You are out of system.");
    }

    public string GetFullInfo()
    {
        return $"{FirstName} {LastName} | Login: {Username} | Online: {IsLoggedIn.ToString().ToLower()}";
    }

    public void ChangePassword(string oldPassword, string newPassword)
    {
        string oldHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(oldPassword));
        if (oldHash == PasswordHash)
        {
            PasswordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(newPassword));
            Console.WriteLine("The password changed successfully.");
        }
        else
        {
            Console.WriteLine("Last password is false.");
        }
    }

    public int GetAccountAgeInDays()
    {
        return (DateTime.Now - CreatedAt).Days;
    }
}