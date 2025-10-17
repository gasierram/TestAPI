using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Domain.ValueObjects
{
    public record UserId
    {
        public Guid Value { get; init; }
        internal UserId(Guid value_)
        {
            Value = value_;
        }

        public static UserId Create(Guid value_)
        {
            // Add validation logic here if needed
            return new UserId(value_);
        }

        public static implicit operator Guid(UserId userId)
        {
            return userId.Value;
        }
    }
}
