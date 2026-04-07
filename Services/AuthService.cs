using System;
using System.Collections.Generic;
using System.Linq;
using MidtermLab.Models;

namespace MidtermLab.Services
{
    public class AuthService
    {
        private readonly List<User> _users;
        private User _currentUser;

        public User CurrentUser { get { return _currentUser; } }
        public bool IsLoggedIn { get { return _currentUser != null; } }
        public bool IsAdmin { get { return _currentUser != null && _currentUser.Role == UserRole.Admin; } }

        public AuthService()
        {
            _users = new List<User>();
            SeedUsers();
        }

        public bool Login(string username, string password)
        {
            User found = null;
            foreach (User u in _users)
            {
                if (u.Username.Equals(username.Trim().ToLower(), StringComparison.Ordinal) && u.IsActive)
                {
                    found = u;
                    break;
                }
            }

            if (found == null || !found.VerifyPassword(password))
                return false;

            found.RecordLogin();
            _currentUser = found;
            return true;
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public User RegisterUser(string username, string fullName, string password, UserRole role)
        {
            foreach (User u in _users)
            {
                if (u.Username.Equals(username.Trim().ToLower()))
                    throw new InvalidOperationException(
                        string.Format("Username '{0}' already taken.", username));
            }

            var user = new User(username, fullName, password, role);
            _users.Add(user);
            return user;
        }

        public IReadOnlyList<User> GetAllUsers()
        {
            return _users.AsReadOnly();
        }

        private void SeedUsers()
        {
            _users.Add(new User("admin", "Administrator", "admin123", UserRole.Admin));
            _users.Add(new User("staff1", "Maria Santos", "staff123", UserRole.Staff));
        }
    }
}