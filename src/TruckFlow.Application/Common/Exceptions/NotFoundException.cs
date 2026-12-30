namespace TruckFlow.Application.Common.Exceptions;

public sealed class NotFoundException : Exception
{
    public NotFoundException(
        string resourceName,
        object id)
        : base($"{resourceName} with id '{id}' was not found.")
    {
    }
}