using MassTransit;
using MassTransit.Transports;
using SagaPattern.Shared;

namespace SagaPattern.OrderService
{
	public sealed class OrderConsumer : IConsumer<PaymentResult>, IConsumer<StockReserved>
	{
		public Task Consume(ConsumeContext<PaymentResult> context)
		{
			// sipariş durumunu işlem başarılı ya da başarısız olarak değiştirebilir

			// eğer işlem başarılı ise product kuyruğuna haber verip stoktan düşülmesini sağlayabilir

			if (context.Message.IsDone)
			{
				var result = new ProductResult
				{
					OrderId = context.Message.OrderId,
					ProductId = context.Message.ProductId,
					Quantity = 5
				};
				context.Publish(result);
			}

			return Task.CompletedTask;
		}

		public Task Consume(ConsumeContext<StockReserved> context)
		{
			if (context.Message.IsSuccess)
			{
				Console.WriteLine($"Sipariş {context.Message.OrderId} başarıyla tamamlandı.");
			}
			else
			{
				// Stok düşülemediyse (Compensating Transaction - Telafi işlemi tetiklenmeli)
				// Örn: Ödemeyi iade etme kuyruğuna mesaj gönder.
			}

			return Task.CompletedTask;
		}
	}
}
