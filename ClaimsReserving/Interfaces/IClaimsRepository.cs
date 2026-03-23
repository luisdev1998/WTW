using ClaimsReserving.Models;

namespace ClaimsReserving.Interfaces;

public interface IClaimsRepository
{
    Task<IReadOnlyList<ClaimRecord>> GetAllAsync();

    Task<IReadOnlyList<string>> GetWarningsAsync();
}
