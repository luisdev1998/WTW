using ClaimsReserving.Models;

namespace ClaimsReserving.Interfaces;

public interface ITriangleService
{
    TriangleResult BuildCumulativeTriangles(IReadOnlyList<ClaimRecord> records);
}
