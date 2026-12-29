namespace EventEase.Services;

public class UserSessionService
{
    public string DisplayName { get; private set; } = "Guest";

    public void SetUser(string name)
    {
        DisplayName = string.IsNullOrWhiteSpace(name) ? "Guest" : name.Trim();
    }
}
