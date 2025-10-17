using System;

namespace Test.Domain.ValueObjects
{
    public record UserName
    {

        private string Value { get; init; }

        internal UserName(string value)
        {
            this.Value = value;
        }

        public static UserName Create(string value)
        {
            // Add validation logic here if needed
            Validate(value);
            return new UserName(value);
        }

        private static void Validate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name cannot be null or empty.");
            }
        }
    }

}
