using FinFlow.BuildingBlocks.Domain;
using FinFlow.BuildingBlocks.Results;
using FinFlow.Payments.Domain.Errors;
using FinFlow.Payments.Domain.Events;

namespace Payments.Domain.Payments
{
    public sealed class Payment : AggregateRoot
    {
        public Guid Id { get; private set; }

        public Guid TransactionId { get; private set; }

        public decimal Amount { get; private set; }

        public PaymentStatus Status { get; private set; }

        public string? FailureReason { get; private set; }

        public DateTime CreatedOnUtc { get; private set; }

        public DateTime? ProcessedOnUtc { get; private set; }

        public string CorrelationId { get; private set; }

        private Payment() { }

        private Payment(Guid id, Guid transactionId, decimal amount, string correlationId)
        {
            Id = id;
            TransactionId = transactionId;
            Amount = amount;
            Status = PaymentStatus.Pending;
            CreatedOnUtc = DateTime.UtcNow;
            CorrelationId = correlationId;
        }

        public static Result<Payment> Start(Guid transactionId,
            decimal amount, 
            string correlationId)
        {
            if (transactionId == Guid.Empty)
                return Result<Payment>.Failure(PaymentErrors.InvalidTransaction);

            if (amount <= 0)
                return Result<Payment>.Failure(PaymentErrors.InvalidAmount);

            var payment = new Payment(
                Guid.NewGuid(),
                transactionId,
                amount,
                correlationId);

            payment.AddDomainEvent(
                new PaymentStartedDomainEvent(
                    payment.Id,
                    payment.TransactionId,
                    payment.Amount,
                    payment.CorrelationId));

            return Result<Payment>.Success(payment);
        }

        public Result Confirm(string correlationId)
        {
            if (Status != PaymentStatus.Pending)
                return Result.Failure(PaymentErrors.InvalidState);

            Status = PaymentStatus.Confirmed;
            ProcessedOnUtc = DateTime.UtcNow;

            AddDomainEvent(
                new PaymentConfirmedDomainEvent(
                    Id,
                    TransactionId,
                    Amount,
                    correlationId));

            return Result.Success();
        }
        
        public Result Fail(string reason, string correlationId)
        {
            if (Status != PaymentStatus.Pending)
                return Result.Failure(PaymentErrors.InvalidState);

            if (string.IsNullOrWhiteSpace(reason))
                return Result.Failure(PaymentErrors.EmptyFailureReason);

            Status = PaymentStatus.Failed;
            FailureReason = reason;
            ProcessedOnUtc = DateTime.UtcNow;

            AddDomainEvent(
                new PaymentFailedDomainEvent(
                    Id,
                    TransactionId,
                    reason,
                    correlationId));

            return Result.Success();
        }

        public void Process(string correlationId)
        {
            if (Amount > 5000)
            {
                Fail("Amount exceeds allowed limit.", correlationId);
                return;
            }

            Confirm(correlationId);
        }




    }
}

