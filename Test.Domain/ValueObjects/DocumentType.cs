using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Domain.ValueObjects
{
    public class DocumentType
    {
        public string Value { get; init; }
        internal DocumentType(string value)
        {
            Value = value;
        }
        public static DocumentType Create(string value_)
        {
            // Add validation logic here if needed
            return new DocumentType(value_);
        }

        public static implicit operator String(DocumentType document)
        {
            return document.Value;
        }
    }
}
