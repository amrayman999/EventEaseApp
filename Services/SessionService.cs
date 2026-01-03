using System;

namespace EventEaseApp.Services
{
    public class SessionService
    {
        private string? _currentUser;
        public event Action? OnChange;

        public string? CurrentUser => _currentUser;

        public void SignIn(string name)
        {
            _currentUser = name;
            Notify();
        }

        public void SignOut()
        {
            _currentUser = null;
            Notify();
        }

        private void Notify() => OnChange?.Invoke();
    }
}
