using System;
using System.Diagnostics.SymbolStore;
using System.Reflection.Metadata;
using Test.Domain.ValueObjects;

namespace Test.Domain.Entities
{
    public class User
    {
        public Guid Id { get; init; }

        public DocumentType DocumentType { get; private set; }
        public string IdentificationNumber { get; private set; }
        public UserName FullName { get; private set; }
        public string Email { get; private set; }
        public string? PhoneNumber { get; private set; }
        public string? Address { get; private set; }

        public List<Invoice>? Invoices { get; private set; } 
        public Byte _isActive { get; private set; } = 1;

        public string Status { get; private set; }
        public User(Guid id)
        {
            this.Id = id;
            this.Status = "Creado";
        }
        public void SetDocumentType(DocumentType type)
        {
            DocumentType = type;
        }
        public void SetIdentificationNumber(string id)
        {
            IdentificationNumber = id;
        }
        public void SetName(UserName name)
        {
            FullName = name;
        }

        public void SetEmail(string email)
        {
            Email = email;
        }

        public void SetPhoneNumber(string phoneNumber)
        {
            PhoneNumber = phoneNumber;
        }
        public void SetAddress(string address)
        {
            Address = address;
        }
        public void SetStatus(string state) {
            Status = state;
        }
        public void SetIsActive(bool isActive) {
            var convert = isActive ? (Byte)1 : (Byte)0;
            _isActive = convert;

        }
    }
}
