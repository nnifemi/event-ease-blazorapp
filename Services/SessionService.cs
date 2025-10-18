namespace EventEase.Services
{
    public class SessionService
    {
        public string? UserName { get; private set; }
        public string? UserEmail { get; private set; }
        public List<string> RegisteredEvents { get; private set; } = new();

        public void AddUser(string name, string email)
        {
            UserName = name;
            UserEmail = email;
        }

        public void RegisterEvent(string eventName)
        {
            if (!RegisteredEvents.Contains(eventName))
                RegisteredEvents.Add(eventName);
        }
    }
}
