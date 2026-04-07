using System;

namespace MidtermLab.Models
{
    public class Category
    {
        private static int _nextId = 1;

        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public Category(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty.");

            Id = _nextId++;
            Name = name.Trim();
            Description = description != null ? description.Trim() : string.Empty;
            CreatedAt = DateTime.Now;
        }

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty.");
            Name = name.Trim();
        }

        public void UpdateDescription(string description)
        {
            Description = description != null ? description.Trim() : string.Empty;
        }

        public override string ToString()
        {
            return string.Format("[{0}] {1} - {2}", Id, Name, Description);
        }
    }
}