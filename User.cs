using System;

namespace MyApp.Domain.Entities
{
    public class User
    {
        public Guid Id { get; init; }
        public UserName Name { get; private set; }
        public string Email { get; private set; }
        public string PhoneNumber { get; private set; }

        public User(Guid id)
        {
            this.Id = id;
        }

        public void SetName(UserName name)
        {
            this.Name = name;
        }

        public void SetEmail(string email)
        {
            this.Email = email;
        }
    }

}
