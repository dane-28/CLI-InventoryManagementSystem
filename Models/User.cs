using System;

namespace MidtermLab.Models
{
    public enum UserRole
    {
        Admin,
        Staff
    }

    public class User
    {
        private static int _nextId = 1;
        private string _passwordHash;

        public int Id { get; private set; }
        public string Username { get; private set; }
        public string FullName { get; private set; }
        public UserRole Role { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime LastLoginAt { get; private set; }
        public bool IsActive { get; private set; }

        public User(string username, string fullName, string password, UserRole role = UserRole.Staff)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username cannot be empty.");
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name cannot be empty.");

            Id = _nextId++;
            Username = username.Trim().ToLower();
            FullName = fullName.Trim();
            _passwordHash = HashPassword(password);
            Role = role;
            CreatedAt = DateTime.Now;
            LastLoginAt = DateTime.MinValue;
            IsActive = true;
        }

        public bool VerifyPassword(string password)
        {
            return _passwordHash == HashPassword(password);
        }

        public void RecordLogin()
        {
            LastLoginAt = DateTime.Now;
        }

        public void ChangePassword(string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("Password cannot be empty.");
            _passwordHash = HashPassword(newPassword);
        }

        public void Deactivate() { IsActive = false; }
        public void Activate() { IsActive = true; }

        private string HashPassword(string password)
        {
            int hash = 17;
            foreach (char c in password)
                hash = hash * 31 + c;
            return hash.ToString("X8");
        }

        public override string ToString()
        {
            return string.Format("[{0}] {1} ({2}) - Role: {3} | Active: {4}",
                Id, Username, FullName, Role, IsActive);
        }
    }
}