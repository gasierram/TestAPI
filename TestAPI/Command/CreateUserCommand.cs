namespace TestAPI.Command
{
    public record CreateUserCommand(Guid Id, string Name, string Email, string PhoneNumber, string DocumentType, string IdentificationNumber, string Address)
    {
    }
}
