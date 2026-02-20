
using Payments.Domain.Payments;

namespace FinFlow.Payments.Application.Abstractions;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    Task<Payment?> GetByTransactionIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
    Task AddAsync(
        Payment payment,
        CancellationToken cancellationToken = default);
}
