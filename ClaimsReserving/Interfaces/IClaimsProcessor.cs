namespace ClaimsReserving.Interfaces;

public interface IClaimsProcessor
{
    Task<int> ProcessAsync();
}
