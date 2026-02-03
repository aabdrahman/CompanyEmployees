namespace Entities.Exceptions;

public sealed class EmployeeCollectionBadRequest : BadRequestException
{
    public EmployeeCollectionBadRequest() : base("Company collection sent from client is empty.")
    {
    }
}