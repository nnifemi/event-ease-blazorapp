namespace EventEase.Services
{
    public class UserSessionService
    {
        private readonly List<RegistrationModel> _registrations = new();

        public IReadOnlyList<RegistrationModel> Registrations => _registrations.AsReadOnly();

        public void RegisterUser(string name, string email)
        {
            if (!_registrations.Any(u => u.Email == email))
            {
                _registrations.Add(new RegistrationModel
                {
                    Name = name,
                    Email = email
                });
            }
        }

        public void ClearAll()
        {
            _registrations.Clear();
        }
    }

    public class RegistrationModel
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
