using MassTransit;
using Message.Contracts;

namespace Payment.Service.Consumers;

public class RefundPaymentConsumer : IConsumer<RefundPayment>
{
    private readonly ILogger<RefundPaymentConsumer> _logger;

    public RefundPaymentConsumer(ILogger<RefundPaymentConsumer> logger)
    {
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<RefundPayment> context)
    {
        _logger.LogInformation(
            "Refunding {Amount} for order: {OrderId}",
            context.Message.Amount,
            context.Message.OrderId);

        // Simulate the refund
        await Task.Delay(1000, context.CancellationToken);
    }
}
