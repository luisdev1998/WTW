using ClaimsReserving.Models;

namespace ClaimsReserving.Interfaces;

public interface IResultWriter
{
    Task WriteAsync(TriangleResult result);
}
