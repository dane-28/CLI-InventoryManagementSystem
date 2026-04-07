using System;

namespace MidtermLab.Models
{
    public class Supplier
    {
        private static int _nextId = 1;

        public int Id { get; private set; }
        public string Name { get; private set; }
        public string ContactPerson { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }
        public string Address { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public Supplier(string name, string contactPerson, string email, string phone, string address)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Supplier name cannot be empty.");
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Supplier email cannot be empty.");

            Id = _nextId++;
            Name = name.Trim();
            ContactPerson = contactPerson != null ? contactPerson.Trim() : string.Empty;
            Email = email.Trim();
            Phone = phone != null ? phone.Trim() : string.Empty;
            Address = address != null ? address.Trim() : string.Empty;
            CreatedAt = DateTime.Now;
        }

        public void UpdateDetails(string name, string contactPerson, string email, string phone, string address)
        {
            if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
            if (!string.IsNullOrWhiteSpace(email)) Email = email.Trim();
            if (contactPerson != null) ContactPerson = contactPerson.Trim();
            if (phone != null) Phone = phone.Trim();
            if (address != null) Address = address.Trim();
        }

        public override string ToString()
        {
            return string.Format("[{0}] {1} | Contact: {2} | Email: {3} | Phone: {4}",
                Id, Name, ContactPerson, Email, Phone);
        }
    }
}