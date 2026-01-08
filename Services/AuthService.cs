using Microsoft.Maui.Storage;

namespace lume.Services
{
    public class AuthService
    {
        private const string PinKey = "user_pin";
        public bool IsAuthenticated { get; private set; } = false;

        public bool HasAccount()
        {
            return Preferences.ContainsKey(PinKey);
        }

        public bool CheckPin(string pin)
        {
            var storedPin = Preferences.Get(PinKey, string.Empty);
            return storedPin == pin;
        }

        public void SetPin(string pin)
        {
            Preferences.Set(PinKey, pin);
        }

        public void Login()
        {
            IsAuthenticated = true;
        }

        public void Logout()
        {
            IsAuthenticated = false;
        }
    }
}
