namespace LagerGate.Core;

public sealed class DomainException(string errorCode, string message)
    : Exception($"{errorCode}: {message}")
{
    public string ErrorCode { get; } = errorCode;
}
